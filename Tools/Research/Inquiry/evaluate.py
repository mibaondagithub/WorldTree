from devwheel import *
from semantics import *
exec(Path('Builds/Dev/Inquiry/setup/numeric.py').read_text())
data=np.load(d/'setup'/'wheel_dev.npz')
x,u,z=np.array(data['e']),np.array(data['u']),data['z']
record='入力 120 W　軸 90 W　残り 30 W'
ys=np.repeat(np.arange(5),22)
xx=np.eye(5)[ys]
def show(score,idx,out=False):
 hit=(np.argmax(score,axis=1)==ys)
 print(idx,hit.sum(),(hit.reshape((5,-1))).sum(axis=1))
 if out:
  for j in np.flatnonzero(~hit):print(str(j),ys[j],score[j].argmax(),items[j][1])
# nearest neighbour
mat=x@u.T
np.fill_diagonal(mat,-1)
emb=np.array([[np.mean(np.sort(v[k::1])[::-1][:3]) for k in []] for v in mat])
emb=np.array([[np.mean(np.sort(v[ys==i])[::-1][:2])for i in range(5)]for v in mat])
show(emb,0)
def normalize_cols(m):
 return (m-m.mean(axis=0))/np.maximum(m.std(axis=0),.01)
def loo(m,reg):
 h=m@np.linalg.solve(m.T@m+np.eye(m.shape[1])*reg,m.T) if m.shape[1]<m.shape[0] else np.eye(len(m))-reg*np.linalg.inv(m@m.T+np.eye(len(m))*reg)
 return (h@xx-np.diag(h)[:,None]*xx)/(1-np.diag(h)[:,None])
wv=np.array([wheel_signals(plain(t),None,record)for _,t in items])
words=np.array([[a,b,a*b,c,int(not(a or b or c))]for a,b,c in wv])
show(words+np.array([0,0,.1,2,.01]),1)
e=normalize_cols(emb)
f=normalize_cols(z-z.mean(axis=1,keepdims=True))
r=normalize_cols(x)
for features in [r,words*8,np.hstack((r*.5,words*9,e*3,f*4)),np.hstack((r*.15,words*7,e*3,f*3)),np.hstack((r*.15,words*9,e*1,f*1))]:
 show(loo(features,52),2)
show(np.array([[a,b,a*b*1.6,c*4,int(not(a or b or c))*.48]for a,b,c in wv])*2+e*.53+f*.22,3,True)
m.close()
