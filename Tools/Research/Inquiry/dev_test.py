import sys
sys.path.insert(0,'Services/Inquiry')
from solver import *
home=Path("Builds/Dev/Inquiry")
m=Solver(home,home/'index')
def test(f,s,text,**more):
    q=dict(v=1,requestId="q1",sessionId="s",runId="r2",requestRevision=1,profileRevision=1,
           profileId="inq.1.3.v1",feature=f,step=s,questionJa=text,**more)
    a=m.handle(q)
    print(f,s,a["elapsedMs"],{k:v for k,v in a.items() if k not in FIELDS and k not in ['model','modelRevision','source','elapsedMs','tokensIn','status']},flush=True)
    return a
for q in ["高さだけ半分にして。","効率を50%にして","水の量が毎秒6キロなら？","落差を1.5mに縮める","効率は百パーセント","水を毎秒2 kgにして"]:
    test("18","offer",q)
pair1=dict(a="r2-a",b="r2-b",observationA="入力 120 W・軸 90 W・残り 30 W",observationB="入力 60 W・軸 45 W・残り 15 W",variantId="B")
test("18","compare","",**pair1)
test("18","explain","",**pair1,comparison="軸の出力 90 W → 45 W、半分")
for q in ["水が持っていた分と軸の出力の差が熱に移るんだ。","入れた分と軸へ出た分を引き算する。","うずに変わったよ。","軸以外のエネルギーは消滅する。","木の実を見かけたよ。"]:
    test("11","teach",q,observationB=pair1["observationA"])
for q in ["落ちる水の力は全部、軸に届く？","荷を右に寄せると左右の支えはどうなる？"]:
    hits=test("01","lookup",q)["leaves"]
    if hits:test("01","reasons",q,leaves=hits)
m.close()
