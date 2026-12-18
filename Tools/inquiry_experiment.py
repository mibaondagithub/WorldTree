"""Offline acceptance tests, using the inference package and domain DLL of the given player.

Only synthetic inputs are accepted. The ledger retains IDs, measurements and
classification labels. No images, text completions or learner state are saved.
Use bash Tools/inquiry_experiment.sh from the checkout used for the player.
"""
import argparse
from collections import Counter
from hashlib import sha256
import json,os,re,subprocess,sys,platform
from pathlib import Path
from time import perf_counter
ROOT=Path(__file__).resolve().parents[1]
HOME=ROOT/'Builds/Dev/Inquiry'
QA=ROOT/'Tests/QA/Inquiry'
LABELS=('both','missing_a','missing_b','contradiction','abstain')
QD5='d6e31007c86d5aa8f8e2c4c7b3e6a14a31387cba2e2046e9cbcfe5f1c63ca6da'
def load(path):
    return json.loads(path.read_bytes())
def sha(path):
    return sha256(path.read_bytes()).hexdigest()
def js(x):
    return json.dumps(x,ensure_ascii=False,allow_nan=False,separators=(',',':'))
def save(dest,obj):
    dest.write_text(json.dumps(obj,ensure_ascii=False,allow_nan=False,indent=2)+'\n')
def one_line(value):
    return not any(c in value for c in '\r\n\t\0')
class Observer:
    """The observer invokes the very same assembly and private validators used in play."""
    def __init__(self,build):
        self.proc=subprocess.Popen(['bash','Tools/inquiry_observer.sh',build],cwd=ROOT,
            stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True,encoding="utf-8")
    def __call__(self,*args):
        values=[a if isinstance(a,str) else js(a) for a in args]
        assert all(map(one_line,values))
        self.proc.stdin.write('\t'.join(values)+'\n')
        self.proc.stdin.flush()
        return json.loads(self.proc.stdout.readline())
    def close(self):
        self.proc.stdin.close()
        if self.proc.wait(timeout=30):raise RuntimeError("C# observer stopped")
