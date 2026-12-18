"""Release report. Never copy a result across versions, or count a fallback as live.

Run from the root with a complete, network-denied player run:
python3 -B Tools/inquiry_verdict.py BUILD --out docs/beta/INQUIRY_42.md
"""
from pathlib import Path
import argparse, csv, json, re, math, subprocess
from collections import Counter
from inquiry_matrix import report,features
from inquiry_receipt import identity, proof_files, digest
ROOT=Path(__file__).resolve().parents[1]
QA=ROOT/'Tests/QA/Inquiry'
FIELDS={'04':['see'],'01':['lookup','reasons'],'18':['offer','compare','explain'],'11':['teach']}
def read(path):return json.loads(path.read_bytes())
def lines(path):return list(csv.reader(path.open(),delimiter='\t'))
def rel(path):return str(path.relative_to(ROOT))
def write(path,items):
    path.write_text(json.dumps(items,ensure_ascii=False,indent=2)+'\n')
def path_for(code):return 'inq.'+code+'.v1'
def numerical_match(lab,independent):
    """Read the units declared by the independent author before comparing.

    A reviewer may record ratios as decimals and also print both percentages,
    e.g. 0.5（50％）. The other reviews with percentages already use 0–100.
    Never infer the scale from a failed comparison or a value below one.
    """
    pair=independent['measure']
    if len(pair)!=2 or 'valueA' not in lab or 'valueB' not in lab:return False
    equivalents=re.findall(r'(\d+\.\d+)（(\d+(?:\.\d+)?)％）',independent['abJa'])
    if equivalents and lab.get('unit','').strip() in ('%','％'):
        if len(equivalents)!=2:return False
        if not all(math.isclose(float(frac),v) and math.isclose(float(percent),v*100)
                   for (frac,percent),v in zip(equivalents,pair)):return False
        pair=[v*100 for v in pair]
    return all(math.isclose(lab[k],v,abs_tol=.001,rel_tol=0)
               for k,v in zip(('valueA','valueB'),pair))
def keyed(rows,func):
    result={func(x):x for x in rows}
    assert len(result)==len(rows),'duplicate evidence'
    return result
def confirm(root,player,name,scenario):
    p=root/name
    proof=read(p/'receipt.json')
    assert all(proof[k]==v for k,v in player.items()) and proof['files']==proof_files(p),name
    assert proof['case']==scenario and proof['networkDenied'] and '(deny network*)' in (p/'network.sb').read_text()
    assert proof['savedOnly']==(name=='manual') and not proof['disabled']
    return p
def audit(model,ev,player):
    meta=read(ev/'manifest.json')
    assert meta['build']==player['build'] and meta['sha']==player['sha'] and 'deny network*' in meta['networkPolicy']
    assert meta['assembly']==player['player']['Resources/Data/Managed/Assembly-CSharp.dll']
    assert {k.split('/')[-1]:v for k,v in player['player'].items() if k.startswith('Resources/Inquiry/')}==meta['package']
    for path,h in meta['cases'].items():assert digest(QA/path)==h,path
    assert all(('frozen%d.json'%i)in meta['cases'] for i in range(1,8))
    data=list(map(json.loads,(ev/'scores.jsonl').open()))
    assert (ev/'complete.txt').read_text().strip()==f"{player['build']} {player['sha']} {len(data)} synthetic trials"
    ids=keyed(data,lambda r:(r['test'],r['id']))
    assert len(model['profiles'])==42
    return ids
def state_match(trial):
    return trial['status']=='pass' and all(stage['source']=='local_model' and stage['status']=='ok' and stage['modelRevision']
        and stage['elapsedMs']<stage['timeoutMs'] and (stage['step']=='lookup' or (stage['tokensOut'] or 0)>0)
        for stage in trial['steps'])
