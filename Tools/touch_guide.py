"""Bind bilingual instructions to the archived, synthetic game screens."""
from __future__ import annotations
import argparse
import hashlib
import json
from pathlib import Path
import re
import tempfile
from atlas_proof import ROOT, TABLET, check, need, screen_report, verify_build
from study_page import thumb

NAME = "WorldTree-0.2-Touch.html"
SOURCE = ROOT / "docs/beta/touch_02.txt"


def parse(text):
    """One action per row. Optional marks are percentages of the landscape screen."""
    routes, used = [], set()
    for number, row in enumerate(text.splitlines(), start=1):
        if not row.strip():
            continue
        parts = row.split("|")
        reason = f"Check touch instructions line {number}"
        need(all(p and p.strip() == p for p in parts), reason)
        if row.startswith("# "):
            name = parts[0][2:]
            need(len(parts) == 3 and re.fullmatch("[a-z]+", name) and
                 all(r["id"] != name for r in routes), reason)
            routes.append(dict(id=name, name=parts[1:], steps=[]))
            continue
        need(routes and len(parts) == 6 and parts[0] not in used and
             re.fullmatch(r"(journey|search|canopy|sky|resume|live)/[0-9]{2}-[a-z-]+", parts[0]), reason)
        used.add(parts[0])
        point = None
        if parts[1] != "-":
            point = list(map(float, parts[1].split(",")))
            need(len(point) == 4 and all(3 <= n <= 97 for n in point) and
                 all(0 < center - size/2 and center + size/2 < 100
                     for center, size in zip(point[:2], point[2:])), reason)
        routes[-1]["steps"].append(dict(photo=parts[0], point=point,
                                       label=parts[2:4], body=parts[4:]))
    need([r["id"] for r in routes] == ["field", "market", "summit", "sky", "tutor"], "Wrong routes")
    need([len(r["steps"]) for r in routes] == [16,14,21,13,7], "Incomplete routes")
    need(all(r["steps"][-1]["point"] is None for r in routes), "End of route")
    need(sum(s["point"] is not None for r in routes for s in r["steps"]) == 64, "Missing touch locations")
    # The final route alone changes device. Never illustrate a live reply
    # with the Simulator's saved hint, or a saved hint with a Mac reply.
    modes = ("journey", "search", "canopy", "sky", "resume")
    for trail, mode in zip(routes, modes):
        last = 0
        for index, step in enumerate(trail["steps"]):
            area, image = step["photo"].split("/")
            expected = "live" if mode == "resume" and index >= 5 else mode
            number = int(image[:2])
            need(area == expected and number > last, "Wrong source or order in " + trail["id"])
            last = number
    return routes


def sources(d, rev, version, routes):
    e = d / "Evidence"
    manifest = e / "verification.json"
    need(manifest.is_file() and manifest.resolve() == manifest, "Verification path")
    info = json.loads(manifest.read_bytes())
    need((info["revision"], info["edition"]) == (rev, version), "Guide and build differ")
    seen, paths = set(), {}
    for trail in routes:
        for step in trail["steps"]:
            key = step["photo"]
            mode, shot = key.split("/")
            sim = mode in TABLET
            accepted = info["simulator" if sim else "mac"][mode]
            label = accepted["label"]
            need(re.fullmatch(mode + r"(?:-r[1-9][0-9]*)?", label), "Unexpected run name")
            base = e / "Tablet" if sim else e
            alias = base / (mode + ".accepted")
            need(alias.resolve() == alias and not alias.is_symlink(), "Unexpected alias link")
            need(label == (alias.read_text().strip() if alias.exists() else mode), "Changed run")
            root = base / label
            need(root.resolve() == root, "Run link")
            if mode not in seen:
                result = screen_report(root, mode) if sim else check(root, mode, version)
                need(dict(label=label, **result) == accepted, "Run or screen mismatch " + mode)
                if not sim:
                    need(mode == "live" and result["hint"]["mode"] == "live", "Need a real Mac response")
                seen.add(mode)
            image = (root / "Screens" if sim else root) / (shot + ".png")
            need(image.is_file() and image.resolve() == image, "Missing photo " + key)
            paths[key] = image
    return paths


def render(d, rev, version):
    routes = parse(SOURCE.read_text())
    shots = sources(d, rev, version, routes)
    code = (ROOT / "Assets/Core/Beta.cs").read_text()
    title = re.search(r'const string Title\s*=\s*"([^"]+)"', code)[1]
    data = dict(revision=rev, title=title, edition=version, routes=routes, images={}, originals={})
    with tempfile.TemporaryDirectory(prefix="worldtree-touch-") as tmp:
        for key, path in shots.items():
            work = Path(tmp) / key.split("/")[0]
            work.mkdir(exist_ok=True)
            data["originals"][key] = hashlib.sha256(path.read_bytes()).hexdigest()
            data["images"][key] = thumb(path, work, 1340)
    raw = json.dumps(data, ensure_ascii=False, separators=(",",":")).replace("<",r"\u003c")
    template = (ROOT / "Tools/touch.html").read_text()
    need(template.count("@@RECORDS@@") == 1 and "connect-src 'none'" in template
         and "img-src data:" in template, "Non-local guide")
    html = template.replace("@@RECORDS@@", raw)
    need(html.count("data:image/jpeg;base64,") == 71 and "/Users/" not in html
         and "file:///" not in html and not re.search(r"<(?:iframe|audio|video|source)\b|<(?:img|script)\b[^>]*\bsrc=", html),
         "Unexpected link or output")
    return html.encode()


def make(d, revision, edition, dest, verify):
    need(dest.name == NAME and dest.resolve() == dest and dest.parent.is_dir(), "Guide path")
    need(verify or not dest.exists(), "Supply a new destination")
    content = render(d, revision, edition)
    if not verify:
        with dest.open("xb") as stream:
            stream.write(content)
    need(dest.read_bytes() == content, "Stale touch guide")
    print("Touch guide, 5 routes, 69 Simulator + 2 Mac photos", len(content),
          "bytes", hashlib.sha256(content).hexdigest())


if __name__ == "__main__":
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("build")
    cli.add_argument("--check", action="store_true")
    args = cli.parse_args()
    folder, revision, edition = verify_build(args.build)
    make(folder, revision, edition, folder / NAME, args.check)