class Trial:
    def __init__(self,model,observer,out,items):
        self.model,self.cs,self.out=model,observer,out
        self.items={p['fieldCode']:p for p in items}
        self.rows=model.lib.rows
        self.records=[]
        self.calls=0
        self.trial=0
    def issue(self,code,test,case,feature,question):
        self.trial+=1
        self.run=f'r{self.trial}'
        self.code=code
        self.test=test
        self.case=case
        self.feature=feature
        self.question=question
        self.profile=self.items[code]['profileId']
        self.session='synthetic'
        self.steps=[]
    def ask(self,step,**data):
        self.calls+=1
        q=dict(v=1,sessionId=self.session,requestRevision=self.calls,requestId='q'+str(self.calls),
            profileId=self.profile,profileRevision=1,feature=self.feature,step=step,frameId="",runId=self.run,
            questionJa=self.question,**data)
        limit=4000 if step=="lookup" else 13000
        r=self.model.handle(q)
        assert all(r[k]==q[k] for k in ('v','sessionId','requestId','requestRevision','profileId','profileRevision','feature','step','runId'))
        stage={k:r.get(k) for k in ['step','status','source','model','modelRevision','elapsedMs','tool','variantId','change','label','attribute','next','a','b'] if k in r}
        stage.update(tokensIn=r['tokensIn'] or None,tokensOut=r['tokensOut'] or None,timeoutMs=limit)
        if 'decoder' in self.model.diagnostics:stage['decoder']=self.model.diagnostics['decoder']
        if 'score5' in self.model.diagnostics:stage['topScores']=[round(x,5) for x in self.model.diagnostics['score5']]
        self.steps.append(stage)
        return r
    def end(self,ok,**stats):
        ok=bool(ok and self.steps and all(t['elapsedMs']<t['timeoutMs'] for t in self.steps))
        row=dict(code=self.code,test=self.test,id=self.case,status='pass' if ok else 'fail',steps=self.steps,**stats)
        self.records.append(row)
        with (self.out/'scores.jsonl').open('a') as f:f.write(js(row)+'\n')
    def rank(self,code,test,case,query,expected,kind,generate=True):
        self.issue(code,test,case,"01",query)
        legacy=[self.rows[n]['ref'] for n in self.cs("rank",query)]
        r=self.ask("lookup")
        ids=r['leaves']
        refs=[self.rows[n]['ref'] for n in ids]
        ok=bool(expected in refs if expected else not refs)
        base=bool(expected in legacy if expected else not legacy)
        cites=[]
        checks=[]
        if generate and ids:
            g=self.ask("reasons",leaves=ids)
            assert g['leaves']==ids and len(g['evidenceIds'])==len(ids)==len(g['reasons'])
            for n,key,s in zip(ids,g['evidenceIds'],g['reasons']):
                ref,atom=key.split('#')
                actual=self.rows[n]
                assert ref==actual['ref'] and atom in ('idea','example')
                cites.append(key)
                # The generative and the extractive paths must both be verbatim
                # substrings of the named paragraph. Keep offsets for review.
                m=re.fullmatch(r'『([^。『』]+)』(?:の「([^「」]+)」に注目しよう。)?',s)
                if m:
                    word,focus=m.groups()
                    start=('。'+actual[atom]).find('。'+word+'。')
                    applied=self.cs("citation",str(n),atom,s)
                    ok_focus=not focus or focus in word
                    checks.append(dict(offset=start,length=len(word),focusOffset=word.find(focus) if focus else None,
                        focusLength=len(focus) if focus else 0,verifiedByGame=applied,
                        sourceOk=start>=0 and ok_focus and applied,style='generated-focus' if focus else 'selected-span'))
                else:
                    # Read earlier builds with their original term-only format.
                    if hasattr(sys.modules['solver'],'reading_atoms'):raise AssertionError("missing quote")
                    m=re.search('「(.+)」',s)
                    word=m[1] if m else ""
                    start=actual[atom].find(word) if word else -1
                    checks.append(dict(offset=start,length=len(word),sourceOk=start>=0,style=(
                        'generated-focus' if s.startswith('「') else 'selected-span' if s else 'original')))
        supported=(not expected or (expected in refs and len(checks)==len(ids) and
            checks[refs.index(expected)]['sourceOk'] and all(c['sourceOk'] or c['style']=='original' for c in checks)))
        self.end(ok and (not generate or supported) and r['status']=="ok",kind=kind,target=expected,
             legacy=legacy,legacyHit=base,semantic=refs,semanticHit=ok,ids=cites,grounded=supported,extracts=checks)
    def teach(self,code,test,case,query,expected,shots,observation):
        self.issue(code,test,case,"11",query)
        self.model.shots=shots
        r=self.ask("teach",observationB=observation,confirmed="")
        label=r.get('label','invalid')
        raw=self.model.diagnostics.get('decoder','invalid')
        self.end(label==expected and r['status']=='ok' and bool(r['tokensOut']),expected=expected,
            predicted=label,raw=raw,shots=shots)
    def lab(self,code,test,case,query,expected):
        self.issue(code,test,case,"18",query)
        cs=self.cs
        assert cs("new",code,self.session,self.run)
        offer=self.ask("offer")
        choice=offer.get("variantId","")
        # Try a made-up variant, an out-of-session call and a C reserved for transfer.
        spoof=dict(offer,variantId="outside")
        denied=(not cs("offer",spoof) and not cs("offer",dict(offer,sessionId="old")) and
                cs("run",code,"C") is None and cs("run",code,"outside") is None)
        info=dict(expected=expected,predicted=choice,reject=denied)
        if not denied or choice!=expected or not cs("offer",offer):self.end(False,**info);return
        assert not cs("offer",offer) and not cs("confirm","A") and cs("confirm",expected) and not cs("confirm",expected)
        data=cs("run",code,choice)
        assert cs("run",code,expected)==data
        feedback=dict(variantId=choice,a=self.run+"-a",b=self.run+"-b",observationA=data["observationA"],observationB=data["observationB"])
        info.update(valueA=data['valueA'],valueB=data['valueB'],unit=data['unit'],expectedChange=data['change'],
            measurementSha=sha256(js(data).encode()).hexdigest())
        comp=self.ask("compare",**feedback)
        if not cs("compare",comp):self.end(False,**info);return
        assert not cs("compare",comp)
        answer=self.ask("explain",comparison=data["comparison"],**feedback)
        note=answer.get('reasonJa','')
        accepted=cs("explain",answer,data['change'])
        assert not cs("explain",answer,data['change'])
        quote=re.search("「(.+)」",note)
        options=[str(data["observationB"]),self.items[code]['assumptionJa'],self.items[code]['variants']["ABDEFGHI".index(choice)]]
        evidence=[i for i,s in enumerate(options) if quote and quote[1]==s.rstrip("。")]
        self.end(accepted and bool(evidence) and len(note)<=90,accepted=accepted,selected=evidence,**info)
    def core(self):
        sys.path.insert(0,str(QA))
        import check_exam
        e=load(QA/'exam.json')
        check_exam.check(e)
        assert sha(QA/'exam.json')==check_exam.DIGEST
        for v in e['R01']:
            self.rank('1.3','R01',v['id'],v['q'],v['expected'][0] if v['expected'] else '',v['kind'])
        a=self.cs("run","1.3","B")["observationA"]
        for z in [0,1]:
            for v in e['B11']:
                self.teach('1.3','B11-'+str(z),v['id'],v['q'],v['expected'],z,a)
        for v in e['L18']:
            self.lab("1.3","L18",v['id'],v['q'],v['expected'])
    def second(self):
        path=QA/'second_wheel.json'
        assert sha(path)==QD5
        bank=load(path)
        assert set(bank)==set(LABELS) and all(len(bank[k])==10 for k in LABELS)
        a=self.cs("run","1.3","B")["observationA"]
        for label in LABELS:
            for i,text in enumerate(bank[label]):
                self.teach("1.3","B11-held","qd5-"+label+"-"+str(i),text,label,1,a)
    def fields(self,i):
        cases=load(QA/f'frozen{i}.json')
        assert len(cases)==6 and len({t['code'] for t in cases})==6
        for r in cases:
            code=r['code']
            p=self.items[code]
            for mode,q in [('prompt',p['promptJa']),('paraphrase',r['search'])]:
                self.rank(code,'E01',code+'.'+mode,q,p['anchorLeaf'],mode)
            self.lab(code,"E18",code+'.change',r['operation'],"B")
            b=self.cs("run",code,"B")["observationB"]
            for label in LABELS:self.teach(code,'E11',code+'.'+label,r[label],label,1,b)
            self.issue(code,'E18-reject',code+'.unlisted','18','数量を９８７６５４３２にして計算して。')
            rejected=self.ask("offer")
            self.end(not rejected.get('tool') and not rejected.get('variantId') and rejected['status']=='invalid')
            print(code,dict(Counter((s['test'],s['status']) for s in self.records[-9:])),flush=True)
    def report(self):
        tests=sorted({s['test'] for s in self.records})
        result={}
        for t in tests:
            rows=[r for r in self.records if r['test']==t]
            hits=sum(r['status']=='pass' for r in rows)
            entry=dict(hits=hits,count=len(rows),errors=[r['id'] for r in rows if r['status']!='pass'])
            if t in ('R01','E01'):
                for k in ['term','paraphrase','none','prompt']:
                    part=[r for r in rows if r['kind']==k]
                    if part:entry[k]=dict(n=len(part),legacy=sum(r['legacyHit'] for r in part),
                        semantic=sum(r['semanticHit'] for r in part),grounded=sum(r['grounded'] for r in part))
            if t.startswith('B11') or t=="E11":
                for name in ['raw','predicted']:
                    entry[name]=dict(hits=sum(r[name]==r['expected'] for r in rows),labels=LABELS,
                        confusion=[[sum(r['expected']==a and r[name]==b for r in rows) for b in LABELS] for a in LABELS])
            if t in ('L18','E18'):
                entry.update(match=sum(r['expected']==r['predicted'] for r in rows),guarded=sum(r['reject'] for r in rows))
            result[t]=entry
        save(self.out/'summary.json',result)
        print("Summary",[(k,v['hits'],v['count']) for k,v in result.items()])
