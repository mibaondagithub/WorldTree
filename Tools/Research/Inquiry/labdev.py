from pathlib import Path
import sys,json,subprocess as sp
d=Path("Builds/Dev/Inquiry")
sys.path.insert(0,"Services/Inquiry")
from solver import Solver,pair
m=Solver(d,d/'index')
c=sp.Popen(['bash','Tools/inquiry_observer.sh',sys.argv[1]],stdin=sp.PIPE,stdout=sp.PIPE,text=True)
for entry in json.loads(Path("Assets/Resources/Inquiry.json").read_text())["profiles"]:
 p=m.lib.items[entry["profileId"]]
 code=entry["fieldCode"]
 c.stdin.write(f"run\t{code}\tB\n")
 c.stdin.flush()
 data=json.loads(c.stdout.readline())
 for run in ("r3","r17") if code=="1.2" else ("r7",):
  q=dict(step="explain",variantId="B",runId=run,requestId="q9",**data)
  q.update(pair(q))
  m.reset()
  try:
   r=m.lab(q,p,entry["experimentJa"])
   print(code,run,data['change'],r.get('change','-'),m.tokens_out,flush=True)
  except Exception as e:print(type(e),e)
m.close()
c.stdin.write("stop\n");c.stdin.close();c.wait()
