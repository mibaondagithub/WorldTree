"""Create or verify an isolated Unity snapshot from the exact game revision."""
import argparse
import hashlib
import os
import json
import sys
import tempfile
from pathlib import Path
import re
import subprocess
import zipfile

ROOT=Path(__file__).resolve().parents[1]
PATHS=(".gitignore","Assets","Packages","ProjectSettings","Curriculum",
       "Tools/trails.py","Tools/bind_trails.py","Tools/quiz_audit.py","Tools/branches_music.py",
       "Tools/publish_trails.py","Tools/check_handbook.py","docs/quality","docs/beta/ORCA_02.md",
       "Tools/Native","Tools/build-beta-mac.sh","Tools/export-beta-ipad.sh",
       "Tools/build-game.sh","Tools/build-simulator.sh","Tools/orchestra.py","Tools/Paper.swift",
       "docs/beta/PLAY_02_JA.md","docs/beta/PLAY_JA.md","docs/beta/FIELDS.md","docs/beta/ASSETS.md","docs/beta/licenses",
       "docs/beta/fixture.json","Tests/QA/solutions.json","Tests/Experiment","Tests/Blind",
       "Tests/RaterA/assessment.json","Tests/RaterB/assessment.json")
STUDY=("Tools/bilingual_book.py","Tools/atlas_proof.py","Tools/atlas_album.py","Tools/itinerary.js",
       "Tools/atlas.html","docs/beta/titles_02.json","docs/beta/tours_02.json","docs/beta/RESEARCH_02.md")
PREFIX="WorldTree/"
SUFFIXES=(".key",".p12",".cer",".mobileprovision",".pem",".log",".keystore")


def need(ok,why):
    if not ok:
        raise ValueError(why)


def git(*args):
    return subprocess.check_output(["git",*args],cwd=ROOT)


def source_paths(revision):
    # Pre-index builds retain their original, verifiable archive layout.
    marker="Services/Inquiry/concept-calibration.json"
    optional=("Tools/check_inquiry_dialogue.py","Tools/inquiry_separation.py","Tools/inquiry_gallery.py",
              "Tools/inquiry_gallery.html","Tests/QA/InquiryGallery.swift","Tools/compile-exports.py",
              "Tools/ipad.py","Tools/test-inquiry.sh","Tools/inquiry_findings.py",
              "Tests/Tablet/fields.py","Tests/Tablet/InquiryFields.swift","Tests/Tablet/bind.py",
              "Tools/inquiry_tablet.py","Tools/inquiry_saved.py","docs/beta/INQUIRY_REVIEW.md")
    sources=git("ls-tree","--name-only",revision,"--","Tools/bilingual_book.py",marker,*optional).splitlines()
    if b"Tools/bilingual_book.py" not in sources:
        return PATHS
    # A later guide introduced two dependencies. Consult the archived
    # implementation so checking an earlier build never needs today's files.
    album=git("show",revision+":Tools/atlas_album.py")
    fields=PATHS+STUDY
    if b"Tools/player_guide.py" in album:
        fields+=("Tools/player_guide.py",)
    if b"from letter_tours import" in album:
        fields+=("Tools/letter_tours.py","Tools/letter_tours.js")
    if b"Tools/council.html" in album:
        fields+=("Tools/council.html",)
    if b"from touch_guide import" in album:
        fields+=("Tools/touch_guide.py","Tools/touch.html","Tools/study_page.py",
                 "docs/beta/touch_02.txt","Tests/Tablet/evidence.py")
    if b"from payload_check import" in git("show",revision+":Tools/atlas_proof.py"):
        fields+=("Tools/payload_check.py",)
    if marker.encode() in sources:
        fields+=("Services/Inquiry","Tests/QA/Inquiry","Tools/inquiry_book.py","Tools/inquiry_music.py",
                 "Tools/inquiry_index.py","Tools/inquiry_experiment.py","Tools/inquiry_experiment.sh",
                 "Tools/inquiry_observer.sh","Tools/inquiry_studio.py","Tools/inquiry_receipt.py",
                 "Tools/inquiry_verdict.py","Tools/inquiry_matrix.py","Tools/compile-inquiry.sh",
                 "Tools/calibrate_inquiry.py","Tools/calibrate_concepts.py","Tools/check_inquiry_search.py",
                 "Tools/probe-mac.sh","Tools/monitor.py","Tools/film.py","Tools/Recording.swift",
                 "Tools/inquiry_runtime.py","Tools/check_inquiry_controls.py","Tools/inquiry_music_proof.py",
                 "Tools/inquiry_quality.py","Tools/play-inquiry.command","Tests/QA/proof.py","Tests/QA/edges.py",
                 "Tests/QA/scope.py","Tools/performance.py",
                 "Tools/probe-inquiry-index.sh","Tools/probe-simulator.sh","Tests/Tablet/WorldTreeUITests.swift",
                 "Tests/Tablet/make_project.py","Tests/Tablet/ConfirmedEntry.swift","Tests/Tablet/PortraitPixels.swift",
                 "docs/beta/INQUIRY_CONTRACT.md","docs/beta/INQUIRY_PLAY.md","docs/beta/INQUIRY_MODEL.md")
        if b"Tools/inquiry_gallery.py" in sources:
            fields+=tuple(f for f in optional if f.encode() in sources)
    return fields


