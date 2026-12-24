from pathlib import Path
import sys
sys.path[:0]=['Services/Inquiry','Tools']
from solver import *
from check_inquiry_search import BASE
model=Solver(BASE,BASE/'index')
folk=['古い二つの村に似たお話が残っているけど、どっちが本家か分かる？',
'ほぼ同じ筋の言い伝えなのに、最後だけ違う。','西の村と東の村で同じような場面が三つ重なった。西が先だったのかな？',
'二つの話の共通する場面を調べるよ。','よく似ている出来事を並べたら、どちらの土地で生まれた話なのかがわかる？',
'同じ場面が多いと元の話が分かる？','話の内容が似ていたら、元はどちらか断定してよいかな。',
'村に残る二つの物語の似ているところを比べるだけで、どう伝わってきたかが分かる？',
'語り継いだふたつの物語が同じ筋で違う結末になることはあるの？','昔話に共通したモチーフがある理由は？',
'伝わった向きが東から西なのか、場面を照らし合わせて決めたい。','隣り合う集落で重なる場面が多ければ、どっちがまねたか決まるの？',
'話Aと話Bに共通点があるからAが起源でいい？','似たエピソードの数から出発点を探れるの？',
'どちらが先に広まったかは、筋書きの一致で決まるの？','なぜ同じ話なのに語り方が違うの？',
'鈴を探すやり取りが家と祭りで違うのはなぜ？','共通の場面は三つ。どっちからどっちへ広まった？',
'話し手や聞き手も記録する理由は？','似通った物語を比べて元の形を説明したい。','こんなに同じシーンの多いふたつの話なら先にできた方が分かるよね？',
'語り手が違えば中身が違っていいの？','異伝とモチーフの関連は？','西の話と東の話に同じ所が多ければどっちが先？']
control=[('6.5/0','きつねとからす、すずをかえした子はどちら？'),('6.5/0','二人の話で鈴を返したのはどの動物かな？'),('6.5/2','目録の来歴と採集した場所の記録を確かめたい。'),('6.5/3','言葉を翻訳する時、音と意味をどう選ぶ？'),('6.5/4','同じ誤りを持った写本の関係を考えたい。'),('6.5/5','原本の文字を写す翻刻と校異って？'),('6.5/6','同じ場面が続く場合に、費用の最小の対応が二つありうる？'),('6.5/7','結末が分からない物語も含めた集計に幅がある理由は？')]
def simulate(qexp,gloss,show=True):
    bank=model.lib.documents().copy()
    for ref,title in gloss.items():
        idx=next(i for i,r in enumerate(model.lib.rows) if r['ref']==ref)
        bank[idx]=model.enc.e5([title+'　'+document(model.lib.rows[idx],model.lib.readings)],query=False)[0]
    model.lib.search=bank
    scored=[]
    for ref,q in [('6.5/1',s)for s in folk]+control:
        q1=qexp(q)
        x=model.retrieve(q1)
        keys=[model.lib.rows[i]['ref'] for i in x['leaves']]
        if show:print('*' if ref not in keys else '+',q,keys)
        scored.append(ref in keys)
    print(sum(scored[:len(folk)]),len(folk),'controls',sum(scored[len(folk):]),len(control))
    model.lib.search=None
if __name__=='__main__':simulate(lambda t:t,{})
