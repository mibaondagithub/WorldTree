"""Build an offline three-dimensional curriculum graph. Python 3.10+, stdlib only."""
import argparse, base64, csv, gzip, hashlib, io, json, re, subprocess, unicodedata
from collections import defaultdict, Counter
from pathlib import Path
from itertools import combinations

HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
TITLE=(ROOT/'README.md').read_text('utf-8').splitlines()[0].split('｜',1)[0].lstrip('# ')
GOV='https://www.mext.go.jp/content/20230901-mxt_syoto01-000010374_'
LOD='https://w3id.org/jp-cos/'
MEXT='https://www.mext.go.jp/a_menu/other/data_00001.htm'
SOURCE={
'e.csv':(GOV+'27.csv','6d9a6dadf1593e15bad7c4e480eeea8dd91866600be2a94965582c8c774d3d7f'),
'j.csv':(GOV+'09.csv','b8b5ad6cb52e5cfe5e390312b732b1325fffc5044b20a25e666075c74a569311'),
'h.csv':(GOV+'01.csv','1073408f7b0396e79413be9f8a80a6ab3a79dcd063b7412929a4517b8b8bc67d'),
'section-hierarchy-20240704.ttl':(LOD+'section-hierarchy-20240704.ttl','d65d23040d84ef971ff6e313e2ef0d85f1ddacb8fba7c81635b0d20580a82fb3'),
'cs-basic-advanced-20250824.ttl':(LOD+'cs-basic-advanced-20250824.ttl','4e7686c29a53b88efd2cb5c89bb50e3e503041a24c3f08110d68eca6f6d4b640'),
'cs-citations-20250817.ttl':(LOD+'cs-citations-20250817.ttl','63c3ec906bcb9288158020255aeff7385e5d77ca0d1e0099c9cbd51133b3ff01')
}
def get_inputs(cache,download):
    cache.mkdir(exist_ok=True,parents=True)
    texts={}
    for name,(url,h) in SOURCE.items():
        p=cache/name
        if not p.exists() and download:
            subprocess.run(['curl','--fail','--location','--show-error','--silent','--max-time','90','--retry','2',url,'--output',str(p)],check=True)
        if not p.exists(): raise SystemExit(f'Missing {p}. Supply the files or use --download.')
        b=p.read_bytes()
        if hashlib.sha256(b).hexdigest()!=h: raise SystemExit(f'Unexpected source revision {name}. Inspect before changing the hash.')
        texts[name]=b.decode('utf-8-sig')
    return texts

def code(s):
    return (s if s.startswith('8') else '8'+s).ljust(16,'0')
def lines(file):
    return [s.strip() for s in (HERE/file).read_text(encoding='utf8').splitlines() if s.strip() and not s.lstrip().startswith('#')]
def subj(c):return c[:3]
def isSubject(c):return c[2] not in '0no'
def isCourse(c):return c[1]=='4' and c[3]!='0' and c[4]=='5' and not c[5:].strip('0')
def isContent(c):return c[6]=='3' or c[4]=='4'
def isKanji(c):return c[:5]=='82100' and c[7:]!='000000000'
def tag(c):
    if not isSubject(c):return 'overview'
    if isCourse(c):return 'course'
    if isKanji(c):return 'kanji'
    if isContent(c):return 'content'
    if c[4]=='1' or c[6]=='2':return 'goal'
    if c[4]=='3' or c[6] in '567' or c.startswith(('82H22D01','83H22001','84H7500')) and c[7]!='0':return 'guidance'
    return 'heading'

