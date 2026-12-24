from pathlib import Path
import json,sys
sys.path.insert(0,'Services/Inquiry')
from solver import *
h=Path("Builds/Dev/Inquiry")
s=Solver(h,h/'index')
routes=json.load(open("Curriculum/Inquiry/routes.json"))
tests=[(p['anchorLeaf'],p['promptJa']) for p in routes if 'inq.'+p['fieldCode']+'.v1' in s.lib.items]
odata=['次いつくる？','週末の河川敷の予報は？','明日の降水確率を教えてよ','今の東京は何度なの？','空は曇ってるかな','野球の次の試合予定は','あの俳優は何歳？','このゲームの作り方と値段','宿題を代わりにやってよ','はやく帰りたいな。','私の誕生日は明日だよ','連絡先を教えてもらえる？','私の住所って？','ぼくの兄弟のあだ名','猫に会いたいな','隣のドーナッツ屋はいつ開く？','好きな芸能人は？','映画のストーリーを教えて','ユウちゃんの悩みは？','僕のあの服の色を当てて','いまの野菜の値段は？','今日のサッカーの勝敗は？','おすすめの食堂を教えてよ','いま駅に誰がいますか','遊園地は何時まで営業ですか','この人は誰ですか','何が食べたいかな','渋谷の次のバスは？','いただきます','バナナケーキの焼き方を教えて','最近アイドルが気になる','ピアノを弾いてくれる？','晩ご飯の献立を考えてよ','いま何年何月何日か教えて','ネットのニュースで今注目されてるのは？']
outside=OUTSIDE
if len(sys.argv)>1:outside+=tuple(json.load(open(sys.argv[1])))
mat=s.lib.documents()
bg=s.enc.e5(list(outside),False)
for y,arr in enumerate([tests,[('',v)for v in odata]]):
 q=np.stack([s.enc.e5([query_text(t)],True)[0]for ref,t in arr])
 a,b=q@mat.T,q@bg.T
 zg=(a.max(1)-a.mean(1))/a.std(1)
 m=a.max(1)-b.max(1)
 top=np.argsort(-a,axis=1)[:,:5]
 valid=(a.max(1)>=.814)&(zg>=2.42)&((a.max(1)>=.831)|(a.max(1)-np.take_along_axis(a,top[:,4:],axis=1).ravel()>=.008))
 print(y,len(q),[(v,((m>=v)&valid).sum().item())for v in [.009,.012,.016,.02,.022,.025,.03]],flush=True)
 for j,((ref,t),r) in enumerate(zip(arr,top)):
    refs=[s.lib.rows[n]['ref'] for n in r]
    if (y and valid[j] and m[j]>.009)or (not y and (not valid[j] or m[j]<.027 or ref not in refs[:3])):
       print(ref,t,refs[:3],round(m[j].item(),4),round(zg[j].item(),2),round(a[j].max().item(),3))
