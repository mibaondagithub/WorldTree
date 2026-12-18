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
from atlas_proof import check, walking, png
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


def waterwheel(e, player, run, live, size, forced=False):
    f=confirm(e,player,run,'inqDemo' if live else 'inqSaved')
    receipt=json.loads((f/'receipt.json').read_bytes())
    assert tuple(map(int,receipt['resolution']))==size and receipt['savedOnly']==forced
    screens=sorted(f.glob('*.png'))
    assert len(screens)==(17 if live else 13) and all(png(path)==size for path in screens)
    log=(f/'play.log').read_text()
    for step in [f'capabilities live={live}', 'confirmed A and B', 'wrong concept retries',
                 'transfer retry', 'both concepts and independent transfer',
                 'no progression or movement', 'field volume restored', 'no lingering mix']:
        assert 'WT checked '+step in log,(run,step)
    if live:
        assert [r[2] for r in tsv(f,'stages')]==ROUTE
        assert 'WT checked model proposed head only' in log and 'WT checked model stages 7' in log
        assert 'WT checked map camera d=' in log
    else:
        assert not (f/'stages.tsv').exists() and 'WT checked model stages 0' in log
        assert 'WT checked saved waterwheel keyword result' in log
    return dict(resolution=size,screens=len(screens),stages=7 if live else 0,forced=forced)


def copies(d,player):
    port=ROOT/'Builds/Dev/Inquiry/detached'/d.name
    assert identity(port)==player
    out={'absent':waterwheel(port/'Evidence',player,'absent',False,(896,630))}
    bad=d.with_name(d.name+'-badindex')
    variant=identity(bad)
    assert variant['sha']==player['sha'] and variant['player'].keys()==player['player'].keys()
    changed=sorted(k for k,v in variant['player'].items() if v!=player['player'][k])
    # Re-signing the isolated throwaway build changes the Mach-O signature.
    assert set(changed)=={'Resources/Inquiry/search.npz','MacOS/WorldTree','_CodeSignature/CodeResources'}
    error=confirm(bad/'Evidence',variant,'retry','inqBadIndex')
    trace=(error/'play.log').read_text()
    assert all(s in trace for s in ['rejected damaged index without attribution',
        'keyword retry from same query','return without grading'])
    out.update(changedForDamagedIndex=changed,keywordRecovery=True)
    return out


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
    sequence=[]
    stopped=0
    with (folder/'frames.csv').open() as stream:
        for frame in csv.DictReader(stream):
            track='Title' if frame['score']=='0' else 'Trip'+frame['score']
            if not sequence or sequence[-1]!=track:
                sequence.append(track)
            stopped+=int(frame['playing']!='1')
    assert sequence==order,(sequence,order)
    log=(folder/'play.log').read_text()
    assert 'playlist persists through overlay and pause' in log and 'return to instrumental' in log
    assert log.count('WT checked no lingering mix')==9
    gaps=re.findall(r'maxStop ([\d.eE+-]+)',log)
    assert len(gaps)==6 and max(map(float,gaps))<.5
    assert report['seconds']>600
    stamps=[(float(t),track) for t,track in re.findall(r'([\d.]+) WT music (\w+) playing=True samples=0',log)]
    assert [name for _,name in stamps]==order[1:]
    transitions=[]
    lengths=json.loads((ROOT/'Builds/Dev/Score/manifest.json').read_bytes())
    for (t,track),(next_t,next_track) in zip(stamps[:6],stamps[1:7]):
        info=lengths[int(track[-1])]
        assert info['track']==track
        duration=info['toSec']-info['fromSec']
        before_end=duration-(next_t-t)
        # Frame-limited transition with two independently read clocks.
        assert 1.5<before_end<2.8,(track,before_end)
        transitions.append(dict(track=track,next=next_track,at=next_t,beforeEnd=round(before_end,3)))
    return dict(order=order,seconds=report['seconds'],frames=report['frames'],
                bothStoppedFrames=stopped,maxBothStopped=max(map(float,gaps)),
                changes=transitions,
                rms=[float(r[4]) for r in rows])