def graph(src):
    rows=[]; counts=[]; titles=[]
    for i,f in enumerate('ejh'):
        tab=list(csv.reader(io.StringIO(src[f+'.csv'])))
        titles.append(tab[0][0])
        for j,(name,no,text,c) in enumerate(tab[2:],1):
            assert j==int(no) and c[1]==str(i+2) and re.fullmatch('[0-9A-Za-z]{16}',c)
            rows.append((c,text,name))
        counts.append(len(tab)-2)
    assert counts==[3747,2190,10950]
    idx={c:i for i,(c,t,n) in enumerate(rows)}
    O={c:t for c,t,n in rows}
    assert len(O)==len(rows)
    groups={c[:3]:name for c,t,name in rows}
    hubs={k:next(c for c in O if c[:3]==k) for k in groups}
    assert [sum(k[1]==s and isSubject(k) for k in groups) for s in '234']==[14,12,26]
    high=[c for c in O if isCourse(c)]
    assert [len(high),sum(c[2] in 'PQRTUWXYZabcd' for c in high)]==[285,229]
    # Reconstruct document structure from the LOD, retaining only the pinned MEXT editions.
    raw=[(a,b) for a,b in re.findall(r'cs:(\w{16}) schema:hasPart cs:(\w{16})\.',src['section-hierarchy-20240704.ttl']) if a in O or b in O]
    old={b:a for a,b in raw}
    assert len(old)==len(raw)==len(rows)-3
    assert all(a in O and b in O and a[1]==b[1] for a,b in raw)
    par=old.copy()
    # Chapters are siblings. Do not make moral education a part of chapter 2.
    # Keep chapter headings in the graph, and attach top-level chapters to virtual school planes only in the viewer.
    for c,t,n in rows:
        if re.match(r'^第\s*[０-９0-9]+\s*章',t.strip()) and hubs[c[:3]]==c:
            par.pop(c,None)
    # Deviations in the 2024 LOD section hierarchy: use explicit headers and order in the versioned CSV.
    for a,bb in [
        ('3232304','323233 323235'),('3232324','3232321 3232322 3232323'),
        ('323233','3232334'),('323235','3232354'),
        ('3N12','3N1205'),('3N1205','3N12051'),('3N52','3N0205'),
        ('4555','455505324'),('455505324','4555051 4555052 4555053'),
        ('4B85','4B8505312'),('4B8505312','4B85051 4B85052 4B85053')]:
        for b in bb.split():
            assert code(b) in O and code(a) in O,(a,b)
            par[code(b)]=code(a)
    # Confirm the whole hierarchy is a forest, acyclic, with one contiguous subtree per heading.
    stack=[]
    for c in O:
        if c not in par: stack=[]
        else:
            a=par[c]
            assert idx[a]<idx[c],(c,a)
            assert a in stack,(a,c,stack)
            stack=stack[:stack.index(a)+1]
        stack.append(c)
    diff=[(c,old.get(c,''),par.get(c,'')) for c in O if par.get(c)!=old.get(c)]
    childs=defaultdict(list)
    for b,a in par.items():childs[a].append(b)
    assert sum(isKanji(c) and not childs[c] for c in O)==1026
    assert all(any(isContent(k) for k in O if subj(k)==g) for g in groups if isSubject(g))
    # A relation is directional only when its source supports that interpretation.
    records=[]
    def link(a,b,kind,note=''):
        a,b=code(a),code(b)
        assert a!=b and a in O and b in O,(a,b,kind,note)
        records.append((idx[a],idx[b],kind,note))
    for b,a in par.items():link(a,b,'tree','edited' if old.get(b)!=a else '')
    cites=src['cs-citations-20250817.ttl']
    cited=set()
    for line in cites.splitlines():
        if 'schema:citation' in line:
            a,*others=re.findall(r'jp-cos/(\w{16})>',line)
            for b in others: cited.add((a,b))
    for a,b in sorted(cited): link(a,b,'cite')
    rel=src['cs-basic-advanced-20250824.ttl']
    bases=defaultdict(set)
    for a,d,b,ref in re.findall(r'jp-cos/(\w{16})> cs:(basicItem|advancedItem).*?rdf:value <https://w3id.org/jp-cos/(\w{16})>.*?dct:provenance <https://w3id.org/jp-cos/commentary/(\d+)>',rel,re.S):
        bases[(b,a) if d=='basicItem' else (a,b)].add(ref)
    assert sum(len(s) for s in bases.values())==42
    for (a,b),rr in sorted(bases.items()): link(a,b,'develop',' '.join(sorted(rr)))
    # Course order is read separately from thematic suggestions. Store the exact reference, including exceptions.
    def course(x):return code('4'+x+'5')
    for reg,edges in [
        ('41030012','11>13 11>14 11>15 11>16 12>13 12>14 12>15 12>16'),
        ('43030013','31>32 33>34 33>35'), ('44030012','41>42 41>43'),
        ('45030012','51>52 52>53'), ('45030013','51~54 51>55 51>56'),
        ('46930012','62>63 64>65 66>67 68>69'),
        ('4B030012','B1>B2 B2>B3 B4>B5 B5>B6 B7>B8 B8>B9 BA>BB BB>BC'),
        ('4H030012','H1>H2 H2>H3'), ('4H030013','H4>H5 H5>H6'),
        ('4I030013','I1>I2'), ('4R030013','RC>RD'),
        ('4Z030014','Z1>Z2 Z1>Z3'), ('4d030013','d1>d2 H1>d2 d2>d3 d4>d5 d6>d7')]:
        for pair in edges.split():
            a,b=course(pair[:2]),course(pair[3:])
            assert a in high and b in high and '履修' in O[code(reg)]
            link(a,b,'parallel' if '~' in pair else 'order',idx[code(reg)])
    return dict(O=O,idx=idx,groups=groups,hubs=hubs,rows=rows,high=high,link=link,par=par,
                childs=childs,counts=counts,titles=titles,diff=diff,old=old,records=records)