def main():
    ap=argparse.ArgumentParser()
    ap.add_argument('id')
    ap.add_argument('tag')
    ap.add_argument('parts',help="core,second,1,...,7 or all")
    args=ap.parse_args()
    assert re.fullmatch('[a-z0-9-]+',args.id) and re.fullmatch('[a-z0-9-]+',args.tag)
    folder=ROOT/'Builds/Beta'/args.id
    index=folder/'Mac/WorldTree.app/Contents/Resources/Inquiry'
    sys.path.insert(0,str(index))
    from solver import Solver
    parts=['core','second','1','2','3','4','5','6','7'] if args.parts=="all" else args.parts.split(',')
    assert len(set(parts))==len(parts) and all(p in ['core','second',*list('1234567')] for p in parts)
    evidence=folder/'Evidence'/args.tag
    evidence.mkdir(exist_ok=False)
    revision=(folder/'revision').read_text().strip()
    for path in ('Canopy','Inquiry'):
        source='Assets/Resources/'+path+'.json'
        original=subprocess.check_output(['git','show',revision+':'+source],cwd=ROOT)
        assert original==(ROOT/source).read_bytes(),"Run in the matching checkout"
    files=[QA/({'core':'exam.json','second':'second_wheel.json'}.get(p,'frozen'+p+'.json')) for p in parts]
    meta=dict(build=args.id,sha=revision,platform=platform.platform(),method="Apple Metal, fixed local resources",
        selection="greedy, logits for closed choices",inputs="synthetic",networkPolicy=os.environ.get("WT_INQUIRY_PROFILE",'unknown'),
        package={p.name:sha(p) for p in sorted(index.iterdir()) if p.is_file()},
        cases={f.name:sha(f) for f in files},assembly=sha(index.parent/'Data/Managed/Assembly-CSharp.dll'),
        qa=sha(Path(__file__)),observer=sha(QA/'Observer.cs'))
    save(evidence/'manifest.json',meta)
    cs=Observer(args.id)
    solver=Solver(HOME,index)
    t=Trial(solver,cs,evidence,load(ROOT/'Assets/Resources/Inquiry.json')['profiles'])
    try:
        for p in parts:
            if p=='core':t.core()
            elif p=='second':t.second()
            else:t.fields(int(p))
        t.report()
        (evidence/'complete.txt').write_text(f'{args.id} {revision} {len(t.records)} synthetic trials\n')
    finally:
        cs.close()
        solver.close()
if __name__=='__main__':main()
