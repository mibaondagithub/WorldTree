"""Assemble a private player guide from accepted beta runs. No network, no raw logs."""
from __future__ import annotations
import argparse
import ast
import hashlib
from html import escape
import json
from pathlib import Path
import re
import subprocess
import zipfile

from atlas_proof import ROOT, PHASES, TABLET, need, verify_build
from letter_tours import read_letters

TRACKS=("Meadow","Canal","Duel","Canopy","CanopyRain","Clockwork","GlassSky","GoldField","NightFair","MoonPoem")
NAMES=(("초원","草原"),("수로","水路"),("대결","決闘"),("세계수","世界樹"),
       ("자연과학","自然科学"),("공학·기술","工学・技術"),("의학·보건","医学・保健学"),
       ("농학·수의학","農学・獣医学"),("사회과학","社会科学"),("인문학·예술","人文学・芸術"))
MOVIES=(("Highlands","philosophy","07-plain","철학의 산길","哲学の山道"),
        ("Whale","wind","03-whale","구름고래의 시련","雲鯨の試練"),
        ("Journey","film","02-plain","바람의 골짜기","風の谷"),
        ("Tutor","live","19-advice","수호령에게 묻기","精霊に聞く"))

def read_json(p):return json.loads(p.read_bytes())

def sha(p):
    with p.open("rb") as f:
        h=hashlib.sha256()
        for block in iter(lambda:f.read(512*1024),b""):h.update(block)
        return h.hexdigest()

def extract():
    """Read the printed handbook's metadata without a PDF or font dependency."""
    src=(ROOT/"Tools/publish_trails.py").read_text()
    names=ast.literal_eval("("+re.search(r"KOREAN=\((.*?)\)\.split",src,re.S)[1]+")").split("|")
    pdfs=[(ast.literal_eval(re.search("^"+key+r"=(.+)$",src,re.M)[1]))
          for key in ("SHORT","CATALOG","BOOKLET")]
    guide=(ROOT/"Tools/player_guide.py").read_text()
    pdfs.append(ast.literal_eval(re.search(r"^NAME=(.+)$",guide,re.M)[1]))
    return names,pdfs