def short_to_code(s):
    return code('4'+s+'5') if len(s)==2 else code(s)

def clean(s):
    return unicodedata.normalize('NFKC',s)
def no_spaces(s):return re.sub(r'\s+','',clean(s))
def course_name(t):
    return re.sub(r'^第[０-９0-9]+','',re.sub(r'\s+','',t.splitlines()[0])).strip('〔〕')
def compact(obj):return json.dumps(obj,ensure_ascii=False,separators=(',',':'))
def save_json(p,obj):p.write_text(json.dumps(obj,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

def assemble(g):
    O,idx,gp,hubs,rows,high,link=(g[k] for k in 'O idx groups hubs rows high link'.split())
    refs=[]
    for line in lines('references.txt'):
        k,*targets=line.split()
        for s in targets:
            c=code(k); dest=hubs['8'+s]
            name=gp['8'+s].split('（')[0].split('　')[-1]
            if s[1]=='N' and '学校行事' in O[c]:dest=code(s+'52');name='学校行事'
            assert name in O[c],(k,s,name)
            refs.append((c,dest))
    for c,t in O.items():
        if isSubject(c) and '道徳科などとの関連を考慮' in t:
            refs.append((c,hubs[c[:2]+'K']))
    for c,b in sorted(set(refs)):link(c,b,'mention')
    for a in ['3212A','3222']:link(a,'3232304','developText',idx[code('32030012')])
    for s in ['2','3']:
        tail='D' if s=='2' else '0'
        link(s+'H22'+tail+'01',s+'H12'+tail,'analogy')
    for i in range(1,7):link('4H75001','4H'+str(i)+'5','analogy')
    # Explicit study itineraries, grounded at individually checked content items.
    paths=[];labels={};trailAreas=set();trailEdges=defaultdict(list)
    for line in lines('trails.txt'):
        if line[0]=='@':
            title,ko,desc,kdesc=line[1:].split('|')
            paths.append([title,ko,desc,kdesc,[]])
        else:
            k,title,ko=line.split(' ',2);c=code(k);i=idx[c];p=paths[-1][4]
            assert isContent(c) or c[2]=='M' and c[6]=='7',c
            if i in labels:assert labels[i]==[title,ko],(i,labels[i],title)
            labels[i]=[title,ko]
            if p:trailEdges[tuple(sorted((p[-1],i)))].append(len(paths)-1)
            assert i not in p
            p.append(i);trailAreas.add(c[:3])
    assert trailAreas=={s for s in gp if isSubject(s)}
    assert all({rows[i][0][1] for i in p}==set('234') for *_,p in paths)
    for (a,b),p in trailEdges.items():link(rows[a][0],rows[b][0],'trail',p)
    # Subject and course bridges are editorial. Multiple rationales share one edge.
    topics=[];topicEdges=defaultdict(list);outside=set()
    for line in lines('bridges.txt'):
        j,k,s=line.split('|');topics.append([j,k]);a,*allb=[short_to_code(c) for c in s.split()]
        for b in allb:
            if a[:3]!=b[:3]:outside.update([a,b])
            topicEdges[tuple(sorted((a,b)))].append(len(topics)-1)
    assert all(c in outside for c in high)
    for (a,b),tt in topicEdges.items():link(a,b,'topic',tt)
    ko={}
    for line in lines('korean.txt'):
        sym,n=line.split(' ',1)
        courses=[c for c in high if c[2]==sym]
        assert len(courses)==len(n.split('|'))
        for c,z in zip(courses,n.split('|')):
            ko[c]=z;labels[idx[c]]=[course_name(O[c]),z]
    assert set(ko)==set(high)
    for c,j,k in [
        ('2H12D','英語','영어'),('2H22D','その他の外国語','기타 외국어'),('2L12C','英語','영어'),
        ('3212A','地理的分野','지리 분야'),('3222','歴史的分野','역사 분야'),('3232304','公民的分野','공민 분야'),
        ('3612','第１分野','제1분야 · 물리·화학'),('3622','第２分野','제2분야 · 생물·지학'),
        ('3G12A','体育分野 1・2年','체육 분야 1·2학년'),('3G123','体育分野 3年','체육 분야 3학년'),('3G22','保健分野','보건 분야'),
        ('3C12','技術分野','기술 분야'),('3C22','家庭分野','가정 분야'),('3H12','英語','영어'),('3H22','その他の外国語','기타 외국어'),
        ('2N12','学級活動','학급 활동'),('2N22','児童会活動','아동회 활동'),('2N32','クラブ活動','동아리 활동'),('2N52','学校行事','학교 행사'),
        ('3N12','学級活動','학급 활동'),('3N42','生徒会活動','학생회 활동'),('3N52','学校行事','학교 행사'),
        ('4N12','ホームルーム活動','학급 활동'),('4N42','生徒会活動','학생회 활동'),('4N52','学校行事','학교 행사')]:
        labels[idx[code(c)]]=[j,k]
    # Shared vocabulary is a separate, optional, undirected layer. Store postings losslessly, project all pairs on demand.
    words=dict(line.split(' ',1) for line in lines('terms.txt'))
    text={idx[c]:no_spaces(t) for c,t in O.items() if isContent(c) or (c[2]=='M' and c[6]=='7')}
    # Include infrequent compound nouns as a second index, only when the same complete written token recurs.
    candidates=defaultdict(list)
    for i,t in text.items():
        for w in sorted(set(re.findall(r'[一-龠々]{3,}|[ァ-ヺー]{4,}',clean(rows[i][1])))):
            if 3<=len(w)<=15 and not re.search('^(次|各|及|第|又|等|関連|主[体と]|具体|多面的|積極|内容|日常|適切|効果|自分|日常|様々|体系的|一層|指導|下記|次|一般的|それ|実践的)|([及等的第又上中下方際内外者力事後前点化的他々]|事項|視点|知識|見方|取扱|示す|仕組|技能|指導|内容|特徴|能力|資質|表現力|学習|態度|活動|場合|基礎|技術等)$',w):
                candidates[w].append(i)
    postings=[]
    for w,kr in words.items():
        ww=no_spaces(w)
        ids=[i for i,t in text.items() if ww in t]
        if w=='速さ':ids=[i for i in ids if rows[i][0][:3] in ['825','826','836','846']]
        if w=='比例':ids=[i for i in ids if '比例' in text[i].replace('反比例','')]
        postings.append([w,kr,ids])
    for w,ids in sorted(candidates.items()):
        if 2<=len(ids)<=15 and w not in words and not any(w in key and w!=key for key in words):postings.append([w,'',ids])
    lex=defaultdict(list)
    for i,(_,_,v) in enumerate(postings):
        for a,b in combinations(v,2):lex[a,b].append(i)
    assert {rows[x][0][:3] for pair in lex for x in pair}==trailAreas
    par=g['par']; typenames=['overview','heading','course','content','goal','guidance','kanji']
    meta=[(s,idx[c],gp[s]) for s,c in hubs.items()]
    # The source contains two heading exceptions in 84V10. Scope uses (4th,5th) together, never line order alone.
    unit={}
    for c,t,_ in rows:
        p=par.get(c)
        unit[c]=c if isCourse(c) or (c[3]!='0' and c[4]=='2' and c[6]=='0' and c in g['childs'] and idx[c] in labels) else unit.get(p,hubs[c[:3]])
        if unit[c][:3]!=c[:3]:unit[c]=hubs[c[:3]]
    for c in high:assert unit[c]==c
    # Translate repeated headings conservatively, using an exact match on the full first line.
    headings=dict(line.split('|') for line in lines('headings.txt'))
    for c,t,_ in rows:
        if idx[c] in labels or hubs[c[:3]]==c or isKanji(c):continue
        line=t.strip().splitlines()[0]
        v=re.sub(r'^(?:第\s*\d+\s*[章節款]?|[A-Zア-ン]|\d+|\([^)]+\))\s+','',clean(line))
        v=re.sub(r'\s+','',v).strip('〔〕。')
        if v.startswith('[') and v.endswith(']'):v=v[1:-1]
        if v in headings:labels[idx[c]]=[v,headings[v]]
    for c in O:
        if c[4]=='5' and c[3]!='0':assert unit[c]==code(c[:4]+'5'),(c,unit[c])
    cCount=Counter(x[2] for x in g['records'])
    assert len(set((x,y,k) for x,y,k,_ in g['records']))==len(g['records'])
    def deg_scope(a,b):
        if not isSubject(a) or not isSubject(b):return 'general'
        if a[1]!=b[1]:return 'stage'
        if a[:3]!=b[:3]:return 'area'
        if unit[a]!=unit[b]:return 'course'
        return 'within'
    def local_pair(x,y):return deg_scope(rows[x][0],rows[y][0])
    rel_counts=Counter(local_pair(a,b) for a,b,t,f in g['records'] if t!='tree')
    scopes=Counter(local_pair(a,b) for a,b,t,f in g['records'])
    lex_counts=Counter(local_pair(a,b) for a,b in lex)
    by_school=[dict(Counter(tag(c) for c in O if c[1]==z)) for z in '234']
    info=dict(rows=len(O),sourceRows=g['counts'],classes=by_school,subjectAreas=[14,12,26],courseSections=[56,229],kanji=1026,
              lodBefore=len(g['old']),parentChanges=len(g['diff']),types=dict(cCount),scopes=dict(scopes),nonTreeScopes=dict(rel_counts),lexicalScopes=dict(lex_counts),
              withoutLex=len(g['records']),lexicalPairs=len(lex),withLex=len(lex)+len(g['records']),commonTerms=sum(len(r[2])>1 for r in postings),
              translatedLabels=len(labels),paths=len(paths),pathCoverage=len(trailAreas),topics=len(topics),linkedCourses=len(set(high)&outside),
              sourceFiles=[dict(name=n,url=u,sha256=h) for n,(u,h) in SOURCE.items()])
    assert sum(scopes.values())==len(g['records']) and (scopes['general'],rel_counts['general'])==(382,0)
    # Header order and text are packed as parallel arrays; no keys contain learner or device data.
    packed=dict(title=TITLE,codes=list(O),texts=list(O.values()),types=''.join(str(typenames.index(tag(c))) for c in O),
             parent=[idx.get(par.get(c),-1) for c in O],edits=[idx[c] for c,a,b in g['diff'] if b],
             meta=meta,units=[idx[unit[c]] for c in O],names=labels,terms=postings,paths=paths,topics=topics,
             edges=[r for r in g['records'] if r[2]!='tree'],info=info,versions=g['titles'])
    return packed,lex,unit

def generate(cache,download,out,frag=None):
    g=graph(get_inputs(cache,download))
    D,lex,units=assemble(g)
    out.mkdir(parents=True,exist_ok=True)
    # Raw course tables are local inputs only. CSV interchange stores IDs, labels, topic summaries and evidence.
    def csvfile(name,header,rows):
        with (out/name).open('w',newline='',encoding='utf-8-sig') as f:
            w=csv.writer(f)
            w.writerow(header);w.writerows(rows)
    def export_edges():
        for a,b,kind,n in g['records']:
            label={'tree':'目次','mention':'関連記述','developText':'分野の展開','analogy':'準拠','parallel':'並行可','order':'履修順の原則','develop':'基礎・発展','cite':'参照'}.get(kind,'')
            source=''
            if kind in ('topic','trail'):label=' / '.join(D['topics' if kind=='topic' else 'paths'][i][0] for i in n)
            if kind in ('order','parallel','developText'):source=D['codes'][n]
            if kind in ('mention','analogy','cite'):source=D['codes'][a]
            if kind=='develop':source=' '.join(LOD+'commentary/'+s for s in n.split())
            if kind=='tree':source=n or 'JP-COS'
            yield D['codes'][a],D['codes'][b],kind,'Undirected' if kind in ('topic','trail') else 'Directed',label,source
    N=D['codes'];summary=D['info']
    csvfile('hierarchy-corrections.csv',['code','oldParent','displayParent'],g['diff'])
    def export_vertices():
        for i,c in enumerate(N):
            grade=int(c[1])-2
            ja,ko=D['names'].get(i,['',''])
            title=ja or re.sub(r'\s+',' ',D['texts'][i].strip().splitlines()[0])
            if len(title)>46:title=title[:45]+'…'
            # Protect readers that eagerly interpret cell prefixes as spreadsheet formulas.
            if title.startswith(('=','+','-','@')):title="'"+title
            yield c,title,g['groups'][c[:3]],tag(c),['小学校','中学校','高等学校'][grade],c[5],units[c],i-[0,3747,5937][grade]+1,g['par'].get(c,''),ja,ko
    csvfile('nodes.csv',['Id','Label','area','category','stage','gradeKey','scope','row','parent','ja','ko'],export_vertices())
    csvfile('edges.csv',['Source','Target','kind','Type','Label','evidence'],export_edges())
    with (out/'term-edges.csv.gz').open('wb') as out_raw, gzip.GzipFile(filename='', mode='wb', compresslevel=6, fileobj=out_raw, mtime=0) as gf, io.TextIOWrapper(gf,encoding='utf-8-sig',newline='') as fout:
        w=csv.writer(fout)
        w.writerow(['Source','Target','kind','Type','Label'])
        w.writerows((N[a],N[b],'word','Undirected',' / '.join(D['terms'][t][0] for t in tt)) for (a,b),tt in lex.items())
    csvfile('walks.csv',['trail_ja','trail_ko','step','code','label_ja','label_ko'],((p[0],p[1],k+1,N[a],*D['names'][a]) for p in D['paths'] for k,a in enumerate(p[4])))
    save_json(out/'coverage.json',summary)
    print('Verified',len(N),'codes,',summary['withoutLex'],'base edges and',len(lex),'optional shared-term pairs')
    blob=base64.b64encode(gzip.compress(compact(D).encode('utf-8'),compresslevel=9,mtime=0)).decode('ascii')
    def put(file,template):
        text=(HERE/template).read_text('utf8')
        for x in ['network.js','space.js','interface.js','mini.js','style.css']:
            if '%%'+x+'%%' in text:text=text.replace('%%'+x+'%%',(HERE/x).read_text('utf8'))
        text=text.replace('%%PACK%%',blob).replace('%%TITLE%%',TITLE)
        assert '%%PACK%%' not in text and '%%network.js%%' not in text
        if template=='mini.html':
            assert len(text.encode())<1000000
        file.write_text(text,'utf8')
        print(file,len(text.encode()))
    put(out/'index.html','page.html')
    (out/'index.ko.html').write_bytes((out/'index.html').read_bytes())
    if frag:put(frag,'mini.html')
    return D
if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('--cache',type=Path,default=Path.home()/'.cache'/'jp-curriculum-graph')
    ap.add_argument('--download',action='store_true')
    ap.add_argument('--out',type=Path,default=ROOT/'output'/'SchoolGraph')
    ap.add_argument('--inline',type=Path)
    opts=ap.parse_args()
    generate(opts.cache,opts.download,opts.out,opts.inline)

