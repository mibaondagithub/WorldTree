"""Build a local-only index from the game recordings and anonymized Simulator captures.
Only synthetic cases are shown. Keep player logs and raw device output private.
"""
import argparse
import csv
import json
import statistics
from pathlib import Path
import re
import subprocess
import sys
import zipfile

if __package__:
    from .performance import analyze
    from .cadence import compare
else:
    from performance import analyze
    from cadence import compare

ROOT=Path(__file__).resolve().parents[1]

def need(value,message):
    if not value:
        raise ValueError(message)

def test(args):
    subprocess.run([sys.executable, "-B", *map(str,args)], cwd=ROOT,check=True)

def chapters(file):
    raw=subprocess.check_output(["ffprobe","-v","error","-show_chapters","-of","json",str(file)])
    return {c["tags"]["title"]:round(float(c["start_time"]),3) for c in json.loads(raw)["chapters"]}

def album(e,out,payload,verify=False):
    # Keep a closed allowlist. No file discovered by traversing builds, logs
    # or a device container should ever enter the presentation.
    sources={"Badge.png","Journey.mp4","Tutor.mp4","film/00-title.png"}
    sources.update(payload["tablet"])
    for card in payload["cards"]:
        sources.update(card["images"])
    archive=out.parent.parent/(out.stem+"-presentation.zip")
    files={"Beta/index.html":out}
    for name in sorted(sources):
        src=e/name
        need(re.fullmatch(r"[A-Za-z0-9_/-]+\.png",name) or name in {"Journey.mp4","Tutor.mp4"},
             "Unexpected media name")
        need(src.resolve()==src and src.is_file() and e in src.parents and src.relative_to(e).as_posix()==name,
             "Invalid media path "+name)
        files["Beta/"+name]=src
    need(out.resolve()==out and out.is_file() and out.parent==e,"Invalid review page")
    need(archive.resolve()==archive,"Archive cannot be a link")
    if not verify:
        with zipfile.ZipFile(archive,"x",compression=zipfile.ZIP_STORED) as z:
            for name,src in files.items():
                z.write(src,name)
    with zipfile.ZipFile(archive,"r") as z:
        need(len(z.infolist())==len(files) and set(z.namelist())==set(files),"Wrong entries in presentation")
        for name,src in files.items():
            info=z.getinfo(name)
            need(info.file_size==src.stat().st_size and info.compress_type==zipfile.ZIP_STORED,"Wrong media size or encoding")
            with z.open(info) as copy, src.open("rb") as original:
                while chunk:=original.read(1<<20):
                    need(copy.read(len(chunk))==chunk,"Presentation media changed "+name)
                need(not copy.read(1),"Presentation contains trailing media data")
        print(archive.name,len(files),"files checked against source bytes")

def per_second(trace, perf):
    counts=[0]*600
    longest=[0.0]*600
    views=[""]*600
    crossing={}
    with (trace/"frames.csv").open(encoding="utf-8", newline="") as f:
        for row in csv.DictReader(f):
            end=float(row["seconds"])
            ms=float(row["ms"])
            second=int(end)
            # Counts and durations use the end of a frame. A frame that ends
            # in the following bin can explain a low count one bin earlier.
            if ms>100:
                for i in range(max(0,int(end-ms*.001)),min(second,600)):
                    crossing[i]=max(round(ms,2),crossing.get(i,0))
            if 0<=second<600:
                counts[second]+=1
                if ms>longest[second]:
                    longest[second]=ms
                    views[second]=row["page"]
    need(min(counts)==perf["lowestCompleteSecondFPS"] and sum(counts)==perf["count"],"Frame count mismatch")
    need(round(max(longest),3)==perf["maxMs"],"Wrong maximum frame time")
    return dict(count=counts,ms=[round(x,2) for x in longest],page=views,cross=crossing,
                fps=perf["fpsMean"],low=perf["lowestCompleteSecondFPS"],below=sum(n<30 for n in counts),
                over=perf["over100ms"],p99=perf["p99Ms"],peak=perf["maxMs"])

