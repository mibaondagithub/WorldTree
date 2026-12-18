"""Evidence for beta 0.2. Standard library only. Never sign, install or access physical devices."""
import argparse
from collections import Counter
import csv
import hashlib
import json
import math
from pathlib import Path
import re
import statistics
import struct
import subprocess
import sys
import zlib

ROOT=Path(__file__).resolve().parents[1]
TESTS=ROOT/"Tests"
PHASES={"film":"offline","second":"offline2","live":"live","catalog":"catalog","regression":"regression",
        "interrupt":"interrupt","portrait":"portrait","endurance":"endurance","philosophy":"philosophy",
        "economics":"economics","index":"index","landmarks":"landmarks","wind":"wind",
        "matrix":"matrix","stories":"stories","trek":"trek","bridges":"bridges","spirit":"spirit"}
TABLET=("launch","journey","canal","resume","canopy","search","sky")
NAMES=("CanopyRain","Clockwork","GlassSky","GoldField","NightFair","MoonPoem")


def need(ok,why):
    if not ok:raise ValueError(why)


def run(*args):
    return subprocess.run(args,cwd=ROOT,capture_output=True,text=True,check=True).stdout.strip()


def png(path):
    """Check the PNG structure and CRCs without comparing against brittle pixel hashes."""
    data=path.read_bytes()
    need(data[:8]==b'\x89PNG\r\n\x1a\n' and data[12:16]==b'IHDR' and len(data)>19000,path.name)
    i=8
    while i<len(data):
        length=int.from_bytes(data[i:i+4],'big')
        end=i+8+length
        need(end+4<=len(data) and int.from_bytes(data[end:end+4],'big')==zlib.crc32(memoryview(data)[i+4:end]),'bad PNG '+path.name)
        name=data[i+4:i+8]
        i=end+4
    need(name==b'IEND' and i==len(data),'incomplete PNG '+path.name)
    return struct.unpack('>II',data[16:24])


def ordered(text,labels):
    i=-1
    for label in labels:
        i=text.find(label,i+1)
        need(i>=0,"Out of order or missing "+label)


def walking(path,music_required=range(4,10)):
    timing,regions,music=[],set(),set()
    worst=unity=managed=0
    previous=0.
    with (path/"frames.csv").open() as stream:
        for row in csv.DictReader(stream):
            now=float(row["seconds"])
            ms=float(row["ms"])
            need(math.isfinite(ms) and ms>=0 and now>previous and abs(1000*(now-previous)-ms)<.05,"Bad frame clock")
            previous=now
            timing.append(ms)
            worst=max(worst,ms)
            unity=max(unity,int(row["unityBytes"]))
            managed=max(managed,int(row["managedBytes"]))
            if row["page"]=="Field":regions.add(row["region"])
            if row["playing"]=="1":music.add(int(row["score"]))
    timing.sort()
    if "WT playlist six private=True" in (path/"play.log").read_text():
        need(music<=set(range(7)) and bool(music-{0}),"Director's playlist")
    else:
        need(set(music_required).issubset(music),"Regional arrangements")
    return dict(frames=len(timing),seconds=round(previous,2),meanFps=round(len(timing)/previous,2),
                p50ms=round(statistics.median(timing),2),p95ms=round(timing[math.ceil(.95*len(timing))-1],2),
                p99ms=round(timing[math.ceil(.99*len(timing))-1],2),worstMs=round(worst,2),
                framesOver100ms=sum(t>100 for t in timing),
                unityMiB=round(unity/1048576,2),managedMiB=round(managed/1048576,2),
                regions=sorted(regions),music=sorted(music))


