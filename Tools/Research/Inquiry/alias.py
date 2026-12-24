from stories import *
from spellings import READING
import solver
for limit in [1,2]:
    forms={normalize(r['title']):'　'.join(filter(None,[r['title'],model.lib.readings.get(r['ref']),READING.get(r['ref']),r['idea'].split('。')[0] if limit==2 else None])) for r in model.lib.rows}
    solver.query_text=lambda s: forms[normalize(s)]
    hits=[]
    for i,r in enumerate(model.lib.rows):
        got=model.retrieve(r['title'])['leaves']
        hits.append((i in got,len(got)>0 and got[0]==i))
        if not hits[-1][-1]:print(limit,i,r['title'],got,forms[normalize(r['title'])][:100])
    print(limit,np.sum(hits,axis=0))
