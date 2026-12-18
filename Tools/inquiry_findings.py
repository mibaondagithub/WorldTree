"""Turn signed-player measurements into comparison tables. No learner records or held-out text."""
from pathlib import Path
import argparse
from collections import defaultdict
import hashlib
import json
import re
import subprocess

from inquiry_verdict import audit,read,ROOT,lines,state_match
from inquiry_receipt import digest,identity

EXPECTED={'R01':30,'E01':84,'B11-0':30,'B11-1':30,'B11-held':50,'E11':210,
          'L18':12,'E18':42,'E18-reject':42}
CLASSES=['both','missing_a','missing_b','contradiction','abstain']
KOR=dict(zip(CLASSES,['둘 다','① 누락','② 누락','모순','보류']))
TITLE={'B11-0':'수차 · 예시 없음','B11-1':'수차 · 예시 한 개',
       'B11-held':'수차 · 보충','E11':'전체 42분야'}


def blob(sha,path):
    return subprocess.check_output(['git','show',sha+':'+path],cwd=ROOT)


def safe_result(out,data):
    if out.exists():
        if out.read_bytes()!=data:raise ValueError('Report would change '+out.name)
    else:
        with out.open('xb') as f:f.write(data)


def proof(d):
    player=identity(d)
    ev=d/'Evidence'
    spec=read(ev/'aggregate/manifest.json')
    sha=player['sha']
    for k,p in [('qa','Tools/inquiry_experiment.py'),('observer','Tests/QA/Inquiry/Observer.cs')]:
        assert hashlib.sha256(blob(sha,p)).hexdigest()==spec[k]
    assets=json.loads(blob(sha,'Assets/Resources/Inquiry.json'))
    assert digest(ROOT/'Assets/Resources/Canopy.json')==assets['bookHash']
    raw=audit(assets,ev/'aggregate',player)
    assert len(raw)==sum(EXPECTED.values())==530
    by=defaultdict(list)
    for (k,name),r in raw.items():
        assert r['id']==name
        by[k].append(r)
    assert {k:len(v)for k,v in by.items()}==EXPECTED
    index=d/'Mac/WorldTree.app/Contents/Resources/Inquiry'
    paragraphs={r['ref']:r for r in read(index/'library.json')['rows']}
    assert len(paragraphs)==336
    assert read(ev/'runtime.json')['player']==player['player']
    overlap=read(ev/'overlap.json')
    assert overlap['sha']==sha
    report=['# 탐구 모델 비교 실험','',
        f"Mac · {d.name} · `{sha}`",'',
        '실제 앱에 넣은 로컬 추론 모듈과 게임의 계산·검증 코드를 사용했다. Mac의 외부 네트워크를 프로세스 단위로 차단했다. '
        '모든 문항은 시험용으로 작성했다. 이 문서의 분모 530건은 질문에 대한 반복 조건을 포함하며 플레이 횟수와 구별한다.',
        '', '## 01　知の共鳴', '',
        '기존 검색과 임베딩 검색이 각각 돌려준 상위 세 장에서 지정한 장이 있는지 확인했다. '
        '추천 링크를 후보에 추가하지 않았다. 무관한 질문에서는 빈 목록을 성공으로 센다.',
        '', '| 시험 | 기존 검색 | 의미 검색 | 첫 순위 | 지정 장 본문 일치 | 강조어까지 생성 |',
        '|---|---:|---:|---:|---:|---:|']
    trace=[]
    for test,kind,label in [('R01','term','용어'),('R01','paraphrase','바꿔 말한 질문'),('R01','none','무관 질문 기권'),
                            ('E01','prompt','42개 분야 기준 질문'),('E01','paraphrase','42개 분야 독립 표현')]:
        rows=[t for t in by[test] if t['kind']==kind]
        assert len(rows)=={('R01','none'):6}.get((test,kind),12 if test=='R01' else 42)
        hits=first=quotes=legacy=generated=0
        for t in rows:
            target=t['target']
            assert len(t['ids'])==len(t['extracts'])==len(t['semantic'])<=3
            assert all(i in paragraphs for i in t['semantic']+t['legacy'])
            assert len(set(t['semantic']))==len(t['semantic'])
            legacy+=int(t['legacyHit'])
            hits+=int(t['semanticHit'])
            for j,(ref,e) in enumerate(zip(t['ids'],t['extracts'])):
                chapter,part=ref.split('#')
                assert chapter==t['semantic'][j] and part in ('idea','example')
                source=paragraphs[chapter][part]
                i,n=e['offset'],e['length']
                assert e['sourceOk'] and e['verifiedByGame'] and i>=0 and 7<=n<=51
                assert not i or source[i-1]=='。'
                assert source[i+n]=='。' and '。' not in source[i:i+n]
                b=e['focusOffset']
                m=e['focusLength']
                focus=e['style']=='generated-focus'
                assert (focus and 2<=m<=12 and 0<=b<=n-m) or (not focus and b is None and not m)
                trace.append([test,t['id'],j+1,ref,i,n,e['style'],b,m,int(target==chapter)])
                if target==chapter:
                    first+=j==0
                    quotes+=1
                    generated+=focus
        n=len(rows)
        tail=('— | — | —' if not rows[0]['target'] else f'{first}/{n} | {quotes}/{n} | {generated}/{n}')
        report.append(f'| {label} | {legacy}/{n} | {hits}/{n} | {tail} |')
    report+=['',f'모든 후보의 인용문 {len(trace)}건을 장, 문단과 대조했다. '
        '표의 마지막 두 열은 목표 장에 대해서만 집계했다. 응답이 강조어를 생성한 경우에도 원문에서 직접 확인한 표현만 표시한다. '
        '근거 문장만 남은 경우에는 AI選択으로 표시한다. 문장 일치는 추천의 교육적 적절성을 보증하지 않는다.',
        '', '## 11　逆授業', '',
        '모델과 해독 설정, 설명 및 수차 관측값을 고정하고, 분류법을 보여 주는 독립 예시 한 개의 유무만 바꿨다. '
        '언어 모델의 첫 분류와 교재·표현 비교를 반영한 게임 판정을 따로 집계했다.',
        '', '| 조건 | 언어 모델 첫 분류 | 게임 판정 | 게임 판정 오분류 수 |','|---|---:|---:|---:|']
    confusion={}
    for k,name in TITLE.items():
        group=by[k]
        assert all(t['shots']==int(k!='B11-0') for t in group)
        assert all(t['steps'][0]['step']=='teach' for t in group)
        confusion[k]={}
        for stage in ('raw','predicted'):
            mat=[[sum(t['expected']==a and t[stage]==b for t in group) for b in CLASSES] for a in CLASSES]
            assert sum(map(sum,mat))==len(group)
            confusion[k][stage]=mat
        r=sum(t['raw']==t['expected']for t in group)
        p=sum(t['predicted']==t['expected']for t in group)
        assert p==sum(t['status']=='pass' for t in group)
        report.append(f'| {name} | {r}/{len(group)} | {p}/{len(group)} | {len(group)-p} |')
    pairs={t['id']:t for t in by['B11-0']}
    assert set(pairs)=={t['id']for t in by['B11-1']}
    changed=raw_changed=0
    for t in by['B11-1']:
        u=pairs[t['id']]
        assert t['expected']==u['expected']
        assert t['steps'][0]['modelRevision']==u['steps'][0]['modelRevision']
        changed+=u['predicted']!=t['predicted']
        raw_changed+=u['raw']!=t['raw']
    report+=['',f'예시를 넣은 뒤 언어 모델의 첫 선택이 달라진 문항은 {raw_changed}/30, 최종 판정이 달라진 문항은 {changed}/30이다. '
          '두 조건 중 더 좋은 방법을 단정할 근거는 부족하다. '
          '플레이어가 두 근거를 카드로 확인하고 새로운 사례를 풀어야 승리한다.','',
          '### 혼동표를 읽는 법','', '행은 기준이고 열은 게임의 판정이다. ① 누락은 두 번째 내용만 설명한 경우다. '
          '언어 모델 첫 분류의 행렬도 별도 파일 confusion.json에 보관했다.']
    for k,name in TITLE.items():
        report+=['',f'#### {name}','','| 기준 | 둘 다 | ① 누락 | ② 누락 | 모순 | 보류 |','|---|---:|---:|---:|---:|---:|']
        for key,counts in zip(CLASSES,confusion[k]['predicted']):
            report.append('| '+KOR[key]+' | '+' | '.join(map(str,counts))+' |')
    report+=['','### 오분류 재현','', '같은 ID의 두 조건이 같은 방식으로 실패한 경우에만 한 행으로 묶었다. 시험 원문은 별도 보관한다.',
        '','| 사례 | 조건 | 기준 | 실제 판정 |','|---|---|---|---|']
    errors=defaultdict(list)
    for k in TITLE:
        for r in by[k]:
            if r['expected']!=r['predicted']:
                errors[r['id'],r['expected'],r['predicted']].append(k)
    for (code,a,b),modes in errors.items():
        report.append('| '+code+' | '+' · '.join(modes)+' | '+KOR[a]+' | '+KOR[b]+' |')
    overlap_n=sum(sum(r['matches'].values())for r in overlap['training'].values())
    n=sum(overlap['samples'].values())
    report+=['','### 자료의 범위','',
        f'공백·기호와 문자 폭을 정규화한 뒤 분류 시험 {n}문장에서 서로 다른 표현은 {overlap["testUnique"]}개였다. '
        f'분야 연습문 820개, 수차 연습문 110개, 표현 자료와 기준·오해 문장을 합친 네 집합에 대한 완전 일치는 {overlap_n}건이다. '
        '유사한 뜻이나 문제 틀의 중복까지 배제한 수치는 아니다. 여러 차례 확인한 시험이므로 새 학습자와 수업에서의 성능은 별도로 평가해야 한다.',
        '', '## 18　世界樹研究所','',
        '| 시험 | 일치 | 재계산·피드백 | 변조된 도구 인자 차단 |','|---|---:|---:|---:|']
    for k,name in [('L18','수차 단일 변경'),('E18','분야별 변경')]:
        group=by[k]
        n=len(group)
        n1=sum(t['predicted']==t['expected'] for t in group)
        n2=sum(state_match(t) and t.get('accepted',False) and bool(t.get('selected'))
               and [s['step'] for s in t['steps']]==['offer','compare','explain'] for t in group)
        n3=sum(t['reject']for t in group)
        report.append(f'| {name} | {n1}/{n} | {n2}/{n} | {n3}/{n} |')
    stopped=sum(t['steps'][0]['status']=='invalid' and t['status']=='pass' for t in by['E18-reject'])
    wheel=next(t for t in by['E18'] if t['code']=='1.3')
    assert wheel['steps'][0]['tool']=='run_case' and wheel['steps'][1]['tool']=='compare_runs'
    report+=['',f'별도 미등록 인자 {stopped}/42건을 실행 전에 거부했다. 수차에서 허용된 낙차 변경을 요청한 '
        f'`{wheel["id"]}`의 출력은 {wheel["valueA"]} W에서 {wheel["valueB"]} W로 바뀌었다. '
        '게임의 C# 코드가 계산했고 두 관측을 다시 모델에 전달해 비교·설명의 초점을 선택하게 했다. '
        '사용자가 승인하기 전에는 실행하지 않는다. 미등록 조건과 이전 세션, 중복 실행도 함께 검사했다.',
        '', '## 원자료와 재현','',
        '이 폴더의 citations.tsv에는 인용문을 찾기 위한 문단 식별자와 시작 위치·글자 수를 기록했다. '
        '글자 위치는 문단의 첫 문자를 0으로 센다. '
        '강조어 위치는 인용문의 첫 문자를 0으로 센다. 원문은 Mac 앱의 Resources/Inquiry/library.json에 있다.',
        '', '기존 결과를 보존하려면 사용하지 않은 시험 이름을 지정해 같은 커밋에서 실행한다. 예를 들어 다음 명령을 쓸 수 있다.', '',
        '```sh',f'bash Tools/inquiry_experiment.sh {d.name} repeat-01 all','```',
        '',f'판정 모듈 SHA-256 `{spec["assembly"]}`', '', f'색인 SHA-256 `{spec["package"]["search.npz"]}`']
    dest=ev/'comparison'
    dest.mkdir(exist_ok=True)
    safe_result(dest/'results.md',('\n'.join(report)+'\n').encode())
    safe_result(dest/'confusion.json',(json.dumps(dict(labels=CLASSES,matrices=confusion),indent=2)+'\n').encode())
    text='set\tcase\trank\tparagraph\toffset\tlength\tstyle\tfocusOffset\tfocusLength\ttarget\n'
    text+=''.join('\t'.join(str(a) if a is not None else '' for a in x)+'\n'for x in trace)
    safe_result(dest/'citations.tsv',text.encode())
    print(len(raw),'trials',len(trace),'quotes',len(errors),'distinct error cases',d.name)


if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('build')
    args=ap.parse_args()
    assert re.fullmatch(r'[a-z0-9-]+',args.build)
    proof(ROOT/'Builds/Beta'/args.build)
