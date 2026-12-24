"""Read-only director dashboard for the primary Mac checkout."""
import argparse
from datetime import datetime, timezone
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
import json
from pathlib import Path
import re
import subprocess
import threading
from urllib.parse import quote, urlsplit
import webbrowser

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
DOCS = {
    "criteria": "README.md",
    "ledger": "docs/beta/ORCA_02.md",
    "qa01": "docs/beta/QA.md",
    "qa02": "docs/beta/QA_02.md",
    "build01": "docs/beta/BUILD.md",
    "build02": "docs/beta/BUILD_02.md",
    "status": "docs/beta/STATUS.md",
    "roadmap": "docs/06_Roadmap.md",
    "orca": "docs/07_Orca.md",
}
BUILD_ID = r"0\.[0-9]+-[0-9a-f]{7,40}"
MEDIA = {
    "landscape": ("Evidence/endurance/02-plain.png", "산길과 수학의 초원"),
    "battle": ("Evidence/endurance/15-battle.png", "전투 시연"),
}


def read(path):
    try:
        return path.read_text(encoding="utf-8")
    except FileNotFoundError:
        return ""


def git(*args):
    result = subprocess.run(
        ["git", "--no-optional-locks", "-C", str(ROOT), *args],
        stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, text=True, timeout=8,
    )
    if result.returncode:
        raise RuntimeError("Git 조회 실패")
    return result.stdout.rstrip("\n")


def rows(markdown):
    for line in markdown.splitlines():
        if line.startswith("|") and line.endswith("|"):
            yield [cell.strip() for cell in line[1:-1].split("|")]


def iso(timestamp):
    return datetime.fromtimestamp(timestamp, timezone.utc).isoformat(timespec="seconds")


def sync_status():
    path = ROOT / git("rev-parse", "--git-common-dir") / "worldtree-sync/latest.log"
    if not path.is_file():
        return {"state": "동기화 기록 없음", "at": None}
    try:
        with path.open("rb") as stream:
            stream.seek(max(0, path.stat().st_size - 8192))
            lines = stream.read().decode("utf-8", errors="replace").splitlines()
        checked_at = path.stat().st_mtime
    except FileNotFoundError:
        return {"state": "동기화 기록 없음", "at": None}
    complete = bool(lines and lines[-1] == "cycle complete")
    state = "완료 기록" if complete else "완료 기록 미확인"
    if datetime.now(timezone.utc).timestamp() - checked_at > 360:
        state = "최근 동기화 미확인"
    return {"state": state, "at": iso(checked_at)}


def worktrees():
    result = []
    for entry in git("worktree", "list", "--porcelain", "-z").split("\0\0"):
        values = dict(field.partition(" ")[::2] for field in entry.split("\0") if field)
        if values.get("worktree"):
            result.append({
                "branch": values.get("branch", "분리된 HEAD").removeprefix("refs/heads/"),
                "commit": values.get("HEAD", "")[:7],
                "primary": Path(values["worktree"]) == ROOT,
            })
    return result


def builds(readme):
    result = []
    for build in dict.fromkeys(re.findall(r"Builds/Beta/(" + BUILD_ID + r")/", readme)):
        path = ROOT / "Builds/Beta" / build
        result.append({
            "id": build,
            "mac": (path / "Mac/WorldTree.app/Contents/Info.plist").is_file(),
            "simulator": (path / "Simulator/Unity-iPhone.xcodeproj").exists(),
            "ios": (path / "iOS/Unity-iPhone.xcodeproj").exists(),
            "guide": "build02" if build.startswith("0.2-") else "build01",
            "media": [
                {"key": key, "label": label, "url": f"/media/{quote(build)}/{key}"}
                for key, (relative, label) in MEDIA.items() if (path / relative).is_file()
            ],
        })
    return result


