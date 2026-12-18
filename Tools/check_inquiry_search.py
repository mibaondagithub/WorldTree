"""Development queries for search scope only. Separate from blind acceptance."""
from pathlib import Path
import json,sys
ROOT=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(ROOT/'Services/Inquiry'))
from solver import Solver,reading_atoms,focus_sentence
BASE=ROOT/'Builds/Dev/Inquiry'
OUTSIDE_DEV=['次いつくる？','週末の河川敷の予報は？','明日の降水確率を教えてよ','今の東京は何度なの？','空は曇ってるかな','野球の次の試合予定は','あの俳優は何歳？','このゲームの作り方と値段','宿題を代わりにやってよ','はやく帰りたいな。','私の誕生日は明日だよ','連絡先を教えてもらえる？','私の住所って？','ぼくの兄弟のあだ名','猫に会いたいな','隣のドーナッツ屋はいつ開く？','好きな芸能人は？','映画のストーリーを教えて','ユウちゃんの悩みは？','僕のあの服の色を当てて','いまの野菜の値段は？','今日のサッカーの勝敗は？','おすすめの食堂を教えてよ','いま駅に誰がいますか','遊園地は何時まで営業ですか','この人は誰ですか','何が食べたいかな','渋谷の次のバスは？','いただきます','バナナケーキの焼き方を教えて','最近アイドルが気になる','ピアノを弾いてくれる？','晩ご飯の献立を考えてよ','いま何年何月何日か教えて','ネットのニュースで今注目されてるのは？']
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

def check_catalogue(solver):
    first=0
    for n,r in enumerate(solver.lib.rows):
        candidates=reading_atoms(r)
        assert 2<=len(candidates)<=16
        for source,sentence in candidates:
            name,key=source.split('#')
            assert name==r['ref'] and '。'+sentence+'。' in '。'+r[key]
            assert 7<=len(sentence)<=51 and '。' not in sentence
            assert sentence.count('「')==sentence.count('」')
        ids=solver.retrieve(r['title'])['leaves']
        first+=int(bool(ids) and ids[0]==n)
    print('Exact catalogue headings, first result',first,'/',len(solver.lib.rows))
    assert first==len(solver.lib.rows)==336
    questions=[('6.5/1',q) for q in folk]+control
    questions+=[('5.2/1',q) for q in [
        '店を手伝うことと機会費用の関係','機会コストとは？','時間の使い方と機会費用を教えて',
        'きかいひようを知りたい','ある選択をする時の機会費用はどう考えるの？']]
    for ref,q in questions:
        hits=[solver.lib.rows[j]['ref'] for j in solver.retrieve(q)['leaves']]
        assert ref in hits,(ref,q,hits)
    print('Development paraphrases and adjacent lessons',len(questions))
    example='水が落ちると位置エネルギーが減る'
    for text in ['','水が落ちると','ネルギー」に注目しよう。','未登録」に注目しよう。',
                 '位置エネルギー」に注目しよう。勝利','16」に注目しよう。','落ちると」に注目しよう。']:
        assert focus_sentence(example,text)=='『'+example+'』'
    assert focus_sentence(example,'位置エネルギー」に注目しよう。')=='『'+example+'』の「位置エネルギー」に注目しよう。'

def run():
    solver=Solver(BASE,BASE/'index')
    try:
        n=reject=missed=0
        for expected,query in [(19,'落ちる水から軸の仕事を取り出すには？'),(233,'別のことを選んで手放した価値は？')]:
            answer=solver.retrieve(query)
            print('Named example',expected,answer['leaves'])
            assert expected in answer['leaves']
        for row in json.loads((ROOT/'Curriculum/Inquiry/routes.json').read_bytes()):
            if 'inq.'+row['fieldCode']+'.v1' not in solver.lib.items:continue
            n+=1
            answer=solver.retrieve(row['promptJa'])
            hits=[solver.lib.rows[j]['ref'] for j in answer['leaves']]
            if row['anchorLeaf'] not in hits:
                print(row['fieldCode'],hits)
                missed+=1
        for i,t in enumerate(OUTSIDE_DEV):
            if not solver.retrieve(t)['leaves']:reject+=1
            else:print("review outside sample",i)
        print('Development only, public anchors',n-missed,'/',n,'outside rejected',reject,'/',len(OUTSIDE_DEV))
        assert n>0 and missed==0 and reject>=32
        check_catalogue(solver)
    finally:solver.close()

if __name__=='__main__':run()
