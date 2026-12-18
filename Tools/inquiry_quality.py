"""Verify game captures, timers and two independent ten-minute sessions.

All timings are measurements in the Unity Mac player. This command never runs
model inference or accesses a learner save. A 'first' timing means the first
call to the named step in a fresh session, not a guarantee of cold disk cache.
"""
from pathlib import Path
import argparse
from collections import Counter, defaultdict
import csv
import json
import math
import re
import statistics
from atlas_proof import check, walking
from inquiry_receipt import digest, identity, proof_files

ROOT = Path(__file__).resolve().parents[1]
LIMITS = {'see':19000,'lookup':4000,'reasons':13000,'offer':13000,
          'compare':13000,'explain':13000,'teach':13000}
ROUTE = list(LIMITS)
LEGACY = {'off':'film','offline2':'second','tutor':'live','spirit':'spirit',
          **{k:k for k in 'portrait matrix stories index wind philosophy economics landmarks bridges regression'.split()}}


def series(data):
    values = sorted(data)
    assert values and all(math.isfinite(x) and x>=0 for x in values)
    return dict(n=len(values),p50=statistics.median(values),
                p95=values[math.ceil(.95*len(values))-1],peak=values[-1])


def tsv(folder, name):
    with (folder/(name+'.tsv')).open() as handle:
        return list(csv.reader(handle,delimiter='\t'))


def compact_time(series_ms):
    return f"{series_ms['n']} · {series_ms['p50']:g} / {series_ms['p95']:g}"


def confirm(e, player, name, scenario, flags=''):
    f=e/name
    receipt=json.loads((f/'receipt.json').read_bytes())
    assert all(receipt[k]==v for k,v in player.items()), name
    assert receipt['case']==scenario and receipt['networkDenied'] and receipt['disabled']==flags
    assert receipt['files']==proof_files(f), name
    assert '(deny network*)' in (f/'network.sb').read_text()
    assert (f/'play.log').read_text().rstrip().endswith('WT finish PASS')
    assert 'WT playlist six private=True' in (f/'play.log').read_text()
    return f


def latency(e, player, plans):
    first, later = defaultdict(list), defaultdict(list)
    keys=set()
    for name, scenario in plans.items():
        folder=confirm(e,player,name,scenario)
        rows=tsv(folder,'stages')
        order=[s[2] for s in rows]
        if scenario=='inqLive':
            assert order==ROUTE*42
        elif scenario=='inqCycle':
            assert order==ROUTE[:3]*20
        else:
            assert set(order)==set(ROUTE)
        seen=set()
        for r in rows:
            key=r[2]
            assert r[4] and r[5] and key in LIMITS
            assert key=='lookup' or int(r[7])>0
            wall=int(r[9])
            assert 0 <= wall < LIMITS[key]
            (later if key in seen else first)[key].append(wall)
            seen.add(key)
            keys.add(key)
    assert keys==set(ROUTE)
    return {key:dict(initialMs=series(first[key]),repeatMs=series(later[key]),timeoutMs=LIMITS[key])
            for key in ROUTE}


def picture_trials(folder, valley=False):
    rows=tsv(folder,'vision')
    calls=tsv(folder,'stages')
    assert len(rows)==len(calls)==(32 if valley else 126)
    bins=defaultdict(Counter)
    for v,stage in zip(rows,calls):
        case,expected,matched,chosen,attribute,status,hint,_,_,raw,slot=v
        present=expected!='none'
        category=('positive' if present else ('occluded' if case.startswith('occluded') else 'background'))
        row=bins[category]
        row['n']+=1
        assert stage[2]=='see' and raw==stage[20] and int(stage[9])<19000
        assert stage[14]==hint
        raw_result=raw if raw not in ('sky','land','water','empty') else 'none'
        row['clipTop1']+=int(raw_result==expected)
        row['candidate']+=int((hint or 'none')==expected)
        row['confirmedObject']+=int(chosen==expected)
        row['accepted']+=int(status=='pass')
        row['visualTokens']+=int(stage[7])
        row['withVLM']+=int('Qwen' in stage[4])
        row['invalidVisibleClaim']+=int(attribute=='attribute' and
                                  (slot not in ('1','2') or chosen!=expected or not present))
        if present and status=='pass':
            assert matched=='True' and chosen==expected and slot in ('1','2')
            assert 'Qwen' in stage[4] and int(stage[7])>=1 and attribute=='attribute'
        if not present and status=='pass':
            assert matched=='False' and chosen=='none' and attribute=='-'
    assert bins['positive']['n']==(20 if valley else 84)
    assert bins['background']['n']==(10 if valley else 42)
    return dict(bins)


