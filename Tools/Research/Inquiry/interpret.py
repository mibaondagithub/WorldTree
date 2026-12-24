"""Independent Japanese concept probes. No card positions or transfer examples."""
from __future__ import annotations
import re
import numpy as np
from semantics import plain, signals, seeds

def compact(model,question,p,record):
    prompt=(f"観測「{record}」\n観点ア：{p['rubric'][0]}\n観点イ：{p['rubric'][1]}"
            f"\n誤った説：{p['misconceptionJa']}\n\n発言「{question}」\n発言に書かれている内容だけを判定する。")
    model.choose("短い日本語の発言を五択で採点する。発言の一部でも誤りがあれば D とする。発言にない説明は補わない。",
                 prompt,["アだけに言及した","イだけに言及した","アとイを両方述べた",
                         "誤った説を支持した、または事実に反する","説明がない、興味がない、無関係、分からない"])
    return model.last_logits

def split(text):
    candidates=[(m.start(),m.end())for m in re.finditer('。|、|けど|ので|のに|それで|から|そして|だから|だからこそ|つまり|しかも|つまり|または|ならば|だけど|なので|でも',text)
        if min(m.start(),len(text)-m.end())>=6]
    if not candidates:return [text]
    i,j=min(candidates,key=lambda ij:abs(ij[0]+ij[1]-len(text))-8*int(text[ij[0]]in '。'))
    return [text,text[:i],text[j:]]

def grams(s,n):
    return {s[i:i+n] for i in range(len(s)-n+1)}
def exact_overlap(s,claims,n):
    q=grams(s,n)
    result=[]
    for bank in claims:
        best=0
        for t in bank:
            z=grams(plain(t),n)
            best=max(best,2*len(q&z)/max(1,len(q)+len(z)))
        result.append(best)
    return result

def assess(m,p,question,record,banks):
    lex=m.lib.lexicon[p['profileId']]
    raw=np.asarray(m.last_logits)
    short=compact(m,question,p,record)
    parts=split(question)
    vec=m.enc.e5([question],True)[0]
    probs,words=signals(question,vec,lex,banks)
    if len(parts)==3:
        seg=m.enc.e5(parts[1:],True)
        halves=np.stack([signals(q,u,lex,banks)[0][0] for q,u in zip(parts[1:],seg)])
    else:halves=np.stack([probs[0],probs[0]])
    phrases=seeds(p,lex)
    s=plain(question)
    return dict(n=len(s),cut=int(len(parts)>1),words=words.tolist(),raw=raw.tolist(),short=list(short),
            peak=probs[0].tolist(),mean=probs[1].tolist(),halves=halves.tolist(),
            overlap=[exact_overlap(s,phrases,n) for n in [1,2]],
            flags=[int(bool(re.search(rule,s))) for rule in (
            'から|けど|ので|それで|だから|つまり|なので|ものの|けれど',
            'だけ|なら|必ず|絶対|全て|全部|しか|いつも|はず|すべて|いつでも|みんな|ずっと',
            'わから|分から|知りたい|かな$|質問|したい|ごめん|考え中|遊ぼ|気に|おしえて|教えて|分かりませ|気になる',
            '違う|なく|な[いかく]|できず|ならず|だめ|逆|足りな|下がる|少な|減る|いけな|ぬ$',
            '一方|それぞれ|あっても|二つ|どちら|それでも|しかも|両方|としても|一緒|同じ|ことは|別々')])
