"""Check one anonymous beta play.log or proof directory. Never echo input."""
import argparse
from collections import Counter
from pathlib import Path
import re

from catalog import HERE, ROOT, TOPICS, load, region

CASES = ("walk", "offline", "offline2", "short", "review", "live", "endurance")
ANSWERS = load(HERE / "solutions.json")
OPTIONS = {row["id"]: row["options"] for row in load(ROOT / "Tests/Blind/questions.json")}


class Invalid(ValueError):
    pass


def require(condition, reason):
    if not condition:
        raise Invalid(reason)


def fields(event):
    pairs = re.findall(r"(\w+)=([^\s]+)", event)
    require(len(dict(pairs)) == len(pairs), "duplicate field")
    return dict(pairs)


def parse(lines):
    events = []
    previous = -1
    for n, line in enumerate(lines, 1):
        match = re.fullmatch(r"(\d+(?:[.,]\d+)?)\s+WT (.+)", line.strip())
        require(match, f"line {n} is not an anonymous WT event")
        timestamp, event = match.groups()
        now = float(timestamp.replace(",", "."))
        require(now >= previous, f"time reversed at line {n}")
        previous = now
        events.append(event)
    require(events and events[-1] == "finish PASS", "missing successful finish")
    require(sum(e.startswith("finish ") for e in events) == 1, "multiple finishes")
    require(not any(e.startswith(("test failure", "touch expected")) for e in events),
            "failure or mismatched touch")
    return events


def ordered(events, expected):
    stream = iter(events)
    for marker in expected:
        require(any(e == marker for e in stream), "missing or out of order: " + marker)


def check_answers(rows, review, walked):
    route = [("v01", "60"), ("v01", "60")]
    if review:
        route.append(("u01", None))
    route.extend((qid, None) for qid in ("v01", "v03", "v01", "v02", "v03", "l03"))
    route.append(("d02", "144"))
    require(len(rows) == len(route), "answer count")
    solved = set()
    points = Counter()
    notes = stage = 0
    marks = set()
    # Six journey changes plus the first *walked* bridge crossing.
    progress = 7 if walked else 1
    for n, (line, (qid, wrong)) in enumerate(zip(rows, route), 1):
        prefix = f"answer {n}: "
        parts = line.split()
        require(len(parts) >= 5 and parts[1:3] == [f"act{n}", qid + ".1"], prefix + "attempt")
        value = wrong or ANSWERS[qid]["answer"]
        index = OPTIONS[qid].index(value)
        require(parts[3] == qid + "." + "abcd"[index], prefix + "choice")
        require(parts[4] == ("lose" if wrong else "win"), prefix + "grade")
        gain = not wrong and qid not in solved
        if gain:
            solved.add(qid)
            points[region(qid)] += 1
        if wrong:
            notes += 1
        progress += 1
        # Only a stage crossing adds a trait. Review reaches stage 2 in math.
        next_stage = sum(len(solved) * 8192 >= bound for bound in (8000, 16000, 32000))
        if next_stage > stage:
            marks.add(region(qid).title())
            stage = next_stage
        expected = dict(hint=str(qid == "v01" and n > 1 and points["physics"] == 0),
                        notes=str(notes), gate=str("v01" in solved), progress=str(progress),
                        new=str(gain), points=f'{points["math"]}/{points["physics"]}', stage=str(stage))
        data = fields(line)
        for key, value in expected.items():
            require(data.get(key) == value, prefix + key)
        traits = re.search(r"\btraits=(\w+(?:,\s*\w+)*)", line)
        require(traits and set(re.split(r",\s*", traits[1])) == (marks or {"None"}), prefix + "traits")
        if gain and qid == "v01":
            progress += 1 if walked else 2  # region, plus first wheel discovery


def check_learning(events, case, walked):
    review = case in ("offline2", "review")
    answers = [e for e in events if e.startswith("answer ")]
    check_answers(answers, review, walked)
    hints = [e for e in events if e.startswith("hint ")]
    require(len(hints) == 1 and hints[0].startswith("hint act1 "), "hint linkage")
    hint = fields(hints[0])
    require(hint.get("mode") == ("live" if case == "live" else "saved"), "hint mode")
    require(hint.get("source") == "time.seconds" and hint.get("suggested") in TOPICS.values(),
            "hint concept")
    require(hint.get("request") == "ask-1" and hint.get("ms", "").isdigit(), "hint metadata")
    warps = [e for e in events if e.startswith("warp ")]
    require(len(warps) == 1 and fields(warps[0]).get("destination") == "wheel"
            and fields(warps[0]).get("region") == "physics", "warp destination")
    require(re.search(r"pos=\(0[.,]000,\s*-?\d+[.,]\d+,\s*48[.,]000\)", warps[0]),
            "warp coordinates")
    ordered(events, ["checked three self-tests passed, fresh session", answers[0],
                     "checked 60 miss, single note, checkpoint, no perk",
                     *(["checked free Japanese committed through Input System"] if case == "live" else []),
                     hints[0], "checked mode & error linked to hint", answers[1],
                     "checked second miss suggests seconds",
                     *(["checked prerequisite returns, no shortcut"] if review else []),
                     answers[3 if review else 2], warps[0],
                     "checked first win to wheel; mastery separate",
                     "checked shortcut persists and camera returns", "checked transfer problem",
                     "checked different histories at 8000 XP",
                     "checked replayed question gives no extra reward", answers[-1],
                     "checked exam mastered with 4/5", "checked restart", "session physics",
                     "checked new start in canal, session clear"])


