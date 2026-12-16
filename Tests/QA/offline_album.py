"""Verify and open the private presentation from a clean directory in WebKit."""
from pathlib import Path
import json
import os
import shutil
import subprocess
import sys
import tempfile
import zipfile

ROOT=Path(__file__).resolve().parents[2]
sys.path.insert(0,str(ROOT/"Tools"))
from atlas_album import make, prepare, sha
from atlas_proof import need, verify_build


def check_pack(build):
    d,rev,version=verify_build(build)
    html,extras,names=prepare(d,rev,version)
    make(d,html,extras,names,True)
    # Only the allowlisted human-facing content is present. The original
    # working copy, project logs and screenshots from failed runs stay out.
    temp=Path(os.environ["TMPDIR"]).resolve(strict=True)
    with tempfile.TemporaryDirectory(dir=temp,prefix="worldtree-album-") as folder:
        root=Path(folder)/"WorldTree"
        with zipfile.ZipFile(d/"index-presentation.zip") as z:
            need(z.namelist()==["WorldTree/"+n for n in names],"Unlisted file")
            for n in names:
                rel=Path(n)
                need(not rel.is_absolute() and ".." not in rel.parts and n==rel.as_posix(),"Invalid entry")
                item=root/rel
                item.parent.mkdir(parents=True,exist_ok=True)
                need(item.resolve()==item,"Unexpected symlink")
                with z.open("WorldTree/"+n) as source, item.open("xb") as target:
                    shutil.copyfileobj(source,target)
                need(sha(item)==sha(d/"Evidence"/rel),"Extraction mismatch "+n)
        proof=json.loads((root/"verification.json").read_text())
        need(proof["revision"]==rev and (root/"index.html").read_text()==html,"Wrong edition")
        print("Clean extraction",len(names),"files",rev[:8],flush=True)
        subprocess.run(["xcrun","swift",ROOT/"Tests/QA/Workbook.swift",root/"index.html"],
                       check=True,cwd=root,timeout=300)
        subprocess.run(["xcrun","swift",ROOT/"Tests/QA/Workbook.swift",root/"WorldTree-0.2-Touch.html"],
                       check=True,cwd=root,timeout=120)


if __name__=="__main__":
    os.umask(0o077)
    check_pack(sys.argv[1])
