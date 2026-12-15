"""Repeat the Mac test with an independent process sampling its own wakeups.
This does not measure GPU utilization or establish the cause of a Unity stall.
"""
import argparse
import csv
import json
import os
from pathlib import Path
import re
import subprocess
import sys
import time

if __package__:
    from .performance import analyze, need
else:
    from performance import analyze, need


def monitor(build, name):
    output=build/"Evidence"/name
    need(not output.exists(),"Pick a new trial name")
    subprocess.run(["codesign","--verify","--deep","--strict",build/"Mac/WorldTree.app"],check=True)
    start=time.time()
    clock=time.monotonic()
    samples=[]
    last=clock
    process=subprocess.Popen(["bash","Tools/probe-mac.sh",build,name,"endurance","1120","840"],
                             env=dict(os.environ,WT_FILM="0",WT_NO_NETWORK="1"))
    while process.poll() is None:
        time.sleep(.010)
        now=time.monotonic()
        samples.append((now-clock,(now-last)*1000))
        last=now
    end=time.time()
    need(process.returncode==0, "Game proof failed")
    need(abs((end-start)-samples[-1][0])<.05,"Clock adjustment or sleep, timings cannot be matched")
    origin=(output/"frames.csv").stat().st_birthtime-start
    need(0<=origin<=90,"Cannot align timer")
    with (output/"timer.csv").open("x",newline="") as f:
        writer=csv.writer(f)
        writer.writerow(["seconds","wakeMs"])
        for t,gap in samples:
            writer.writerow([f"{t-origin:.6f}",f"{gap:.4f}"])
    with (output/"metrics.json").open("x") as f:
        f.write(json.dumps(analyze(output),indent=2)+"\n")
    return output


def compare(output):
    m=analyze(output)
    need(m==json.loads((output/"metrics.json").read_text()),"Changed measurement")
    with (output/"timer.csv").open() as f:
        ticks=[(float(r["seconds"]),float(r["wakeMs"])) for r in csv.DictReader(f)]
    need(ticks[0][0]<.1 and ticks[-1][0]>600 and len(ticks)>10000,"Incomplete wakeup log")
    need(all(a[0]<b[0] and abs(1000*(b[0]-a[0])-b[1])<.01 for a,b in zip(ticks,ticks[1:])),"Invalid timer ordering")
    with (output/"frames.csv").open() as f:
        drops=[r for r in csv.DictReader(f) if float(r["seconds"])<600 and float(r["ms"])>100]
    events=[]
    for row in drops:
        t=float(row["seconds"])
        dt=float(row["ms"])
        # Align against file creation time in BeginRecord. Allow 20 ms for
        # the file opening and scheduler resolution on either side.
        overlap=[gap for u,gap in ticks if u>=t-.001*dt-.020 and u-.001*gap<=t+.020]
        events.append(dict(at=t,frameMs=round(dt,2),screen=row["page"],
                           longestWakeMs=round(max(overlap,default=0),2)))
    ordered=sorted(gap for t,gap in ticks if 0<=t<600)
    return dict(durationSec=600,windows=len(ordered),nominalMs=10,
                medianWakeMs=round(ordered[len(ordered)//2],2),maxWakeMs=round(ordered[-1],2),
                events=events,withWakeOver80ms=sum(e["longestWakeMs"]>80 for e in events))


if __name__=="__main__":
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument("build")
    p.add_argument("--name",default="cadence")
    p.add_argument("--read",action="store_true",help="Read an existing trial without launching the app")
    args=p.parse_args()
    for tag in (args.build,args.name):
        need(re.fullmatch(r"[a-zA-Z0-9][a-zA-Z0-9._-]*",tag),"Use a build or trial name")
    os.umask(0o077)
    build=Path.cwd()/"Builds/Beta"/args.build
    output=build/"Evidence"/args.name if args.read else monitor(build,args.name)
    subprocess.run([sys.executable,"-B","Tests/QA/proof.py",output,"--case","endurance"],check=True)
    result=compare(output)
    summary=output/"timer-summary.json"
    if args.read:
        need(result==json.loads(summary.read_text()),"Different independent timer summary")
    else:
        with summary.open("x") as f:
            f.write(json.dumps(result,indent=2)+"\n")
    print(result)