def main():
    ap=argparse.ArgumentParser()
    ap.add_argument('build')
    ap.add_argument('--experiment',default='aggregate')
    ap.add_argument('--out',type=Path)
    options=ap.parse_args()
    assert re.fullmatch('[a-z0-9-]+',options.build)
    d=ROOT/'Builds/Beta'/options.build
    ev=d/'Evidence'
    player=identity(d)
    src=ROOT/'Assets/Resources'
    for k in ['Canopy','Inquiry','InquiryAnswers']:
        path=src/(k+'.json')
        assert path.read_bytes()==subprocess.check_output(['git','show',player['sha']+':'+rel(path)],cwd=ROOT)
    catalog=read(src/'Inquiry.json')
    book=read(src/'Canopy.json')
    assert digest(src/'Canopy.json')==catalog['bookHash']
    check_passages=b'ProofRow("passages"' in subprocess.check_output(
        ['git','show',player['sha']+':Assets/Canopy/InquiryFullProof.cs'],cwd=ROOT)
    passages=keyed(lines(ev/'live/passages.tsv'),lambda r:r[0]) if check_passages else {}
    solutions={r['profileId']:r['accepted'] for r in read(src/'InquiryAnswers.json')['answers']}
    fields=[f['code'] for f in book['fields']]
    assert fields==[r['fieldCode'] for r in catalog['profiles']]
    def number(ref):
        c,j=ref.split('/')
        return fields.index(c)*8+int(j)
    dual={}
    for k,case in [('live','inqLive'),('manual','inqManual'),('routes','inqRoutes'),('vision','inqVision')]:
        p=confirm(ev,player,k,case)
        if k in ('manual','live'):
            dual[k]=(keyed(lines(p/'journey.tsv'),lambda r:(r[0],r[1])),
                     keyed(lines(p/'trace.tsv'),lambda r:r[0]),keyed(lines(p/'links.tsv'),lambda r:r[0]),
                     keyed(lines(p/'routes.tsv'),lambda r:r[0]))
            assert len(dual[k][0])==168
            if k=='manual':assert not(p/'stages.tsv').exists()
            else:stages=lines(p/'stages.tsv')
        if k=='routes':
            routes=keyed(lines(p/'routes.tsv'),lambda r:int(r[1]))
            assert set(routes)==set(range(336)) and not (p/'stages.tsv').exists()
        if k=='vision':
            shots=keyed(lines(p/'vision.tsv'),lambda r:r[0])
            observations=[r for r in lines(p/'stages.tsv')if r[2]=='see']
            assert len(shots)==len(observations)==126
    experiments=ev/options.experiment
    trials=audit(catalog,experiments,player)
    proofs=ev/'verdict'
    proofs.mkdir(exist_ok=True)
    results=[]
    not_ok=[]
    for idx,profile in enumerate(catalog['profiles']):
        code=profile['fieldCode'];key=path_for(code);anchor=number(profile['anchorLeaf'])
        assert key==profile['profileId'] and anchor//8==idx
        destination=profile['linkRef'].split('/')[0]
        pack=next(r['batch'] for r in read(ROOT/'Curriculum/Inquiry/routes.json') if r['fieldCode']==code)
        def query(name):return next(r for r in read(QA/(name+str(pack)+'.json')) if r['code']==code)
        blind=query('blind')
        independent=query('fq')
        accepted=solutions[key]
        assert accepted==independent['case']==[blind['chosen']] and independent['a'] and independent['b']
        routes_ok=all(routes[j]==[code,str(j),str(anchor),'04,01,18,11','pass'] for j in range(idx*8,idx*8+8))
        lab=trials['E18',code+'.change']
        reject=trials['E18-reject',code+'.unlisted']
        for mode,local in [('live',True),('manual',False)]:
            journey,trace,links,opened=dual[mode]
            for feature in features:
                row=journey[code,feature]
                checks={'returnEight':routes_ok,'journey':row[2]=='pass',
                    'anchor':opened[code]==[code,str(anchor),str(anchor),'04,01,18,11','pass'],
                    'branch':links.get(code)==[code,destination,'pass']}
                claims=[code+'.entry.'+str(j) for j in range(8)]+[code+'.'+mode+'.'+feature,code+'.link']
                if local:
                    calls=[r for r in stages if r[:2]==[key,feature]]
                    checks['sequence']=[r[2] for r in calls]==FIELDS[feature]
                    checks['actualModel']=all(r[4] and r[5] and int(r[9])<{'lookup':4000,'see':19000}.get(r[2],13000)
                        and (r[2]=='lookup' or int(r[7])>0) for r in calls)
                else:calls=[]
                if feature=='04':
                    checks['registration']=row[3]==profile['propId'] and int(row[4])==int(local)
                    if local:
                        for view in ['front','side','absent']:
                            name=code+'-'+view
                            got=shots[name]
                            claims.append(name)
                            target='none' if view=='absent' else profile['propId']
                            checks[name]=(got[5]=='pass' and got[1]==got[3]==target and
                                (got[2:5]==['False','none','-'] if view=='absent' else
                                 got[2]=='True' and got[4]=='attribute' and got[10] in ('1','2')))
                elif feature=='01':
                    checks['linkIndependent']=destination!=code and row[5]==profile['linkRef']
                    if local:
                        checks['citation']=int(row[3]) in (1,2,3) and row[4] in profile['evidenceIds']
                        if check_passages:
                            excerpt=passages.get(code)
                            checks['passage']=False
                            if excerpt and checks['citation'] and excerpt[1]==row[4]:
                                start,length=map(int,excerpt[2:4])
                                text=book['fields'][idx]['lessons'][anchor%8][row[4].split('#')[1]]
                                checks['passage']=(0<=start and 7<=length<=51 and start+length<len(text)
                                    and (start==0 or text[start-1]=='。') and text[start+length]=='。'
                                    and '。' not in text[start:start+length] and excerpt[4] in ('quote','focus'))
                        for form in ['prompt','paraphrase']:
                            name=code+'.'+form
                            t=trials['E01',name];claims.append(name)
                            checks[form]=(state_match(t) and t['grounded'] and t['target']==profile['anchorLeaf']
                              and t['semanticHit'] and all(i.split('#')[0]==j for i,j in zip(t['ids'],t['semantic'])))
                            if check_passages:
                                checks[form+'GameProof']=(len(t['semantic'])==len(t['ids'])==len(t['extracts'])
                                    and all(e.get('verifiedByGame') and e['sourceOk'] for e in t['extracts']))
                    else:
                        checks['savedSource']=row[4]=='-'
                        checks['keywordRetrieved']=int(row[3]) in (1,2,3)
                elif feature=='18':
                    checks['trace']=trace[code][1]==profile['labKind'] and int(trace[code][2])>1 and trace[code][3]=='pass'
                    checks['origin']=row[-1]==('model' if local else 'manual')
                    if local:
                        checks['measured']=row[3:6]==dual['manual'][0][code,feature][3:6]
                        checks['tool']=state_match(lab) and lab.get('accepted') and lab.get('reject') and lab['predicted']=='B'
                        checks['returned']=lab.get('expectedChange')==row[3] and bool(lab.get('measurementSha'))
                        checks['unregistered']=reject['status']=='pass' and reject['steps'][0]['status']=='invalid'
                        claims+=[lab['id'],reject['id']]
                        if blind['measure'] is not None:
                            checks['numerical']=numerical_match(lab,blind)
                    checks['independentReview']=bool(blind['abJa'] and independent['a'] and independent['b'])
                else:
                    checks['transfer']=int(row[4]) in accepted and row[3]==('contradiction' if local else 'cards')
                    claims.append(code+'.C')
                    if local:
                        for label in ('both','missing_b','missing_a','contradiction','abstain'):
                            name=code+'.'+label
                            t=trials['E11',name];claims.append(name)
                            checks[label]=state_match(t) and t['expected']==label==t['predicted']
                status='pass' if all(checks.values()) else 'fail'
                route='live' if local else 'fallback'
                note=dict(code=code,feature=feature,mode=route,platform='Mac',build=player['build'],status=status,cases=claims)
                dest=proofs/f'{code}-{feature}-{route}.json'
                if status!='pass':not_ok.append((dest.name,[k for k,v in checks.items() if not v]))
                write(dest,dict(**note,sha=player['sha'],checks=checks,journey=row,stageCount=len(calls),
                   sources=[rel(ev/p/'receipt.json') for p in (mode,'routes')+ (('vision',) if local and feature=='04' else ())]
                   +([rel(experiments/'manifest.json')] if local else [])))
                results.append(dict(note,evidence=rel(dest)))
    assert len(results)==336
    write(proofs/'ledger.json',results)
    write(proofs/'exceptions.json',not_ok)
    report(book,results,options.build,'Mac',options.out or proofs/'matrix.md')
    print('observations',len(shots),'lessons',len(routes),'journeys',len(dual['live'][0]),'+',len(dual['manual'][0]))
    print('exceptions',len(not_ok),not_ok[:30])
if __name__=='__main__':main()