def bridges(path,count,*,require_prefetch=True):
    """Measure actual horizontal transitions. Do not count the initial course load."""
    events=(path/"play.log").read_text()
    frames=[]
    with (path/"frames.csv").open() as stream:
        for r in csv.DictReader(stream):
            if r["page"]=="Field" and re.fullmatch(r"\d+\.\d+",r["region"]):
                frames.append((float(r["seconds"]),float(r["ms"]),r["region"]))
    edges=[i for i in range(1,len(frames)) if frames[i-1][2]!=frames[i][2]]
    need(len(edges)==count,"Missing bridge timestamps")
    # One adjacent frame covers both orders of recording and Update. Extend
    # either way to cover any work deferred until the next rendered frame.
    peaks=[]
    for i in edges:
        t=frames[i][0]
        cluster=[r[1] for r in frames[max(0,i-190):i+191] if abs(r[0]-t)<=.45]
        peaks.append(max(cluster+list(r[1] for r in frames[i-1:i+2])))
    worst=max(peaks)
    result=dict(bridges=count,maxMs=round(worst,3),medianMs=round(statistics.median(peaks),3),
                p95Ms=round(sorted(peaks)[math.ceil(.95*count)-1],3),over100ms=sum(n>100 for n in peaks),
                destination=frames[edges[peaks.index(worst)]][2])
    if require_prefetch:
        stamps=re.findall(r"WT edges prepared=(\d+) late=(\d+) resumed=(\d+) peakMs=([\d.]+)",events)
        need(len(stamps)==1 and events.count("WT checked all five visible ridges complete")==count,
             "Incomplete edge checks")
        prepared,late,resumed,slice_ms=stamps[0]
        need(int(prepared)+int(late)==count and int(resumed)<=int(prepared),"Edge accounting")
        result.update(prepared=int(prepared),late=int(late),resumed=int(resumed),peakSliceMs=float(slice_ms))
    return result


def arrivals(rows,path):
    transitions=[]
    for m in re.finditer(r"WT arrival (\d+) lamps=(\d+) frames=(\d+) seconds=([\d.]+)",rows):
        target,lamps,frames,seconds=int(m[1]),int(m[2]),int(m[3]),float(m[4])
        need(0<=target<336 and lamps==5 and frames>=3 and seconds>0,"Incomplete illustrated transfer")
        transitions.append(dict(target=target,frames=frames,seconds=seconds))
    need(len(transitions)==rows.count("WT checked visible landing after "),"Unobserved landing")
    info=dict(shown=len(transitions),trips=transitions)
    if (path/"frames.csv").is_file() and transitions:
        with (path/"frames.csv").open() as stream:
            frames=[r for r in csv.DictReader(stream) if r["page"]=="Arrival"]
        need(len(frames)==sum(t["frames"]-1 for t in transitions),"Arrival frame count")
        need(all(r["playing"]=="1" for r in frames),"Interrupted score during travel")
        dts=sorted(float(r["ms"]) for r in frames)
        info.update(frames=len(frames),peakMs=round(max(dts),3),p95Ms=round(dts[math.ceil(.95*len(dts))-1],3))
    return info


def journey_pictures(rows,count=42):
    """Infer the altitude from the recorded vista, never from the legacy 'peak-' file stem."""
    views=re.findall(r"WT snapshot peak-(\d\d) True \(([-.\d]+), ([-.\d]+), ([-.\d]+)\)",rows)
    need(len(views)==count,"Missing walking views")
    heights=[]
    for i,(key,x,y,z) in enumerate(views):
        # Terraces.Base 1024, Pace 22, Rise 6.6, Span 44 in this release.
        h=round((float(z)-1024)/22)
        need(int(key)==i and h in (0,7) and abs(44*i-float(x))<1.5
             and abs(float(z)-(1024+22*h))<1.5 and abs(float(y)-6.6*h)<1,
             "View does not match the path "+key)
        heights.append(h)
    need(heights==[7 if i%2==0 else 0 for i in range(count)],"Unexpected height at the bridge")
    return heights


