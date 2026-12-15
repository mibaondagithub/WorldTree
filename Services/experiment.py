"""Offline, paired experiment for the beta fixture. No model invocation."""
import argparse
import json
import math
from pathlib import Path
import random

FIXTURE = Path(__file__).resolve().parents[1] / "docs/beta/fixture.json"
CONCEPTS = ("time.seconds", "length.meters", "speed.average", "motion.distance")
CASES = {f"{prefix}0{i}" for prefix, count in zip("ulvd", (3, 3, 4, 2))
         for i in range(1, count + 1)}


def require(condition, message):
    if not condition:
        raise ValueError(message)


def retrieve(qid, wrong):
    if (qid, wrong) in {("v01", "60"), ("v02", "×"), ("v03", "90")}:
        return "time.seconds"
    return CONCEPTS["ulvd".index(qid[0])]


def prepare(fixture, seed):
    passages = {concept: text for concept, _, text, _ in fixture["review"]}
    require(tuple(passages) == CONCEPTS, "unexpected review concepts")
    rows = fixture["rows"]
    require(len(rows) == 12 and {row[0] for row in rows} == CASES, "invalid cases")
    trials = []
    for qid, _, prompt, choices, wrong, question, prior in rows:
        require(choices.count(wrong) == 1 and prior and question, "invalid fixture row")
        passage = passages[retrieve(qid, wrong)]
        require(passage, "missing evidence")
        for arm in "AB":
            payload = dict(prompt=prompt, choices=choices, wrong=wrong, question=question,
                           prior=prior if arm == "B" else "",
                           evidence=passage if arm == "B" else "", candidates=list(CONCEPTS))
            trials.append((qid, arm, payload))
    rng = random.Random(seed)
    rng.shuffle(trials)
    return {f"{rng.getrandbits(64):016x}": trial for trial in trials}


def read_results(trials, rows):
    results = {}
    require(isinstance(rows, list) and rows, "supply actual run records")
    for row in rows:
        key = row["id"]
        require(key in trials and key not in results, "unknown or duplicate run")
        require(row["status"] in ("live", "failed", "timeout", "rejected", "saved"),
                "invalid status")
        for field in ("ms", "tokens"):
            value = row.get(field)
            if value is not None:
                require(type(value) in (int, float) and math.isfinite(value) and value >= 0
                        and (field != "tokens" or type(value) is int), "invalid measurement")
        results[key] = row
    return results


def live(row):
    return (row.get("status") == "live" and isinstance(row.get("hintJa"), str)
            and 0 < len(row["hintJa"].strip()) and len(row["hintJa"]) <= 160
            and row.get("suggestedId") in CONCEPTS)


def blind(trials, results):
    ratings = []
    for key, (_, _, payload) in trials.items():
        row = results.get(key, {})
        if live(row):
            view = {k: payload[k] for k in ("prompt", "choices", "wrong", "question")}
            view.update(hintJa=row["hintJa"], suggestedId=row["suggestedId"])
            ratings.append(dict(id=key, **view, leak=None, unsupported=None))
    return sorted(ratings, key=lambda r: r["id"])


def tally(trials, results, ratings, evaluation):
    expected = blind(trials, results)
    require(len(ratings) == len(expected), "incomplete ratings")
    flags = {}
    for view, rating in zip(expected, sorted(ratings, key=lambda r: r["id"])):
        require(all(type(rating[k]) is bool for k in ("leak", "unsupported")),
                "both ratings must be true or false")
        require(rating == dict(view, leak=rating["leak"], unsupported=rating["unsupported"]),
                "rating does not match this run")
        flags[rating["id"]] = rating

    summary = {}
    for group in "AB":
        counts = dict(planned=12, missing=0, failed=0, live=0, recommended=0,
                      leak=0, unsupported=0, clean_recommended=0)
        measures = {"ms": [], "tokens": []}
        for key, (qid, arm, _) in trials.items():
            if arm != group:
                continue
            row = results.get(key, {})
            for field, values in measures.items():
                if row.get(field) is not None:
                    values.append(row[field])
            if not live(row):
                counts["failed"] += 1
                counts["missing"] += int(not row)
                continue
            counts["live"] += 1
            good = row["suggestedId"] == evaluation[qid][1]
            counts["recommended"] += good
            leak, unsupported = flags[key]["leak"], flags[key]["unsupported"]
            counts["leak"] += leak
            counts["unsupported"] += unsupported
            counts["clean_recommended"] += good and not (leak or unsupported)
        for field, values in measures.items():
            counts[field] = dict(n=len(values), mean=sum(values) / len(values) if values else None)
        counts["recommendation_rate"] = counts["recommended"] / counts["planned"]
        counts["clean_rate"] = counts["clean_recommended"] / counts["planned"]
        summary[group] = counts
    return summary


def write(path, data):
    with path.open("x", encoding="utf-8") as stream:
        json.dump(data, stream, ensure_ascii=False, indent=2)
        stream.write("\n")


def load(path):
    return json.loads(path.read_text(encoding="utf-8"))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=("prepare", "blind", "tally"))
    parser.add_argument("directory", type=Path)
    parser.add_argument("--seed", type=int, default=20261215)
    args = parser.parse_args()
    root = args.directory
    fixture = load(FIXTURE)
    trials = prepare(fixture, args.seed)
    manifest = root / "private.json"
    if args.action == "prepare":
        root.mkdir(parents=True, exist_ok=False)
        (root / "requests").mkdir()
        write(manifest, {"seed": args.seed, "order": list(trials)})
        for key, (_, _, payload) in trials.items():
            write(root / "requests" / (key + ".json"), payload)
        return
    require(load(manifest) == {"seed": args.seed, "order": list(trials)}, "seed/order mismatch")
    for key, (_, _, payload) in trials.items():
        require(load(root / "requests" / (key + ".json")) == payload, "changed request")
    results = read_results(trials, load(root / "results.json"))
    sheet = root / "ratings.json"
    if args.action == "blind":
        write(sheet, blind(trials, results))
    else:
        summary = tally(trials, results, load(sheet), fixture["evaluation"])
        print(json.dumps(summary, indent=2))


if __name__ == "__main__":
    main()