def measurements(e):
    runs=[]
    for name in ("endurance","cadence"):
        trace=e/name
        if name=="cadence":
            if not trace.exists():
                continue
            test(["Tests/QA/proof.py",trace,"--case","endurance"])
            need(compare(trace)==json.loads((trace/"timer-summary.json").read_text()),"Different second timer")
        m=analyze(trace)
        need(m==json.loads((trace/"metrics.json").read_text()),"Inconsistent performance summary")
        need(m["networkDenied"] and m["resolution"]=="1120x840","Performance conditions")
        runs.append(per_second(trace,m["first600"]))
    return runs

def tutor_images(e,latency):
    # The failed attempt is optional when rebuilding. The injected timeout
    # must always be separate from the observed elapsed times.
    log=(e/"interrupt/play.log").read_text()
    fresh=int(re.search(r"request=ask-4 mode=live [^\n]*?ms=(\d+)",log)[1])
    shots=[
        ("live/19-advice",f"기기 내 모델 응답 · {latency:,} ms",f"端末内モデルの応答 · {latency:,} ms"),
        ("live/18-typed","오답과 직접 작성한 시험 문구","誤答と自動入力したテスト文"),
        ("film/19-advice","저장 힌트를 선택한 여행","保存済みヒントを選んだ旅")]
    failed=e/"live-timeout"
    if failed.exists():
        text=(failed/"play.log").read_text()
        timeout=int(re.search(r"request=ask-1 mode=saved [^\n]*?ms=(\d+)",text)[1])
        need(timeout>=15000 and "WT finish FAIL" in text,"Unexpected earlier model result")
        shots.append(("live-timeout/19-advice",f"실제 시간 초과 · {timeout:,} ms 후 저장 힌트",
                      f"実際の時間切れ · {timeout:,} ms 後に保存済みヒント"))
    shots.extend([
        ("interrupt/r20-timeout","시험 시계를 앞당겨 유도한 시간 초과","テスト時計を進めて起こした時間切れ"),
        ("interrupt/r21-reconnected",f"중단 뒤 새 요청에 대한 실제 응답 · {fresh:,} ms",
         f"中断後の新しい質問への応答 · {fresh:,} ms")])
    return shots

def pilot():
    # report.py validates fixture and prompt hashes, re-joins blinded judgments
    # and checks the entire CSV before we select fields for display.
    test(["Services/report.py"])
    fixture=json.loads((ROOT/"docs/beta/fixture.json").read_text())
    labels={p[0]:p[1] for p in fixture["review"]}
    sheet={r["id"]:r for r in json.loads((ROOT/"Tests/Blind/hints.json").read_text())}
    with (ROOT/"Tests/Experiment/pairs.csv").open(encoding="utf-8",newline="") as f:
        results={(r["caseId"],r["condition"]):r for r in csv.DictReader(f)}
    need(len(results)==24,"Incomplete comparison")
    cases=[]
    for qid,_,prompt,_,wrong,question,prior in fixture["rows"]:
        pair=[]
        for arm in "AB":
            r=results[qid,arm]
            need(r["status"]=="live" and r["failed"]=="0","This viewer expects all 24 original responses")
            answer=sheet[r["notes"]]
            need([answer[k] for k in ("prompt","wrong","question")]==[prompt,wrong,question],"Case mismatch")
            pair.append(dict(hint=answer["hintJa"],review=labels[r["firstSuggestedId"]],
                             success=r["success"]=="1",unsafe=r["unsupported"]=="1",
                             leaked=r["leak"]=="1",ms=int(r["latencyMs"])))
        cases.append(dict(id=qid,prompt=prompt,wrong=wrong,ask=question,prior=prior,
                          target=labels[fixture["evaluation"][qid][1]],pair=pair))
    totals=[]
    for arm in range(2):
        rows=[c["pair"][arm] for c in cases]
        totals.append([sum(r["success"] for r in rows),
                       sum(r["success"] and not r["unsafe"] for r in rows),
                       sum(r["leaked"] for r in rows),statistics.median(r["ms"] for r in rows)])
    return dict(cases=cases,totals=totals)

