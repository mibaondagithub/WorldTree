"""Provisional, mixed-revision development evidence. Never use for release gates."""
import json, csv
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]
SCHEDULE=[
    ('05','04','eval1'),('07','07','core'),('09','09','eval3'),
    ('11','11','eval4'),('13','13','eval5'),('15','15','eval6'),('17','17','eval7')]
def folder(rev):return ROOT/f'Builds/Beta/iq-dev{rev}/Evidence'
def tsv(path,cat):
    if not (path/'pass.txt').exists():return []
    return list(csv.reader((path/f'{cat}.tsv').open(),delimiter='\t'))
def report():
    book=json.loads((ROOT/'Assets/Resources/Canopy.json').read_text())
    schedule=json.loads((ROOT/'Curriculum/Inquiry/routes.json').read_text())
    present={p['fieldCode'] for p in json.loads((ROOT/'Assets/Resources/Inquiry.json').read_text())['profiles']}
    lines=['# 42개 분야 개발 기록','','묶음별 첫 시험을 보존한 표다. 리비전을 합산해 제품 인수로 판정하지 않는다. 한 빌드의 두 경로를 비교하는 [최종 검증표](INQUIRY_42.md)를 별도로 관리한다.','',
        '분자와 분모는 각각 통과한 사례와 시험한 사례다. 04는 정면·측면·빈 장면, 01은 기획 질문과 독립 질문, 18은 독립 실험 요청, 11은 다섯 종류의 설명에 대한 결과다. 여정은 별도 실시간 플레이의 해당 단계가 실패했음을 뜻한다.','',
        '| 분야 | 04 万象の瞳 | 01 知の共鳴 | 18 世界樹研究所 | 11 逆授業 |','|---|---|---|---|---|']
    notes=[]
    cells={}
    for i,(app,art,tag) in enumerate(SCHEDULE,1):
        exp=folder('06' if i==2 else app)/tag
        if not (exp/'complete.txt').exists():continue
        scores=[json.loads(t) for t in (exp/'scores.jsonl').read_text().splitlines()]
        vision=tsv(folder(art)/'vision','vision')
        live=tsv(folder(app)/'live','journey')
        for row in schedule:
            if row['batch']!=i:continue
            code=row['fieldCode']
            for ft in ('04','01','18','11'):
                cases=([a[5] for a in vision if a[0].startswith(code+'-')] if ft=='04' else
                       [a['status'] for a in scores if a['code']==code and a['test']=='E'+ft])
                if cases:
                    result=f"{cases.count('pass')}/{len(cases)}"
                    touch=[a[2] for a in live if a[0:2]==[code,ft]]
                    if touch!=['pass']:result+=' · '+('여정 실패' if touch else '여정 미확인')
                    cells[(code,ft)]=result
        notes.append(f"- {i}묶음의 관찰은 iq-dev{art}, 실시간 여정은 iq-dev{app}, 독립 시험은 `{exp.relative_to(ROOT)}`에 있다.")
    for f in book['fields']:
        k=f['code']
        empty='통합' if k in present else '원고' if (ROOT/'Curriculum/Inquiry'/k/'episode.json').exists() else '대기'
        lines.append('| '+k+' '+f['name']+' | '+' | '.join(cells.get((k,ft),empty)for ft in ('04','01','18','11'))+' |')
    (ROOT/'docs/beta/INQUIRY_PROGRESS.md').write_text('\n'.join(lines+['']+notes)+'\n')
if __name__=='__main__':report()
