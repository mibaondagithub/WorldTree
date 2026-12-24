from dev41 import *
D="〇一二三四五六七八九"
def digits(m):
    token=m[0]
    if len(token)==1 and token in D:return str(D.index(token))
    parts=re.split('([百十])',token)
    if len(parts)>5:return token
    if len(parts)==1:return ''.join(str(D.index(a)) for a in token)
    v=0
    for left,scale in zip(parts[::2],parts[1::2]):
        if left and left not in D:return token
        v+=(D.index(left) if left else 1)*(100 if scale=='百' else 10)
    if parts[-1] not in D:return token
    return str(v+(D.index(parts[-1]) if parts[-1] else 0))
def compare_num(s):
    s=unicodedata.normalize('NFKC',s).replace('零','〇').replace('ゼロ','〇')
    s=re.sub('[〇一二三四五六七八九十百]+',digits,s)
    s=re.sub(r'([0-9])点([0-9]+)(?=[度%ワミメ])',r'\1.\2',s)
    return set(re.findall(r'[0-9]+(?:\.[0-9]+)?',s))
def content(s):
    s=unicodedata.normalize('NFKC',s).lower().replace('零','〇').replace('ゼロ','〇')
    s=re.sub('[〇一二三四五六七八九十百]+',digits,s)
    return re.sub(r'[^ァ-ヶー一-龥0-9a-z]','',s)
def features(text,p,lex,group):
    a,b,ab,c,z=semantics.seeds(p,lex)
    other=author[1-group][p['profileId'][4:-3]]
    def bank(k,base):return base+other[k]
    groups=[bank(0,a),bank(1,b),bank(2,ab),bank(3,c),bank(4,z)]
    present=compare_num(text)
    def material(k):return compare_num('。'.join(groups[k]))
    index=[material(j)for j in range(5)]
    support=index[0]|index[1]|index[2]
    extra=present-support
    feats=[len(present),len(extra),bool(extra),bool(extra&index[3]),bool(present&(support-index[3])),
        len(present & support),bool(present &(index[0]-index[1])),bool(present &(index[1]-index[0]))]
    num=np.hstack((feats,[len(present&s)for s in index],[int(not s-present and s!=set())for s in index])).astype(float)
    aux=[]
    for pat in ['だけで|必ず|に決ま|と思|と言え|いつも|はず|でしか|きっと','すれば|なら|として|によ|こと|のに|しかし|一方','ない|なく|ずに|せず|ぬ|ません|いいえ|違','べき|よい|だめ|ならない|なきゃ|慎重|注意','なぜ|気になる|ようか|だろ|よくわから|まだ|難し|自信|忘れ|覚え|ねぇ','もう|つまり|そして|である|にも|から|ほう|ので|それでも|関係なく|同時|ところが|両方|二つ|けれど|けど|けれども','[？?]|しまう|だけだ|間違い|もよい|どちら|絶対','なった|なる|にした|増え|高い|低い|減る|少な|多い|少ない|増加|減少|一定|同じ|まま','[。！ありますねだよ]{2,}[一-龥ぁ-ん]','[、。]']:
        aux.append(min(3,len(re.findall(pat,text))))
    src=content(text)
    vals=[]
    for size in (1,2,3):
        x=ix.grams(src,size)
        for g in groups:
            allg=[ix.grams(content(s),size) for s in g]
            y=set.union(*allg)
            vals.append([len(x&y)/max(len(x),1), max(len(x&w)/max(1,len(w))for w in allg),
                max(2*len(x&w)/max(1,len(x)+len(w)) for w in allg)])
    w=np.array(vals).reshape(3,5,3)
    general=np.maximum(w[:,0],w[:,1])
    both=np.minimum(w[:,0],w[:,1])
    zs=np.hstack((w.ravel(),general.ravel(),both.ravel(),(general-w[:,3]).ravel()))
    return num,aux,zs
def study(rows):
    base=ix.design(rows)
    groups=[features(r['text'],lib.items['inq.'+r['code']+'.v1'], lib.lexicon['inq.'+r['code']+'.v1'], r['g']) for r in rows]
    x1,x2,x3=[np.array(e) for e in zip(*groups)]
    for mode in range(8):
        opts=[base]
        for i,x in enumerate([x1*.6,x2*.6,x3*1.45]):
            if mode&(1<<i):opts.append(x)
        full=np.column_stack(opts)
        metric(mode,test(full,rows,9),rows)
if __name__=='__main__':study(cached())
