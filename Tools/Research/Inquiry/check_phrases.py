from pathlib import Path
import sys,json,numpy as np
rows=[];fields=[]
for p in map(json.loads,Path('Builds/Dev/Inquiry/setup/phrase_out.jsonl').open()):
  rows.extend(p['rows']);fields.extend([p['k']]*5)
def col(k):return np.array([r[k]for r in rows])
y=col('gold')
def report(name,pred,full=False):
 mat=np.array([np.bincount(pred[y==k],minlength=5) for k in range(5)])
 print(name,len(y),np.sum(y==pred),round(100*np.mean(y==pred),2),mat.diagonal())
 if full:print(mat)
def center(x):return (x-x.mean(1,keepdims=True))
def score(x):return np.exp(x-x.max(1,keepdims=True))/np.exp(x-x.max(1,keepdims=True)).sum(1,keepdims=True)
def features(kind):
 parts=[]
 for k in kind:
    if k=='s':
        for u in ['peak','mean']:
            z=col(u)
            parts.extend([(z-.84)*24,center(z)*63,score(z*90)])
    if k=='l':parts.extend([np.minimum(1,col('words')),np.minimum(3,col('words'))*.45])
    if k=='q':parts.extend([center(col('raw'))*.15,score(col('raw'))])
    if k=='d':parts.extend([center(col('short'))*.15,score(col('short'))])
    if k=='n':parts.extend([(col('n')[:,None]/29-.84)])
 return np.c_[np.hstack(parts),np.ones(len(rows))]
fields=np.array(fields)
def fit(x,t,alpha):
 z=x[t];return np.linalg.solve(z.T@z+np.eye(z.shape[1])*alpha,z.T@np.eye(5)[y[t]])
def cross(code,alpha,full=False):
 x=features(code);pred=np.zeros(len(y),dtype=int)
 for z in set(fields):
    t=fields==z;w=fit(x,~t,alpha);pred[t]=(x[t]@w).argmax(1)
 report(code,pred,full)
if __name__=='__main__':
 report('raw',col('raw').argmax(1))
 report('alt',col('short').argmax(1))
 report('cur',col('guessed'),True)
 for code in ['s','q','d','qd','sl','sq','sqd','sql','sqld','sqldn','sqdn']:
    cross(code,4,code=='sqld')
