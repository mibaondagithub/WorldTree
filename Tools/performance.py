"""Report wall-clock frames, resident/Unity memory, actual music playback and thermal samples.
No live device identifiers, file paths, or learner inputs are part of the report.
"""
import argparse
import collections
import csv
import json
import math
import pathlib
import re
import statistics


def need(ok, message):
    if not ok:
        raise ValueError(message)


def percentile(values, p):
    return round(values[max(0, math.ceil(p*len(values))-1)], 3)


def series(samples):
    # First and last 30 seconds avoid a single infrequent collection dominating a trend.
    need(len(samples) >= 3, 'not enough memory samples')
    return {label: round(n / 1048576, 2) for label, n in (
        ('earlyMedianMiB', statistics.median(v for t, v in samples if t <= samples[0][0]+30)),
        ('lateMedianMiB', statistics.median(v for t, v in samples if t >= samples[-1][0]-30)),
        ('peakMiB', max(v for t, v in samples)))}


def window(frames, start, stop):
    need(start >= 0 and stop > start, 'invalid window')
    interval = [row for row in frames if start <= row[0] < stop]
    dts = sorted(row[1] for row in interval)
    bins = [0] * (stop-start)
    for row in interval:
        bins[math.floor(row[0])-start] += 1
    slow = sorted(interval, key=lambda r: r[1], reverse=True)[:6]
    stopped = [row for row in interval if row[4] != 1]
    return dict(seconds=[start, stop], count=len(interval),
                fpsMean=round(len(interval)/(stop-start), 3),
                lowestCompleteSecondFPS=min(bins), lowestSecondStartsAt=start+bins.index(min(bins)),
                medianMs=percentile(dts, .5), p95Ms=percentile(dts, .95), p99Ms=percentile(dts, .99),
                maxMs=round(max(dts), 3), over33_33ms=sum(x > 1000/30 for x in dts),
                over50ms=sum(x > 50 for x in dts), over100ms=sum(x > 100 for x in dts),
                longFrames=[dict(t=t, ms=ms, page=page, region=region) for t, ms, page, region, _, _ in slow],
                scoreNotPlayingFrames=len(stopped))


def analyze(root):
    text = (root/'play.log').read_text()
    header = re.search(r'WT proof endurance (\d+x\d+) (\S+)', text)
    need(header and text.strip().endswith('WT finish PASS') and
         (root/'pass.txt').read_text().strip().endswith('endurance'), 'incomplete test')
    need('WT checked ten minutes invariants' in text and 'WT checked endurance start' in text,
         'endurance did not complete')
    with (root/'frames.csv').open() as f:
        samples = list(csv.DictReader(f))
    frames = [(float(r['seconds']), float(r['ms']), r['page'], r['region'],
               int(r['playing']), int(r['score'])) for r in samples]
    need(frames and frames[-1][0] >= 605, 'duration')
    prev = 0.0
    for row in frames:
        t, ms = row[:2]
        need(t > prev and abs((t-prev)*1000-ms) < .025, 'frame order or timing')
        prev = t
    if 'WT playlist six private=True' in text:
        played=[r[5] for r in frames if r[5]>0 and r[4]]
        need(set(played)<=set(range(1,7)) and len(set(played))>=3,'missing playlist rotation')
    else:
        need(set(r[5] for r in frames) == {0, 1, 2, 3}, 'missing score')
    need(set(r[3] for r in frames) == {'math', 'physics'}, 'missing region')
    with (root/'host.csv').open() as f:
        host = list(csv.DictReader(f))
    need(float(host[-1]['seconds']) > 596, 'incomplete host samples')
    need(max(float(b['seconds'])-float(a['seconds']) for a, b in zip(host, host[1:])) < 20, 'missing host samples')
    memory = {}
    for field in ('unityBytes', 'managedBytes'):
        memory[field] = series([(float(v['seconds']), int(v[field])) for v in samples
                                if int(v[field]) > 0 and float(v['seconds']) > 5])
    memory['rss'] = series([(float(v['seconds']), int(v['rssKiB'])*1024)
                            for v in host if float(v['seconds']) > 4.9])
    first = window(frames, 0, 600)
    steady = window(frames, 5, 605)
    return dict(platform='macOS', resolution=header[1], unity=header[2],
                duration=frames[-1][0], totalFrames=len(frames),
                networkDenied=(root/'network.sb').is_file() and '(deny network*)' in (root/'network.sb').read_text(),
                first600=first, after5s=steady,
                target30Mean=first['fpsMean'] >= 30, allBinsAtLeast30=first['lowestCompleteSecondFPS'] >= 30,
                memory=memory, thermalStateCounts=dict(collections.Counter(v['thermalState'] for v in host)),
                allCycles=text.count('WT endurance cycle '), mapRestores=text.count('WT restore '),
                scoreChanges=text.count('WT music '),
                first600SecondsPerPage={page: round(sum(ms/1000 for t, ms, p, *_ in frames if t<600 and p==page), 3)
                                     for page in sorted(set(f[2] for f in frames))})


if __name__ == '__main__':
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument('root', type=pathlib.Path)
    ap.add_argument('--out', type=pathlib.Path)
    args = ap.parse_args()
    result = analyze(args.root)
    payload = json.dumps(result, ensure_ascii=False, indent=2)
    if args.out:
        with args.out.open('x') as f:
            f.write(payload + '\n')
    print(payload)