def manifest(revision):
    result={}
    paths=source_paths(revision)
    for entry in git("ls-tree","-r","-z",revision,"--",*paths).split(b"\0"):
        if not entry:
            continue
        header,path=entry.decode("utf-8").split("\t",1)
        mode,kind,digest=header.split()
        need(kind=="blob" and mode in ("100644","100755"),"Unexpected link in source")
        need(not path.lower().endswith(SUFFIXES) and not Path(path).name.startswith(".env"),"Private path in source")
        need(any(path==p or path.startswith(p+"/") for p in paths),"Unlisted path")
        result[PREFIX+path]=digest
    for path in paths:
        name=PREFIX+path
        need(any(f==name or f.startswith(name+"/") for f in result),f"Missing {path}")
    return result


def instructions(sha):
    if "Services/Inquiry" in source_paths(sha):
        return f"""# 전 분야 탐구판 Unity 소스

게임 입력 커밋 {sha}에서 만들었다. [시작 안내](docs/beta/INQUIRY_PLAY.md)와 [연결 규약](docs/beta/INQUIRY_CONTRACT.md)을 참고한다. 본편은 Assets/Resources/Canopy.json, 분야별 실험·역수업은 Curriculum/Inquiry와 Assets/World/Inquiry 안에 있다.

압축을 새 경로에 풀고 Unity 6000.7.0f1에서 WorldTree 폴더를 연 뒤 Assets/Scenes/FirstWalk.unity를 재생한다. 원본이 들어 있는 Mac 저장소와 기존 0.2 인도 폴더는 그대로 둔다.

맥에서 별도 소스 빌드를 만들 때는 압축을 푼 새 폴더에서 Unity를 열기 전에 전체 소스를 로컬 Git에 한 번 커밋한다. 이후 다음 명령을 실행한다.

    python3 -B Tools/bind_trails.py
    python3 -B Tools/inquiry_book.py --check
    WT_SOURCE_ONLY=1 bash Tools/build-game.sh Mac local-inquiry
    WT_SOURCE_ONLY=1 bash Tools/build-game.sh iOS local-inquiry

개인 음원과 로컬 모델 가중치, 런타임은 소스 압축에서 제외했다. 별도 설치 없는 사본은 내장 음악과 저장 자료를 사용한다. 지정 음원과 실시간 탐구를 함께 쓰려면 원래 Mac의 Builds/Beta 폴더에 보존한 앱을 그 자리에서 실행한다. 일곱 원본과 작업용 복사본은 Mac에만 남는다. 기기용 Xcode 프로젝트에는 서명·기기 설치 단계가 포함되지 않는다.
""".encode("utf-8")
    extra=("" if source_paths(sha)==PATHS else
           "\n한국어 찾아보기가 붙은 학습서의 원본은 [단원 대조표](docs/beta/titles_02.json)와 "
           "[색인 제작기](Tools/bilingual_book.py)다. [42개 토론 질문](docs/beta/RESEARCH_02.md)과 "
           "열람 페이지의 템플릿도 들어 있다. 실제 영상과 사진은 별도 발표 자료에 보관했다.\n")
    return f"""# 전 분야판 0.2 Unity 소스 보관본

게임 입력 커밋 `{sha}`에서 추출했다. 실제 앱을 열려면 별도의 Mac 실행본을 사용한다. 이 보관본에는 게임 소스·자산과 .meta, 패키지와 프로젝트 설정, 네이티브 코드, 빌드 스크립트, 원고와 읽을거리, 글꼴 라이선스와 합성 사례가 있다. 42개 분야의 336단원은 `Assets/Resources/Canopy.json`에 들어 있다. `python3 -B Tools/bind_trails.py`로 원고와 대조할 수 있다. 서버 연결 설정과 개발자 인증서, 원본 로그, Git 이력, 외부 기기 설치 도구는 제외했다.
{extra}
1. 압축을 새 경로에 모두 풀고 Mac의 Unity Hub에서 Assets와 Packages가 있는 WorldTree 폴더를 추가한다.
2. Unity 6000.7.0f1에서 `Assets/Scenes/FirstWalk.unity`를 열고 재생한다. [일본어 조작](docs/beta/PLAY_02_JA.md) · [제작 근거](docs/beta/ASSETS.md) · [학문 분류](docs/beta/FIELDS.md)
3. 에디터에서는 기기 내 모델용 Mac 보조 실행 파일을 별도로 만들기 전까지 저장 힌트를 사용한다. 완전한 Mac 앱의 빌드 단계가 모델 보조 파일을 포함한다.

공부 자료를 다시 만들려면 Python에 ReportLab과 PyMuPDF가 필요하다. 한국어 글꼴은 Mac에 설치된 malgun.ttf와 malgunbd.ttf의 폴더를 WT_KR_FONTS로 지정한다. 배포용 파일에는 이 글꼴 원본을 포함하지 않는다. 게임 실행에 필요하지 않다.

## 이 소스로 새 빌드를 만들려면

원래 Mac 저장소의 도구와 Git 이력은 그대로 보존되어 있다. 그곳에서는 docs/beta/BUILD_02.md를 따른다. 이 묶음만 보유한 경우 기존 저장소 밖의 새 폴더에 풀고 Unity를 처음 열기 전에 기준 소스를 로컬 Git에 먼저 커밋한다. 빌더는 입력 커밋과 변경 상태를 확인한다. 패키지 해석이나 Unity 라이선스 확인에 네트워크가 필요할 수 있다.

```bash
# 새 경로에 푼 WorldTree 폴더에서만 실행
git init
git add -- .gitignore Assets Packages ProjectSettings Curriculum Tools Tests docs OPEN-ME.md
git commit -m "Import beta sources from {sha[:10]}"
id="local-$(date -u +%Y%m%dT%H%M%SZ)"
bash Tools/build-beta-mac.sh "$id"
bash Tools/export-beta-ipad.sh "$id"
```

Apple Silicon Mac에서 Xcode 26.5와 Unity iOS Build Support를 사용했다. 기기용 내보내기에는 서명과 설치가 포함되지 않는다. 새 Git 이력으로 빌드하면 원래와 다른 커밋 번호가 기록된다.
""".encode("utf-8")


