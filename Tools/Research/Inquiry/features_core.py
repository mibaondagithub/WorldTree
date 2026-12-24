import numpy as np, json, sys
from pathlib import Path
import claimfit as cf
import re
def fetch(groups,need=True):
    rows=[]
    for n in groups:
        data=Path(__file__).parent
        def values(tag):return {r['id']:r for r in map(json.loads,(data/f'{tag}{n}.jsonl').open())}
        if need and not (data/f'pair{n}.jsonl').exists():continue
        links=values("pair") if (data/f'pair{n}.jsonl').exists() else {}
        if n<=5:
            main=values("measure"); extra=values("alt")
            for key in main:
                if need and key not in links:continue
                rows.append(main[key]|extra[key]|links.get(key,{})|dict(group=n))
        else:rows.extend(r|dict(group=n)for r in links.values())
    return rows

def expanded(rows,code):
    u=cf.stack(rows,code) if code!="p" else np.ones((len(rows),1))
    def col(k):return np.array([r[k]for r in rows])
    parts=[u]
    if "p"in code:
        t=col('pair').reshape(len(u),3,3)
        for j in range(3):
            z=t[:,j,:]
            parts.extend([cf.c(z)*.17,cf.soft(z)])
    if "j"in code:
        peak=col("peak");near=col("mean")
        word=np.clip(col("words"),0,1)
        gram=col('overlap').mean(1)
        for v in (peak*55,near*70,gram*6):
            parts.extend([np.minimum(v[:,0],v[:,1])-v[:,3],v[:,2]-v[:,:2].max(1),np.abs(v[:,0]-v[:,1]),np.maximum(v[:,3],v[:,4])-v[:,:3].max(1)])
        parts.extend([word[:,0]*word[:,1],cf.soft(peak*75)*cf.soft(gram*9)])
    if "r"in code:
        for k in ['otherP','otherM']:
            z=col(k)
            parts.extend([cf.c(z)*35,cf.soft(z*72)])
        t=col('otherG')
        for j in (0,1):
            z=t[:,j,:]
            parts.extend([cf.c(z)*3,cf.soft(z*10)])
    return np.column_stack(parts)
def cv(x,y,fields,alpha=6.,mode='lin'):
    if mode=='lin':X=x@x.T
    elif mode=='quad':X=x@x.T;X=X*(1+X/np.median(X.diagonal()))
    else:
        X=x@x.T
        X=np.exp((2*X-X.diagonal()[:,None]-X.diagonal()[None,:])/(2*float(mode)**2))
    W=np.linalg.inv(X+np.eye(len(X))*alpha)
    z=np.eye(5)[y]
    offsets=W@z
    pred=np.zeros_like(z)
    for f in np.unique(fields):
        keep=fields==f
        pred[keep]=z[keep]-np.linalg.solve(W[keep][:,keep],offsets[keep])
    return pred
if __name__=='__main__':
    rows=fetch(range(1,12))
    print(len(rows))
    y=np.array([r['gold'] for r in rows])
    fields=np.array([r['code'] for r in rows])
    cf.y=y
    for code in ['sqdlnfghbte','p','sqdp','sdp','sqdlnfghp','sqdlnfghbtep','sqdlnfghbtepj','sqdlnfghpj']:
        x=expanded(rows,code)
        for mode in ('lin','quad'):
            cf.metric(code+mode,cv(x,y,fields,8.,mode),code=='sqdlnfghbtepj'and mode=='lin')
