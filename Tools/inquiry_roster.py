"""Verify the directly fetched commits and their task receipts offline."""
from pathlib import Path
import argparse
import json
import re
import subprocess

ROOT = Path(__file__).resolve().parents[1]
RUN = 'inquiry-20261217A'
TEAM = {
    'w1': '수차 계산과 가시성', 'b1': '두 봉인과 독립 응용전', 't1': '교재 판본과 색인 검증',
    'm2': '지도 순위 표시', 'a2': '관찰창·출력 막대·수호령', 't2': 'E5·CLIP 로컬 인코더',
    't3': '승인한 실험과 관측 쌍 검사', 'g3': '연습과 본편 성장 분리', 'q3': '비교 시험 72건 고정',
    'v0': '수차·다리 입체 전시', 'q4': '물리·토목 응용 검토', 'rt0': '입문 42장 검색용 표기',
    'td5': '수차 연습문 110건', 'qd5': '수차 별도 시험 50건',
}
GROUPS = {'p':'일본어 장면과 응용', 'pr':'독립 검토와 평가문', 'd':'실험 계산과 카드', 'talk':'개념별 요물의 질문',
          'v':'입체 관찰물', 'ft':'역수업 의미 자료', 'fq':'분야별 교차 검증', 'tc':'독립 연습문'}


def git(*args):
    return subprocess.check_output(['git', *args], cwd=ROOT, text=True).strip()


def audit(revision='HEAD'):
    expected = set(TEAM) | {t+str(i) for t in GROUPS for i in range(1, {'tc':12,'talk':4}.get(t,8))}
    files = sorted((ROOT/'Builds/Dev/Inquiry/evidence').glob('*.json'))
    rows = [json.loads(p.read_bytes()) for p in files]
    assert expected == {r['name'] for r in rows}, 'Missing or unreviewed receipts'
    for key in ('name','branch','task','head','dispatch','worker_done'):
        assert len(set(r[key] for r in rows)) == len(rows)
    refs = dict(line.split() for line in git('for-each-ref','--format=%(refname:short) %(objectname)',
                'refs/remotes/hostinger/task/'+RUN,'refs/remotes/hostinger/base/'+RUN+'-*').splitlines())
    history = reversed(git('rev-list','--topo-order',revision).splitlines())
    order = {key:i for i,key in enumerate(history)}
    for r in rows:
        name, base, head = r['name'], r['base'], r['head']
        assert r['outcome'] == 'succeeded' and r['terminal'] == 'released'
        assert r['branch'] == 'wt1217-'+name and r['ref'] == 'task/'+RUN+'/'+name
        assert re.fullmatch(r'[a-f0-9]{40}', head) and head in order and base in order
        for key, prefix in [('task','task'),('dispatch','ctx'),('worker_done','msg')]:
            assert re.fullmatch(prefix+r'_[0-9a-f]+', r[key])
        assert refs['hostinger/'+r['ref']] == head
        assert any(k.startswith('hostinger/base/'+RUN+'-') and v==base for k,v in refs.items()), (name,base)
        git('merge-base','--is-ancestor',base,head)
        git('diff','--check',base,head)
        assert git('diff','--name-only',base,head)
        if name in TEAM:
            r['contribution'] = TEAM[name]
        else:
            team, number = re.fullmatch(r'([a-z]+)([0-9]+)', name).groups()
            r['contribution'] = GROUPS[team]+' '+number
    return sorted(rows, key=lambda r:order[r['head']])


def main():
    cmd = argparse.ArgumentParser()
    cmd.add_argument('--revision', default='HEAD')
    cmd.add_argument('--out', type=Path, default=ROOT/'docs/beta/INQUIRY_ORCA.md')
    args = cmd.parse_args()
    rows = audit(args.revision)
    md = ['# 탐구 개발 · Orca 회수 기록', '',
          f'run_7ac57b7b0acf · {len(rows)}건 · 동시 최대 세 작업 · 팀별 독립 작업 트리', '',
          f'각 작업의 기준과 반환 커밋을 hostinger/base/{RUN}-* 및 hostinger/task/{RUN}/작업명과 대조했다. '
          '각 결과는 기준 커밋의 후손이며 통합 이력에서 확인된다. '
          '모든 행에서 완료 메시지와 터미널 반환을 확인하고 변경분에 Git 공백 검사를 실행했다. '
          '플레이 결과는 별도 검증표에서 판정한다.', '',
          '| 작업 | 기여 | 기준 | Task / Dispatch / 완료 메시지 | 작업 브랜치 | 반환 커밋 | 결과 |',
          '|---|---|---|---|---|---|---|']
    for r in rows:
        md.append(('| {name} | {contribution} | {base} | {task}<br>{dispatch}<br>{worker_done} | '
                   '{branch} | {head} | 통합 · 반환 |').format(**r))
    args.out.write_text('\n'.join(md)+'\n')
    print(len(rows), 'verified')


if __name__ == '__main__':
    main()