def verify(file,rev,entries):
    note=PREFIX+"OPEN-ME.md"
    with zipfile.ZipFile(file,"r") as src:
        need(src.comment==rev.encode(),"Wrong source revision")
        names=set(src.namelist())
        need(len(names)==len(src.infolist()),"Duplicate zip entry")
        expected=set(entries)|{note}
        for path in entries:
            expected.update(str(x)+"/" for x in Path(path).parents if str(x)!=".")
        need(set(entries)|{note}<=names<=expected,"Source files differ")
        need(src.read(note)==instructions(rev),"Wrong instructions")
        for path,oid in entries.items():
            info=src.getinfo(path)
            need((info.external_attr>>16)&0o170000 in (0,0o100000),"Unexpected file kind")
            h=hashlib.sha1(b"blob "+str(info.file_size).encode()+b"\x00")
            with src.open(path) as f:
                while data:=f.read(1<<20):
                    h.update(data)
            need(h.hexdigest()==oid,"Git blob mismatch "+path)
    print("Checked",len(entries),"tracked files and instructions at",rev)
    print(file.name,file.stat().st_size,"bytes")
    h=hashlib.sha256()
    with file.open("rb") as f:
        while data:=f.read(1<<20):
            h.update(data)
    print("SHA256",h.hexdigest())