def check(path,mode,edition):
    case=PHASES[mode]
    rows=(path/"play.log").read_text()
    flags=(path/"pass.txt").read_text().split()
    engine=(ROOT/"ProjectSettings/ProjectVersion.txt").read_text().splitlines()[0].split()[-1]
    need(flags==[engine,edition,case],"Missing pass marker "+mode)
    headers=re.findall(r"WT proof (\w+) (\d+)x(\d+) ([\d.f]+)",rows)
    need(len(headers)==1 and headers[0][0]==case and headers[0][-1]==engine,"Wrong capture "+mode)
    size=tuple(int(q) for q in headers[0][1:3])
    need(rows.strip().endswith("WT finish PASS") and rows.count("WT finish")==1,"Incomplete "+mode)
    raw=(path/"player.log").read_text(errors="replace")
    need(not any(key in raw for key in ("WT test failure","Exception:","Shader error:","Crash!!!","error CS","ok=False")),"Runtime errors "+mode)
    blocked=(path/"network.sb").is_file() and "(deny network*)" in (path/"network.sb").read_text()
    need(blocked,"Missing process-local offline policy "+mode)
    captures=re.findall(r"WT snapshot (\S+) True ",rows)
    need(len(captures)==len(set(captures))>0 and set(captures)=={p.stem for p in path.glob('*.png')},"Inconsistent snapshots "+mode)
    need(all(png(path/(name+".png"))==size for name in captures),"Viewport "+mode)
    info=dict(mode=case,offlinePolicy=blocked,width=size[0],height=size[1],
              duration=float(rows.strip().splitlines()[-1].split()[0]),captures=len(captures),
              checked=rows.count("WT checked "),taps=rows.count("WT tap "),
              score=sorted(set(re.findall("WT music (\\w+) playing=True",rows))))
    if mode in ("bridges","trek","landmarks","economics","philosophy","index") or "WT arrival " in rows:
        info["arrivals"]=arrivals(rows,path)
        need(info["arrivals"]["shown"]>=1,"Missing travel transition")
    if mode in ("film","second","live","endurance"):
        run(sys.executable,"-B",TESTS/"QA/proof.py",path,"--case",case)
        hint=re.search(r"WT hint (\S+) request=(\S+) mode=(\w+) source=(\S+) suggested=(\S+) ms=(\d+)",rows)
        need(hint,"Missing guardian evidence")
        info["hint"]=dict(mode=hint[3],source=hint[4],suggested=hint[5],milliseconds=int(hint[6]))
        if mode=="endurance":
            info["performance"]=json.loads(run(sys.executable,"-B",ROOT/"Tools/performance.py",path))
    elif mode in ("portrait","interrupt","regression"):
        run(sys.executable,"-B",TESTS/"QA/edges.py",path,case)
        if mode=="portrait":
            ordered(rows,["six inactive canopy marks inherit traveller layer in valley",
                          "portrait preserves wheel position, camera and fins","portrait never grants an extra level"])
    elif mode=="catalog":
        run(sys.executable,"-B",TESTS/"QA/scope.py",path)
    elif mode in ("philosophy","economics"):
        ordered(rows,["fresh independent atlas","select "+mode,"earned one workshop stamp","chose a free origin",
                      "round trip before any victory","vertical height change","rotate star chart independently",
                      "restore high ground and camera","premise preserves the question","first defeat and sealed gate",
                      "saved only on demand","two wrong, one item for review","saved clue labelled separately",
                      "retry and unlock","3D mark worn","no double reward","warp after knowledge victory",
                      "optional transfer return","traversed route persisted on tree","aborted exam has no side effects",
                      "paired mastery threshold","review paired test","temporary bookmark round-trip",
                      "valley preserves book and prologue independence","restore saved branch after return to title"])
        need(rows.count("WT restore pos=")>=2 and "mode=live" not in rows,"Restore or hint mode")
        info["form"]=5 if mode=="philosophy" else 4
    elif mode=="index":
        ordered(rows,["all 336 chapters searchable","interdisciplinary keyword","middle-school economics",
                "jump from keyword to text","remember search on return","full-width code plus keyword",
                "no search text in tutor","return only by walking","save from pause",
                "protect progress before first landing","keep unsaved reading","prior bookmark intact"])
    elif mode=="matrix":
        data=re.findall(r"WT matrix (\d+\.\d+) layouts=(\d+) problems=(\d+)",rows)
        codes=[item["code"] for item in json.loads((ROOT/"Assets/Resources/Canopy.json").read_bytes())["fields"]]
        need([d[0] for d in data]==codes and not any(int(d[2]) for d in data),"Layout census")
        total=re.search("WT matrix total (\\d+) issues=0",rows)
        need(total and int(total[1])>=17685,"Incomplete QA sweep")
        info["layouts"]=int(total[1])
        ordered(rows,["all visible questions, exams and exhibits via desk actions","full festival and story choices","minimum text fit and active buttons"])
    elif mode=="bridges":
        need(rows.count("WT checked horizontal walk ")==8 and "reversed and looped both ways" in rows,
             "Reversal route")
        need("02-arrival" in captures,"Initial illustrated destination")
        info["performance"]=walking(path,(4,9))
        info["edges"]=bridges(path,8)
        need(info["edges"]["resumed"]>=4 and info["edges"]["resumed"]<=8,"Bridge reuse")
        need("WT tap rdpick" not in rows and "WT tap rdcross" not in rows,"Quiz or warp on reversal")
    elif mode=="trek":
        markers=re.findall(r"WT checked marker (\d+)\.(\d+)",rows)
        need(Counter(markers)==Counter((str(i),str(j)) for i in range(42) for j in range(8)),"Walking coverage")
        need(rows.count("WT checked horizontal walk ")==42 and "full ring 336 sites and no warp" in rows,"Walking ring")
        need("WT tap rdpick" not in rows and "WT tap rdcross" not in rows,"Quiz or warp on trek")
        info["sites"]=len(markers)
        info["viewHeights"]=journey_pictures(rows)
        info["edges"]=bridges(path,42)
        info["performance"]=walking(path)
        need(len(set(info["performance"]["regions"])-{"math","physics"})==42,"All disciplines")
    elif mode=="landmarks":
        info["performance"]=walking(path)
        need(all("arrival-"+str(i) in captures for i in range(6)),"All regional arrival paintings")
        if "WT playlist six private=True" in rows:
            need(rows.count("WT checked playlist in region ")==14,"Audible music across regions")
        else:
            need(set(NAMES)<=set(info["score"]) and rows.count("WT checked regional score ")==14,"Six audible regional themes")
        ordered(rows,["mountain form "+str(i) for i in range(6)]+["accumulate all six history marks",
                      "six equipped marks share the portrait mask","preserve independent valley form",
                      "tree resolves 2.10 separately from 2.1"])
    elif mode=="wind":
        ordered(rows,["original chapter is the arena","pause holds sky position","no passive reward",
             "steered through five gates 0","opening two questions","no partial reward",
             "preserve answers through action","steered through five gates 1","four hits in complete sky trial",
             "abandon restores camera actor and original record","bell retained"])
    elif mode=="stories":
        need(rows.count("WT checked story solved ")==42 and rows.count("WT checked second outcome ")==7 and
             rows.count("WT checked first outcome ")==7,"Story branches")
        ordered(rows,["seven letters completed","seven choices persisted"])
    elif mode=="spirit":
        spans=re.findall(r"WT synthetic (\S+) mode=(live|saved) latencyMs=(\d+) / ",rows)
        need(len(set(r[0] for r in spans))==len(spans)==6,"Synthetic set")
        count=sum(r[1]=="live" for r in spans)
        need(count>0 and "WT leaf AI accepted "+str(count)+" of 6" in rows,"Generated hints")
        need(rows.count("WT checked ready-made hint separate")==6,"Stored control")
        info["guardian"]=[dict(id=i,mode=m,milliseconds=int(ms)) for i,m,ms in spans]
    else:raise ValueError("Unknown mode")
    return info

