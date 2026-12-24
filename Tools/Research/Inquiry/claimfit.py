"""Development set cross-validation, one entire discipline omitted per fold."""
from pathlib import Path
import numpy as np,json,sys
def soft(x):
 z=np.exp(x-x.max(1,keepdims=True))
 return z/z.sum(1,keepdims=True)
def c(x):return x-x.mean(1,keepdims=True)
def stack(rows,kind):
 def col(k):return np.asarray([r[k]for r in rows],dtype=float)
 parts=[]
 for a in kind:
    if a in 'bte':
        z=col({'b':'errors','t':'detail','e':'examples'}[a])
        parts.extend([c(z)*.14,soft(z)])
    if a in 'qd':
        z=col('raw' if a=='q' else 'short')
        parts.extend([c(z)*.14,soft(z)])
    if a=='s':
        for k in ['peak','mean']:
            m=col(k)
            parts.extend([(m-.84)*17,c(m)*50,soft(m*85)])
    if a=='l':
        t=col('words')
        parts.extend([np.minimum(1,t),np.minimum(t,3)*.37])
    if a=='g':
        t=col('overlap')
        for j in [0,1]:
            z=t[:,j,:]
            parts.extend([z*2,c(z)*3,soft(z*10)])
    if a=='n':
        parts.extend([(col('n')[:,None]-25)*.044])
    if a=='f':
        parts.extend([col('flags'),col('cut')[:,None]])
    if a=='h':
        t=col('halves')
        z=t.max(1)
        parts.extend([c(z)*43,soft(z*85),np.abs(c(t[:,0])-c(t[:,1]))*18])
 return np.c_[np.hstack(parts),np.ones(len(rows))]
def fit(x,t,alpha):
 z=x[t];return np.linalg.solve(z.T@z+np.eye(z.shape[1])*alpha,z.T@np.eye(5)[y[t]])
def cross(code,alpha,full=False):
 x=stack(rows,code)
 pred=np.zeros((len(y),5),dtype=float)
 for z in set(fields):
    t=fields==z
    w=fit(x,~t,alpha)
    pred[t]=x[t]@w
 return pred
def metric(name,pred,full=False):
 labels=pred.argmax(1)
 cm=np.array([np.bincount(labels[y==k],minlength=5) for k in range(5)])
 print(name,np.sum(y==labels),round(100*np.mean(y==labels),2),cm.diagonal())
 if full:print(cm)
if __name__=='__main__':
 rows=[]
 for file in sorted(Path(__file__).parent.glob("measure[1-5].jsonl")):rows+=list(map(json.loads,file.open()))
 if len(sys.argv)>1:
    extra={r['id']:r for f in Path(__file__).parent.glob("alt[1-5].jsonl") for r in map(json.loads,f.open())}
    rows=[dict(r,**extra[r['id']])for r in rows if r['id']in extra]
 y=np.array([r['gold'] for r in rows])
 fields=np.array([r['code'] for r in rows])
 print(len(y),len(set(fields)))
 for key in ('raw','short'):metric(key,np.stack([r[key] for r in rows]),True)
 for k in (['q','d','t','e','teb','tebqd','sqdlnfg','sqdlnfgb','sqdlnfgt','sqdlnfge','sqdlnfgbte','sqdlnfghbte'] if len(sys.argv)>1 else ['s','q','d','qd','sq','sd','sqd','sql','sdl','sqld','sqldn','sqdlnf','sqdlnfg','sqdlnfgh']):
    metric(k,cross(k,7),k=='sqdlnfgh')
