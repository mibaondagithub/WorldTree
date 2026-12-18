"""Verify the authored NPC utterances against the exact player model and A/B records."""
import json
from pathlib import Path
import re
import sys
from inquiry_experiment import HOME, ROOT, Observer, Trial, load, save, sha

if __name__=='__main__':
    build=sys.argv[1]
    assert re.fullmatch('[a-z0-9-]+',build)
    base=ROOT/'Builds/Beta'/build
    index=base/'Mac/WorldTree.app/Contents/Resources/Inquiry'
    sys.path.insert(0,str(index))
    from solver import Solver
    output=base/'Evidence/dialogue'
    output.mkdir(exist_ok=False)
    data=load(ROOT/'Assets/Resources/Inquiry.json')['profiles']
    assert len(data)==42
    cs=Observer(build)
    solver=Solver(HOME,index)
    try:
        tests=Trial(solver,cs,output,data)
        for mode in ('B','A'):
            for p in data:
                code=p['fieldCode']
                facts=cs('run',code,'B')['observation'+mode]
                tests.teach(code,'npc-'+mode,code+'.intro.'+mode,p['misconceptionJa'],'contradiction',1,facts)
                if tests.records[-1]['status']!='pass':print('Check',code,mode,tests.records[-1]['predicted'],flush=True)
            tests.report()
        save(output/'context.json',dict(build=build,sha=(base/'revision').read_text().strip(),
                source=sha(ROOT/'Assets/Resources/Inquiry.json'),checks=len(tests.records)))
    finally:
        solver.close()
        cs.close()
