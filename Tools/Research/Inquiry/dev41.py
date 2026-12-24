from pathlib import Path
import sys
root=Path(__file__).resolve().parents[4]
sys.path[:0]=[str(root/'Services/Inquiry'),str(root/'Tools')]
from calibrate_concepts import *
from encoders import Encoders
import re,unicodedata
import collections, time, pickle, itertools
folder=Path(__file__).parent
SRC=ROOT/'Services/Inquiry'
lib=Library(HOME/'index')
items={r['fieldCode']:r for r in json.loads((ROOT/'Assets/Resources/Inquiry.json').read_bytes())['profiles']}
cfg=json.loads((SRC/'concept-calibration.json').read_bytes())
author=cfg['examples']
def raw_rows():
    return {r['id']:r for r in map(json.loads,(folder/'fields01.jsonl').open())}
def cached():
    path=folder/'dev41-v1.pickle'
    if not path.exists():
        enc=Encoders(HOME/'models')
        rows=add_context(enc,author,raw_rows())
        for r,tup in zip(rows,tags(author)):
            k,g,f,l,t=tup
            assert r['id']==k and r['code']==f and l==r['gold']
            r.update(text=t,g=g)
        with path.open('xb')as fd:pickle.dump(rows,fd)
    else:
        with path.open('rb')as fd:rows=pickle.load(fd)
    return rows
def metric(name,probs,rows,debug=0):
    y=np.array([r['gold'] for r in rows])
    picks=probs.argmax(1)
    table=np.bincount(y*5+picks,minlength=25).reshape(5,5)
    print(name,np.trace(table),table.diagonal(),flush=True)
    if debug:
        print(table)
        for r,p,q in zip(rows,picks,probs):
            if r['gold']!=p and debug>1:print(r['code'],r['gold'],'=>',p,round(float(q[p]-q[r['gold']]),2),r['text'])
def test(x,rows,penalty=9):
    y=np.array([r['gold']for r in rows])
    f=np.array([r['code']for r in rows])
    scores=np.zeros((len(x),5))
    for key in np.unique(f):
        mask=f==key
        scores[mask]=x[mask]@fit(x[~mask],y[~mask],penalty)
    return scores
if __name__=='__main__':
    rows=cached()
    metric('base',test(ix.design(rows),rows),rows,2)
