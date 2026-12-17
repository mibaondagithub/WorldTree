"""Create a per-build evidence ledger. Missing data never implies a pass."""
from pathlib import Path
from collections import Counter
import json,csv,argparse,hashlib
root=Path(__file__).resolve().parents[1]
features=['04','01','18','11']
modes=['live','fallback']
gates=['A','B','C','D','E','F','G','K','L']
def check(plan,book):
    assert len(plan['profiles'])==len(book['fields'])==42 and plan['format']=='worldtree.inquiry.handoff/2'
    assert plan['reference']['sha256']==hashlib.sha256((root/'Assets/Resources/Canopy.json').read_bytes()).hexdigest()
    prior=set()
    for t in plan['tasks']:
        assert set(t['dependsOn'])<=prior and t['id'] not in prior
        prior.add(t['id'])
    assert 'ALL42' in prior
    for i,(p,t) in enumerate(zip(plan['profiles'],book['fields'])):
        assert p['code']==t['code'] and p['fieldIndex']==i and p['profileId']=='inq.'+p['code']+'.v1'
        assert p['entryLeaves']==[t['code']+'/'+str(n) for n in range(8)]
        for a in (p['anchorLeaf'],p['features']['01']['editorialLink']):
            f,h=divmod(a['n'],8)
            assert a['ref']==book['fields'][f]['code']+'/'+str(h)
            assert a['title']==book['fields'][f]['lessons'][h]['title']
        n=p['anchorLeaf']['n']
        assert t['lessons'][n%8]['destination']*8+n%8==p['bridgeN']
    assert set(Counter(p['batch'] for p in plan['profiles']).values())=={6}
def report(book,results,build,platform,dest):
    rows={}
    for a in results:
        assert a['platform']==platform and a['build']==build
        key=(a['code'],a['feature'],a['mode'])
        assert key not in rows and key[1] in features and key[2] in modes
        assert a['status'] in ('pass','fail','untested','unsupported')
        if a['status'] in ('pass','fail'):
            assert a['cases'] and (root/a['evidence']).is_file()
        rows[key]=a
    counts=Counter()
    lines=['# 탐구 42분야 검증표', '',f'{platform} · {build}　각 칸은 실시간 / 대체 경로 순서다. 두 경로가 모두 통과해야 완료로 센다.','','| 분야 | 04 万象の瞳 | 01 知の共鳴 | 18 世界樹研究所 | 11 逆授業 |','|---|---|---|---|---|']
    for t in book['fields']:
        row=[t['code']+' '+t['name']]
        for f in features:
            states=[rows.pop((t['code'],f,m),{}).get('status','untested') for m in modes]
            row.append(' / '.join(states))
            counts[f]+=int(states==['pass','pass'])
        lines.append('| '+' | '.join(row)+' |')
    assert not rows
    lines+=['| 양쪽 통과 | '+' | '.join(str(counts[f])+'/42' for f in features)+' |','',f'완료 {sum(counts.values())}/168']
    dest.write_text('\n'.join(lines)+'\n')
if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('build');ap.add_argument('out',type=Path)
    ap.add_argument('--platform',default='Mac')
    ap.add_argument('--evidence',type=Path)
    ap.add_argument('--proposal',type=Path)
    a=ap.parse_args()
    book=json.loads((root/'Assets/Resources/Canopy.json').read_bytes())
    if a.proposal:check(json.loads(a.proposal.read_text()),book)
    report(book,json.loads(a.evidence.read_text()) if a.evidence else [],a.build,a.platform,a.out)
