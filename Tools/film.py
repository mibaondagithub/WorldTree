"""Encode a local Mac test capture. Only the game's rendered frames and audio are read."""
from pathlib import Path
import csv, json, math, subprocess, sys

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
# Unity's Metal render texture has a bottom-left origin in the captured JPEGs.
subprocess.run(["ffmpeg","-hide_banner","-loglevel","error","-n","-f","concat",
    "-safe","0","-i",str(concat),"-f","f32le","-ac",str(n),"-ar",str(rate),"-i",str(mix),
    "-vf","vflip,fps=30,pad=ceil(iw/2)*2:ceil(ih/2)*2,format=yuv420p",
    "-c:v","libx264","-crf","17","-threads","4","-preset","veryfast",
    "-af",sync+",apad","-c:a","aac","-b:a","224k","-shortest",
    "-movflags","+faststart","-metadata","title=WorldTree beta 0.1 | Mac",str(out)],check=True)
meta=json.loads(subprocess.check_output(["ffprobe","-v","error","-show_entries",
    "stream=codec_name,codec_type,width,height,channels,sample_rate,duration",
    "-of","json",str(out)]))
print(json.dumps(meta,indent=2))
tracks=meta["streams"]
assert [t["codec_type"] for t in tracks]==["video","audio"]
assert all(abs(float(t["duration"]) - (last - first)) < .3 for t in tracks)
subprocess.run(["ffmpeg","-v","error","-xerror","-i",str(out),"-f","null","-"],check=True)
print(len(images),"frames, verified decode to end")
