from stories import *
qs=[r['title']for r in model.lib.rows]
for first in [0,1]:
  terms=[s if not first else s+'　'+r['idea'].split('。')[0] for s,r in zip(qs,model.lib.rows)]
  v=model.enc.e5(terms,True)
  scores=v@model.lib.documents().T
  for i,w in enumerate(scores):
      if not first:
          r=model.retrieve(terms[i])
          if r['leaves'] and r['leaves'][0]==i:continue
          print(i,terms[i],r['leaves'])
      elif w.argmax()!=i:print('diff',i,w.argmax(),terms[i])
  print('all',np.sum(scores.argmax(1)==np.arange(336)))