def valley_quizzes(source,book):
    """Keep the 12 introductory items in the order and wording used in the game."""
    units=[
        dict(topic=key,ko=ko,ja=ja,page=page,quiz=[])
        for key,ko,ja,page in (("time.seconds","분과 초","分と秒",4),
                               ("length.meters","길이의 단위","長さの単位",4),
                               ("speed.average","평균 속력","平均の速さ",5),
                               ("motion.distance","거리와 시간","道のりと時間",5))]
    by_topic={u["topic"]:u for u in units}
    blocks=re.findall(r'\bMake\((".*?")\),',source,re.S)
    answers=re.findall(r'\{ "([ulvd]\d+)", \("([^"]*)", "([^"]*)"\) \}',source)
    keys={k:(value,solution) for k,value,solution in answers}
    need(len(blocks)==len(answers)==len(keys)==12,"Prologue count")
    order=[]
    for i,block in enumerate(blocks):
        pid,region,topic,prompt,hint,*choices=re.findall(r'"([^"]*)"',block)
        need(pid in keys and topic in by_topic and region in ("math","physics"),"Prologue key")
        right,solution=keys[pid]
        need(len(choices)==len(set(choices)) and len(choices) in (2,4) and right in choices
             and prompt and hint and solution and 4+i//6==by_topic[topic]["page"],"Prologue item "+pid)
        entry=dict(id=pid,prompt=prompt,hint=hint,choices=choices,key=choices.index(right),answer=solution)
        by_topic[topic]["quiz"].append(entry)
        order.append(pid)
    need(order==[q["id"] for u in units for q in u["quiz"]]
         and [len(u["quiz"]) for u in units]==[3,3,4,2],"Prologue order")
    ids=order+[q["id"] for f in book["fields"] for l in f["lessons"] for q in l["quiz"]]
    need(len(ids)==len(set(ids))==1020,"Question IDs must be unique within the whole book")
    return units


def chapters(file):
    out=subprocess.check_output(["ffprobe","-v","error","-show_entries",
        "chapter=start_time:chapter_tags=title","-of","json",file])
    return [[round(float(c["start_time"]),2),c["tags"]["title"]] for c in json.loads(out)["chapters"]]

SUBJECTS={
    "1.2":"전산학 컴퓨터공학 이론전산학","1.3":"물리학","1.5":"지구과학 환경과학 기후과학",
    "1.6":"생물학 생명과학 생태학","1.7":"천문학 관측천문학","2.2":"전기공학 전자공학 전기전자 신호처리",
    "2.4":"화공","2.5":"재료과학 신소재공학","2.6":"의용공학 생체공학 의료영상","2.10":"나노공학",
    "3.3":"보건학 공중보건학","3.4":"의료윤리","4.1":"농업 임업 산림학 어업","4.2":"축산학 낙농학",
    "5.1":"심리학 인지심리학","5.2":"경제학 경영학 미시경제학","5.5":"법률",
    "5.7":"사회지리학 경제지리학","5.8":"언론학 미디어학 매체학","5.9":"문화인류학",
    "6.1":"역사학 고고학 사학","6.2":"언어학 문학 일본어학","6.3":"윤리학 종교학",
    "6.4":"예술학 음악 미술","6.5":"디지털인문학 문헌학"
}


def guide_titles(book,rows,*,local_only=True):
    """Bind Korean search aids only when the corresponding Japanese heading still matches."""
    fields=book["fields"]
    need(len(fields)==42 and len(rows)==336,"Expected 42 fields with eight labels each")
    for i,f in enumerate(fields):
        need(len(f["lessons"])==8,"Study height "+f["code"])
        for h,l in enumerate(f["lessons"]):
            key,japanese,korean,tags=rows[i*8+h]
            need(key==f["code"]+"/"+str(h) and japanese==l["title"],"Outdated label "+key)
            need(isinstance(korean,str) and korean==korean.strip() and re.search("[가-힣]",korean)
                 and isinstance(tags,str),"Korean label "+key)
            l.update(ko=korean,tags=tags+" "+SUBJECTS.get(f["code"],""),page=7+i*9+h)
        # Readings open the companion's local field overview. Only the PDF
        # offers a separate user-initiated link to the outside paper.
        if local_only:
            f["reading"]={k:f["reading"][k] for k in ("credit","why")}


def discussion(book,names,lines):
    """Keep the discussion handout, external reading and original chapter in sync."""
    rows=[s.split(" | ") for s in lines if re.match(r"^\| \d+\.\d+ ",s)]
    need(len(names)==len(rows)==len(book["fields"])==42,"Expected a question per field")
    used=set()
    for f,ko,(left,link,question,source) in zip(book["fields"],names,rows):
        key=f["code"]
        unit=f["lessons"][7]
        need(left=="| "+key+" "+ko,"Field and heading "+key)
        need(link.startswith("["+unit["ko"]+" · "+str(unit["page"])+"쪽](")
             and link.endswith("#page="+str(unit["page"])+")"),"Frontier page "+key)
        ref=f["reading"]
        need(source=="["+ref["credit"]+"]("+ref["url"]+") |","Reading mismatch "+key)
        need(question.endswith("?") and question not in used and len(question)>15,"Question "+key)
        used.add(question)
        ref["prompt"]=question
        # Never include an external link in the player-facing HTML.
        del ref["url"]


def lessons(rev,edition,heights,view):
    """Both guides use the same questions, translations, tours and observed camera heights."""
    source=ROOT/"Assets/Resources/Canopy.json"
    book=read_json(source)
    guide_titles(book,read_json(ROOT/"docs/beta/titles_02.json"),local_only=False)
    checksum=sha(source)
    need(len(heights)==42 and all(level in (0,7) for level in heights),"Photo levels")
    names,pdfs=extract()
    need(len(names)==len(book["fields"])==42,"Names")
    discussion(book,names,(ROOT/"docs/beta/RESEARCH_02.md").read_text().splitlines())
    for i,(name,field) in enumerate(zip(names,book["fields"])):
        field["ko"]=name
        field["routeView"]=view(i)
        field["viewHeight"]=heights[i]
        for lesson in field["lessons"]:
            need(len(lesson["quiz"])==3,"Incomplete quiz")
    lines=(ROOT/"Assets/Core/Beta.cs").read_text()
    title=re.search(r'const string Title\s*=\s*"([^"]+)"',lines)[1]
    choices=read_json(ROOT/"docs/beta/tours_02.json")
    need(len(choices)==8,"Eight starting points")
    for h,r in enumerate(choices):
        f=book["fields"][r["seq"]//8]
        unit=f["lessons"][h]
        other=book["fields"][unit["destination"]]
        need(r["seq"]%8==h and (r["code"],r["src"],r["p"])==(f["code"],unit["title"],unit["page"]),"Start location")
        goal=other["lessons"][h]
        need((r["dest"],r["goal"],r["other"])==(other["code"],goal["title"],goal["page"]),"Destination")
    valley=valley_quizzes((ROOT/"Assets/Battle/Trials.cs").read_text(),book)
    return dict(title=title,book=book,valley=valley,routes=choices,revision=rev[:8],edition=edition),pdfs,checksum


def render(data):
    template=(ROOT/"Tools/atlas.html").read_text()
    full=r"<!--FULL-->(.*?)<!--/FULL-->"
    play=r"<!--ACTIVITY-->(.*?)<!--/ACTIVITY-->"
    start=r"<!--JOURNEYS-->(.*?)<!--/JOURNEYS-->"
    need([len(re.findall(k,template,re.S)) for k in (full,play,start)] == [8,4,1],"Guide sections changed")
    local=bool(data.get("workbook"))
    guided=bool(data.get("journeys"))
    need(local or not guided,"Use journeys only in a local workbook")
    template=re.sub(start,r"\1" if guided else "",template,flags=re.S)
    if local:
        template=re.sub(full,"",template,flags=re.S)
        template=template.replace("img-src 'self' file:; media-src 'self' file:;","img-src data:; media-src 'none';")
        template=template.replace("03　 /　 ATLAS","02　 /　 ATLAS").replace("04　 /　 GALLERY","03　 /　 GALLERY")
        badge=("여행 학습장","旅の練習帳") if guided else ("오프라인 문제집","練習帳")
        template=template.replace("전 분야판</span>",badge[0]+"</span>").replace("全分野版</span>",badge[1]+"</span>")
        need("Study/" not in template.split("<script")[0] and 'href="#show"' not in template,"External dependency")
    else:
        template=re.sub(full,r"\1",template,flags=re.S)
    template=re.sub(play,r"\1" if guided or not local else "",template,flags=re.S)
    if guided or not local:
        # Keep the first standalone workbook byte-for-byte independent of this route.
        tours=read_letters((ROOT/"Assets/Canopy/Tale.cs").read_text())
        script=(ROOT/"Tools/letter_tours.js").read_text()
        need(template.count("@@LETTERS@@")==1 and "</script" not in script.lower(),"Letter routes")
        template=template.replace("@@LETTERS@@",script)
        activity=(ROOT/"Tools/council.html").read_text()
        parts=re.fullmatch(r"<style>(.*?)</style>\s*(.*?)\s*<script>(.*?)</script>\s*",activity,re.S)
        need(parts and activity.count("<script>")==activity.count("</script>")==1,"Council parts")
        for key,content in zip(("CSS","BODY","JS"),parts.groups()):
            token="@@COUNCIL_"+key+"@@"
            need(template.count(token)==1,"Council "+key)
            template=template.replace(token,content.strip())
        data=dict(data,letters=tours)
        if not local:
            data["handbook"]="Study/3.pdf"
    encoded=json.dumps(data,ensure_ascii=False,separators=(",",":")).replace("<",r"\u003c")
    pathfinder=(ROOT/"Tools/itinerary.js").read_text()
    need(template.count("@@ROUTER@@")==1 and "</script" not in pathfinder.lower(),"Route planner")
    repeat=data.get("repeat")
    extra=""
    if repeat:
        delay=round(repeat["latencyMs"]/1000,1)
        extra=(f'<p><a id="repeat" class="navlink" href="TutorAfterRestart.mp4" target="_blank" rel="noopener">'
               f'<span data-lang="ko">재부팅 후 수호령 응답 {delay}초　↗</span>'
               f'<span data-lang="ja">再起動後の精霊の応答 {delay} 秒　↗</span></a></p>')
    template=template.replace("@@REPLAY@@",extra)
    html=template.replace("@@TITLE@@",escape(data["title"])).replace("@@ROUTER@@",pathfinder).replace("@@DATA@@",encoded)
    need("@@COUNCIL" not in html and "@@LETTERS@@" not in html and "@@DATA@@" not in html and "file:///" not in html and "/Users/" not in html,"Private link")
    return html


def prepare(d,rev,edition):
    e=d/"Evidence"
    info=read_json(e/"verification.json")
    need(rev==info["revision"] and edition==info["edition"],"Mixed album and build")
    need(set(info["mac"])==set(PHASES) and set(info["simulator"])==set(TABLET),"Partial album")
    orientation=read_json(d/"Introduction.json")
    need(orientation["metadata"]["revision"]==rev and orientation["seconds"]==90
         and orientation["sha256"]==sha(d/"Introduction.mp4"),"Introduction and game differ")
    from touch_guide import make as check_touch, NAME as touch
    check_touch(d,rev,edition,d/touch,True)
    external={"Introduction.mp4":d/"Introduction.mp4",touch:d/touch}
    files={"verification.json"}
    def media(key,filename):
        entry=info["mac"][key]["label"]
        need(re.fullmatch(key+r"(?:-r\d+)?",entry) and re.fullmatch(r"[a-zA-Z0-9-]+",filename),"Unsafe name")
        path=f"{entry}/{filename}.png"
        files.add(path)
        return path
    data,pdfs,checksum=lessons(rev,edition,info["mac"]["trek"]["viewHeights"],lambda i:media("trek",f"peak-{i:02}"))
    need(checksum==info["syllabus"]["sha256"],"Book mismatch")
    for i,name in enumerate(pdfs):
        need(name==Path(name).name and name.endswith(".pdf"),"Unexpected edition")
        # The guide includes actual responses and screens from this build.
        home=d if i==3 else d.parent/("Study-"+edition+"-"+checksum[:7])
        external[f"Study/{i+1}.pdf"]=home/name
    for key in TRACKS:external[f"Music/{key}.wav"]=ROOT/"Assets/Resources/Music"/(key+".wav")
    films=[]
    for key,mode,still,ko,ja in MOVIES:
        path=key+".mp4"
        files.add(path)
        points=chapters(e/path)
        need(len(points)==info["films"][key]["chapters"],"Chapter mismatch")
        films.append(dict(file=path,poster=media(mode,still),ko=ko,ja=ja,points=points,**info["films"][key]))
    ledger=info["mac"]
    response=next(r for r in ledger["spirit"]["guardian"] if r["mode"]=="live")
    m=ledger["spirit"]["guardian"].index(response)
    data.update(
        tracks=[(k,*n) for k,n in zip(TRACKS,NAMES)],films=films,
        hero=media("philosophy","07-plain"),cover=media("film","00-title"),
        live=ledger["live"]["hint"]["milliseconds"],answered=sum(
          r["mode"]=="live" for r in ledger["spirit"]["guardian"]),
        links=info["syllabus"]["crossings"],modes=len(ledger),touch=len(info["simulator"]),
        map=media("philosophy","10a-stars"),festival=media("stories","89-festival"),
        gallery=[media(a,b) for a,b in [
            ("film","02-plain"),("film","05-canal"),("philosophy","10a-stars"),
            ("philosophy","03-workshop"),("live","16-defeat"),("live","17-notes"),
            ("film","19-advice"),("live","19-advice"),("spirit",f"1{m}-live"),
            ("film","25-warp"),("film","26-shortcut"),("film","27-transfer"),
            ("film","30-twins"),("landmarks","shape-6"),("stories","89-festival")]])
    for i in (0,8,19,24,29,39):data.setdefault("views",[]).append(media("landmarks",f"field-{i:02}-plain"))
    # An extra session after the power interruption. Keep it distinct from
    # the continuous recording used for the original presentation cut.
    replay=e/"TutorAfterRestart.mp4"
    if replay.exists():
        from atlas_proof import check as verify_run, verify_video
        folder=e/"live-fresh-3"
        need(replay.resolve()==replay and folder.resolve()==folder,"Supplement path")
        attempt=verify_run(folder,"live",edition)
        movie=verify_video(replay,"TutorAfterRestart")
        need(attempt["hint"]["mode"]=="live" and movie["width"]==attempt["width"]
             and movie["height"]==attempt["height"]+52
             and abs(movie["seconds"]-attempt["duration"])<2,"Different supplementary recording")
        data["repeat"]=dict(latencyMs=attempt["hint"]["milliseconds"],**movie)
        files.add(replay.name)
    html=render(data)
    for target in files:
        file=e/target
        need(file.is_file() and file.resolve()==file and file.stat().st_size>64,target)
    for key,file in external.items():
        need(file.is_file() and file.resolve()==file and file.stat().st_size>1024,key)
    return html,external,sorted(files|set(external)|{"index.html"})

def make(d,html,external,files,check=False):
    e=d/"Evidence"
    index=e/"index.html"
    bundle=d/"index-presentation.zip"
    if not check:
        need(not index.exists() and not bundle.exists(),"Use --check on a finished album")
    for key,src in external.items():
        target=e/key
        if not check and not target.exists():
            target.parent.mkdir(parents=True,exist_ok=True)
            need(target.parent.resolve()==target.parent,"Unsafe folder")
            subprocess.run(["/bin/cp","-c","-n",src,target],check=True)
        need(target.resolve()==target and sha(target)==sha(src),"Asset mismatch "+key)
    if not check:
        with index.open("x",encoding="utf-8") as h:h.write(html)
        with zipfile.ZipFile(bundle,"x",compression=zipfile.ZIP_STORED) as z:
            for key in files:
                z.write(e/key,"WorldTree/"+key,compress_type=zipfile.ZIP_DEFLATED if key.endswith((".html",".json")) else zipfile.ZIP_STORED)
    need(index.read_text()==html,"Stale index")
    with zipfile.ZipFile(bundle) as z:
        need(z.namelist()==["WorldTree/"+k for k in files],"Archive file list")
        for key in files:
            with z.open("WorldTree/"+key) as src:
                digest=hashlib.sha256()
                for chunk in iter(lambda:src.read(1024*512),b""):digest.update(chunk)
            need(digest.hexdigest()==sha(e/key),key)
    print(index)
    print("Archive",len(files),"entries",bundle.stat().st_size,"bytes",sha(bundle))

if __name__=="__main__":
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument("id")
    ap.add_argument("--check",action="store_true")
    ns=ap.parse_args()
    d,rev,edition=verify_build(ns.id)
    make(d,*prepare(d,rev,edition),ns.check)
