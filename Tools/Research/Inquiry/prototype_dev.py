from pathlib import Path
import json,sys,unicodedata
import numpy as np
ROOT=Path.cwd();d=ROOT/'Builds/Dev/Inquiry'
sys.path.insert(0,str(ROOT/'Services/Inquiry'))
import semantics,interpret
from solver import Solver
from features_core import expanded,cv,fetch,cf

def measurements():
    sets=[{},{}]
    for i in range(1,12):
        bank=sets[int(i>5)]
        for row in json.load(open(f'Curriculum/Inquiry/Practice/claims{i}.json')):
            bank[row['code']]=[[unicodedata.normalize('NFKC',t.strip()) for t in row[k]] for k in semantics.LABELS]
    m=Solver(d,d/'index')
    extra={}
    for code in sets[0]:
        for g in range(2):
            model,others=sets[g][code],sets[1-g][code]
            values=m.enc.e5([t for group in others for t in group],False).reshape(5,2,384)
            for label,key in enumerate(semantics.LABELS):
                for j,t in enumerate(model[label]):
                    vec=m.enc.e5([t],True)[0]
                    sim=values@vec
                    otherG=[interpret.exact_overlap(semantics.plain(t),others,n) for n in (1,2)]
                    extra[f'{g}:{code}-{label}-{j}']=dict(otherP=sim.max(1).tolist(),otherM=sim.mean(1).tolist(),otherG=otherG)
    m.close()
    (d/'setup/proto.json').write_text(json.dumps(extra))
if __name__=='__main__':
 if not (d/'setup/proto.json').exists():measurements()
 extra=json.loads((d/'setup/proto.json').read_text())
 rows=fetch(range(1,12))
 for r in rows:
    r.update(extra[str(int(r['group']>5))+':'+r['id']])
 y=np.array([r['gold'] for r in rows])
 f=np.array([r['code'] for r in rows])
 cf.y=y
 print(len(rows))
 for spec in ['sqdlnfghbtep','sqdlnfghbtepr','sqdlnfghpr','sdlnfghpr','sqdlnfghr','sqdlnfghbter','sqdlnfghbteprj']:
    x=expanded(rows,spec)
    for mode,lam in [('lin',7.),('lin',19.),('quad',10.)]:
        pred=cv(x,y,f,lam,mode)
        cf.metric(spec+mode+str(lam),pred)