def screen_report(path,mode):
    summary=run(sys.executable,"-B",TESTS/"Tablet/evidence.py",path,mode)
    need("PASS "+mode+" observed" in summary,"XCUITest "+mode)
    files=sorted((path/"Screens").glob("*.png"))
    sizes=Counter(png(img) for img in files)
    need(len(sizes)<=2 and len(files)==dict(launch=10,journey=31,resume=9,canal=16,canopy=24,search=16,sky=14)[mode],
         "Screens "+mode)
    return dict(images=len(files),pixels=[list(d) for d in sizes],
                states=summary.splitlines()[0],assertion=summary.split("PASS ")[-1].splitlines()[0])


def verify_video(path,name):
    data=json.loads(run("ffprobe","-v","error","-show_entries",
        "stream=codec_name,codec_type,width,height,channels,sample_rate,duration:chapter=start_time,end_time:chapter_tags=title","-of","json",path))
    run("ffmpeg","-nostdin","-v","error","-xerror","-i",path,"-f","null","-")
    v,a=[t for t in data["streams"] if t["codec_type"]!="data"]
    need(v["codec_name"]=="h264" and a["codec_name"]=="aac" and int(a["channels"])==2,"Playable tracks "+name)
    need(float(v["duration"])>15 and abs(float(v["duration"])-float(a["duration"]))<.35,"Audio sync "+name)
    need(len(data["chapters"])>2,"Chapters "+name)
    return dict(seconds=round(float(v["duration"]),2),width=v["width"],height=v["height"],
                channels=a["channels"],hz=int(a["sample_rate"]),chapters=len(data["chapters"]))


