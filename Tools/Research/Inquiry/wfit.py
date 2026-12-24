from devwheel import *
import water
data=np.load(d/'setup'/'wheel_dev.npz')
record='入力 120 W　軸 90 W　残り 30 W'
x=np.array([water.features(t,record,data['e'][j],data['z'][j])for j,(i,t)in enumerate(items)])
ys=np.repeat(np.arange(5),22)
for penalty in [.1,.64,1.6,5.]:
 h=x@x.T
 H=h@np.linalg.inv(h+np.eye(len(h))*penalty)
 y=np.eye(5)[ys]
 mtx=(H@y-np.diag(H)[:,None]*y)/(1-np.diag(H)[:,None])
 print(penalty, np.sum(mtx.argmax(axis=1)==ys),[(j,ys[j].item(),v.argmax().item()) for j,v in enumerate(mtx) if v.argmax()!=ys[j]][:14])
m.close()
