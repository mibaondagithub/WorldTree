"""Read the beta's literal C# data tables without running Unity."""
import json
import re
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
TOPICS = dict(u="time.seconds", l="length.meters", v="speed.average", d="motion.distance")


def load(path):
    return json.loads(path.read_text(encoding="utf-8"))


def region(qid):
    return "math" if qid.startswith("u") or qid in ("l01", "l02", "v01") else "physics"


def trials_tables():
    code = (ROOT / "Assets/Battle/Trials.cs").read_text(encoding="utf-8")
    # Restrict extraction to literal argument lists. Missing/changed forms fail
    # the caller's ID coverage check instead of quietly skipping the record.
    literal = r'"(?:[^"\\]|\\.)*"'
    args = rf'{literal}(?:\s*,\s*{literal})+'
    lessons = [json.loads("[" + group + "]")
               for group in re.findall(rf'\bMake\s*\(\s*({args})\s*\)', code)]
    pairs = re.findall(rf'{{\s*({literal})\s*,\s*\(\s*({args})\s*\)\s*}}', code)
    keys = [json.loads("[" + key + "," + group + "]") for key, group in pairs]
    return lessons, keys
