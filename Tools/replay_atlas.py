#!/usr/bin/env python3
"""Run 0.2 acceptance tests against a Mac application or the isolated simulator."""
from __future__ import annotations
import argparse
import os
from pathlib import Path
import re
import subprocess
import sys
from atlas_proof import ROOT,PHASES,TABLET,check,need,screen_report,verify_build

FILMS={"film":"Journey","live":"Tutor","philosophy":"Highlands","wind":"Whale"}
# Match the on-device tutor recording. Its 32-second response deadline is unchanged.
SHAPE={"wind":(1280,800),"philosophy":(1280,800),"live":(896,630)}
for key in ("second","portrait","regression","catalog","interrupt","endurance"):SHAPE[key]=(1120,840)

def call(*a,env=None):
    subprocess.run(a,cwd=ROOT,env=env,check=True)

def label_for(e,mode):
    alt=e/(mode+".accepted")
    if not alt.exists():return mode
    value=alt.read_text().strip()
    need(re.fullmatch(mode+r"-r[1-9][0-9]*",value),"Unknown re-test")
    return value

def capture_mac(root,edition,mode,label):
    output=root/"Evidence"/label
    if not output.exists():
        env=dict(os.environ,WT_FILM=str(int(mode in FILMS)),WT_NO_NETWORK="1")
        size=SHAPE.get(mode,(1194,834))
        call("/bin/bash","Tools/probe-mac.sh",root.relative_to(ROOT),label,PHASES[mode],*map(str,size),env=env)
    report=check(output,mode,edition)
    print(label,"PASS",report["duration"],"seconds,",report["captures"],"frames",flush=True)

def capture_tablet(root,edition,mode,label):
    # No physical device, signing or provisioning commands in this runner.
    output=root/"Evidence"/"Tablet"/label
    if not output.exists():
        job_name="qa-"+root.name+"-"+label
        job=ROOT/"Builds/Dev/Simulator02"/job_name
        need(not job.exists(),"Use --retry for a previous job")
        call("/bin/bash","Tools/probe-simulator.sh",root.name,job_name,mode)
        report=screen_report(job,mode)
        source=job/"Screens"
        need(not source.is_symlink(),"Unexpected screens link")
        (output/"Screens").mkdir(parents=True)
        for item in source.iterdir():
            if not re.fullmatch(r"(?:[0-9A-Za-z-]+[.]png|states[12][.]txt)",item.name):continue
            dest=output/"Screens"/item.name
            need(item.is_file() and not item.is_symlink(),"Link instead of screenshot")
            call("/bin/cp","-c","-n",item,dest)
            need(item.read_bytes()==dest.read_bytes(),"Capture transfer")
        need(report==screen_report(output,mode),"Trace transfer")
    print(label,"PASS",screen_report(output,mode)["images"],"images",flush=True)

def main():
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument("id")
    ap.add_argument("action",choices=("mac","simulator","movies","check"))
    ap.add_argument("mode",nargs="?",choices=tuple(PHASES)+TABLET)
    ap.add_argument("--retry",type=int,help="An unused positive re-test number for one mode")
    args=ap.parse_args()
    d,revision,edition=verify_build(args.id)
    e=d/"Evidence"
    need(e.is_dir() and e.resolve()==e,"Evidence path")
    if args.action=="check":
        need(args.mode is None and args.retry is None,"Check the whole build")
        for script,opts in (("source-snapshot.py",["--verify","--standalone"]),
                            ("atlas_proof.py",[]),("introduction.py",["--check"]),
                            ("study_page.py",["--check"]),("study_page.py",["--journeys","--check"]),
                            ("atlas_album.py",["--check"])):
            call(sys.executable,"-B",ROOT/"Tools"/script,args.id,*opts)
        return
    if args.action=="movies":
        need(args.mode is None and args.retry is None,"Encode all missing movies")
        for mode,name in FILMS.items():
            path=e/label_for(e,mode)
            check(path,mode,edition)
            output=e/(name+".mp4")
            if not output.exists():
                call(sys.executable,"-B",ROOT/"Tools/film.py",path,output)
            else:
                from atlas_proof import verify_video
                print(name,verify_video(output,name))
        return
    tablet=args.action=="simulator"
    choices=TABLET if tablet else tuple(PHASES)
    if args.mode:need(args.mode in choices,"Scenario belongs to the other platform")
    if args.retry is not None:
        need(args.mode and args.retry>0,"Choose one mode and a fresh --retry number")
    dest=e/"Tablet" if tablet else e
    need(dest.resolve()==dest,"Unexpected evidence directory")
    for mode in ([args.mode] if args.mode else choices):
        label=mode+"-r"+str(args.retry) if args.retry else label_for(dest,mode)
        if args.retry:need(not (dest/label).exists(),"Previous evidence is immutable")
        path=dest/label
        need(path.resolve()==path,"Linked proof")
        (capture_tablet if tablet else capture_mac)(d,edition,mode,label)
        if args.retry:
            print("Retest preserved separately. Review before selecting:",dest/(mode+".accepted"),label)

if __name__=="__main__":
    os.umask(0o077)
    main()
