"""Rebuild from a verified source ZIP outside the project, then play a new Mac run.

This is deliberately opt-in. The Unity import uses the Mac's installed editor,
license and package caches. Only the game process is run with networking blocked.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import tempfile
import time
import zipfile

from atlas_proof import ROOT, check, need, verify_build
from payload_check import inspect


def launch(game, extracted, proof):
    # Keep the original installation and the newly imported Unity assets out
    # of the player's read scope. The new .app is in the temporary build tree.
    blocked = [ROOT, Path.home() / ".codex/worktrees"]
    blocked.extend(extracted / x for x in ("Assets", "Library", "Packages", "ProjectSettings", ".git"))
    policy = "(version 1) (allow default) (deny network*) "
    for folder in blocked:
        policy += "(deny file-read* (subpath " + json.dumps(str(folder), ensure_ascii=False) + ")) "
    (proof / "network.sb").write_text(policy)
    app = game / "Mac/WorldTree.app"
    subprocess.run(["codesign", "--verify", "--deep", "--strict", app], check=True)
    child = ["/usr/bin/sandbox-exec", "-p", policy, app / "Contents/MacOS/WorldTree",
             "-screen-fullscreen", "0", "-screen-width", "1194", "-screen-height", "834",
             "-logFile", proof / "player.log"]
    with (proof / "launcher.log").open("xb") as outfile:
        subprocess.run(child, cwd=extracted.parent, check=True, timeout=600,
                       env=dict(os.environ, WT_FILM="0", WT_PROOF=str(proof), WT_CASE="index"),
                       stdout=outfile, stderr=subprocess.STDOUT)


def rebuild(root, folder, job):
    # New, short-lived Git database for the archive's own reproducible
    # build script. No added remotes and no changes to the original repository.
    env = {k: v for k, v in os.environ.items() if not k.startswith(("GIT_", "WT_"))}
    def git(*args):
        return subprocess.check_output(["git", *args], cwd=folder, env=env, text=True).strip()
    git("init", "-q", "-b", "codex/restore")
    need(Path(git("rev-parse", "--show-toplevel")).resolve() == folder, "Wrong Git root")
    need(not git("remote") and not (folder / "Library").exists(), "Not an independent source import")
    git("add", "--", ".gitignore", "Assets", "Packages", "ProjectSettings",
        "Curriculum", "Tools", "Tests", "docs", "OPEN-ME.md")
    git("-c", "user.name=WorldTree Restore Test", "-c", "user.email=restore@example.invalid",
        "commit", "-q", "-m", "Build from verified source archive")
    revision = git("rev-parse", "HEAD")
    tracked = len(git("ls-files", "-z").rstrip("\0").split("\0"))
    need(not git("status", "--porcelain"), "Initial archive modifications")
    output = folder / "Builds/Beta/restore"
    print("Fresh archive ready,", tracked, "files including instructions", flush=True)
    with (job / "driver.log").open("xb") as log:
        proc = subprocess.run(["/bin/bash", "Tools/build-beta-mac.sh", "restore"],
                              cwd=folder, env=env, stdout=log, stderr=subprocess.STDOUT)
    stats = git("status", "--porcelain")
    (job / "status.txt").write_text(stats)
    if (output / "Mac.log").is_file():
        shutil.copyfile(output / "Mac.log", job / "unity.log")
    need(proc.returncode == 0 and not stats, "Check private driver and Unity logs in " + job.name)
    need((output / "revision").read_text().strip() == revision, "Revision changed during build")
    need(not git("remote") and folder not in root.parents and root not in folder.parents, "Unexpected remote or root")
    return output, tracked


def validate_saved(d, revision, edition, dest, job):
    """Repeat the log and package comparisons without launching Unity."""
    proof = job / "game"
    for folder in (dest, job, proof):
        need(folder.is_dir() and folder == folder.resolve(), "Missing local restore evidence")
    manifest = json.loads((dest / "summary.json").read_bytes())
    source = d / "WorldTree-Unity-source.zip"
    need(source == source.resolve() and manifest["revision"] == revision, "Wrong restored build")
    need(manifest["sourceSHA256"] == hashlib.sha256(source.read_bytes()).hexdigest(), "Different source ZIP")
    with zipfile.ZipFile(source) as z:
        need(sum(not f.is_dir() for f in z.infolist()) == manifest["tracked"], "Different ZIP contents")
    need(not (job / "status.txt").read_text().strip(), "Import changed source files")
    need("WT built StandaloneOSX " in (job / "driver.log").read_text(), "Missing Unity build")
    blocked = (proof / "network.sb").read_text()
    need(all(item in blocked for item in ("(deny network*)", str(ROOT), "/Assets", "/Library",
                                          "/Packages", "/ProjectSettings", "/.git")), "Unisolated test")
    need(manifest["game"] == check(proof, "index", edition), "Different gameplay trace")
    files = sorted(proof.glob("*.png")) + [proof / "play.log"]
    need({p.name for p in dest.glob("*.png")} == {p.name for p in files[:-1]}, "Different image set")
    for src in files:
        copy = dest / src.name
        need(src.resolve() == src and copy.resolve() == copy and src.read_bytes() == copy.read_bytes(),
             "Different capture " + src.name)
    original = inspect(d, targets=("mac",))
    for key in ("book", "bookBytes", "introStrings", "storyStrings", "clips"):
        need(manifest["embedded"][key] == original[key], "Restored content differs " + key)
    print("Rechecked archive, fresh import and gameplay", dest.name, manifest["game"]["captures"], "screens")


def main(build, label, verify=False):
    d, rev, edition = verify_build(build)
    need(re.fullmatch(r"restore[0-9]{2}", label), "Choose a new restoreNN label")
    dest = d / "Evidence" / label
    job = ROOT / "Builds/Dev/Source02" / label
    if verify:
        validate_saved(d, rev, edition, dest, job)
        return
    need(dest.resolve() == dest and not dest.exists() and job.resolve() == job, "Unexpected destination")
    job.mkdir(parents=True, exist_ok=False)
    archive = d / "WorldTree-Unity-source.zip"
    subprocess.run([sys.executable, "-B", ROOT / "Tools/source-snapshot.py", build,
                    "--verify", "--standalone"], cwd=ROOT, check=True)
    fingerprint = hashlib.sha256(archive.read_bytes()).hexdigest()
    with tempfile.TemporaryDirectory(prefix="WorldTree-source-", dir="/private/tmp") as tmp:
        folder = Path(tmp) / "WorldTree"
        need(folder.resolve() == folder and ROOT not in folder.parents, "Not independent")
        with zipfile.ZipFile(archive) as src:
            for item in src.infolist():
                relative = Path(item.filename)
                need(relative.parts[:1] == ("WorldTree",) and ".." not in relative.parts
                     and not relative.is_absolute(), "Unexpected archive path")
            members = sum(not item.is_dir() for item in src.infolist())
            src.extractall(tmp)
        need(hashlib.sha256(archive.read_bytes()).hexdigest() == fingerprint, "Archive changed")
        started = time.monotonic()
        game, tracked = rebuild(ROOT, folder, job)
        need(tracked == members, "Untracked files in extraction")
        seconds = round(time.monotonic() - started, 3)
        print("Rebuilt. Comparing textbook and music before play.", seconds, flush=True)
        original = inspect(d, targets=("mac",))
        restored = inspect(game, root=folder, targets=("mac",))
        for key in ("book", "bookBytes", "introStrings", "storyStrings", "clips"):
            need(restored[key] == original[key], "Restored content differs " + key)
        trial = Path(tmp) / "trial"
        trial.mkdir()
        proof = job / "game"
        try:
            launch(game, folder, trial)
        finally:
            shutil.copytree(trial, proof, symlinks=True)
        run = check(proof, "index", edition)
        result = dict(revision=rev, sourceSHA256=fingerprint, tracked=tracked,
                      seconds=seconds, game=run, embedded=restored)
    dest.mkdir()
    for img in sorted(proof.glob("*.png")) + [proof / "play.log"]:
        need(img.resolve() == img, "Unexpected capture link")
        shutil.copyfile(img, dest / img.name)
        need(img.read_bytes() == (dest / img.name).read_bytes(), "Evidence copy failed")
    with (dest / "summary.json").open("x") as out:
        json.dump(result, out, indent=2, ensure_ascii=False)
    validate_saved(d, rev, edition, dest, job)
    print("Restore PASS", tracked, "files,", run["checked"], "checks,", run["captures"], "screens")


if __name__ == "__main__":
    os.umask(0o077)
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("build")
    cli.add_argument("label", help="A fresh restoreNN, or the recorded label with --check")
    cli.add_argument("--check", action="store_true", help="Check an existing local run instead of building")
    opts = cli.parse_args()
    main(opts.build, opts.label, opts.check)
