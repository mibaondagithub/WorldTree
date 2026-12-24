"""Pilot different readings of the model on out-of-bank development utterances."""
from pathlib import Path
import json,sys,re,numpy as np
BASE=Path('Builds/Dev/Inquiry')
build='iq-ridge01'
sys.path[:0]=['Tools',str(Path('Builds/Beta')/build/'Mac/WorldTree.app/Contents/Resources/Inquiry')]
from inquiry_experiment import Observer
from solver import Solver
import semantics
from semantics import plain
m=Solver(BASE,BASE/'index')
b=semantics.unpack(m.lib.path,m.lib.items.values(),m.lib.lexicon)
cs=Observer(build)
tally=[0,0,0]
outside=['ご飯にしよう。','もうすぐ学校が始まるね。','この先は思い出せないよ。','どう言えばいいか分からない。','次は何をしようか？','もう少し考えたいな。','美味しいものを食べたいな。','好きな花の色は何色？','海まで遊びに行ってみたい。','友だちと走って遊ぶのが楽しい。','教わったことを忘れてしまった。','答えはまだ決められない。','ちょっと休もうよ。','よく覚えていません。','この歌を聞いたことがある？','この辺りに川はある？']
def disc(text,p,record):
    prompt=f"観測「{record}」\n観点ア：{p['rubric'][0]}\n観点イ：{p['rubric'][1]}\n誤った説：{p['misconceptionJa']}\n\n発言「{text}」\n発言に書かれている内容だけを判定する。"
    m.choose("短い日本語の発言を五択で採点する。発言の一部でも誤りがあれば D とする。発言にない説明は補わない。",prompt,["アだけに言及した","イだけに言及した","アとイを両方述べた","誤った説を支持した、または事実に反する","説明がない、興味がない、無関係、分からない"])
    return m.last_logits
out=BASE/'setup/phrase_out.jsonl'
done=set((v['k'],v['j'])for v in map(json.loads,out.open()))if out.exists()else set()
try:
 with out.open('a') as fp:
    for ii,(k,x) in enumerate(m.lib.lexicon.items()):
        if x['code']=='1.3':continue
        p=m.lib.items[k];record=cs('run',x['code'],'B')['observationB']
        for j in range(1,5):
            if (k,j)in done:continue
            seeds=semantics.seeds(p,x)
            a,d,c=[seeds[z][j] for z in (0,1,3)]
            pair=(a,d) if (ii+j)%2 else (d,a)
            merged=pair[0].rstrip("。")+['。','、','し、','。また、'][j-1]+pair[1]
            bank=[np.delete(r,j,axis=0) if t!=4 else r for t,r in enumerate(b[k])]
            questions=[a,d,merged,c,outside[(j+ii)%len(outside)]]
            qv=m.enc.e5(questions,True)
            records=[]
            for label,(text,vec) in enumerate(zip(questions,qv)):
                ps,words=semantics.signals(text,vec,x,bank)
                m.reset()
                m.teach_logits(dict(observationB=record),p,text)
                ll=np.array(m.last_logits)
                dd=np.array(disc(text,p,record))
                fusion=semantics.fuse(ll,(ps,words),text)
                l=plain(text)
                tally=[v+(label==t) for v,t in zip(tally,[ll.argmax(),dd.argmax(),fusion])]
                records.append(dict(gold=label,n=len(l),words=words.tolist(),raw=ll.tolist(),short=dd.tolist(),
                                   guessed=fusion,peak=ps[0].tolist(),mean=ps[1].tolist()))
            print(json.dumps(dict(k=k,j=j,rows=records)),file=fp,flush=True)
        print(ii,k,tally,flush=True)
finally:
 m.close()
 cs.close()
