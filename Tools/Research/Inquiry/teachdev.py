import sys
sys.path.insert(0,'Services/Inquiry')
from solver import *
home=Path("Builds/Dev/Inquiry")
m=Solver(home,home/'index')
p=m.lib.items["inq.1.3.v1"]
r=p["rubric"]
q=["水が持っていた分と軸の出力の差が熱に移るんだ。","入れた分と軸へ出た分を引き算する。","うずに変わったよ。","軸以外のエネルギーは消滅する。","木の実を見かけたよ。","水から得た分と軸の出力の差が、渦や熱に回るんだ","熱になったんだよ","入力と出力の差は消えたよ",*r,"。".join(r),p["misconceptionJa"],"思い出せません。"]
exp="CABDECBDABCDE"
def worker(Q):
  result=[]
  for a in Q:
    m.reset()
    r=m.teach(dict(observationB="入力 120 W　軸 90 W　残り 30 W"),p,a)
    result.append("ABCDE"[semantics.LABELS.index(r['label'])])
  return ''.join(result)
for m.shots in [0,1]:
 z=worker(q)
 print(m.shots,exp,z,sum(k==v for k,v in zip(exp,z)),flush=True)
m.close()
