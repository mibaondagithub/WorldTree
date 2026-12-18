"""Train a frozen linear readout. No exam, learner data or answer keys."""
from pathlib import Path
from hashlib import sha256
import json, argparse, sys, numpy as np
ROOT=Path(__file__).resolve().parents[1]
HOME=ROOT/'Builds/Dev/Inquiry'
SRC=ROOT/'Services/Inquiry'
sys.path.insert(0,str(SRC))
import water
from solver import Solver
from semantics import LABELS
def sha(path):return sha256(path.read_bytes()).hexdigest()
def run():
    ap=argparse.ArgumentParser()
    ap.add_argument("--out",type=Path,required=True)
    p=ap.parse_args()
    src=ROOT/'Curriculum/Inquiry/Practice/wheel_utterances.json'
    bank=json.loads(src.read_text())
    cases=[(i,t)for i,k in enumerate(LABELS)for t in bank[k]]
    assert set(bank)==set(LABELS)and len({t for i,t in cases})==len(cases)==110
    s=Solver(HOME, HOME/'index')
    prof=s.lib.items['inq.1.3.v1']
    record="入力 120 W　軸 90 W　残り 30 W"
    x=[];y=[];base=[]
    try:
        for i,text in cases:
            s.reset()
            s.teach_logits(dict(observationB=record),prof,text)
            assert s.tokens_out==1 and 'decoder' in s.diagnostics
            q=s.enc.e5([text],True)[0]
            x.append(water.features(text,record,q,s.last_logits))
            y.append(i)
            base.append(int(np.argmax(s.last_logits)))
    finally:s.close()
    y=np.asarray(y);x=np.asarray(x)
    # Analytic leave-one-out predictions for a fixed, regularized linear model.
    h=x@x.T
    H=np.linalg.solve(h+np.eye(len(x))*.64,h)
    labels=np.eye(5)[y]
    pred=(H@labels-labels*np.diag(H)[:,None])/(1-np.diag(H)[:,None])
    report={'revision':water.VERSION,'n':len(cases),'source':sha(src),'featureSha':sha(SRC/'water.py'),
            'labels':list(LABELS),'penalty':.64,'shots':1,'rawHits':int(np.sum(y==base)),
            'looHits':int(np.sum(y==pred.argmax(axis=1)))}
    print(report,flush=True)
    report['weights']=water.train(x,y).round(9).tolist()
    with p.out.open('x') as f:json.dump(report,f,separators=(',',':'))
if __name__=='__main__':run()