def verify_build(build):
    need(re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9._-]*",build),"Build ID")
    d=ROOT/"Builds/Beta"/build
    need(d.resolve()==d,"Unexpected symlink")
    revision=(d/"revision").read_text().strip()
    need(re.fullmatch(r"[a-f0-9]{40}",revision),"Bad revision")
    run("git","merge-base","--is-ancestor",revision,"HEAD")
    run("git","diff","--exit-code",revision,"HEAD","--","Assets","Curriculum","Packages","Tools/Native","ProjectSettings")
    rev=run("git","show",revision+":Assets/Core/Beta.cs")
    edition=re.search(r'const string Version\s*=\s*"([^"]+)"',rev)[1]
    need(edition=="0.2","Version")
    return d,revision,edition


def reachability(rows):
    """Check all starts independently. Walking needs no answer or portal."""
    destinations=[]
    allq=[]
    need(len(rows)==42,"Field count")
    groups=Counter(f["group"] for f in rows)
    need(groups==Counter(dict(enumerate((7,11,5,5,9,5)))),"Fields by branch")
    for f,field in enumerate(rows):
        need(len(field['lessons'])==8,"Heights")
        for h,l in enumerate(field["lessons"]):
            dest=l["destination"]
            need(type(dest) is int and 0<=dest<42 and dest!=f,"Self-link or invalid gate")
            destinations.append(dest*8+h)
            need(len(l["quiz"])==3,"Problems per height")
            for j,q in enumerate(l["quiz"]):
                need(q["id"]==f"{field['code']}/{h}/{j}","Lesson and ID mismatch")
                need(len(q["choices"])==len(set(q["choices"]))==4 and q["key"] in range(4),"Question")
                allq.append(q)
    for key in ["prompt","hint","answer"]:
        need(len({q[key] for q in allq})==1008,"Repeated "+key)
    answers=[q["choices"][q["key"]] for q in allq]
    need(all(len(a)<6 or a not in q["hint"] for q,a in zip(allq,answers)),"Long answer copied into hint")
    def test(gates):
        total=longest=0
        for start in range(336):
            dist={start:0}
            queue=[start]
            for n in queue:
                h=n%8
                steps=[n+x for x in (-1,1) if 0<=h+x<8]
                if gates:steps.append(destinations[n])
                else:steps.extend(((n+8)%336,(n-8)%336))
                for k in steps:
                    if k not in dist:
                        dist[k]=dist[n]+1
                        queue.append(k)
            need(len(dist)==336,"Disconnected travel")
            total+=len(dist)-1
            longest=max(longest,max(dist.values()))
        return dict(directedPairs=total,maximumSteps=longest)
    sources=Counter(k//8 for k in destinations)
    return dict(byFoot=test(False),verticalPlusGates=test(True),
                incoming=[sources[x] for x in range(42)],distinctPrompts=len(allq),
                distinctHints=len(allq),distinctExplanations=len(allq))


def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("id")
    parser.add_argument("--mode",choices=tuple(PHASES)+TABLET)
    parser.add_argument("--label",help="Use an alternate, recorded evidence label for one mode")
    parser.add_argument("--save",action="store_true")
    args=parser.parse_args()
    d,revision,edition=verify_build(args.id)
    e=d/"Evidence"
    if args.mode:
        need(not args.save,"Save a complete report, without --mode")
        label=args.label or args.mode
        need(re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9._-]*",label),"Label")
        report=check(e/label,args.mode,edition) if args.mode in PHASES else screen_report(e/"Tablet"/label,args.mode)
        print(json.dumps(report,indent=2,ensure_ascii=False))
        return
    need(not args.label,"Supply a mode with --label")
    def validate_set(modes,paths,validate):
        result={}
        for mode in modes:
            path=paths/mode
            # A re-test may use a separate sibling folder. It never overwrites
            # or renames the previous run. Keep its label in the report.
            alt=paths/(mode+".accepted")
            if alt.is_file():
                label=alt.read_text().strip()
                need(re.fullmatch(re.escape(mode)+r"-r[0-9]+",label),"Bad retest label")
                path=paths/label
            need(path.resolve()==path,"Evidence link")
            result[mode]=dict(label=path.name,**validate(path,mode))
            print(mode,path.name,"PASS",flush=True)
        return result
    run(sys.executable,"-B",ROOT/"Tools/bind_trails.py")
    run(sys.executable,"-B",ROOT/"Tools/audit-products.py",args.id)
    run(sys.executable,"-B",ROOT/"Tools/ipad.py",args.id,"verify")
    run(sys.executable,"-B",ROOT/"Tools/source-snapshot.py",args.id,"--verify")
    dataBase=ROOT/"Assets/Resources/Canopy.json"
    atlas=dataBase.read_bytes()
    book=json.loads(atlas)
    rows=book["fields"]
    chapters=[l for f in rows for l in f["lessons"]]
    questions=[q for l in chapters for q in l["quiz"]]
    need(len(rows)==42 and len(chapters)==336 and len(questions)==1008 and len({q["id"] for q in questions})==1008,"Book shape")
    payload=dict(fields=len(rows),heights=book["heights"],lessons=len(chapters),questions=len(questions),
                 crossings=sum(f["group"]!=rows[l["destination"]]["group"] for f in rows for l in f["lessons"]),
                 routes=reachability(rows),sha256=hashlib.sha256(atlas).hexdigest(),bytes=len(atlas),deflateBytes=len(zlib.compress(atlas,9)))
    mac=validate_set(PHASES,e,lambda p,m:check(p,m,edition))
    ipad=validate_set(TABLET,e/"Tablet",screen_report)
    ip=e/"Tablet"
    canal=ip/ipad["canal"]["label"]/"Screens"
    resume=ip/ipad["resume"]["label"]/"Screens"
    portrait=e/mac["portrait"]["label"]
    run("xcrun","swift",TESTS/"Tablet/PortraitPixels.swift",portrait/"water-fin.png",portrait/"repeat-win.png",
        canal/"15-body.png",canal/"05-repeat.png")
    run("xcrun","swift",TESTS/"Tablet/ConfirmedEntry.swift",resume/"06-input.png",resume/"07-entry.png",resume/"08-model-unavailable.png")
    films={name:verify_video(e/(name+".mp4"),name) for name in ("Journey","Tutor","Highlands","Whale")}
    copy=json.loads((e/"portable/summary.json").read_text())
    need(copy["revision"]==revision and hashlib.sha256((d/"WorldTree-macOS.zip").read_bytes()).hexdigest()==copy["archiveSHA256"],"Archived app")
    from payload_check import inspect as packed_content
    packed=packed_content(d)
    need(packed["book"]==payload["sha256"],"Compiled book mismatch")
    report=dict(edition=edition,revision=revision,syllabus=payload,packed=packed,mac=mac,simulator=ipad,
             physicalIPad="Deferred by owner. No device run.",portable=copy,films=films)
    target=e/"verification.json"
    if args.save:
        with target.open("x") as out:json.dump(report,out,indent=2,ensure_ascii=False)
    else:
        need(report==json.loads(target.read_text()),"Re-run differs from report")
    print("Verified",len(mac),"Mac runs,",len(ipad),"simulator runs and",len(films),"continuous captures")
    print(target)


if __name__=="__main__":main()
