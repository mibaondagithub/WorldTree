"""Compare three searches on identical questions without changing the model trials."""
from pathlib import Path
import argparse, json, re, subprocess, tempfile
from inquiry_findings import ROOT, blob, identity, read, digest, safe_result, audit
QA=ROOT/'Tests/QA/Inquiry'

def run(build):
    assert re.fullmatch(r'[a-z0-9-]+',build)
    d=ROOT/'Builds/Beta'/build
    player=identity(d)
    sha=player['sha']
    def asset(stem):
        name='Assets/Resources/'+stem+'.json'
        path=ROOT/name
        assert path.read_bytes()==blob(sha,name)
        return path
    book=asset('Canopy')
    words=asset('InquiryWords')
    catalog=read(asset('Inquiry'))
    assert digest(book)==catalog['bookHash']==read(words)['bookHash']
    cases=audit(catalog,d/'Evidence/aggregate',player)
    rows=[f['code']+'/'+str(n) for f in read(book)['fields'] for n in range(8)]
    tests={('R01',v['id']):v['q'] for v in read(QA/'exam.json')['R01']}
    for p in catalog['profiles']:
        tests['E01',p['fieldCode']+'.prompt']=p['promptJa']
    for i in range(1,8):
        for item in read(QA/('frozen%d.json'%i)):
            tests['E01',item['code']+'.paraphrase']=item['search']
    assert len(tests)==114 and all(len(s.splitlines())==1 for s in tests.values())
    payload='\n'.join(tests.values())+'\n'
    lib='Resources/Data/Managed/Assembly-CSharp.dll'
    assembly=d/'Mac/WorldTree.app/Contents'/lib
    assert digest(assembly)==player['player'][lib]
    unity=re.search(r'm_EditorVersion: ([\d.f]+)',(ROOT/'ProjectSettings/ProjectVersion.txt').read_text())[1]
    home=Path('/Applications/Unity/Hub/Editor')/unity/'Unity.app/Contents/Resources/Scripting/MonoBleedingEdge'
    compiler=home/'lib/mono/4.5'
    mono=home/'bin/mono'
    source=QA/'SavedRank.cs'
    with tempfile.TemporaryDirectory(dir=ROOT/'Builds/Dev/Inquiry/baseline') as temp:
        exe=Path(temp)/'words.exe'
        subprocess.run([mono,compiler/'csc.exe','-nologo','-langversion:latest','-out:'+str(exe),
                        '-r:'+str(compiler/'System.Web.Extensions.dll'),source],check=True)
        result=subprocess.run([mono,exe,assembly,book,words,digest(book)],check=True,text=True,
                              input=payload,stdout=subprocess.PIPE)
    results=[json.loads(line) for line in result.stdout.splitlines()]
    assert len(results)==114
    outcomes=[]
    for k,hits in zip(tests,results):
        t=cases[k]
        assert len(set(hits))==len(hits)<=3 and all(0<=i<336 for i in hits)
        ref=t['target']
        found=[rows[i] for i in hits]
        outcomes.append(dict(test=k[0],id=k[1],kind=t['kind'],target=ref,saved=found,semantic=t['semantic'],
            legacyHit=t['legacyHit'],semanticHit=t['semanticHit'],savedHit=(ref in found if ref else not found)))
    dest=d/'Evidence/comparison'
    dest.mkdir(exist_ok=True)
    safe_result(dest/'saved-ranks.json',(json.dumps(dict(build=build,revision=sha,observer=digest(source),
        assembly=digest(assembly),words=digest(words),metrics=outcomes),indent=2)+'\n').encode())
    desc=['# 같은 질문으로 본 세 가지 검색','',f'{build} · {sha[:9]} · 상위 3개에 목표 장이 있으면 통과로 셌다.',
        '기존 목차의 「さがす」, 탐구의 「ことば検索」, 로컬 임베딩을 쓰는 「共鳴を探す」를 비교했다. 무관한 질문은 결과가 비어야 통과다.',
        '전시 질문은 색인어를 다듬는 데 사용했다. 별도 표현은 색인어를 고정한 뒤 실행했다. 저장 검색은 추천 링크, 전시 번호, 현재 위치를 받지 않는다.',
        '','| 질문 | 기존 목차 | 저장 자료 | 의미 검색 |','|---|---:|---:|---:|']
    for test,kind,title in [('R01','term','기초 용어'),('R01','paraphrase','기초 바꿔 말하기'),('R01','none','무관 질문 기권'),
                            ('E01','prompt','전시 질문'),('E01','paraphrase','독립 표현')]:
        part=[v for v in outcomes if v['test']==test and v['kind']==kind]
        a=[f"{sum(int(t[k+'Hit']) for t in part)}/{len(part)}" for k in ['legacy','saved','semantic']]
        desc+=['| '+title+' | '+' | '.join(a)+' |']
        print(test,kind,' '.join(a))
    desc+=['','저장 검색이 놓친 사례의 ID를 saved-ranks.json에서 확인할 수 있다. 대상 장을 여는 바로가기는 순위에 포함하지 않았다.']
    safe_result(dest/'saved-search.md',('\n'.join(desc)+'\n').encode())

if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('build')
    run(ap.parse_args().build)
