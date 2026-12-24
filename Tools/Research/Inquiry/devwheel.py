from pathlib import Path
import sys,json
sys.path.insert(0,"Services/Inquiry")
from solver import Solver
from semantics import LABELS,signals,plain
import numpy as np
d=Path("Builds/Dev/Inquiry")
train=json.loads(Path('Curriculum/Inquiry/Practice/wheel_utterances.json').read_text())
items=[(i,t)for i,name in enumerate(LABELS)for t in train[name]]
m=Solver(d,d/'index')
code="inq.1.3.v1"
p=m.lib.items[code]
lex=m.lib.lexicon[code]
if __name__=='__main__':
  qs=[t for i,t in items]
  db=m.enc.e5(qs,False)
  x=[];logit=[];scores=[];orig=[]
  for j,(i,t) in enumerate(items):
    m.reset()
    ret=m.teach({'observationB':'入力 120 W　軸 90 W　残り 30 W'},p,t)
    raw=np.array(m.last_logits)
    v=m.enc.e5([t],True)[0]
    x.append(v);logit.append(raw);orig.append(LABELS.index(ret['label']))
    if (j+1)%22==0:print(i,sum(y==i for y in orig[-22:]),'out of 22',flush=True)
  np.savez(d/'setup'/'wheel_dev.npz',e=x,o=orig,u=db,z=logit)
  m.close()