def prove_extracted(file):
    """Run only after the archive and every Git object have been verified."""
    with tempfile.TemporaryDirectory(prefix="WorldTree-source-") as name:
        folder=Path(name).resolve()
        need(ROOT not in folder.parents,"Temporary path is inside the checkout")
        with zipfile.ZipFile(file,"r") as src:
            src.extractall(folder)
        app=folder/PREFIX
        assets=app/"Assets"
        paths=[p for p in assets.rglob("*") if not any(x.startswith(".") for x in p.relative_to(assets).parts)]
        companions={Path(str(p)+".meta") for p in paths if p.suffix!=".meta"}
        metas={p for p in paths if p.suffix==".meta"}
        need(companions==metas,"Missing or orphaned meta in packaged assets: "+str(sorted(companions^metas)[:4]))
        guids=[]
        for p in metas:
            matches=re.findall(r"^guid: ([0-9a-f]{32})$",p.read_text(),re.MULTILINE)
            need(len(matches)==1,"Missing or duplicate GUID in "+p.name)
            guids.append(matches[0])
        need(guids and len(set(guids))==len(guids),"Duplicate asset GUIDs")
        print("Extracted assets and their unique GUIDs",len(guids),flush=True)
        for path in ("Assets/Scenes/FirstWalk.unity","Packages/manifest.json","Packages/packages-lock.json",
                     "ProjectSettings/ProjectVersion.txt","Tools/Native/Wisdom.swift","Tools/Native/PipeBridge.swift"):
            need((app/path).stat().st_size>0,"Missing game input "+path)
        profile="(version 1) (allow default) (deny network*) "
        for directory in (ROOT,Path.home()/".codex/worktrees"):
            profile+="(deny file-read* (subpath "+json.dumps(str(directory),ensure_ascii=False)+")) "
        env={"PATH":"/usr/bin:/bin","HOME":str(folder),"TMPDIR":str(folder),"LANG":"en_US.UTF-8"}
        commands=[("Tools/bind_trails.py",),("Tools/quiz_audit.py","summary")]
        if (app/"Tools/inquiry_book.py").exists():
            commands.append(("Tools/inquiry_book.py","--check"))
        for args in commands:
            cmd=["/usr/bin/sandbox-exec","-p",profile,sys.executable,"-E","-s","-B",*args]
            task=subprocess.run(cmd,env=env,cwd=app,capture_output=True,text=True,timeout=90)
            need(task.returncode==0,"Extracted check failed: "+task.stderr[-600:])
            if args[0]=="Tools/quiz_audit.py":
                need("questions 1008 mismatches 0 " in task.stdout,"Inspect the lesson comparison: "+task.stdout[-180:])
            print(task.stdout.strip(),flush=True)
        print("Source-only check passed without the repository, worktrees or network")


def run(build,read,prove=False):
    need(re.fullmatch(r"[a-zA-Z0-9][a-zA-Z0-9._-]*",build),"Use a build ID")
    d=ROOT/"Builds/Beta"/build
    rev=(d/"revision").read_text().strip()
    need(re.fullmatch(r"[a-f0-9]{40}",rev),"Expected full revision")
    git("merge-base","--is-ancestor",rev,"HEAD")
    entries=manifest(rev)
    file=d/"WorldTree-Unity-source.zip"
    need(file.resolve()==file,"Source archive may not be a link")
    if not read:
        with file.open("xb") as f:
            subprocess.run(["git","archive","--format=zip","--prefix="+PREFIX,rev,"--",*source_paths(rev)],cwd=ROOT,stdout=f,check=True)
        with zipfile.ZipFile(file,"a") as z:
            z.writestr(PREFIX+"OPEN-ME.md",instructions(rev))
    verify(file,rev,entries)
    if prove:
        prove_extracted(file)


if __name__=="__main__":
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument("build")
    ap.add_argument("--verify",action="store_true")
    ap.add_argument("--standalone",action="store_true",help="Exercise the extracted Unity data in an isolated macOS subprocess")
    args=ap.parse_args()
    os.umask(0o077)
    run(args.build,args.verify,args.standalone)