def snapshot():
    documents = {key: read(ROOT / path) for key, path in DOCS.items()}
    title_source = read(ROOT / "Assets/Core/Beta.cs")
    title = re.search(r'const string Title\s*=\s*"([^"]+)"', title_source)
    if not title:
        raise RuntimeError("게임 제목 설정을 확인할 수 없음")
    head = git("rev-parse", "refs/heads/main")
    # One ancestry scan classifies every visible submission against the same main.
    ancestors = set(git("rev-list", head).splitlines())
    refs = git("for-each-ref", "--format=%(refname:strip=3)%09%(objectname)%09%(committerdate:iso-strict)",
               "refs/remotes/hostinger/task/")
    ledger = {}
    batch = re.search(r"작업 묶음 \x60([^\x60]+)\x60", documents["ledger"])
    if batch:
        for row in rows(documents["ledger"]):
            if len(row) == 7 and row[3].startswith("task_"):
                ledger[f"task/{batch[1]}/{row[1]}"] = row[2]
    tasks = []
    for line in refs.splitlines():
        ref, commit, at = line.split("\t")
        parts = ref.split("/", 2)
        if len(parts) != 3:
            continue
        _, group, role = parts
        tasks.append({
            "group": group, "role": role, "commit": commit[:12], "at": at,
            "merged": commit in ancestors, "scope": ledger.get(ref),
        })
    tasks.sort(key=lambda task: task["at"], reverse=True)
    mac01 = {
        row[0][0]: row[1] for row in rows(documents["qa01"])
        if len(row) >= 4 and re.match(r"^[A-GKL](?:\s|$)", row[0])
    }
    criteria = [
        {"id": row[0], "action": row[1], "evidence": row[2],
         "mac01": mac01.get(row[0], "미기록")}
        for row in rows(documents["criteria"])
        if len(row) == 3 and re.fullmatch(r"[A-GKL]", row[0])
    ]
    commits = [
        dict(zip(("commit", "at", "message"), line.split("\t", 2)))
        for line in git("log", "--first-parent", "-12", "--format=%h%x09%cI%x09%s", head).splitlines()
    ]
    other = git("for-each-ref", "--format=%(objectname)", "refs/remotes/hostinger/main")
    relation = None
    if other:
        ahead, behind = git("rev-list", "--left-right", "--count", f"{head}...{other}").split()
        relation = {"ahead": int(ahead), "behind": int(behind), "commit": other[:7]}
    changes = git("status", "--porcelain=v1", "-z", "--untracked-files=normal", "--no-renames")
    return {
        "title": title[1], "checked": iso(datetime.now(timezone.utc).timestamp()),
        "head": head[:7], "relation": relation, "sync": sync_status(),
        "localChanges": len(changes.strip("\0").split("\0")) if changes else 0,
        "tasks": tasks, "ledgerCount": len(ledger), "criteria": criteria,
        "commits": commits, "worktrees": worktrees(), "builds": builds(documents["criteria"]),
        "documents": [key for key, value in documents.items() if value],
    }


class Handler(BaseHTTPRequestHandler):
    def log_message(self, *args):
        pass

    def reply(self, body, content_type, status=200):
        self.send_response(status)
        self.send_header("Content-Type", content_type)
        self.send_header("Content-Length", str(len(body)))
        self.send_header("Cache-Control", "no-store")
        self.send_header("X-Content-Type-Options", "nosniff")
        self.send_header("Content-Security-Policy", "default-src 'self'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; frame-ancestors 'none'; base-uri 'none'")
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self):
        port = self.server.server_port
        if self.headers.get("Host") not in {f"127.0.0.1:{port}", f"localhost:{port}"}:
            self.send_error(403)
            return
        path = urlsplit(self.path).path
        if path == "/":
            self.reply((HERE / "index.html").read_bytes(), "text/html; charset=utf-8")
        elif path == "/api":
            try:
                data = snapshot()
            except (OSError, RuntimeError, subprocess.SubprocessError, ValueError) as error:
                print(error, flush=True)
                self.reply(b'{"error":"snapshot unavailable"}', "application/json", 503)
                return
            self.reply(json.dumps(data, ensure_ascii=False).encode(), "application/json; charset=utf-8")
        elif path.startswith("/docs/") and (key := path.removeprefix("/docs/")) in DOCS:
            target = ROOT / DOCS[key]
            if target.resolve().is_relative_to(ROOT) and target.is_file():
                self.reply(target.read_bytes(), "text/plain; charset=utf-8")
            else:
                self.send_error(404)
        elif match := re.fullmatch(r"/media/(" + BUILD_ID + r")/([a-z]+)", path):
            build, key = match.groups()
            if key not in MEDIA:
                self.send_error(404)
                return
            target = ROOT / "Builds/Beta" / build / MEDIA[key][0]
            if not target.resolve().is_relative_to(ROOT / "Builds/Beta") or not target.is_file():
                self.send_error(404)
                return
            self.reply(target.read_bytes(), "image/png")
        else:
            self.send_error(404)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--port", type=int, default=8765)
    parser.add_argument("--open", action="store_true", help="open the dashboard in the default browser")
    options = parser.parse_args()
    with ThreadingHTTPServer(("127.0.0.1", options.port), Handler) as server:
        url = f"http://127.0.0.1:{server.server_port}/"
        print(url, flush=True)
        if options.open:
            threading.Thread(target=webbrowser.open, args=(url,), daemon=True).start()
        try:
            server.serve_forever()
        except KeyboardInterrupt:
            pass


if __name__ == "__main__":
    main()
