"""Encode a local Mac test capture. Only the game's rendered frames and audio are read."""
from pathlib import Path
import csv, json, math, re, subprocess, sys

d = Path(sys.argv[1]).resolve(strict=True)
out = Path(sys.argv[2]).resolve()
if out.exists():
    raise FileExistsError(out)
mix = d / "mix.f32le"
frames = d / "Frames"
with (d / "capture.csv").open() as f:
    audio = next(csv.DictReader(f))
rate, n, total = (int(audio[k]) for k in ("rate", "channels", "samples"))
assert n in (1, 2) and rate > 0 and mix.stat().st_size == total*4
assert float(audio["rms"]) > .0001 and float(audio["peak"]) <= 1
with (frames / "times.csv").open() as f:
    images = [(row["frame"], float(row["seconds"])) for row in csv.DictReader(f)]
assert len(images)>30
first, last = images[0][1], images[-1][1]
start = float(audio["firstAudio"])
duration = total / (rate*n)
assert abs(last - (start + duration)) < 1.5, "Incomplete audio track"
playlist = ["ffconcat version 1.0"]
for i,(name,t) in enumerate(images):
    assert name == "%06d.jpg"%i and (frames/name).is_file()
    delta = images[i+1][1]-t if i+1 < len(images) else .05
    assert math.isfinite(delta) and delta > 0
    playlist += ["file "+name, "option framerate 1000", f"duration {delta:.6f}"]
# Duplicate the final frame only for the concat demuxer to honor its duration.
playlist += ["file "+images[-1][0], "option framerate 1000"]
concat=frames / "film.ffconcat"
concat.write_text("\n".join(playlist)+"\n")
sync = f"atrim=start={first-start:.6f},asetpts=PTS-STARTPTS" if start <= first else f"adelay={round(1000*(start-first))}:all=1"
# The original window stays intact. A typeset label occupies a strip below it.
# Markers come from the same anonymous game trace as the evidence directory.
eventlog=(d/"play.log").read_text().splitlines()
version=(d/"pass.txt").read_text().split()[1]
revision=(d.parent.parent/"revision").read_text().strip()[:8]
header=next(line.split() for line in eventlog if " WT proof " in line)
width=int(header[4].split("x")[0])
hints={s.split("mode=")[1].split()[0] for s in eventlog if (" WT hint " in s or " WT synthetic " in s)}
if any(" WT tap saved -> Tutor" in s for s in eventlog):
    hints.add("saved")
legend=({"saved"}==hints and "保存済みヒント" or {"live"}==hints and "端末内で生成した応答" or "ゲーム内の表示を参照")
if header[3]=="inqDemo":
    with (d/"stages.tsv").open() as trace:
        runs=list(csv.reader(trace,delimiter="\t"))
    assert [a[2] for a in runs]=="see lookup reasons offer compare explain teach".split()
    assert all(a[4] and a[5] and int(a[9])>0 for a in runs)
    legend="端末内 AI　・　実測 7 回"
elif header[3]=="inqSaved":
    assert not (d/"stages.tsv").exists()
    legend="手動操作　・　保存済み資料"
strip=out.with_suffix(".label.png")
chapters=out.with_suffix(".chapters")
if chapters.exists() or strip.exists():
    raise FileExistsError("Choose a new movie name")
subprocess.run(["xcrun","swift",str(Path(__file__).with_name("Recording.swift")),
                str(width),legend,version+"  /  "+revision,str(strip)],check=True)
