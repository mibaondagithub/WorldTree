"""Read-only pair check for the Mac app and iOS export, independent of a working tree's name."""
import hashlib
import json
from pathlib import Path
import plistlib
import re
import subprocess
import sys

root=Path.cwd().resolve()

def need(ok,why):
    if not ok: raise ValueError(why)

def git(*args):
    return subprocess.check_output(["git", *args], cwd=root, text=True).strip()

def digest(path):
    h=hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda:stream.read(1024*1024),b""):
            h.update(block)
    return h.hexdigest()

def check(tag):
    need(re.fullmatch(r"[a-zA-Z0-9][a-zA-Z0-9._-]*",tag),"Use a build ID.")
    d=root/"Builds/Beta"/tag
    need(d.resolve()==d,"Check build folder.")
    revision=(d/"revision").read_text().strip()
    need(re.fullmatch(r"[0-9a-f]{40}",revision),"Invalid source revision.")
    subprocess.run(["git","merge-base","--is-ancestor",revision,"HEAD"],check=True)
    paths=["Assets","Curriculum","Tools/bind_trails.py","Tools/trails.py","ProjectSettings","Packages","Tools/Native","Tools/build-game.sh","Tools/build-beta-mac.sh","Tools/export-beta-ipad.sh","Tools/build-simulator.sh"]
    if git("ls-tree","--name-only",revision,"--","Services/Inquiry/concept-calibration.json").strip():
        paths+=["Services/Inquiry","Tools/inquiry_book.py","Tools/inquiry_index.py",
                "Tools/calibrate_concepts.py","Tools/inquiry_runtime.py"]
        fx={p.relative_to(root/"Assets").as_posix() for p in (root/"Assets").rglob("*") if p.suffix.lower() in {".wav",".mp3",".ogg",".aiff",".m4a",".mid",".flac",".mp4",".mov"}}
        need(fx=={"Resources/Effects/Click.wav","Resources/Effects/Step.wav"}, "Unexpected audio or video in the project")
        subprocess.run([sys.executable,"-B","Tools/inquiry_book.py","--check"],check=True)
    need(not git("status","--porcelain","--untracked-files=all","--",*paths),"Uncommitted game inputs")
    need(not git("diff","--name-only",revision,"HEAD","--",*paths),"Build and checkout use different game inputs")
    files=set(git("ls-files","Assets").splitlines())
    guids=set()
    for name in files:
        f=Path(name)
        if f.suffix==".meta":
            source=f.with_suffix("")
            need(source.exists(),f"Orphan metadata {f}")
            match=re.search(r"^guid: ([0-9a-f]{32})$",f.read_text(),re.M)
            need(match and match[1] not in guids,f"Bad metadata {f}")
            guids.add(match[1])
        else:
            need(name+".meta" in files,name)
            for parent in f.parents:
                if str(parent) not in ("Assets","."):
                    need(str(parent)+".meta" in files,str(parent))
    print("Revision",revision,"|",len(guids),"unique Unity metadata entries")
    app=d/"Mac/WorldTree.app"
    base=app/"Contents"
    info=plistlib.loads((base/"Info.plist").read_bytes())
    title=re.search(r'const string Title\s*=\s*"([^"]+)"',(root/"Assets/Core/Beta.cs").read_text())[1]
    need(info["CFBundleName"]==title and info["CFBundleIdentifier"]=="org.worldtree.knowledge.beta","Mac title / bundle")
    version=re.search(r'const string Version\s*=\s*"([^"]+)"',(root/"Assets/Core/Beta.cs").read_text())[1]
    need(info["CFBundleExecutable"]=="WorldTree" and info["CFBundleShortVersionString"]==version,"Mac version")
    subprocess.run(["codesign","--verify","--deep","--strict",str(app)],check=True)
    for name in ("Helpers/TreeTutor","MacOS/WorldTree","PlugIns/libTreeWisdom.dylib"):
        paths=subprocess.check_output(["otool","-L",str(base/name)],text=True).splitlines()[1:]
        need(all(s.strip().startswith(("/usr/lib/","/System/","@loader_path/","@rpath/","@executable_path/")) for s in paths),"Nonlocal dependency "+name)
    need(not any(f.is_symlink() and app not in f.resolve().parents for f in app.rglob("*")),"Bundle link escapes app")
    for name in ("Managed/Assembly-CSharp.dll","level0"):
        need((base/"Resources/Data"/name).stat().st_size>1024,"Missing Mac payload")
    for target,marker in (("Mac","WT built StandaloneOSX "),("iOS","WT built iOS ")):
        proof=d/(target+".log")
        if not proof.exists() and tag=="iq-nomusic-01":
            proof=root/"docs/verification"/tag/(target+"-build.txt")
        need(marker in proof.read_text(errors="replace"),"Missing build proof "+target)
    if tag=="iq-nomusic-01":
        subprocess.run([sys.executable,"-B","Tools/Recovery/restore.py","--verify","--groups","core","ios"],check=True)
    pbx=d/"iOS/Unity-iPhone.xcodeproj/project.pbxproj"
    code=pbx.read_text()
    need("org.worldtree.knowledge.beta" in code and "Wisdom.swift" in code and "org.worldtree.knowledge.dev" not in code,"Incorrect iOS target")
    need("/.codex/worktrees/" not in code and not re.search(r"/home/worldtree/",code),"Remote source attachment")
    xcode=json.loads(subprocess.check_output(["xcodebuild","-list","-json","-project",str(pbx.parent)]))["project"]
    need("Unity-iPhone" in xcode["schemes"] and "Release" in xcode["configurations"],"Scheme or configuration")
    need((d/"iOS/Libraries/Wisdom.swift").read_bytes()==(root/"Tools/Native/Wisdom.swift").read_bytes(),"Native code mismatch")
    need((d/"iOS/Data/level0").stat().st_size>1024,"Missing iOS scene")
    for license_file in ("shipporimincho-OFL.txt","zenmarugothic-OFL.txt"):
        reference=(root/"docs/beta/licenses"/license_file).read_bytes()
        for folder in (base/"Resources/Data/StreamingAssets/Licenses",d/"iOS/Data/Raw/Licenses"):
            need((folder/license_file).read_bytes()==reference,"Font license mismatch")
    print("Mac + iPad export verified. Both title inputs, local runtime, native bridge and OFL texts present.")
    for path in (base/"Resources/Data/Managed/Assembly-CSharp.dll",base/"MacOS/WorldTree",base/"Helpers/TreeTutor",pbx,d/"iOS/Data/level0"):
        print(digest(path),path.relative_to(d))

if __name__=="__main__":
    check(sys.argv[1])
