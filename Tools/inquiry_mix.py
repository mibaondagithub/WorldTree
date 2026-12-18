"""Validate the recorded mix during fades and in actual gameplay, offline.

Run with the local inquiry venv. No source audio or learner data is exported.
Keep a distinction between quiet material, a stopped deck, and digital silence.
"""
import argparse
import csv
import json
import math
import re
from pathlib import Path

import numpy as np

from inquiry_music import DATA, IDS
from inquiry_music_proof import decoder, peak, RATE
from inquiry_receipt import digest, identity, proof_files

ROOT = Path(__file__).resolve().parents[1]


def capture(base, player, session, scenario):
    area = base/'Evidence'/session
    receipt = json.loads((area/'receipt.json').read_bytes())
    assert receipt['case'] == scenario and receipt['networkDenied']
    assert all(receipt[k] == v for k, v in player.items())
    assert receipt['files'] == proof_files(area)
    assert (area/'play.log').read_text().rstrip().endswith('WT finish PASS')
    info = next(csv.DictReader((area/'capture.csv').open()))
    rate = int(info['rate'])
    assert rate % 100 == 0 and int(info['channels']) == 2
    pcm = np.memmap(area/'mix.f32le', dtype='<f4', mode='r').reshape(-1, 2)
    assert pcm.size == int(info['samples']) and 0 < float(info['peak']) < 1
    return area, rate, pcm


