"""One portable file for the Japanese exercises and a Korean index. Requires macOS sips."""
from __future__ import annotations
import argparse
import base64
import hashlib
import json
import re
import subprocess
import tempfile
from pathlib import Path

from atlas_album import ROOT, lessons, render, sha
from atlas_proof import check, need, verify_build

NAME="WorldTree-0.2-Workbook.html"
JOURNEYS="WorldTree-0.2-Journeys.html"


def thumb(source,work,edge=830):
    """Downsample an existing game image only for the embedded preview."""
    need(source.is_file() and source.resolve()==source,"Missing original "+source.name)
    output=work/(source.stem+".jpg")
    need(not output.exists(),"Non-unique still")
    subprocess.run(["/usr/bin/sips","-s","format","jpeg","-s","formatOptions","82",
                    "-Z",str(edge),str(source),"--out",str(output)],check=True,
                   stdout=subprocess.DEVNULL)
    payload=output.read_bytes()
    need(payload.startswith(b"\xff\xd8\xff") and payload.endswith(b"\xff\xd9") and len(payload)>10000,
         "Incomplete picture "+source.name)
    need(b"/Users/" not in payload,"Photo source must be local and anonymous")
    return "data:image/jpeg;base64,"+base64.b64encode(payload).decode("ascii")


def generate(d,revision,edition):
    e=d/"Evidence"
    alias=e/"trek.accepted"
    name=alias.read_text().strip() if alias.is_file() else "trek"
    need(re.fullmatch(r"trek(?:-r[1-9]\d*)?",name),"Invalid trek")
    walk=e/name
    need(walk.resolve()==walk,"Unexpected path")
    proof=check(walk,"trek",edition)
    with tempfile.TemporaryDirectory(prefix="wt-workbook-") as tmp:
        work=Path(tmp)
        def picture(i):
            return thumb(walk/f"peak-{i:02}.png",work)
        data,_,digest=lessons(revision,edition,proof["viewHeights"],picture)
        data.update(workbook=True,sha256=digest,
                    cover=thumb(walk/"00-title.png",work,1100),
                    hero=thumb(ROOT/"Assets/Resources/Ink/Crown.png",work,1560))
        html=render(data)
    return single_file(html)


def single_file(html):
    need(html.count("data:image/jpeg;base64,")==44,"Expected cover, title screen and 42 fields")
    need(all(link.startswith("#") for link in re.findall(r'<a [^>]*?href="([^"]+)"',html)),"External links")
    need("connect-src 'none'" in html and "img-src data:" in html and "media-src 'none'" in html,
         "The exercise book must work locally")
    need(not re.search(r'<(?:audio|video|iframe|source)\b|<(?:script|img) [^>]*src=',html),"External files")
    return html.encode()


def journeys(original,revision,edition):
    """Reuse only the screenshots and the observed heights from the first edition."""
    match=re.search(rb'<script[^<>]*?id="records"[^>]*>(.*?)</script>',original,re.S)
    need(match,"No workbook record")
    record=json.loads(match[1])
    fields=record["book"]["fields"]
    levels=[f["viewHeight"] for f in fields]
    data,_,digest=lessons(revision,edition,levels,lambda i:fields[i]["routeView"])
    data.update(workbook=True,sha256=digest,cover=record["cover"],hero=record["hero"])
    for url in [data["cover"],data["hero"]]+[f["routeView"] for f in fields]:
        need(url.startswith("data:image/jpeg;base64,"),"Use only the original inline images")
        binary=base64.b64decode(url.split(",",1)[1],validate=True)
        need(binary.startswith(b"\xff\xd8\xff") and binary.endswith(b"\xff\xd9")
             and len(binary)>10000 and b"/Users/" not in binary,"Invalid inline photo")
    need(original==render(data).encode(),"Workbook source, lesson or release mismatch")
    result=render(dict(data,journeys=True))
    need('id="letterMap"' in result and 'id="council"' in result and "Study/3.pdf" not in result,
         "Incomplete local activities")
    return single_file(result)


def output(d,revision,edition,folder,verify=False,travel=False):
    destination=folder/(JOURNEYS if travel else NAME)
    need(destination.resolve()==destination and folder.is_dir(),"Unexpected output location")
    need(verify or not destination.exists(),"Use --check for an existing workbook")
    if travel:
        reference=d/NAME
        need(reference.resolve()==reference and reference.is_file(),"Build the regular workbook first")
        source=journeys(reference.read_bytes(),revision,edition)
    else:
        source=generate(d,revision,edition)
    if not verify:
        with destination.open("xb") as stream:
            stream.write(source)
    digest=hashlib.sha256(source).hexdigest()
    need(sha(destination)==digest,"Workbook no longer matches the game")
    print(destination.name,"340 units, 1020 questions, 42 views",len(source),"bytes",digest)


if __name__=="__main__":
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument("id")
    ap.add_argument("--check",action="store_true")
    ap.add_argument("--journeys",action="store_true",help="Add seven letters and a voting activity to an independent copy")
    args=ap.parse_args()
    build,rev,version=verify_build(args.id)
    output(build,rev,version,build,args.check,args.journeys)
