import sys
sys.path.insert(0,'Services/Inquiry')
from solver import *
home=Path("Builds/Dev/Inquiry")
m=Solver(home,home/'index')
p=m.lib.items["inq.1.3.v1"]
r=p["rubric"]
q=["水が持っていた分と軸の出力の差が熱に移るんだ。","入れた分と軸へ出た分を引き算する。","うずに変わったよ。","軸以外のエネルギーは消滅する。","木の実を見かけたよ。","水から得た分と軸の出力の差が、渦や熱に回るんだ","熱になったんだよ","入力と出力の差は消えたよ",*r,"。".join(r),p["misconceptionJa"],"思い出せません。"]
exp="CABDECBDABCDE"
from encoders import Encoders
A=['水の入力と軸出力の差が残りの仕事率だ','水が持つ仕事率から取り出した仕事率を引けば残りを求められる','軸に出た分と与えられた分を比べればいい','入力120 Wから軸の90 Wを引いた30 Wが余りだ','水の入力と回転出力のずれだ']
B=['熱や渦など別の形のエネルギーに変わる','摩擦で水が少し温かくなる','水のうずに移ったり音に変わる','消えずに熱になる','渦ができる']
C=['エネルギーは跡形もなく消える','熱も音も生じず無くなる','水の入力が出力より小さい','足し算で残りを計算する','軸に届かなかった力は消滅する']
G=[A+[r[0]],B+[r[1]],C+[p['misconceptionJa']]]
vs=[m.enc.e5(D,False) for D in G]
for j,t in enumerate(q):
 v=m.enc.e5([t],True)[0]
 print(exp[j],t,' '.join('%.3f/%.3f'%((M@v).max(),(M@v).mean()) for M in vs))
m.close()