def fades(base, player):
    area, rate, pcm = capture(base, player, 'inqMusic', 'inqMusic')
    rows = list(csv.reader((area/'takes.tsv').open(), delimiter='\t'))
    verified = json.loads((area/'audio-match.json').read_bytes())
    assert verified['listenerSha256'] == digest(area/'mix.f32le')
    assert [q['track'] for q in verified['takes']] == [row[0] for row in rows]
    log = (area/'play.log').read_text()
    starts = re.findall(r'([\d.]+) WT music (\w+) playing=True samples=0', log)
    assert len(starts) == len(rows)-1 == 8
    transitions = []
    for previous, (track, lo, _, offset), (clock, logged) in zip(rows, rows[1:], starts):
        # The second clock comes from AudioListener sample indices and
        # AudioSource.timeSamples, independent of the frame-time logger.
        at = float(lo) - float(offset)
        assert logged == track and abs(float(clock)-at) < .25
        duration = .78 if 'Title' in (track, previous[0]) else 1.96
        start = round((at-.25)*rate)
        end = start + round((duration+.45)*100)*(rate//100)
        assert 0 <= start < end <= len(pcm)
        block = pcm[start:end].astype('float64').reshape(-1, rate//100, 2)
        rms = np.sqrt(np.mean(block**2, axis=(1,2)))
        floor, top = float(min(rms)), float(np.max(abs(block)))
        assert math.isfinite(floor) and floor > 0 and top < 1.
        transitions.append(dict(previous=previous[0], track=track, atSec=round(at,4),
            fadeSec=duration, windows=len(rms), peak=round(top,6),
            minRmsDbFS=round(20*math.log10(floor),2), belowMinus100=int((rms<1.e-5).sum()),
            digitalSilence=int((rms==0.).sum())))
    return transitions


def scenes(base, player, session, scenario):
    area, rate, pcm = capture(base, player, session, scenario)
    rendered = decoder(area/'mix.f32le',['-f','f32le','-ar',str(rate),'-ac','2'])
    log = (area/'play.log').read_text()
    songs = [(float(t),name) for t,name in re.findall(r'([\d.]+) WT music (Trip[1-6]|Title) playing=True samples=0',log)]
    assert songs and songs[0][1] != 'Title'
    registry = json.loads((DATA/'manifest.json').read_text())
    songs.append((min(len(pcm)/rate,len(rendered)/RATE),'end'))
    result = []
    for (lo,track),(hi,_) in zip(songs,songs[1:]):
        entry = registry[IDS.index(track)]
        mp3 = DATA/(track+'.mp3')
        assert entry['track'] == track and entry['master'] == digest(mp3)
        ref = decoder(mp3)[round(entry['fromSec']*RATE):]
        # Sample the interior of each scene. A click, a footstep or a victory
        # chime in the same voice mix can reduce the instantaneous correlation.
        windows = []
        for t in range(math.ceil(lo)+3, math.floor(hi)-2, 3):
            audio = rendered[t*RATE:(t+2)*RATE]
            score, delta = peak(ref, audio, t-lo)
            assert math.isfinite(score)
            windows.append(dict(at=t, corr=round(score,5), delta=round(delta,5)))
        if windows:
            scores = [r['corr'] for r in windows]
            result.append(dict(track=track, median=float(np.median(scores)),
                matched=sum(s>.8 for s in scores), n=len(scores), windows=windows))
    assert result and any(r['median']>.85 for r in result)
    return result


def snapshots(base, player):
    """Check the actual music in the second preceding each game screenshot."""
    area, rate, _ = capture(base, player, 'off', 'offline')
    seconds = float(next(csv.DictReader((area/'capture.csv').open()))['firstAudio'])
    rendered = decoder(area/'mix.f32le',['-f','f32le','-ar',str(rate),'-ac','2'])
    log = (area/'play.log').read_text()
    songs = [(float(t),song) for t,song in re.findall(r'([\d.]+) WT music (\w+) playing=True samples=0',log)]
    screens = {name:(float(t), region, page) for t,name,region,page in re.findall(
        r'([\d.]+) WT snapshot (\S+) True [^\n]* region=(\w+) field=(\w+)',log)}
    registry = json.loads((DATA/'manifest.json').read_text())
    masters, checks = {}, []
    for tag,expected in [('02-plain','Field'),('05-canal','Field'),('15-battle','Battle'),
                         ('27-transfer','Battle')]:
        at,region,page = screens[tag]
        assert page == expected
        lo,track = max(s for s in songs if s[0] <= at)
        assert track in IDS[1:] and at-lo>1.2
        if track not in masters:
            master = DATA/(track+'.mp3')
            entry = registry[IDS.index(track)]
            assert digest(master)==entry['master'] and entry['track']==track
            masters[track] = decoder(master)[round(entry['fromSec']*RATE):]
        i = round(RATE*(at-seconds-1.1))
        block = rendered[i:i+RATE]
        match, lag = peak(masters[track],block,at-lo-1.1)
        assert len(block)==RATE and math.isfinite(match)
        checks.append(dict(capture=tag, at=at, region=region, page=page, track=track,
                           correlation=round(match,6), lag=round(lag,6)))
    assert {(r['region'],r['page']) for r in checks}=={(x,y) for x in ('math','physics') for y in ('Field','Battle')}
    return checks


def main():
    p = argparse.ArgumentParser()
    p.add_argument('build')
    p.add_argument('--adventure',action='store_true')
    args = p.parse_args()
    assert re.fullmatch(r'[a-z0-9-]+',args.build)
    base = ROOT/'Builds/Beta'/args.build
    player = identity(base)
    evidence = dict(build=args.build,sha=player['sha'],windowMs=10,transitions=fades(base,player))
    rows = evidence['transitions']
    print('Fades',len(rows),'windows',sum(r['windows'] for r in rows),'below -100 dBFS',
          sum(r['belowMinus100'] for r in rows),'floor',min(r['minRmsDbFS'] for r in rows))
    tests = [('demoMovie','inqDemo')]
    if args.adventure:
        tests.append(('off','offline'))
    for name,scenario in tests:
        evidence[name] = scenes(base,player,name,scenario)
        for r in evidence[name]:
            print(name,r['track'],r['matched'],'/',r['n'],'windows above .80, median',r['median'])
    if args.adventure:
        anchors = snapshots(base, player)
        print('At gameplay frames',[(r['capture'],r['correlation']) for r in anchors])
        record = dict(build=base.name,sha=player['sha'],windowSeconds=1,gameplay=anchors)
        path = base/'Evidence/scene-audio.json'
        if path.exists():
            assert json.loads(path.read_bytes())==record
        else:
            with path.open('x') as f:
                json.dump(record,f,indent=2)
        out = base/'Evidence/mix.json'
        data = json.dumps(evidence,indent=2)+'\n'
        if out.exists():
            assert data == out.read_text()
        else:
            with out.open('x') as f:
                f.write(data)


if __name__ == '__main__':
    main()
