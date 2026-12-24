"""Local development only. No test examples or learner data are read."""
import json,sys,re
from pathlib import Path
ROOT=Path.cwd()
HOME=ROOT/'Builds/Dev/Inquiry'
build=sys.argv[1]
index=ROOT/'Builds/Beta'/build/'Mac/WorldTree.app/Contents/Resources/Inquiry'
sys.path[:0]=[str(index),str(ROOT/'Tools')]
from inquiry_experiment import Observer
from solver import Solver
import semantics, interpret
cs=Observer(build)
m=Solver(HOME,index)
banks=semantics.unpack(m.lib.path,m.lib.items.values(),m.lib.lexicon)
try:
 for n in sys.argv[2:]:
    path=ROOT/'Curriculum/Inquiry/Practice'/f'claims{n}.json'
    rows=json.loads(path.read_text())
    out=HOME/'setup'/f'measure{n}.jsonl'
    done={r['id']for r in map(json.loads,out.open())}if out.exists()else set()
    with out.open('a')as f:
        for row in rows:
            code=row['code']
            k='inq.'+code+'.v1'
            p=m.lib.items[k]
            record=cs("run",code,"B")['observationB']
            for label,key in enumerate(semantics.LABELS):
                for a,text in enumerate(row[key]):
                    uid=code+'-'+str(label)+'-'+str(a)
                    if uid in done:continue
                    text=re.sub(r'^\s+|\s+$','',text)
                    import unicodedata
                    text=unicodedata.normalize('NFKC',text)
                    m.reset()
                    m.teach_logits({'observationB':record},p,text)
                    values=interpret.assess(m,p,text,record,banks[k])
                    assert m.tokens_out==2
                    print(json.dumps(dict(code=code,id=uid,gold=label,**values)),file=f,flush=True)
            print(code,flush=True)
finally:
 cs.close()
 m.close()