meta=[";FFMETADATA1"]
markers=[]
for marker,title in [
    ("tap inq.open -> Inquiry","探究の手帳"),
    ("tap inq.observe -> Inquiry","万象の瞳"),
    ("tap inq.search -> Inquiry","知の共鳴"),
    ("tap inq.map -> Map","共鳴する星を探す"),
    ("tap inq.lab -> Inquiry","世界樹研究所"),
    ("tap inq.teach -> Inquiry","逆授業"),
    ("tap inq.exit -> Field","旅に戻る"),
    ("tap rdstart -> Courses","学びの枝を選ぶ"),
    ("tap idx -> Courses","ことばで探す"),
    ("tap rdexhibit -> Courses","木霊の体験工房"),
    ("tap rdsource -> Courses","研究の窓"),
    ("tap rdtravel -> Field","石碑への道"),
    ("tap windRace -> Sky","雲鯨の試練"),
    ("tap windAgain -> Sky","星門をくぐる"),
    ("tap windQuiz -> Courses","雲鯨の問い"),
    ("tap stars -> Map","知の星図"),
    ("tap rdduel -> Courses","木霊との知恵くらべ"),
    ("tap rdspirit -> Tutor","精霊に質問する"),
    ("tap rdnotes -> Courses","まちがいノート"),
    ("tap rdaward -> Courses","枝の記憶"),
    ("tap rdcross -> Field","分野を越える転移"),
    ("tap rdexam -> Courses","二つの枝の総合試験"),
    ("tap rdhistory -> Courses","枝の記録"),
    ("tap rdresume -> Field","しおりから再開"),
    ("tap start -> Field","数学の草原"),
    ("snapshot 04-mill " if any(" WT snapshot 04-mill " in s for s in eventlog)
                          else "music Canal ","物理の水路"),
    ("tap map -> Map","世界樹"),
    ("tap fight -> Battle","木の葉フクロウ"),
    ("tap notes -> Notes","まちがいノート"),
    ("tap noted0 -> Tutor","精霊に聞く"),
    ("tap next -> Molt","初めての脱皮"),
    ("tap warp -> Field","転移門"),
    ("tap compare -> Compare","異なる履歴の比較"),
    ("tap exam -> Battle","総合試験"),
    ("tap postcard -> Postcard","ユラからの絵はがき"),
    ("tap confirm -> Confirm","新しい旅")]:
    t=next((float(s.split()[0].replace(",",".")) for s in eventlog if " WT "+marker in s),None)
    if t is None: continue
    millis=round((t-first)*1000)
    markers.append((millis,title))
# In a short AI demonstration the canal is first reached by warp.
# Sort actual event times and give that portal precedence over the audio cue.
starts=[(0,"旅立ち")]
for millis,title in sorted(markers):
    if title=="物理の水路" and any(name=="転移門" and abs(t-millis)<500 for t,name in markers):
        continue
    if starts[-1][0]+500<millis<(last-first)*1000-500:
        starts.append((millis,title))
for (a,title), b in zip(starts,[item[0] for item in starts[1:]]+[round((last-first)*1000)]):
    meta += ["[CHAPTER]","TIMEBASE=1/1000",f"START={a}",f"END={b}",f"title={title}"]
chapters.write_text("\n".join(meta)+"\n")
# Unity's Metal render texture has a bottom-left origin in the captured JPEGs.
subprocess.run(["ffmpeg","-hide_banner","-loglevel","error","-n","-f","concat",
    "-safe","0","-i",str(concat),"-f","f32le","-ac",str(n),"-ar",str(rate),"-i",str(mix),
    "-i",str(strip),"-f","ffmetadata","-i",str(chapters),
    "-filter_complex","[0:v]vflip,fps=30,pad=ceil(iw/2)*2:ceil(ih/2)*2+52[full];[full][2:v]overlay=0:main_h-52:repeatlast=1,format=yuv420p[video]",
    "-map","[video]","-map","1:a","-map_chapters","3",
    "-c:v","libx264","-crf","17","-threads","4","-preset","veryfast",
    "-af",sync+",apad","-c:a","aac","-b:a","224k","-shortest",
    "-movflags","+faststart","-metadata","title="+re.search(r'const string Title\s*=\s*"([^"]+)"',(Path(__file__).resolve().parents[1]/"Assets/Core/Beta.cs").read_text())[1]+" | "+version+" | Mac",str(out)],check=True)
meta=json.loads(subprocess.check_output(["ffprobe","-v","error","-show_entries",
    "stream=codec_name,codec_type,width,height,channels,sample_rate,duration:chapter=start_time,end_time",
    "-of","json",str(out)]))
print(json.dumps(meta,indent=2))
tracks=meta["streams"]
assert [t["codec_type"] for t in tracks if t["codec_type"]!="data"]==["video","audio"]
assert tracks[0]["width"]==width and tracks[0]["height"]==int(header[4].split("x")[1])+52
assert len(meta["chapters"])==len(starts)
assert all(abs(float(t["duration"]) - (last - first)) < .3 for t in tracks if t["codec_type"]!="data")
subprocess.run(["ffmpeg","-v","error","-xerror","-i",str(out),"-f","null","-"],check=True)
print(len(images),"frames, verified decode to end")
