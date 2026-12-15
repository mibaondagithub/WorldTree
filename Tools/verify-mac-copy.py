"""Make a local Mac archive and run a verified copy outside the Unity project."""
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys
import tempfile
import time
import zipfile


def require(value, explanation):
    if not value:
        raise ValueError(explanation)


def identity(folder):
    files = {}
    for p in sorted(folder.rglob("*")):
        name = str(p.relative_to(folder))
        if p.is_symlink():
            require(folder in p.resolve(strict=True).parents, "External symlink")
            files[name] = ("link", os.readlink(p))
        elif p.is_file():
            files[name] = (p.stat().st_size, digest(p))
    return files


def digest(path):
    h = hashlib.sha256()
    with path.open("rb") as file:
        for chunk in iter(lambda: file.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def check_signature(app):
    subprocess.run(["codesign", "--verify", "--deep", "--strict", app], check=True)


def prove(root, d, source, extracted, evidence):
    check_signature(extracted)
    files = identity(source)
    require(files == identity(extracted), "The archive changed a file")
    result = {"appFiles": len(files), "appBytes": sum(n for n, _ in files.values() if type(n) is int)}
    evidence.mkdir(exist_ok=False)
    # Deny networking and the original local project inputs only in this child.
    hidden = [root/p for p in ("Assets", "Library", "Packages", "ProjectSettings", ".git")]
    hidden += [d/"Mac", Path.home()/".codex/worktrees"]
    clauses = ["(version 1)", "(allow default)", "(deny network*)"]
    clauses.extend("(deny file-read* (subpath " + json.dumps(str(p), ensure_ascii=False) + "))" for p in hidden)
    policy = "\n".join(clauses) + "\n"
    (evidence/"network.sb").write_text(policy)
    args = ["/usr/bin/sandbox-exec", "-p", policy, extracted/"Contents/MacOS/WorldTree",
            "-screen-fullscreen", "0", "-screen-width", "1120", "-screen-height", "840",
            "-logFile", evidence/"player.log"]
    env = dict(os.environ, WT_CASE="portrait", WT_PROOF=str(evidence), WT_FILM="0")
    start = time.monotonic()
    with (evidence/"launch.log").open("xb") as log:
        with subprocess.Popen(args, cwd=extracted.parent, env=env, stdout=log, stderr=subprocess.STDOUT) as proc:
            title = evidence/"00-title.png"
            try:
                while time.monotonic()-start < 60 and proc.poll() is None:
                    if title.exists() and title.stat().st_size > 25000:
                        result["launchToTitleCaptureSec"] = round(time.monotonic()-start, 3)
                        break
                    time.sleep(.025)
                require(proc.wait(timeout=90) == 0, "Mac test process failed")
            except BaseException:
                if proc.poll() is None:
                    proc.kill()
                raise
    require("launchToTitleCaptureSec" in result, "Missing title capture")
    subprocess.run([sys.executable, "-B", root/"Tests/QA/edges.py", evidence, "portrait"], check=True)
    require((evidence/"pass.txt").read_text().split()[-1] == "portrait", "Missing completion flag")
    require(not any(k in (evidence/"player.log").read_text(errors="replace") for k in
                    ("Exception:", "WT test failure", "Shader error:", "Crash!!!")), "Runtime error")
    return result


def main():
    root = Path.cwd().resolve()
    tag = sys.argv[1]
    subprocess.run([sys.executable, "-B", root/"Tools/audit-products.py", tag], check=True)
    d = root/"Builds/Beta"/tag
    source = d/"Mac/WorldTree.app"
    archive = d/"WorldTree-macOS.zip"
    evidence = d/"Evidence"/(sys.argv[2] if len(sys.argv)>2 else "portable")
    require(evidence.parent.resolve() == d/"Evidence" and not evidence.exists(), "Use a fresh evidence folder")
    require(not archive.exists(), "Archive already exists")
    check_signature(source)
    with tempfile.TemporaryDirectory(dir=d, prefix="package-") as stage:
        draft = Path(stage)/archive.name
        subprocess.run(["ditto","-c","-k","--keepParent",source,draft],check=True)
        with zipfile.ZipFile(draft) as z:
            require(z.testzip() is None,"Archive integrity failure")
        with tempfile.TemporaryDirectory(prefix="worldtree-independent-") as working:
            subprocess.run(["ditto","-x","-k",draft,working],check=True)
            result = prove(root,d,source,Path(working)/source.name,evidence)
        result.update(archiveBytes=draft.stat().st_size, archiveSHA256=digest(draft),
                      revision=(d/"revision").read_text().strip())
        os.link(draft, archive)
        output = json.dumps(result, indent=2) + "\n"
        with (evidence/"summary.json").open("x") as target:
            target.write(output)
        print(output)


if __name__=="__main__":
    os.umask(0o077)
    main()
