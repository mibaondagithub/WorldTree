from pathlib import Path
import sys,json
sys.path.insert(0,'Services/Inquiry')
from encoders import Encoders
from library import Library,document
import numpy as np
root=Path('Builds/Dev/Inquiry')
e=Encoders(root/'models')
lib=Library(root/'index')
X=lib.documents()
queries=['落ちる水から軸の仕事を取り出すには？','別のことを選んで手放した価値は？','橋の板はどこで支えるの？','位置エネルギーと効率の関係を知りたい','何かを選んだ時に失った利益のことを何と呼ぶの？','夏の富士山の頂上は何度？','新しいピザ屋はいつ開店しますか','MacBookの新機種の発売日','よろしくね','駅前の猫の名前は？','次の東京行き特急の発車時刻は？','緑の光が通れるフィルター','議案で意見が割れたときの決め方','変なことがあった','機会費用を教えて','水車の効率が下がる原因は？','わたしのたんじょうびはいつ？']
for q in queries:
    s=X@e.e5([q],True)[0]
    ii=(-s).argsort()[:3]
    print(q,*(str(int(i))+'='+lib.rows[i]['title']+str(round(s[i].item(),3)) for i in ii),'z%.1f'%((s.max()-s.mean())/s.std()))
