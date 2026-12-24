import sys,json,re,unicodedata,numpy as np
from pathlib import Path
HOME=Path('Builds/Dev/Inquiry')
ROOT=Path.cwd()
build=sys.argv[1]
index=ROOT/'Builds/Beta'/build/'Mac/WorldTree.app/Contents/Resources/Inquiry'
sys.path[:0]=[str(index),str(ROOT/'Tools')]
from inquiry_experiment import Observer
from solver import Solver
from semantics import LABELS
def compare(m,p,text,record):
    a,b=p['rubric'];f=p['misconceptionJa']
    lex=m.lib.lexicon[p['profileId']]
    bits=[]
    def take(instruction,prompt,options):
        m.choose(instruction,prompt,options)
        bits.append(m.last_logits)
    basis=f"観測：{record}\n要点①：{a}\n要点②：{b}\n"
    take("次の発言に明白な誤りはあるか？説明の不足と、説明の誤りを区別して。発言を資料に照らして判断。",
        basis+f"よくある誤解：{f}\n正しい例：{lex['a'][1]}{lex['b'][1]}\n誤った例：{lex['falsehood'][0]}\n発言「{text}」\nこの発言について、どちらが正確？",
        ["事実と矛盾している、または誤解を支持している","間違いはない。部分的な説明や回答の保留もここに含める"])
    take("Identify ONLY what the statement explicitly mentions in Japanese. Never fill in missing points using your own knowledge.",
        f"First point: {a} ({lex['a'][0]})\nSecond point: {b} ({lex['b'][0]})\nStatement: {text}\nWhich topics did the speaker actually address?",
        ["Both the first and second points","Neither point","Only the second point","Only the first point"])
    example=f"例\n{lex['a'][0]}→A\n{lex['b'][0]}→B\n{lex['b'][1]}{lex['a'][1]}→C\n{lex['falsehood'][1]}→D\n忘れちゃった。→E"
    take("日本語の文を例にならって分類し、英字一つで答えます。",
        basis+example+f"\n\n発言：{text}\n例と同じ分類はどれですか。",["①の説明","②の説明","①と②を説明","まちがい","不明"])
    return bits
if __name__=='__main__':
 cs=Observer(build)
 m=Solver(HOME,index)
 try:
    for n in sys.argv[2:]:
        path=ROOT/'Curriculum/Inquiry/Practice'/f'claims{n}.json'
        out=HOME/'setup'/f'alt{n}.jsonl'
        done={r['id']for r in map(json.loads,out.open())}if out.exists()else set()
        with out.open('a')as f:
            for row in json.loads(path.read_text()):
                code=row['code'];p=m.lib.items['inq.'+code+'.v1']
                record=cs('run',code,'B')['observationB']
                for l,key in enumerate(LABELS):
                    for a,t in enumerate(row[key]):
                        uid=code+'-'+str(l)+'-'+str(a)
                        if uid in done:continue
                        text=unicodedata.normalize('NFKC',t.strip())
                        m.reset()
                        binary,step,example=compare(m,p,text,record)
                        print(json.dumps(dict(id=uid,code=code,errors=binary,detail=step,examples=example)),file=f,flush=True)
                print(code,flush=True)
 finally:cs.close();m.close()
