"""Check the locked Japanese inquiry trials with the standard library only."""
from collections import Counter
from hashlib import sha256
import json
from pathlib import Path
import re

DIGEST = "4a342bae890154c166e895f5944e848549f33ad0afe87d1785d2e626f2dbf9b4"
COUNTS = {"R01": 30, "B11": 30, "L18": 12}


def require(condition, message):
    if not condition:
        raise ValueError(message)


def check(exam):
    require(exam.keys() == COUNTS.keys(), "unexpected suites")
    questions = set()
    for suite, count in COUNTS.items():
        rows = exam[suite]
        require(isinstance(rows, list) and len(rows) == count, suite)
        ids = {f"{suite}-{i:02}" for i in range(1, count + 1)}
        fields = {"id", "q", "expected"}
        if suite == "R01":
            fields.add("kind")
        for row in rows:
            require(row.keys() == fields and row["id"] in ids, f"{suite} fields or ID")
            ids.remove(row["id"])
            q = row["q"]
            require(isinstance(q, str) and q == q.strip() and q.isprintable()
                    and len(q.encode("utf-16-le")) <= 130 and re.search("[ぁ-んァ-ヶ一-龯]", q)
                    and q not in questions, f"{row['id']} question")
            questions.add(q)

    balance = Counter()
    addresses = set()
    for row in exam["R01"]:
        targets = row["expected"]
        if row["kind"] == "none":
            require(targets == [], row["id"])
            continue
        require(isinstance(targets, list) and len(targets) == 1, row["id"])
        address = targets[0]
        match = re.fullmatch(r"([1-6])\.([1-9][0-9]*)/([0-7])", address)
        require(match and address not in addresses, row["id"])
        group, field, height = map(int, match.groups())
        require(field <= (7, 11, 5, 5, 9, 5)[group - 1], row["id"])
        addresses.add(address)
        balance[group, row["kind"]] += 1
    require(balance == {(g, k): 2 for g in range(1, 7) for k in ("term", "paraphrase")},
            "R01 group and kind balance")
    require(len({a[-1] for a in addresses}) > 1, "R01 heights")

    labels = ("both", "missing_a", "missing_b", "contradiction", "abstain")
    require(Counter(r["expected"] for r in exam["B11"]) == dict.fromkeys(labels, 6),
            "B11 label balance")
    require(Counter(r["expected"] for r in exam["L18"]) ==
            dict(B=2, D=2, E=2, F=2, G=1, H=2, I=1), "L18 variant balance")


if __name__ == "__main__":
    raw = Path(__file__).with_name("exam.json").read_bytes()
    check(json.loads(raw))
    require(sha256(raw).hexdigest() == DIGEST, "exam.json differs from locked trials")
    print("OK R01=30 B11=30 L18=12")