def recorded_mix(e, player):
    samples=json.loads((e/'mix.json').read_bytes())
    captures=json.loads((e/'scene-audio.json').read_bytes())
    for proof in (samples,captures):
        assert proof['build']==player['build'] and proof['sha']==player['sha']
    confirm(e,player,'off','offline')
    shots=captures['gameplay']
    assert len(shots)==4 and {(q['region'],q['page']) for q in shots}=={
        (region,page) for page in ('Field','Battle') for region in ('math','physics')}
    for s in shots:
        assert s['correlation']>.9 and (e/'off'/(s['capture']+'.png')).is_file()
    rows=samples['transitions']
    assert len(rows)==8 and samples['windowMs']==10
    assert all(r['digitalSilence']==0 and r['belowMinus100']==0 and r['peak']<1 for r in rows)
    assert all(any(r['median']>.85 for r in samples[name]) for name in ['off','demoMovie'])
    return dict(screenMinimum=min(q['correlation'] for q in shots),transitions=len(rows),
                floorDbFS=min(r['minRmsDbFS'] for r in rows),windows=sum(r['windows'] for r in rows))


def home_loops(folder, player):
    from inquiry_home import inspect_log, TITLE
    receipt=json.loads((folder/'receipt.json').read_bytes())
    assert all(receipt[k]==v for k,v in player.items())
    assert receipt['case']=='idleTitle' and receipt['networkDenied'] and receipt['dryRun']
    assert '(deny network*)' in (folder/'network.sb').read_text()
    assert all(digest(folder/key)==v for key,v in receipt['files'].items())
    assert inspect_log((folder/'player.log').read_text(errors='replace'))==[TITLE]*3
    stamps=receipt['titleStarts']
    assert len(stamps)==3 and [round(t-s,3) for s,t in zip(stamps,stamps[1:])]==receipt['intervals']
    assert all(abs(g-(receipt['clipSec']-2.25))<1.25 for g in receipt['intervals'])
    return {key:receipt[key] for key in ('clipSec','intervals','titleStarts','timer','quit')}


def walk_music(folder):
    """Cross-check every field and bridge against the uncut music timeline."""
    regions=defaultdict(Counter)
    order=[]
    stopped=0
    frames=0
    crossings=0
    same_song=0
    prev_region=None
    prev_track=None
    with (folder/'frames.csv').open() as f:
        for row in csv.DictReader(f):
            frames+=1
            stopped+=int(row['playing']!='1')
            track=int(row['score'])
            if not order or track!=order[-1]:
                order.append(track)
            if row['page']!='Field':
                continue
            name=row['region']
            assert re.fullmatch(r'\d+\.\d+',name) and 1<=track<=6
            regions[name][track]+=1
            if prev_region is not None and prev_region!=name:
                crossings+=1
                same_song+=int(track==prev_track)
            prev_region,prev_track=name,track
    assert len(regions)==crossings==42
    assert order[0]==0 and len(order)>7 and all(1<=n<=6 for n in order[1:])
    for offset in range(1,len(order),6):
        group=order[offset:offset+6]
        assert len(set(group))==len(group)
        assert order[offset]!=order[offset-1]
    raw=(folder/'player.log').read_text(errors='replace')
    names=re.findall(r'WT music (\w+) playing=True samples=0',raw)
    assert names==['Title']+['Trip'+str(n) for n in order[1:]],names
    trace=(folder/'play.log').read_text()
    times=[float(t) for t in re.findall(r'([\d.]+) WT music Trip\d playing=True samples=0',trace)]
    assert len(times)==len(order)-1
    manifest=json.loads((ROOT/'Builds/Dev/Score/manifest.json').read_bytes())
    remaining=[]
    for n,start,stop in zip(order[1:],times,times[1:]):
        entry=manifest[n]
        assert entry['track']=='Trip'+str(n)
        remaining.append(round(entry['toSec']-entry['fromSec']-(stop-start),3))
    assert all(1.5<r<2.8 for r in remaining),remaining
    fields=json.loads((ROOT/'Assets/Resources/Canopy.json').read_bytes())['fields']
    assert list(regions)==[r['code'] for r in fields]
    pictures={}
    for i,field in enumerate(fields):
        snap=folder/f'peak-{i:02}.png'
        assert png(snap)==(1194,834)
        pictures[field['code']]=dict(file=snap.name,name=field['name'],sha256=digest(snap))
    return dict(frames=frames,stopped=stopped,fieldFrames=regions,order=order[1:],
                changesBeforeEnd=remaining,crossings=crossings,sameTrackAtBoundary=same_song,
                pictures=pictures,ledger=digest(folder/'90-ledger.png'))


