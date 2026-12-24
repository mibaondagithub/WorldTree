from pathlib import Path
import json, subprocess, concurrent.futures, sys
d=Path(__file__).parent
o="/opt/worldtree-orca/bin/orca-ide"
import os
rid=os.environ["WORLDTREE_ORCA_RUN_ID"]
def start(r):
    def call(verb, args, name):
        dest=d/(r+"-"+name+".json")
        with dest.open("x") as out, (d/(r+"-"+name+".err")).open("x") as err:
            p=subprocess.run([o,"orchestration",verb,"--environment","local","--run",rid,*args,"--json"],stdout=out,stderr=err)
        if p.returncode: raise RuntimeError((verb,r,p.returncode))
        return json.loads(dest.read_text())["result"]
    created=call("task-create",["--task-title","atlas-20261215T125207Z "+r,"--spec-file",str(d/(r+".txt"))],"task")
    tid=created.get("taskId") or created.get("id") or created["task"]["id"]
    started=call("worker-start",["--task",tid,"--worktree","new-child","--name","wt125207-"+r,"--base-branch","origin/base/atlas-20261215T125207Z-review","--setup","skip","--agent","codex","--model","gpt-6.3-astra","--timeout-ms","120000"],"start")
    print(r,tid,started.get("dispatchId"),flush=True)
with concurrent.futures.ThreadPoolExecutor(max_workers=3) as pool:
    fs=[pool.submit(start,r) for r in ["forest","ballot","studio"]]
    for f in fs:
        try: f.result()
        except Exception as e: print("Needs inspection",str(e),flush=True)