def validate(lines, directory=None, expected_case=None):
    events = parse(lines)
    headers = [e.split() for e in events if e.startswith("proof ")]
    require(len(headers) == 1 and len(headers[0]) == 4, "proof header")
    _, case, size, unity = headers[0]
    require(case in CASES and expected_case in (None, case), "scenario")
    require(re.fullmatch(r"[1-9]\d*x[1-9]\d*", size), "display dimensions")
    walked = case in ("walk", "offline", "offline2", "endurance")
    learning = case != "walk"
    sessions = [e for e in events if e.startswith("session ")]
    require(sessions == ["session math"] + ["session physics"] * learning, "sessions")
    require(events[0].startswith("proof "), "proof must start the trace")
    ordered(events, ["session math", "checked touch start"])
    restores = [e for e in events if e.startswith("restore ")]
    cycles = [e for e in events if e.startswith("endurance cycle ")]
    if case == "endurance":
        require(len(cycles) >= 3 and cycles == [f"endurance cycle {i+1}" for i in range(len(cycles))],
                "repeated endurance cycles")
        ordered(events, ["checked new start in canal, session clear", "checked endurance start",
                         *cycles, "checked ten minutes invariants"])
        extra = events[events.index("checked endurance start"):]
        require(not any(e.startswith("warp ") or "mode=live" in e for e in extra), "endurance shortcut or model")
        require(sum(e.startswith("answer ") and "new=True" in e for e in extra) == 2, "repeated reward")
    else:
        require(not cycles, "unexpected endurance cycles")
    require(len(restores) == int(walked) + 2 * learning + len(cycles) and
            all(fields(e).get("ok") == "True" for e in restores), "map restore")
    for event in restores:
        data = fields(event)
        for name, limit in (("d", 0.1), ("angle", 2)):
            value = data.get(name, "").replace(",", ".")
            require(re.fullmatch(r"\d+(?:\.\d+)?", value) and float(value) < limit,
                    "map drift")
    if walked:
        require(fields(restores[0]).get("progress") == "5", "first bridge and ridge history")
        ordered(events, [*(f"checked walk to {z} without warp" for z in (28, 48, 79)),
                         *(f"checked FORD {i}" for i in range(1, 7)),
                         "checked map orbit", "checked restore pose and progress",
                         "checked walk to -5 without warp", "checked round trip before lessons",
                         *(["checked three self-tests passed, fresh session"] if learning else [])])
    if learning:
        base = events[:events.index("checked endurance start")] if case == "endurance" else events
        check_learning(base, case, walked)
        ordered(base, [f"checked visible tails {n}" for n in (1, 2, 3)])
    else:
        require(not any(e.startswith(("warp ", "hint ", "answer ")) for e in events),
                "unexpected activity during walk")
    snapshots = set()
    for e in events:
        if not e.startswith("snapshot "):
            continue
        parts = e.split()
        require(len(parts) >= 3 and parts[2] == "True" and re.fullmatch(r"[\w-]+", parts[1]),
                "missing or malformed snapshot")
        name = parts[1]
        snapshots.add(name)
        if directory:
            with (directory / (name + ".png")).open("rb") as image:
                require(image.read(8) == b"\x89PNG\r\n\x1a\n", "invalid screenshot header")
    needed = {"00-title", "01-meadow"}
    if walked:
        needed.update(("02-plain", "05-canal", "06-ridge", "08-atlas", "11-home"))
    if learning:
        needed.update(("16-defeat", "19-advice", "25-warp", "26-shortcut", "30-twins",
                       "34-results", "39-new"))
        if walked:
            needed.update(("36-quests", "36-postcard"))
            ordered(base, ["checked exam mastered with 4/5", "checked postcard preserves progress", "tap field -> Field", "checked restart"])
        else:
            require("36-postcard" not in snapshots and "checked needs full trip to see postcard" in base, "premature postcard")
    require(needed <= snapshots, "missing key snapshots")
    if directory:
        marker = (directory / "pass.txt").read_text(encoding="utf-8").split()
        require(len(marker) >= 3 and marker[0] == unity and marker[-1] == case, "pass marker")
    return case


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("path", type=Path)
    parser.add_argument("--case", choices=CASES)
    args = parser.parse_args()
    folder = args.path if args.path.is_dir() else None
    try:
        with (folder / "play.log" if folder else args.path).open(encoding="utf-8-sig") as stream:
            result = validate(stream, folder, args.case)
    except Invalid as error:
        parser.exit(1, f"FAIL: {error}\n")
    except (OSError, UnicodeError):
        parser.exit(1, "FAIL: missing or unreadable evidence\n")
    print("Consistent WT events:", result, "(directory)" if folder else "(log only)")
