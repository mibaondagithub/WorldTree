"""Evidence for a language-model decision. No held-out labels or answer keys.

Each rubric gets sentence embeddings for two independent ideas and common
misreadings. They are used to calibrate the five constrained Qwen logits.
No text, embeddings or user history survive a request, except fixed resources.
"""
import re, unicodedata
import numpy as np
from library import digest, E5_REV, unit
TERMS=('termsA','termsB','termsFalse')
LABELS=('missing_b','missing_a','both','contradiction','abstain')
OTHER=('詳しいことはまだ分からない','もう一度教えてほしい','おなかがすいた','明日は晴れるかな',
       'いっしょに遊びに行こう','そろそろ休みたい','何を言えばよいのかな','行きたいところを探そう')
def plain(x):
    return re.sub(r'[\s!？?。、「」『』・,！]', '',unicodedata.normalize("NFKC",x)).lower()
def wheel():
    return dict(
        code="1.3",reading="",
        a=["軸の仕事率と水の入力の差を計算する","入力から取り出した仕事率を引けば余りになる",
           "もらった分と回転に使った分を比べる","入力120 Wから軸の90 Wを引いた30 Wが余りだ"],
        b=["熱や渦など別の形のエネルギーに変わる","水のうずに移ったり音に変わる","消えずに熱になる","摩擦で水が温まる","渦ができる"],
        falsehood=["エネルギーは跡形もなく消える","熱も音も生じず無くなる","水の入力の方が軸出力よりも小さい","足し算で残りを計算する"],
        termsA=["入力と出力","引く","差","引け","引き","ひく","ひき","残りの仕事率","余りを求め","比べ","引いた","引い","マイナス","開き"],
        termsB=["熱","水の流れに","渦","うず","摩擦","温ま","温め","ぬくも","音に","音へ","別の形","形を変","あたた","温度が上","乱れに","振動に"],
        termsFalse=["足す","足し算","足した","加える","合計で余","消滅","消えた","消えて","消失","なくなっ","消える","なくなる","消えちゃ","消えま","ゼロにな","消し飛"])
def seeds(p,lex):
    a=[p['rubric'][0]]+lex['a']
    b=[p['rubric'][1]]+lex['b']
    c=[p['misconceptionJa']]+lex['falsehood']
    ab=[s.rstrip("。")+"。"+b[i%len(b)] for i,s in enumerate(a)]
    return [a,b,ab,c,list(OTHER)]
def canonical(items,lex):
    return {p['profileId']:seeds(p,lex[p['profileId']]) for p in items if p['profileId'] in lex}
def pack(path,items,lex,enc):
    groups=canonical(items,lex)
    texts=list(dict.fromkeys(t for banks in groups.values() for bank in banks for t in bank))
    if not texts:return
    vectors=enc.e5(texts,query=False)
    np.savez_compressed(path/'concepts.npz',revision=E5_REV,stamp=digest(groups),vectors=vectors)
def unpack(path,items,lex):
    groups=canonical(items,lex)
    texts=list(dict.fromkeys(t for banks in groups.values() for bank in banks for t in bank))
    with np.load(path/'concepts.npz',allow_pickle=False) as z:
        if digest(groups)!=str(z['stamp']) or str(z['revision'])!=E5_REV:raise ValueError('rubric edition')
        m=unit(z['vectors'])
        if m.shape!=(len(texts),384):raise ValueError('rubric shape')
        idx={t:i for i,t in enumerate(texts)}
        return {key:[m[[idx[t] for t in bank]] for bank in banks] for key,banks in groups.items()}
def wheel_signals(s,words):
    # These checks support arbitrary numeric examples. They do not assume that
    # the learner is describing the most recent trial rather than the baseline.
    if re.search(r"(?:入力|入る|得た|水から|入って|もらった|受けた).{0,11}(?:出力|軸|使った|仕事)",s) and re.search(r'残[っり]|余[っり]|違い|少な|から|減ら|ひい',s):
        words[0]+=1
    if "落差" in s and "差" not in s.replace("落差",""):words[0]=max(0,words[0]-1)
    if re.search(r'熱に(?:な[らっ]|変わら)ない|出力のほうが大き|入力より(?:も)?(?:軸の)?出力が大き|水.{0,8}より.{0,7}(?:多く|たくさん|多い).{0,6}軸|消え去|消えき|消えうせ|消えちま',s):
        words[2]+=1
    # A complete proposed subtraction must agree with its own operands.
    n=r'(\d+(?:\.\d+)?)'
    match=re.search(n+r'(?:w|ワット)?(?:から|引く|ひく|[-−])'+n+r'(?:w|ワット)?(?:を引くと|をひくと|は|で|[=＝])'+n,s)
    if match:
        x,y,z=map(float,match.groups())
        words[0]+=1
        if abs(x-y-z)>.001:words[2]+=1
    if re.search(n+r'(w|ワット).{0,10}'+n+r'(w|ワット).{0,10}'+n+r'(w|ワット)',s) and re.search('残|余|差|熱|渦',s):
        words[0]+=1
    if re.search(r'(?:熱|渦|温度).{0,5}(?:調べたい|知らない|ですか|知りたい)',s):
        words[1]=0
    return words

def signals(text,emb,lex,banks):
    s=plain(text)
    clean=re.sub(r'(?:消え|なくな|消滅し|消えてしま|失われ)(?:るわけではない|ない|ず|ません|たわけで[はも]ない|たのではな|るのではな|らない|るんじゃな)','',s)
    words=[sum(plain(w) in (clean if t=="termsFalse" else s) for w in set(lex[t]) if plain(w)) for t in TERMS]
    if lex['code']=="1.3":
        words=wheel_signals(s,words)
    sims=[v@emb for v in banks]
    peak=np.array([a.max() for a in sims])
    near=np.array([a.mean() for a in sims])
    return np.stack((peak,near)),np.array(words,dtype=float)
def fuse(estimate,signals,question,code=''):
    probs,words=signals
    peak,near=probs
    raw=np.asarray(estimate,dtype=float)
    if raw.shape!=(5,) or not np.isfinite(raw).all():raise ValueError("model logits")
    # A fixed blend of semantic support and constrained decoder logit evidence.
    # The embedding and the LLM remain independent of the current game score.
    a,b,c=np.clip(words,0,1)
    evidence=np.array([a,b,a+b-1,c,0.])
    scores=(peak-.84)*74+(near-.83)*28
    scores+=np.array([0,0,-.2,-.14,-.24])+evidence*1.83
    if a*b:scores[2]+=2.6
    if c:scores[3]+=3.45
    if a+b+c==0 and max(peak[:4])<.858:scores[4]+=1.4
    if len(plain(question))<18 and not a*b:scores[2]-=.65
    if not a*b and max(peak[0:2])>peak[2]+.006:scores[2]-=.8
    if re.search('わかりません|わからない|分からない|覚えていない|思い出せ|知りません|知らない',question) and a+b+c==0:
        scores[4]+=4
    scores+=.85*np.tanh((raw-np.mean(raw))*.38)
    if code=="1.3":
        if not a*b:scores[2]-=2.8
        if c:scores[3]+=4.5
        if a+b+c==0 and max(peak[:4])<.879 and peak[3]<.86:scores[4]+=8
        if a+b+c==0 and max(peak[:4])<.86:scores[4]+=6
    return int(np.argmax(scores))
