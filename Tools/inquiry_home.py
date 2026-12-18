"""Time two real title loops in a fresh Mac player with the save isolated.

No scripted taps, audio seeks or player preference edits. This checks playlist
selection and timing only. The separate Listener recording checks the audio.
"""
import argparse
import json
import os
from pathlib import Path
import re
import subprocess
import time

from inquiry_receipt import digest, identity


ROOT = Path(__file__).resolve().parents[1]
PROFILE = '(version 1) (allow default) (deny network*)'
TITLE = 'WT music Title playing=True samples=0'


def inspect_log(text):
    if any(word in text for word in ('Exception:', 'Shader error:', 'Crash!!!',
            'WT test failure', 'WT session ', 'WT proof ', 'WT music Trip',
            'WT playlist six private=False')):
        raise RuntimeError('The game did not stay on the private home score')
    return [line.strip() for line in text.splitlines() if line.startswith('WT music ')]


def stop_test(proc, app):
    if proc.poll() is not None:
        return 'already exited'
    # Ask only our child, by both PID and bundle path, for a normal GUI quit.
    quit_code = """
    import AppKit
    let args = CommandLine.arguments
    guard let id = Int32(args[1]),
          let target = NSRunningApplication(processIdentifier: id),
          target.bundleURL?.resolvingSymlinksInPath().path ==
            URL(fileURLWithPath: args[2]).resolvingSymlinksInPath().path,
          target.terminate() else { exit(1) }
    """
    try:
        subprocess.run(['/usr/bin/xcrun','swift','-',str(proc.pid),str(app)],
                       input=quit_code, text=True, check=True, timeout=20)
        if proc.wait(timeout=10)==0:
            return 'quit'
    except (subprocess.CalledProcessError, subprocess.TimeoutExpired):
        pass
    if proc.poll() is None:
        proc.terminate()
        proc.wait(timeout=15)
    return 'child termination after observation'


def run(build, tag):
    if not re.fullmatch('[a-z0-9-]+',build) or not re.fullmatch('[a-zA-Z0-9_-]+',tag):
        raise ValueError('Specify a build name and a new local tag')
    base=ROOT/'Builds/Beta'/build
    app=base/'Mac/WorldTree.app'
    player=identity(base)
    subprocess.run(['codesign','--verify','--deep','--strict',app],check=True)
    info=json.loads((ROOT/'Builds/Dev/Score/manifest.json').read_text())[0]
    assert info['track']=='Title'
    length=info['toSec']-info['fromSec']
    assert length>30
    folder=base/'Evidence'/tag
    folder.mkdir(exist_ok=False)
    (folder/'network.sb').write_text(PROFILE+'\n')
    log=folder/'player.log'
    # WT_PROOF isolates the learner's bookmark. No WT_CASE means no test driver.
    env={k:v for k,v in os.environ.items() if not k.startswith('WT_')}
    env['WT_PROOF']=str(folder)
    cmd=['/usr/bin/sandbox-exec','-p',PROFILE,app/'Contents/MacOS/WorldTree',
         '-screen-fullscreen','0','-screen-width','896','-screen-height','630','-logFile',log]
    stamps=[]
    with (folder/'launch.log').open('xb') as stream:
        start=time.monotonic()
        with subprocess.Popen(cmd,env=env,stdout=stream,stderr=subprocess.STDOUT) as game:
            try:
                while game.poll() is None and time.monotonic()-start<2*length+45:
                    now=time.monotonic()-start
                    if log.is_file():
                        tracks=inspect_log(log.read_text(errors='replace'))
                        if len(tracks)>len(stamps) and tracks[-1]==TITLE:
                            if len(tracks)!=len(stamps)+1:
                                raise RuntimeError('Could not resolve distinct loop times')
                            stamps.append(round(now,3))
                            print('Title start',len(stamps),'at',stamps[-1],flush=True)
                        if len(stamps)==3 and now>stamps[-1]+3:
                            break
                    time.sleep(.1)
                if game.poll() is not None or len(stamps)!=3:
                    raise RuntimeError('Could not observe two title loops')
            finally:
                status=stop_test(game,app)
    text=log.read_text(errors='replace')
    assert 'WT playlist six private=True' in text
    assert inspect_log(text)==[TITLE]*3
    gaps=[round(t-s,3) for s,t in zip(stamps,stamps[1:])]
    # Unity starts a 1.96-second transition about 2.25 s before the natural end.
    assert all(abs(g-(length-2.25))<1.25 for g in gaps),gaps
    assert player==identity(base)
    report=dict(**player,case='idleTitle',dryRun=True,networkDenied=True,
                timer='host monotonic log observation, 0.1 second polling',quit=status,
                titleStarts=stamps,clipSec=round(length,3),intervals=gaps,
                files={f:digest(folder/f) for f in ('player.log','network.sb')})
    with (folder/'receipt.json').open('x') as out:
        json.dump(report,out,indent=2)
    print('Two idle title loops PASS',gaps,status)


if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('build')
    parser.add_argument('tag')
    args=parser.parse_args()
    run(args.build,args.tag)
