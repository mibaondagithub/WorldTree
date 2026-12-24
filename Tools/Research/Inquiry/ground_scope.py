from pathlib import Path
import sys,json,re
sys.path[:0]=['Tools','Services/Inquiry']
from solver import *
from check_inquiry_search import OUTSIDE_DEV
from library import document
HOME=Path('Builds/Dev/Inquiry')
model=Solver(HOME,HOME/'index')
extra=['月曜の東京行き最終便','神社まで何秒かかる？','ソフトの月額はいくら？','タレントの誕生日','最新の投票速報を教えて','SNSに書きたいから面白い文章を考えて','キャラのいい名前を考えよう','このゲームに出ている声優は？','馬に乗れたらよいな','次の曲を再生したい','レモンのお菓子を作りたい','新しい時計はどこに置いたの？','誰の足がいちばん長い？','どうしてぼくが一番じゃないの？','いい感じに編集してくれる？','明日も頑張るよ','同じ服を買いたい','前に話した内容はまだ覚えてるの？','この物語の結末は？','大学の入試問題の解答を出して','近所で花火を見たい','一緒に村に行こうよ','おにぎりを作って','部屋の掃除が面倒','物語を書きたい','一億円当たったら何をする？','空を飛んでどこかへ行こう','あの作者さんは男性？','どんな妖怪が好き？','友達は何人いる？','卵かけご飯は美味しい？','クイズを出してみて？','みんなはどこ？','音量を変えたい','自己紹介してくれる？','肩こりの薬を教えて','日本の今の首相は誰？','インスタのフォロワーは？']
routes=json.load(open("Curriculum/Inquiry/routes.json"))
tests=[(p['anchorLeaf'],p['promptJa'])for p in routes if 'inq.'+p['fieldCode']+'.v1' in model.lib.items]
tests+=[('1.3/3','落ちる水から軸の仕事を取り出すには？'),('5.2/1','別のことを選んで手放した価値は？')]
def forms(q):
    s=re.sub('[一七二三四五六八九十人大多少上中下右左前後時何同今本来知水日月年上下店作方当元度食間名好長]','',q)
    return set(re.findall('[一-龥]',s))|set(re.findall('[ァ-ヶ]{2,}',s))
for k,cases in [('public',tests),('extra',[(None,t)for t in extra]),('dev',[(None,t)for t in OUTSIDE_DEV]),('title',[(row['ref'],row['title'])for row in model.lib.rows])]:
    out=[]
    for ref,t in cases:
        model.reset()
        r=model.retrieve(t)
        if not r['leaves']:
            if ref:out.append(('reject',t))
            continue
        cols=[model.lib.rows[n] for n in r['leaves']]
        peak=model.diagnostics['score5'][0]
        top=document(cols[0],model.lib.readings)
        sim=forms(query_text(t))&forms(top)
        both=forms(query_text(t))&forms(''.join(document(c,model.lib.readings)for c in cols))
        if ref and ref not in [c['ref']for c in cols]:
            out.append(('miss',t))
        if k=='extra' or (not both or not sim or peak<.8535):
            out.append((round(peak,4),round(peak-model.diagnostics['score5'][4],4),len(sim),len(both),t))
    print(k,len(cases),len(out),out[:14],flush=True)
