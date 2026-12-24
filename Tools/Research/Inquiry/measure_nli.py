import json,sys,unicodedata
from pathlib import Path
ROOT=Path.cwd()
HOME=ROOT/'Builds/Dev/Inquiry'
build=sys.argv[1]
index=ROOT/'Builds/Beta'/build/'Mac/WorldTree.app/Contents/Resources/Inquiry'
sys.path[:0]=[str(index),str(ROOT/'Tools')]
from inquiry_experiment import Observer
from solver import Solver
import semantics, interpret
from extra_prompts import compare

def relation(m,p,text):
    lex=m.lib.lexicon[p['profileId']]
    out=[]
    for intent,paraphrase in zip(p['rubric']+[p['misconceptionJa']],(lex['a'],lex['b'],lex['falsehood'])):
        m.choose("生徒の言葉を読んで、指定した意味が含まれるかを判定します。言葉にない情報を勝手に補わず、数値や否定にも注意します。",
              f"判定する意味：{intent}\n同じ意味を伝える例：{paraphrase[1]}\n生徒の発言：「{text}」\n発言の中に、指定した意味が実際にありますか？",
              ["この意味を表している。言い換えを含む","この意味とは逆のことを主張した","この意味に関する言及がない・不明"])
        out.extend(m.last_logits)
    return out

def measure(m,p,text,banks,record):
    m.teach_logits({'observationB':record},p,text)
    values=interpret.assess(m,p,text,record,banks)
    binary,step,example=compare(m,p,text,record)
    return dict(errors=binary,detail=step,examples=example,**values)
if __name__=='__main__':
 cs=Observer(build)
 m=Solver(HOME,index)
 banks=semantics.unpack(m.lib.path,m.lib.items.values(),m.lib.lexicon)
 try:
    for n in sys.argv[2:]:
        path=ROOT/'Curriculum/Inquiry/Practice'/f'claims{n}.json'
        out=HOME/'setup'/f'pair{n}.jsonl'
        done={r['id']for r in map(json.loads,out.open())}if out.exists()else set()
        with out.open('a')as f:
            for row in json.loads(path.read_text()):
                code=row['code'];p=m.lib.items['inq.'+code+'.v1']
                record=cs('run',code,'B')['observationB']
                for l,key in enumerate(semantics.LABELS):
                    for a,t in enumerate(row[key]):
                        uid=code+'-'+str(l)+'-'+str(a)
                        if uid in done:continue
                        text=unicodedata.normalize('NFKC',t.strip())
                        m.reset()
                        raw=measure(m,p,text,banks[p['profileId']],record) if int(n)>5 else {}
                        print(json.dumps(dict(id=uid,code=code,gold=l,pair=relation(m,p,text),**raw)),file=f,flush=True)
                print(code,flush=True)
 finally:cs.close();m.close()