def game_playlists(e, data):
    """Use fixed trial names so later manual launches cannot change this report."""
    names=set(data['legacy'])|set(data['waterwheel'])|set(data['isolated'])|set(data['additional'])
    names.update(('inqBridge','inqDials','inqInterrupt','inqSwitch','inqCycleOn','inqCycleOff',
                  'inqMusicFull','inqMusic','live','manual','routes','vision','valley'))
    observed={}
    first=Counter()
    total=rounds=0
    for name in sorted(names):
        folder=e/name
        raw=(folder/'player.log').read_text(errors='replace')
        assert (folder/'play.log').read_text().rstrip().endswith('WT finish PASS'),name
        assert 'WT playlist six private=True' in raw
        changes=[line.strip() for line in raw.splitlines() if line.startswith('WT music ')]
        assert all(re.fullmatch('WT music (Title|Trip[1-6]) playing=True samples=0',r) for r in changes),name
        assert changes[0].split()[2]=='Title'
        songs=[r.split()[2] for r in changes if r.split()[2]!='Title']
        assert songs and all(a!=b for a,b in zip(songs,songs[1:])),name
        for i in range(0,len(songs),6):
            group=songs[i:i+6]
            assert len(set(group))==len(group),(name,group)
        first[songs[0]]+=1
        total+=len(songs)
        rounds+=len(songs)//6
        observed[name]=dict(tracks=songs,log=digest(folder/'player.log'))
    return dict(sessions=len(names),first=first,starts=total,fullBags=rounds,observed=observed)


def guardian_repeats(e,player,data):
    sets=[data['legacy']['spirit']['guardian']]
    sets.extend(data['additional'][k]['guardian'] for k in ('spirit2','spirit3') if k in data['additional'])
    ids=[r['id'] for r in sets[0]]
    assert len(ids)==len(set(ids))==6
    assert all([r['id'] for r in group]==ids for group in sets)
    result={'journeys':len(sets),'accepted':[sum(r['mode']=='live' for r in group) for group in sets],
            'rows':{key:[g[i]['mode'] for g in sets] for i,key in enumerate(ids)}}
    # The offline helper comparison uses separate calls. It does not explain
    # the exact text of answers that the game deliberately did not display.
    sizes={'main':6,'held':6,'valley':2}
    if all((e/('guardian-'+k+'.jsonl')).is_file() for k in sizes):
        probes={}
        for group,count in sizes.items():
            path=e/('guardian-'+group+'.jsonl')
            rows=[json.loads(s) for s in path.read_text().splitlines()]
            assert len(rows)==len({r['id'] for r in rows})==count
            if group=='main':
                assert [r['id'] for r in rows]==ids
            for r in rows:
                assert r['group']==group and r['helper']==player['player']['Helpers/TreeTutor']
                assert 'model' not in r and set(r['markers'])<={'kanji-number','movement-word'}
                assert r['eligible']==(r['check']=='accepted' and 0<=r['seconds']<32)
            probes[group]=dict(file=path.name,sha256=digest(path),calls=count,
                              eligible=sum(r['eligible'] for r in rows),checks=Counter(r['check'] for r in rows))
        result['probes']=probes
    return result


