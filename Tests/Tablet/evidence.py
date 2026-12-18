"""Bind XCUITest attachments to an isolated Simulator run. No device identifiers are copied."""
from pathlib import Path
import json, os, re, shutil, sys

def require(ok, message):
    if not ok:
        raise ValueError(message)

def extract(job, sandbox, test):
    root=job/"export"
    log=(job/"test.log").read_text()
    require(re.search(r"\*\* TEST (EXECUTE )?SUCCEEDED \*\*",log),"XCTest did not finish")
    info=json.loads((root/"manifest.json").read_text())
    out=job/"Screens"
    out.mkdir(exist_ok=True)
    names=set()
    for run in info:
        for a in run.get("attachments",[]):
            name=a["suggestedHumanReadableName"].split("_",1)[0]
            if not re.fullmatch(r"[0-9]{2}-[a-z-]+",name):
                continue
            p=(root/a["exportedFileName"]).resolve(strict=True)
            require(p.parent==root.resolve() and p.suffix==".png","Unexpected attachment")
            require(p.stat().st_size>30000 and name not in names,"Small or duplicate attachment")
            dest=out/(name+".png")
            if not dest.exists():
                try: os.link(p,dest)
                except OSError: shutil.copyfile(p,dest)
            else: require(dest.read_bytes()==p.read_bytes(),"Different run already attached")
            names.add(name)
    if test.startswith("group"):
        from fields import itinerary
        expected=4*len(itinerary(test))
        for jury in range(expected):
            label=("exhibit","source","experiment","taught")[jury%4]
            require(("%02d-%s"%(jury+1,label)) in names,"Missing touch evidence "+label)
    else:
        expected={"sky":14,"search":16,"canopy":24,"launch":10,"journey":31,"resume":9,"canal":16,"inquiry":15}[test]
    require(sorted(n[:2] for n in names)==["%02d"%n for n in range(1,expected+1)],"Incomplete screenshot set")
    print(len(names),"screens")
    traces=sorted((sandbox/"Documents").glob("ui-*.txt"),key=lambda p:p.stat().st_birthtime)
    count=2 if test in ("launch","journey","canopy","inquiry") else 1
    traces=[p for p in traces if job.stat().st_birthtime - 1 <= p.stat().st_birthtime <= (job/"test.log").stat().st_mtime + 1]
    require(len(traces)==count,"One trace file per process expected")
    for n,t in enumerate(traces):
        dst=out/("states%d.txt"%(n+1))
        if not dst.exists(): shutil.copyfile(t,dst)
        else: require(dst.read_bytes()==t.read_bytes(),"Different trace already attached")
    return out

def read(path):
    states=[]
    for line in path.read_text().splitlines():
        t,view,res,*fields=line.split()
        page,near,progress,touch=view.split("/")
        data=dict(item.split("=") for item in fields)
        states.append(dict(time=float(t),page=page,near=near,p=int(progress),touch=touch,res=res,**data))
    require(len(states)>2,"Empty simulator trace")
    if "states1" in path.name:
        require(any(r["touch"]=="True" for r in states),"No real touch events reached the simulator")
    return states

def pages(states):
    path=[]
    for r in states:
        if not path or r["page"]!=path[-1]:
            path.append(r["page"])
    return path

