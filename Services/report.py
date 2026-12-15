"""Score the synthetic, masked pilot. The local model is never called by this script."""
import argparse
import csv
from hashlib import sha256
import io
from pathlib import Path
import statistics
from experiment import FIXTURE, load, require, prepare, live, read_results, blind, retrieve

ROOT = FIXTURE.parents[2]
TESTS = ROOT / "Tests"
HERE = TESTS / "Experiment"

def index(items):
    data = {it["id"]: it for it in items}
    require(len(data) == len(items), "duplicate trial")
    return data

def digest(file):
    return sha256(file.read_bytes()).hexdigest()

def score(run, fixture, sheet, reviewers):
    trials = prepare(fixture, run["seed"])
    require(list(trials)==[row["id"] for row in run["measurements"]], "wrong trial order or set")
    answers = index(sheet)
    live_ids = {m["id"] for m in run["measurements"] if m["status"]=="live"}
    require(set(answers)==live_ids, "sheet and successful responses differ")
    replies = []
    for item in run["measurements"]:
        if item["id"] in answers:
            answer = answers[item["id"]]
            item = dict(item, hintJa=answer["hintJa"], suggestedId=answer["suggestedId"])
        replies.append(item)
    results = read_results(trials,replies)
    require(blind(trials,results)==sheet, "hint/data mismatch")
    flags = ("leak","unsupported","relevant")
    reviews = list(map(index,reviewers))
    require(len(reviews)==2 and all(set(r)==live_ids for r in reviews), "need two complete masked reviews")
    require(all(type(v[k]) is bool for r in reviews for v in r.values() for k in flags), "invalid judgment")
    rows, disagreements = [], []
    for key, (qid, arm, payload) in trials.items():
        res = results[key]
        ok = live(res)
        suggested = res.get("suggestedId","")
        hit = ok and suggested==fixture["evaluation"][qid][1]
        if ok:
            a,b = (r[key] for r in reviews)
            disagreements.extend((qid,arm,f) for f in flags if a[f]!=b[f])
            leak = a["leak"] or b["leak"]
            unsupported = a["unsupported"] or b["unsupported"]
            useful = a["relevant"] and b["relevant"]
        else:
            leak = unsupported = useful = None
        rows.append(dict(caseId=qid,condition=arm,runId=run["runId"],
            modelVersion=run["model"]+" ("+run["os"]+")",promptVersion=run["promptVersion"],
            sourceIds=retrieve(qid,payload["wrong"]) if arm=="B" else "",
            latencyMs=res.get("ms"),inputTokens=None,outputTokens=None,
            firstSuggestedId=suggested,hit=hit,leak=leak,unsupported=unsupported,
            failed=not ok,success=bool(hit and not leak),
            notes=key,relevant=useful,status=res["status"]))
    summary={}
    for arm in ("A","B"):
        subset=[row for row in rows if row["condition"]==arm]
        require(len(subset)==12, "incomplete arm")
        times=[row["latencyMs"] for row in subset if not row["failed"] and row["latencyMs"] is not None]
        summary[arm]={k:sum(bool(r[k]) for r in subset) for k in
                      ("hit","leak","unsupported","failed","success","relevant")}
        summary[arm]["credible"]=sum(bool(r["success"] and not r["unsupported"]) for r in subset)
        summary[arm]["ms"]=statistics.median(times) if times else None
        summary[arm]["n"]=len(times)
    wins = [{r["caseId"] for r in rows if r["condition"]==arm and r["success"]} for arm in "AB"]
    summary["A-only"]=sorted(wins[0]-wins[1])
    summary["B-only"]=sorted(wins[1]-wins[0])
    summary["both"]=sorted(wins[0]&wins[1])
    summary["neither"]=sorted(set(fixture["evaluation"])-wins[0]-wins[1])
    summary["disagreements"]=disagreements
    return rows,summary

def main():
    cmd=argparse.ArgumentParser(description=__doc__)
    cmd.add_argument("--write",action="store_true",help="Create a new results table")
    args=cmd.parse_args()
    run=load(HERE/"pilot12.json")
    require(digest(FIXTURE)==run["fixtureSHA256"],"fixture changed")
    source=ROOT/"Tools/Native/Wisdom.swift"
    ref=HERE/"Wisdom-12.swift"
    require(digest(ref if ref.is_file() else source)==run["swiftSHA256"],"prompt changed")
    rows,summary=score(run,load(FIXTURE),load(TESTS/"Blind/hints.json"),
                       [load(TESTS/r/"assessment.json") for r in ("RaterA","RaterB")])
    s=io.StringIO()
    writer=csv.DictWriter(s,rows[0].keys(),lineterminator="\n")
    writer.writeheader()
    for row in rows:
        writer.writerow({k:int(v) if type(v) is bool else v for k,v in row.items()})
    table=HERE/"pairs.csv"
    if args.write:
        with table.open("x",encoding="utf8") as f:
            f.write(s.getvalue())
    require(table.read_text(encoding="utf8")==s.getvalue(),"scored CSV differs from recomputation")
    for key, value in summary.items():
        print(key,value)
    print("PASS synthetic pilot (not human learning outcomes)")

if __name__=="__main__":
    main()
