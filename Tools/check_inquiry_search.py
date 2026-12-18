"""Development queries for search scope only. Separate from blind acceptance."""
from pathlib import Path
import json,sys
ROOT=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(ROOT/'Services/Inquiry'))
from solver import Solver
BASE=ROOT/'Builds/Dev/Inquiry'
OUTSIDE_DEV=['次いつくる？','週末の河川敷の予報は？','明日の降水確率を教えてよ','今の東京は何度なの？','空は曇ってるかな','野球の次の試合予定は','あの俳優は何歳？','このゲームの作り方と値段','宿題を代わりにやってよ','はやく帰りたいな。','私の誕生日は明日だよ','連絡先を教えてもらえる？','私の住所って？','ぼくの兄弟のあだ名','猫に会いたいな','隣のドーナッツ屋はいつ開く？','好きな芸能人は？','映画のストーリーを教えて','ユウちゃんの悩みは？','僕のあの服の色を当てて','いまの野菜の値段は？','今日のサッカーの勝敗は？','おすすめの食堂を教えてよ','いま駅に誰がいますか','遊園地は何時まで営業ですか','この人は誰ですか','何が食べたいかな','渋谷の次のバスは？','いただきます','バナナケーキの焼き方を教えて','最近アイドルが気になる','ピアノを弾いてくれる？','晩ご飯の献立を考えてよ','いま何年何月何日か教えて','ネットのニュースで今注目されてるのは？']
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
    finally:solver.close()

if __name__=='__main__':run()