def build(d,out,pack=False,verify=False):
    d=d.resolve(strict=True)
    e=d/"Evidence"
    out=out.absolute()
    need(e.resolve()==e and out.parent==e,"Keep the review page beside the recordings.")
    revision=(d/"revision").read_text().strip()
    need(re.fullmatch(r"[a-f0-9]{40}",revision),"Invalid build revision")
    title=re.search(r'const string Title\s*=\s*"([^"]+)"',(ROOT/"Assets/Core/Beta.cs").read_text())[1]
    for batch,case in (("film","offline"),("second","offline2"),("live","live"),("endurance","endurance")):
        test(["Tests/QA/proof.py",e/batch,"--case",case])
        need("(deny network*)" in (e/batch/"network.sb").read_text(),"Network restriction not recorded")
    test(["Tests/QA/scope.py",e/"catalog"])
    for case in ("regression","interrupt","portrait"):
        test(["Tests/QA/edges.py",e/case,case])
    for tag in ("launch","journey","resume","canal"):
        test(["Tests/Tablet/evidence.py",e/"Tablet"/tag,tag])
    for key in ("catalog","regression","interrupt","portrait"):
        need("(deny network*)" in (e/key/"network.sb").read_text(),"Missing network denial for "+key)
    whole=chapters(e/"Journey.mp4")
    tutor=chapters(e/"Tutor.mp4")
    need(len(whole)==13 and len(tutor)==11 and "精霊に聞く" in tutor,"Check chapter list")
    latency=int(re.search(r"mode=live [^\n]*?ms=(\d+)",(e/"live/play.log").read_text())[1])
    traces=measurements(e)
    shots=tutor_images(e,latency)
    def item(code,titles,chapter,sources,ko,ja):
        paths=[s+".png" for s in sources.split()]
        for p in paths:
            need((e/p).stat().st_size>25000,p)
        return dict(code=code,n=titles.split("|"),time=(tutor if code=="F" else whole)[chapter],
                    images=paths,body=[ko,ja],captions=[list(s[1:]) for s in shots] if code=="F" else [])
    cards=[
        item("A","산길을 걸어서 왕복|歩いて丘を往復","数学の草原","film/03-bridge film/06-ridge film/07-quarter film/11-home",
             "수학 초원에서 출발해 다리와 물레를 지나 전망대까지 오른 뒤 출발선으로 돌아왔습니다. 첫 문제는 왕복을 마치고 만납니다.",
             "数学の草原から橋と水車を通り、見晴らしの丘へ。来た道を引き返してから、初めての問題に挑みます。"),
        item("B","초원과 수로|草原と水路","物理の水路","film/02-plain film/05-canal",
             "화면 표시를 숨긴 장면입니다. 초원의 밀빛 돌문과 플루트, 수로의 구리 수차와 낮은 호른을 비교해 보세요.",
             "画面表示を消して見比べます。麦色の石門とフルートから、銅の水車と低いホルンに変わります。"),
        item("C","입체 세계수|立体の世界樹","世界樹","film/08-atlas film/09-orbit film/10-return",
             "능선에서 지도를 열고 가지를 돌립니다. 두 번의 여행에서 지도 복귀 여섯 번 모두 위치와 시선, 학습 상태를 검사했습니다.",
             "丘の上で地図を開き、枝を回します。二つの旅で計６回、地図を閉じた際の位置・視線・進捗を照合しました。"),
        item("D","틀린 문제로 다시|まちがいノート","木の葉フクロウ","film/15-battle film/16-defeat film/17-notes film/19-advice film/21-prerequisite second/22-review film/24-meadow-win",
             "120 m를 2분에 갔을 때 60을 택해 패배하고 거점으로 돌아옵니다. 노트의 단서를 읽고 같은 문제에 다시 도전합니다. 두 번 틀리면 복습을 선택할 수 있습니다.",
             "120 m を２分で進む問題で 60 を選び、拠点に戻ります。ノートのヒントを読み、同じ問題に再挑戦。２回間違えると基礎を復習できます。"),
        item("E","물레 앞의 전이문|水車への転移門","転移門","film/24-meadow-molt film/25-warp film/26-shortcut film/27-transfer",
             "초원의 부엉이에게 이기면 지름길이 열립니다. 전이문으로 물레 앞에 도착한 뒤에는 이동 거리가 달라진 문제를 만납니다.",
             "フクロウに勝つと近道が開きます。転移門で水車の前まで移動すると、道のりが変わった問題に出会います。"),
        item("F","수호령에게 질문|精霊への質問","精霊に聞く"," ".join(s[0] for s in shots),
             f"일본어 자유 질문과 잘못 고른 60을 Mac의 기기 내 모델로 보냈습니다. 이번 녹화에서 응답까지 {latency:,} ms가 걸렸습니다. 저장 문장과 「手帳の補足」은 모델이 쓴 부분과 구분합니다.",
             f"自由に入力した質問と誤答の 60 を Mac 内のモデルに渡しました。録画時の待ち時間は {latency:,} ms。「保存済みヒント」と「手帳の補足」は事前に用意した文章です。"),
        item("G","학습 이력과 탈피|学びの跡と脱皮","異なる履歴の比較","film/30-twins film/24-meadow-molt portrait/water-fin film/28-canal-molt film/33-length-molt catalog/c-star-molt catalog/c-earned",
             "비교용 두 상태는 같은 마지막 활동으로 체격 8,000에 이릅니다. 수학은 뿔, 물리는 지느러미가 자랍니다. 두 지역에서 서로 다른 문제를 합쳐 여덟 개 맞히면 별 고리도 생깁니다.",
             "比較用の二つの履歴に同じ活動を加え、体格 8,000 に到達。数学は角、物理はひれが育ちます。両分野で計８問に初正解すると星環も灯ります。"),
        item("K","6개 분야와 42개 가지|６大分類と42項目","世界樹","catalog/c-branch1 catalog/c-page1-1 catalog/c-page1-3 catalog/c-page2-10 catalog/c-complete",
             "OECD Frascati Manual 2015 표 2.2의 대분류 6개와 세부 분야 42개를 모두 열었습니다. 걸어서 탐험하고 채점받을 수 있는 범위는 자연과학의 수학과 물리 일부입니다.",
             "OECD Frascati Manual 2015 表 2.2 の６大分類・42項目をすべて開きました。歩いて学べるのは自然科学の数学と物理科学の一部です。"),
        item("L","탐험과 전투의 음악|探索と知恵比べの音楽","木の葉フクロウ","film/14-familiar film/15-battle film/24-meadow-win film/36-postcard",
             "같은 8마디 선율을 초원, 수로, 전투, 세계수에 맞춰 편곡했습니다. 영상은 게임에서 직접 녹음한 소리입니다. 모든 악기와 효과음은 합성했습니다.",
             "同じ８小節の旋律を草原、水路、戦闘、世界樹に合わせて編曲しました。音はゲームから直接録音しています。楽器と効果音はすべて合成です。")
    ]
    tablet=["journey/03-grass","journey/06-tree","journey/10-defeat","journey/13-hint",
            "journey/17-warp","journey/26-postcard","journey/31-cold-start","resume/06-input",
            "canal/04-fins","canal/11-orbit","canal/13-gate","canal/15-body"]
    tablet=["Tablet/"+name.replace("/","/Screens/",1)+".png" for name in tablet]
    need(all((e/name).stat().st_size>25000 for name in tablet),"Tablet captures")
    payload=dict(title=title,rev=revision[:8],cards=cards,tablet=tablet,pilot=pilot(),
                 trials=traces,latency=latency,
                 chapters=[list(whole.items()),list(tutor.items())])
    badge=e/"Badge.png"
    data=(ROOT/"Assets/Brand/Bell.png").read_bytes()
    if not badge.exists() and not verify:
        with badge.open("xb") as f:
            f.write(data)
    need(data==badge.read_bytes(),"Unexpected local badge")
    skeleton=Path(__file__).with_name("evidence.html").read_text()
    literal=json.dumps(payload,ensure_ascii=False).replace("<",r"\u003c")
    html=skeleton.replace("@@GAME@@",title).replace("@@DATA@@",literal)
    if verify:
        need(out.read_bytes()==html.encode("utf-8"),"Page differs from evidence")
    else:
        with out.open("x",encoding="utf-8") as f:
            f.write(html)
    print("Review",out)
    if pack:
        album(e,out,payload,verify)

if __name__=="__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("build",type=Path)
    parser.add_argument("--file",default="index.html")
    parser.add_argument("--pack",action="store_true",help="Also archive the two videos, selected images and index without raw logs.")
    parser.add_argument("--verify",action="store_true",help="Recompute and verify the existing page or --pack archive, without writing.")
    args=parser.parse_args()
    if not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9_-]*\.html",args.file):
        parser.error("Use an unused HTML filename")
    build(args.build,args.build/"Evidence"/args.file,args.pack,args.verify)