def sound(folder):
    rows=tsv(folder,'music')
    order=[r[0] for r in rows]
    assert len(rows)==9 and order[0]==order[-1]=='Title'
    assert set(order[1:7])=={'Trip'+str(i) for i in range(1,7)}
    assert order[7] in order[1:7] and order[7]!=order[6]
    assert all(0<=int(r[1])<int(r[2]) and .0001<float(r[3])<1.001 and float(r[4])>.00002 for r in rows)
    report=walking(folder)
    gaps=re.findall(r'maxStop ([\d.eE+-]+)',(folder/'play.log').read_text())
    assert len(gaps)==6 and max(map(float,gaps))<.5
    assert report['seconds']>600
    return dict(order=order,seconds=report['seconds'],maxBothStopped=max(map(float,gaps)),
                rms=[float(r[4]) for r in rows])


def period(folder,enabled):
    stats=walking(folder)
    events=tsv(folder,'cycles')
    assert len(events)==20 and stats['seconds']>=600
    expected=['3','1','0'] if enabled else ['0','0','0']
    for k,row in enumerate(events,1):
        assert row[0]==str(k) and row[1:4]==expected
    if not enabled:
        assert not (folder/'stages.tsv').exists()
    with (folder/'host.csv').open() as handle:
        samples=list(csv.DictReader(handle))
    assert len(samples)>100
    def mib(seq):
        return round(seq/1024,1)
    main=[int(r['rssKiB']) for r in samples]
    helper=[int(r['helperRssKiB']) for r in samples]
    active=sum(1 for n in helper if n)
    if enabled:assert active>0
    with (folder/'frames.csv').open() as handle:
        unexpected=sum(1 for r in csv.DictReader(handle) if float(r['seconds'])>3 and r['playing']!='1')
    return dict(**stats,loops=20,residualBytes=max(int(r[3]) for r in events),silentFramesAfter3s=unexpected,
                rssMiB=dict(peak=mib(max(main)),final=mib(main[-1]),helper=mib(max(helper)),
                            totalPeak=mib(max(x+y for x,y in zip(main,helper))),activeSamples=active),
                hostSamples=len(main),thermal=Counter(r['thermalState'] for r in samples),
                returnMiB=dict(unity=[mib(int(events[i][4])/1024) for i in (0,9,19)],
                               managed=[mib(int(events[i][5])/1024) for i in (0,9,19)]))


def analyze(build):
    d=ROOT/'Builds/Beta'/build
    p=identity(d)
    e=d/'Evidence'
    data=dict(build=build,sha=p['sha'],legacy={})
    for key, mode in LEGACY.items():
        data['legacy'][key]=check(e/key,mode,'0.2')
    for name,on in [('Off',False),('On',True)]:
        f=confirm(e,p,'inqCycle'+name,'inqCycle','' if on else 'all')
        data['cycle'+name]=period(f,on)
    data['latency']=latency(e,p,dict(demo='inqDemo',live='inqLive',demoMovie='inqDemo',inqCycleOn='inqCycle'))
    for name,mode in [('vision','inqVision'),('valley','inqValley')]:
        data[name]=picture_trials(confirm(e,p,name,mode),name=='valley')
    data['music']=sound(confirm(e,p,'inqMusicFull','inqMusicFull'))
    mix=confirm(e,p,'inqMusic','inqMusic')
    audio=json.loads((mix/'audio-match.json').read_bytes())
    assert audio['listenerSha256']==digest(mix/'mix.f32le') and audio['clip']['sha256']==digest(d/'WorldTree-BGM.m4a')
    assert len(audio['takes'])==9 and all(r['match']>.97 and r['match']>r['runnerUp'] and r['bandMatch']>.90 and r['bandMatch']-r['bandRunnerUp']>.32 for r in audio['takes'])
    data['music']['correlation']=series(r['match'] for r in audio['takes'])
    midpoint=audio['inputMidpoints']
    assert len(midpoint)==7 and all(s['match']>.995 and s['match']-s['runnerUp']>.32 for s in midpoint)
    data['music']['inputCenters']=series(s['match'] for s in midpoint)
    data['music']['bands']=series(s['bandMatch'] for s in audio['takes'])
    data['isolated']=[]
    ids=('04','01','18','11')
    for k,flags in [('none','all')]+[('except'+i,i) for i in ids]+[
            ('only'+i,','.join(j for j in ('01','04','18','11') if j!=i)) for i in ids]:
        confirm(e,p,k,'inqSwitch',flags)
        data['isolated'].append(k)
    for k in ['inqBridge','inqDials','inqInterrupt']:
        confirm(e,p,k,k)
    return data


if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('build')
    args=ap.parse_args()
    assert re.fullmatch(r'[a-z0-9-]+',args.build)
    out=analyze(args.build)
    folder=ROOT/'Builds/Beta'/args.build/'Evidence'
    (folder/'quality.json').write_text(json.dumps(out,indent=2,ensure_ascii=False)+'\n')
    print('Verified',out['build'],out['sha'])
    for mode in ('Off','On'):
        s=out['cycle'+mode]
        print(mode,'seconds',s['seconds'],'fps',s['meanFps'],'p95',s['p95ms'],'rss',s['rssMiB'])
    for key,d in out['latency'].items():
        print(key,'first',compact_time(d['initialMs']),'repeat',compact_time(d['repeatMs']))
