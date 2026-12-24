from stories import *
import solver
print('count',len({normalize(r['title']) for r in model.lib.rows}))
for limit in [2,3,16]:
    forms={normalize(r['title']):r['title']+'　'+'。'.join(r['idea'].split('。')[:limit]) for r in model.lib.rows}
    solver.query_text=lambda s: forms[normalize(s)]
    hits=[]
    for i,r in enumerate(model.lib.rows):
        got=model.retrieve(r['title'])['leaves']
        hits.append((i in got,len(got)>0 and got[0]==i))
        if not hits[-1][-1]:print(limit,i,r['title'],got)
    print(limit,np.sum(hits,axis=0))