def verify(out, test):
    a=read(out/"states1.txt")
    b=read(out/"states2.txt") if (out/"states2.txt").is_file() else []
    print(" -> ".join(pages(a)))
    print(" -> ".join(pages(b)))
    if test.startswith("group"):
        from fields import verify_group
        require(not b,'Single process for each branch')
        verify_group(a,test,require)
    elif test=="inquiry":
        require(pages(a)==["Title","Field","Inquiry","Field"] and pages(b)==["Title"],"Enter, return and restart")
        stages=[r for r in a if r["page"]=="Inquiry"]
        steps=[]
        for r in stages:
            if not steps or r["inquiry"]!=steps[-1]:steps.append(r["inquiry"])
        require(steps==["Hub","Observe","Query","Results","Lab","Teach"],"Continuous inquiry "+str(steps))
        require(all(r["code"]=="1.3" and r["experimentAI"]=="False" for r in stages),"Manual wheel")
        require(any(r['inquiry']=='Observe' and r["studied"]=="True" for r in stages),"Registered")
        require(any(r["inquiry"]=="Lab" and r["measured"]==r["opened"]=="True" for r in stages),"Compared")
        require(any(r["inquiry"]=="Teach" and r["retry"]=="True" and r["completed"]=="False" for r in stages),"Independent retry")
        require(stages[-1]["completed"]=="True","Teaching completed")
        first=next(r for r in a if r["page"]=="Field")
        require(all(first[k]==a[-1][k] for k in ["p","z","yaw","region","notes","stage","gate","solved"]),"No progression on return")
        require(any(r["page"]=="Title" and r['playing']=="True" and r["score"]=="0" for r in a),"Home music")
        require(any(r["playing"]==r["playlist"]=="True" and 1<=int(r["score"])<=6 for r in stages),"Gameplay playlist")
        require(b[-1]["score"]=="0" and b[-1]["solved"]=="0","Fresh session")
    elif test=="launch":
        require(pages(a)==["Title","Field","Battle","Defeat"],"Launch and loss")
        require(pages(b)==["Title","Field","Map","Field","Pause"],"Rotate and relaunch")
    elif test=="sky":
        require(pages(a)=="Title Courses Arrival Field Sky Courses Sky Courses Sky Field Courses".split(),"Two sky runs and two quiz sections")
        require(any(r["page"]=="Sky" and r["wind"]=="Running" and 1<=int(r["score"])<=6 and r["playlist"]==r["playing"]=="True" for r in a),"Gameplay music during flight")
        for part in range(2):
            require(any(r["page"]=="Sky" and int(r["leg"])==part and r["wind"]=="Clear" and
                        int(r["gates"])>=3 and int(r["rights"])==0 for r in a),"Clear gates before assessment")
        require(any(r["desk"]=="Trial" and r["bells"]=="1" and r["pass"]=="1" and
                    r["rights"]=="4" and r["pending"]=="1" for r in a),"Complete with one error")
        require(a[-1]["leaf"]=="319" and a[-1]["bells"]=="1" and a[-1]["desk"]=="History","Return with one bell")
    elif test=="search":
        require(pages(a)==["Title","Courses","Tutor","Courses","Arrival","Field","Map","Field"],"Index, spirit, walk and map")
        def has(**cols):
            return any(all(r[k]==str(v) for k,v in cols.items()) for r in a)
        require(has(desk="Index",page="Courses") and has(desk="Lesson",pick=233),"Search result for economics")
        require(has(desk="Index",pick=233),"Return to prior search")
        require(has(desk="Premise",pick=233,rights=0),"Premise before answer")
        require(has(desk="Feedback",pick=233,pending=1,rights=0),"Economics defeat")
        require(has(page="Tutor",leafMode="saved",pending=1),"Separate stored clue")
        require(has(desk="Feedback",rights=1,pending=0),"Correct after saved clue")
        require(has(page="Field",leaf=233,high=True,rights=1),"Depart from economics")
        require(has(page="Field",leaf=241,high=True,rights=1,cross=0),"Neighbour by bridge, without warp")
        require(has(page="Map",leaf=241,rights=1),"Zoom out at the same site")
        require(a[-1]["leaf"]=="241" and a[-1]["cross"]=="0" and a[-1]["zoom"]=="0.00","Walk preserved after map")
    elif test=="canopy":
        path="Title Courses Arrival Field Map Field Courses Field Courses Arrival Field Arrival Field Courses"
        require(pages(a)==path.split(),"Full course page order")
        require(pages(b)==["Title","Arrival","Field","Courses"],"Resume from cold start")
        def matches(records, **labels):
            return any(all(row[k]==str(v) for k,v in labels.items()) for row in records)
        require(matches(a,desk="Source",pick=319),"Philosophy research reading")
        require(matches(a,page="Arrival",leaf=319,rights=0,high=True),"First arrival at philosophy")
        require(matches(a,page="Field",leaf=319,high=True,rights=0),"Departed at philosophy research height")
        orbit=[float(r["mapYaw"]) for r in a if r["lamps"]=="True"]
        require(orbit and max(orbit)-min(orbit)>10,"Rotated 3D canopy")
        require(matches(a,desk="Feedback",rights=0,pending=1),"Incorrect answer")
        require(matches(a,desk="Notes",pending=1),"Wrong note")
        require(matches(a,desk="Duel",hint=True,pending=1),"Saved clue requested")
        require(matches(a,desk="Feedback",rights=1,pending=0),"Retry cleared mistake")
        require(matches(a,desk="Award",crest=32),"Humanities crest")
        book=json.loads((Path(__file__).resolve().parents[2]/"Assets/Resources/Canopy.json").read_text())
        target=book["fields"][39]["lessons"][7]["destination"]*8+7
        require(matches(a,page="Arrival",high=True,leaf=target,cross=1,rights=1),"Arrival image for transfer")
        require(matches(a,page="Field",high=True,leaf=target,cross=1,rights=1),"Travelled from 6.3")
        require(matches(a,page="Arrival",high=True,leaf=319,cross=1,rights=1),"Return transfer to 6.3")
        require(matches(a,page="Field",high=True,leaf=319,cross=1,rights=1),"Back at philosophy after transfer")
        require(matches(a,desk="Trial",leaf=319,rights=5,**{"pass":1}),"Five-question exam")
        expected={"rights":5,"pass":1,"cross":1,"pending":0,"crest":32,"leaf":319,"saved":True}
        require(matches(a,page="Courses",desk="History",**expected),"Saved progress")
        require(matches(b,page="Title",saved=True,rights=0),"Bookmark on clean title")
        require(matches(b,page="Arrival",**expected),"Bookmark destination before input")
        require(matches(b,page="Field",touch=True,**expected),"Resume with real simulator touch")
        require(matches(b,page="Courses",desk="History",**expected),"Restored progress")
    elif test=="resume":
        require(pages(a)==["Title","Field","Pause","Field","Battle","Defeat","Tutor","Battle"],"Return from Home and retry")
        require(any(r["hints"]=="saved" for r in a),"Model unavailable fallback")
    elif test=="canal":
        require(pages(a)=="Title Field Battle Victory Molt Field Battle Victory Field Map Field Status Field".split(),"Route from the canal")
        start=next(r for r in a if r["page"]=="Field")
        require(start["region"]=="physics" and abs(float(start["z"])-48)<.1,"Canal selected")
        require(all(r["gate"]=="False" for r in a),"Carp cannot unlock the meadow shortcut")
        after=a[next(i for i,r in enumerate(a) if r["page"]=="Molt"):]
        require(all(r["stage"]=="1" and r["solved"]=="1" for r in after),"No duplicate stage or lesson")
        require(any(r["region"]=="math" and float(r["z"])<0 for r in after),"Walked to starting meadow")
        require(any(r["region"]=="physics" and r["roundtrip"]=="True" for r in after),"Walked back to wheel")
        i=next(i for i,r in enumerate(a) if r["page"]=="Map")
        j=next(i2 for i2 in range(i,len(a)) if a[i2]["page"]=="Field")
        require(max(float(r["zoom"]) for r in a[i:j])==1 and abs(float(a[i-1]["yaw"]))>12,"Camera drag and map")
        require(all(a[i-1][key]==a[j][key] for key in ("region","z","yaw","p","gate","roundtrip","solved","stage")),"Changed after map")
        print("Canal return",a[j]["z"],"yaw",a[j]["yaw"],"progress",a[j]["p"])
    elif test=="journey":
        path="Title Field Pause Field Map Field Pause Field Battle Defeat Notes Tutor Battle Victory Molt Field Map Field Battle Victory Molt Field Status Compare Status Field Book Battle Victory Battle Victory Battle Victory Battle Victory Molt Battle Defeat Results Field Quest Postcard Field Map Field Pause Confirm Title Field"
        require(pages(a)==path.split(),"Unexpected page order")
        require(pages(b)==["Title"],"Cold start")
        before=next(i for i,r in enumerate(a) if r["page"]=="Battle")
        first=a[:before]
        require(any(float(r["z"])>=77 and r["region"]=="physics" for r in first),"Walk to ridge")
        require(any(r["roundtrip"]=="True" and r["region"]=="math" for r in first),"Walk back")
        require(all(r["gate"]=="False" for r in first),"Warp during walk")
        require(any(r["page"]=="Defeat" and r["notes"]=="True" and float(r["z"])==-5 for r in a),"Loss and note")
        require(any(r["page"]=="Tutor" and r["hints"]=="saved" for r in a),"Saved hint")
        require(any(r["page"]=="Map" and r["gate"]=="True" and r["stage"]=="1" and abs(float(r["z"])-48)<.1 and float(r["zoom"])==1 for r in a),"Warp and map")
        require(any(r["page"]=="Compare" and r["stage"]=="2" for r in a),"Form comparison")
        require(any(r["page"]=="Results" and r["exam"]=="True" and r["roundtrip"]=="True" for r in a),"Exam")
        require(any(r["page"]=="Postcard" and r["stage"]=="3" and r["solved"]=="4" and r["exam"]=="True" for r in a),"Postcard")
        require(all(r["stage"]=="0" and r["solved"]=="0" and r["gate"]=="False" and r["notes"]=="False" for r in [a[-1],b[-1]]),"Restart")
        require(any(r["page"]=="Title" and r["score"]=="0" for r in a),"Home music")
        for p in ("Field","Map","Battle","Defeat","Tutor"):
            require(any(r["page"]==p and 1<=int(r["score"])<=6 and r["playlist"]==r["playing"]=="True" for r in a),"Playing music in "+p)
    else:
        raise ValueError("Unknown simulator scenario")
    print("PASS",test,"observed",a[0]["res"],"over",a[-1]["time"],"s")
    print("Simulator only. The screenshots also require visual review.")

if __name__=="__main__":
    job=Path(sys.argv[1]).resolve()
    test=sys.argv[2]
    out=job/"Screens"
    if not (out/'states1.txt').is_file():
        out=extract(job,Path(sys.argv[3]).resolve(),test)
    verify(out,test)