def period(folder,enabled):
    stats=walking(folder)
    events=tsv(folder,'cycles')
    assert len(events)==20 and stats['seconds']>=600
    trace=(folder/'play.log').read_text()
    assert trace.count('WT checked clean return ')==20
    assert 'WT checked no outstanding buffers' in trace
    assert trace.count('WT checked one album entry')==(20 if enabled else 0)
    expected=['3','1'] if enabled else ['0','0']
    # InquiryPipe.BufferedBytes is the allocated byte[] length (capacity).
    # Poll clears each used slice in finally. A warm worker keeps the scratch
    # space until Cancel. The player's last assertion checks release separately.
    capacities=[int(row[3]) for row in events]
    assert set(capacities)<=({0,65536} if enabled else {0})
    for k,row in enumerate(events,1):
        assert row[0]==str(k) and row[1:3]==expected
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
    pages=defaultdict(list)
    unexpected=0
    with (folder/'frames.csv').open() as handle:
        for r in csv.DictReader(handle):
            if float(r['seconds'])<=3:continue
            unexpected+=int(r['playing']!='1')
            pages[r['page']].append(float(r['ms']))
    timing={k:{**series(v),'meanFps':round(len(v)*1000/sum(v),2),
                  'overBudget':sum(ms>1000/30 for ms in v)} for k,v in pages.items()}
    assert ('Inquiry' in timing)==enabled and 'Field' in timing and 'Map' in timing
    return dict(**stats,loops=20,replyCapacityAtReturn=capacities,capacityAfterCancel=0,
                silentFramesAfter3s=unexpected,
                byPageAfter3s=timing,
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
    data['waterwheel']={}
    for run,live,size in [('demo',True,(1194,834)),('saved',False,(896,630)),('demoMovie',True,(1194,834)),
                          ('demoWide',True,(1280,800)),('savedWide',False,(1280,800)),
                          ('demoCompact',True,(896,630))]:
        data['waterwheel'][run]=waterwheel(e,p,run,live,size,not live)
    data['copies']=copies(d,p)
    data['latency']=latency(e,p,dict(demo='inqDemo',live='inqLive',demoMovie='inqDemo',
                         demoCompact='inqDemo',demoWide='inqDemo',inqCycleOn='inqCycle'))
    for name,mode in [('vision','inqVision'),('valley','inqValley')]:
        data[name]=picture_trials(confirm(e,p,name,mode),name=='valley')
    data['music']=sound(confirm(e,p,'inqMusicFull','inqMusicFull'))
    data['music']['rendered']=recorded_mix(e,p)
    if (e/'idleTitle/receipt.json').is_file():
        data['music']['homeLoops']=home_loops(e/'idleTitle',p)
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
    data['additional']={}
    for name,scenario in [('interrupt','interrupt'),('spirit2','spirit'),('spirit3','spirit'),('trek','trek')]:
        if (e/name/'pass.txt').is_file():
            data['additional'][name]=check(e/name,scenario,'0.2')
    if 'trek' in data['additional']:
        data['music']['trek']=walk_music(e/'trek')
    data['music']['sessions']=game_playlists(e,data)
    data['guardian']=guardian_repeats(e,p,data)
    return data


def markdown(data):
    labels={'see':'촬영 후 확인','lookup':'의미 검색','reasons':'근거 문장 선택',
            'offer':'실험 조건 제안','compare':'계산 결과 비교','explain':'설명의 초점 선택','teach':'역수업 설명 판정'}
    lines=['# Mac 연속 재생과 응답 시간','',
        data['build']+' · 게임 커밋 `'+data['sha']+'`','',
        '1194×834에서 새 세션 두 개를 사용했다. 한 회에 30초씩 20회 세계수 지도를 열고 돌린 뒤 원래 위치로 돌아왔다. '
        '탐구를 켠 쪽은 매회 관찰·도감 등록·검색·근거 확인을 추가했다. 남은 시간은 필드에서 보냈다. '
        '두 세션을 순서대로 실행했으므로 이 차이를 모델만의 비용으로 환산할 수 없다.','',
        '## 화면과 메모리','',
        '| 모드 | 초 | 프레임 수 | 평균 fps | p50 ms | p95 ms | p99 ms | 최장 ms | 100ms 초과 |',
        '|---|---:|---:|---:|---:|---:|---:|---:|---:|']
    runs=[('끄기',data['cycleOff']),('켜기',data['cycleOn'])]
    def row(*cells):lines.append('| '+' | '.join(map(str,cells))+' |')
    for name,s in runs:
        row(name,*(s[k] for k in ('seconds','frames','meanFps','p50ms','p95ms','p99ms','worstMs','framesOver100ms')))
    lines+=['','30fps의 프레임당 예산은 약 33.33ms다. 위 집계는 첫 화면부터, 아래 집계는 시작 3초 뒤부터 계산했다.','',
        '| 모드 | 화면 | 프레임 수 | 평균 fps | p95 ms | 최장 ms | 33.33ms 초과 |',
        '|---|---|---:|---:|---:|---:|---:|']
    for name,s in runs:
        for page,r in s['byPageAfter3s'].items():
            row(name,page,r['n'],r['meanFps'],round(r['p95'],2),round(r['peak'],2),r['overBudget'])
    lines+=['','프로세스의 RSS를 약 5초 간격으로 표본 수집했다. 합계 최고치는 같은 시점에 측정한 게임과 직접 자식 프로세스의 합이다. '
        '공유 페이지가 중복될 수 있으며 GPU 전용 메모리를 뜻하지 않는다.','',
        '| 모드 | 표본 수 | 게임 최고 MiB | 자식 최고 MiB | 합계 최고 MiB | 재생 중단 프레임 | 복귀 시 최대 용량 B | 취소 후 B | 열 상태 및 표본 수 |',
        '|---|---:|---:|---:|---:|---:|---:|---:|---|']
    for name,s in runs:
        rss=s['rssMiB']
        row(name,s['hostSamples'],rss['peak'],rss['helper'],rss['totalPeak'],s['silentFramesAfter3s'],
            max(s['replyCapacityAtReturn']),s['capacityAfterCancel'],', '.join(f'{k} {v}' for k,v in s['thermal'].items()))
    lines+=['','재생 중단 프레임은 첫 3초 이후 두 음악 소스가 모두 재생 상태가 아니던 프레임이다. '
        '용량은 응답을 받아 쓰는 배열의 전체 길이다. 답변의 실제 길이나 사진의 크기를 측정한 값으로 해석할 수 없다. '
        '게임은 사용한 범위를 비우고 배열을 재사용한다. 마지막에 취소한 다음에는 배열 길이와 대기 요청, 촬영 플래그를 함께 검사했다.','',
        '| 모드 | 복귀 회차 | Unity 할당 MiB | 관리 힙 MiB |','|---|---:|---:|---:|']
    for name,s in runs:
        for i,n in enumerate((1,10,20)):
            row(name,n,s['returnMiB']['unity'][i],s['returnMiB']['managed'][i])
    lines+=['','## 모델 요청부터 앱에 반영할 때까지','',
        '단계별로 새 세션의 첫 요청과 같은 세션의 이후 요청을 분리했다. '
        '수차 실시간 시연 4회와 전 분야 실시간 여정 1회, 켜기 20회 반복에서 실행한 해당 단계만 집계했다. '
        '시스템 캐시는 비우지 않았다. p50은 중앙값, p95는 정렬된 자료에서 n×0.95를 올림한 순번이다. '
        '첫 요청은 소수 표본이어서 p95가 최댓값과 같다.','',
        '| 단계 | 첫 요청 수 | p50 ms | p95 ms | 반복 수 | p50 ms | p95 ms | 제한 ms |',
        '|---|---:|---:|---:|---:|---:|---:|---:|']
    for key,s in data['latency'].items():
        a=s['initialMs'];b=s['repeatMs']
        row(labels[key],a['n'],a['p50'],a['p95'],b['n'],b['p50'],b['p95'],s['timeoutMs'])
    m=data['music']
    lines+=['','## 음악 전곡 시험','',
        f"홈에서 출발해 {m['seconds']}초 동안 시험했다. 여섯 곡이 끝날 때까지 재생 위치를 옮기지 않았다. "
        f"각 곡의 전환 대기 중 두 음악 소스의 동시 중단 최장 관측값은 {m['maxBothStopped']}초다. "
        f"전체 {m['frames']:,}프레임에서 양쪽 모두 재생되지 않은 프레임은 {m['bothStoppedFrames']}개다. "
        '프레임별 선곡 순서를 소리 표본과 대조했다. 프레임 사이의 출력까지 평가하는 지표는 아니다.','',
        ' → '.join(m['order']),'',
        '| 직전 곡 | 다음 곡 | 시작 시각 s | 직전 곡 남은 길이 s |','|---|---|---:|---:|']
    for r in m['changes']:row(r['track'],r['next'],r['at'],r['beforeEnd'])
    lines+=['','Title은 홈, Trip1~6은 [플레이 안내](../../../../docs/beta/INQUIRY_PLAY.md)의 여행곡 순번이다. '
        '실제 출력 파형을 대조한 짧은 시험과 전곡 시험은 별도의 세션이다.','']
    if 'homeLoops' in m:
        a,b=m['homeLoops']['intervals']
        lines+=[f'홈에 머무른 별도 세션에서는 늴리리야 inst가 {a}초, {b}초 간격으로 다시 시작됐다. '
                'Mac에서 0.1초 간격으로 기록을 읽은 값이다. 여행곡은 한 번도 시작되지 않았다.','']
    runs=m['sessions']
    lines+=['## 여러 번 실행한 첫 선곡','',
            f"같은 Mac 앱의 시험 {runs['sessions']}개를 모았다. 각 실행의 첫 곡과 이후 선곡을 플레이어 로그에서 대조했다. "
            f"여행곡이 시작된 횟수는 {runs['starts']}회이며 여섯 곡을 모두 뽑은 묶음이 {runs['fullBags']}개였다. "
            '같은 묶음 안에 중복이 없었고 한 실행에서 직전 여행곡이 연속으로 나오지 않았다. '
            '시작 횟수에는 짧은 전환 시험도 포함한다. 완곡 재생 횟수나 균등 분포의 증거로 해석하지 않는다.','',
            '| 첫 여행곡 | Trip1 | Trip2 | Trip3 | Trip4 | Trip5 | Trip6 |','|---|---:|---:|---:|---:|---:|---:|']
    row('실행 수',*(runs['first'].get('Trip'+str(n),0) for n in range(1,7)))
    lines.append('')
    if 'trek' in m:
        route=m['trek']
        info=data['additional']['trek']
        edge=info['edges']
        lines+=['## 도보와 여행곡','',
                f"새 세션에서 42개 분야의 {info['sites']}개 지점을 퀴즈와 전이 없이 걸어 돌아왔다. "
                f"프레임을 기록한 시간은 {info['performance']['seconds']}초였다. "
                f"다리 {route['crossings']}개 중 {route['sameTrackAtBoundary']}개에서 직전과 직후의 곡이 같았다. "
                f"{route['frames']:,}프레임 중 두 소스가 모두 재생되지 않은 프레임은 {route['stopped']}개였다.",'',
                ' → '.join('Trip'+str(n) for n in route['order']),'',
                f"다리를 건넌 각 시점을 기준으로 앞뒤 약 0.45초에서 가장 긴 프레임을 측정했다. "
                f"42개 값의 중앙값은 {edge['medianMs']}ms, p95는 {edge['p95Ms']}ms, 최댓값은 {edge['maxMs']}ms였다.",'',
                '[순회 직후의 게임 기록](trek/90-ledger.png)에서 방문과 전이 횟수를 확인할 수 있다. '
                '분야명을 누르면 그곳에서 찍은 화면이 열린다. 홀수 번째 분야는 가장 높은 곳에서, 짝수 번째는 가장 낮은 곳에서 촬영했다. '
                '다음 표에서 곡별 숫자는 필드 화면에서 해당 곡이 선택된 프레임 수다. '
                '페이드 중에는 직전 곡도 일부 들린다.','',
                '| 분야 | Trip1 | Trip2 | Trip3 | Trip4 | Trip5 | Trip6 |','|---|---:|---:|---:|---:|---:|---:|']
        for field,counts in route['fieldFrames'].items():
            image=route['pictures'][field]
            row(f"[{field} {image['name']}](trek/{image['file']})",
                *(counts.get(n,counts.get(str(n),0)) for n in range(1,7)))
        lines.append('')
    guard=data['guardian']
    labels={'live':'실시간','saved':'저장'}
    lines+=['## 기존 수호령의 본편 질문','',
            '같은 여섯 예시로 매회 새 세션을 시작했다. 각 질문에 답한 뒤 저장 힌트를 따로 확인하고 다시 풀었다. '
            '이 수치는 네 가지 탐구 기능의 실시간 판정과 별개다.','']
    row('질문 ID',*(str(i+1)+'회' for i in range(guard['journeys'])))
    row('---',*(['---']*guard['journeys']))
    for key,modes in guard['rows'].items():
        row(key,*(labels[x] for x in modes))
    row('실시간 채택',*(f'{n}/6' for n in guard['accepted']))
    lines.append('')
    if 'probes' in guard:
        lines+=['다음은 같은 앱의 수호령 도우미를 게임 밖에서 새로 호출한 결과다. 외부 통신을 차단했고 합성 질문만 사용했다. '
                '앱 내부에서 제외된 원문을 복원하거나 다른 시험의 성공 수에 보태지 않았다.','',
                '| 질문 | 32초 이내 기준 충족 | 판정별 건수 |','|---|---:|---|']
        for key,name in [('main','본문과 같은 예시'),('held','다른 분야 예시'),('valley','서장 질문')]:
            group=guard['probes'][key]
            row(name,f"{group['eligible']}/{group['calls']}",', '.join(f'{k} {v}' for k,v in group['checks'].items()))
        lines.append('')
    return '\n'.join(lines)


if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('build')
    args=ap.parse_args()
    assert re.fullmatch(r'[a-z0-9-]+',args.build)
    out=analyze(args.build)
    folder=ROOT/'Builds/Beta'/args.build/'Evidence'
    (folder/'quality.json').write_text(json.dumps(out,indent=2,ensure_ascii=False)+'\n')
    (folder/'quality.md').write_text(markdown(out))
    print('Verified',out['build'],out['sha'])
    for mode in ('Off','On'):
        s=out['cycle'+mode]
        print(mode,'seconds',s['seconds'],'fps',s['meanFps'],'p95',s['p95ms'],'rss',s['rssMiB'])
    for key,d in out['latency'].items():
        print(key,'first',compact_time(d['initialMs']),'repeat',compact_time(d['repeatMs']))
