from pathlib import Path
import json,sys
sys.path.insert(0,'Services/Inquiry')
from encoders import Encoders
from library import Library,document,unit
import numpy as np
d=Path('Builds/Dev/Inquiry')
lib=Library(d/'index')
enc=Encoders(d/'models')
m=lib.documents().copy()
readings=lib.readings.copy()
for f in Path('Services/Inquiry').glob('lexicon[1-7].json'):
 for a in json.loads(f.read_text()):
    uid='inq.'+a['code']+'.v1'
    if uid in lib.items:readings[lib.items[uid]['anchorLeaf']]=a['reading']
indices=[r['n'] for r in lib.rows if readings.get(r['ref'])!=lib.readings.get(r['ref'])]
if indices:
 m[indices]=enc.e5([document(lib.rows[i],readings)for i in indices],False)
dev={'1.2/3':['音を鳴らす順番だけから道の最後を求められる？','高低で部屋を切り替える機械の受理条件を教えて','音の列を覚える装置にはいくつ状態が要る？'],
'5.3/3':['どの問題で正解が増えたのか、点数だけでわかるかな','テストで解き方がどう変わったのか知りたい','子どもの勘違いを見つけて授業を変える方法'],
'3.4/2':['違う担当者が同じ研究に資料を使えるかな','許可された組織以外が睡眠の記録を開いてもいい？'],
'3.5/1':['字幕を出したら聞こえない人も朗読会に参加できる？','利用できる人は環境次第なの？'],
'':['カフェの店長さんのお名前を教えて','今日の天気を知りたい','好きな歌を聞かせて','あした東京から大阪へ行く列車は？','おにぎりを食べたいよ','町のパン屋は何時に閉まる？','うちの犬は今なにをしている？','あたらしいスマホの値段','北海道に一番安く行くルートは？','お気に入りの映画を紹介してください','私の誕生日は？','今いちばん人気の曲はどれ']}
data=[(p['anchorLeaf'],p['promptJa'])for p in json.load(open('Curriculum/Inquiry/routes.json')) if p['anchorLeaf'] in readings]
n=len(data)
data+=[(k,v)for k,vs in dev.items() for v in vs]
qs=enc.e5([v for k,v in data],True)
for j,((k,v),q) in enumerate(zip(data,qs)):
 v0=m@q
 top=np.argsort(-v0)
 refs=[lib.rows[i]['ref']for i in top]
 rank=refs.index(k)+1 if k else 0
 v1=v0[top[0]]
 z=(v1-v0.mean())/v0.std()
 valid=v1>=.814 and z>=2.42 and (v1>=.831 or v1-v0[top[4]]>=.008)
 if rank>1 or not k or j>=n or not valid:
    print(j,k or '-', rank, '%.3f %.1f'%(v1,z), '+' if valid else '-', refs[:2] if k else v)

import re
if len(sys.argv)>1:
 for words in sys.argv[1:]:
  for query in words.split(';'):
   y=enc.e5([query],True)[0]
   v=m@y;top=np.argsort(-v)
   print(query,np.nonzero(top==243)[0][0]+1,round(v[243].item(),4),[lib.rows[r]['ref']for r in top[:3]])

ri=[i for i,r in enumerate(lib.rows) if readings.get(r["ref"]) or r['ref'].endswith('/0')]
from spellings import READING
mi=m.copy()
mj=enc.e5([readings.get(lib.rows[i]['ref']) or READING[lib.rows[i]['ref']] for i in ri],False)
yg=enc.e5(['4点から7点なら新しく解けたのは必ず3問？　テストの得点と正解数'],True)[0]
for a in [0,.14,.26,.36,.45,.62,1.]:
 mi[ri]=unit((1-a)*m[ri]+a*mj)
 def rank(q,k):return np.nonzero(np.argsort(-(mi@q))==k)[0][0]+1
 print(a,[(data[j][0],rank(q,int(next(t['n'] for t in lib.rows if t['ref']==data[j][0]))))for j,q in enumerate(qs[:n]) if rank(q,int(next(t['n'] for t in lib.rows if t['ref']==data[j][0])))>3], rank(yg,243))

unrelated=['天気予報と明日の降水確率や気温','最新ニュースや今週の話題','現在の株価、為替相場','この駅からの行き方や運賃、乗換時刻表','お店の場所、営業時間、臨時休業','店員の個人情報や電話番号、名前','今何時？今日の日付','最新の試合の結果と速報','近くの店の混雑状況やランチのおすすめ','新製品やゲームの発売日、今の価格','ラーメン、寿司、食べ物が欲しい、お腹が空いた','友達やペットの近況、自分の家や名前、連絡先','好きなアニメやマンガ、音楽をおすすめして','人気ランキングと売れ筋','こんにちは元気ですか、お元気で','よろしくお願いします、また遊んでね','歌ったり踊ったりしてほしい','私のことを教えて、個人情報を見せて']
ood=enc.e5(unrelated,False)
print('margins', [round(float((m@q).max()-(ood@q).max()),3)for q in qs])
