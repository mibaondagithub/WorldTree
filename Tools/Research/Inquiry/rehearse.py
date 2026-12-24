# Independent development inputs; never loads frozen acceptance cases.
from pathlib import Path
import sys, json
import numpy as np
sys.path.insert(0,'Services/Inquiry')
from solver import Solver
from semantics import LABELS
home=Path("Builds/Dev/Inquiry")
m=Solver(home,home/'index')
# A number of natural ways to describe the same two parts of a wheel.
wheel={
0:["水から受けた量と回す仕事の開き。","残りは水の入力から軸へ渡った分を引いたもの。","差し引き三十ワットになる。","水の120 Wのうち90 Wだけが使えて30 Wが余る。","入力と出力を比べると余りが出るよ。","水流のエネルギーと仕事の差だけが残るの。"],
1:["流れが乱れて、少しぬくもるよ。","熱に姿を変えているんだ。","うずや音になってるよ。","水をかき回したり軸受を温めたりするんだ。","消えずに、熱になる！","熱や渦に移ったよ。"],
2:["熱や音になる分は入れた量と取り出せた量の差だよ。","入力から出力を引くと残る。うずになった。","入力との差だよ、たとえば摩擦熱になる。","与えた水のエネルギーと軸の仕事の差は水が渦を巻く分に移った。","入力120 Wで軸が90 Wだから熱は30 Wだよ。","120から90を引いたものが別の形になるの。"],
3:["余ったのは水の流れから完全に消え去ったよ。","水から来るのよりたくさんの分を軸に出せる。","入力に軸の出力を足したら余りがわかる。","120 W引く90 Wで40 Wが熱になるんだ。","水の入力より軸に取り出した方が大きいんだ。","残りはどんな形にもならず消えてしまった。"],
4:["水車には羽根があるね。","書いた字が読めないよ。","この水の温度、調べたい。","お腹が空いた。","桜の花は夏に咲くのかな？","回転が少し遅いと思う。","輪っかが大きいんだね。","水車を作るには木材がいる。"]}
def check_wheel():
 for i,tests in wheel.items():
    for q in tests:
        m.reset()
        p=m.lib.items["inq.1.3.v1"]
        r=m.teach(dict(observationB="入力 120 W　軸 90 W　残り 30 W"),p,q)
        yield i, LABELS.index(r['label']),LABELS.index(m.diagnostics['decoder'])
if __name__=='__main__':
 r=list(check_wheel())
 for y in [1,2]:
    print("dev",y, sum(x[0]==x[y]for x in r),len(r),[(i,x[0],x[y])for i,x in enumerate(r)if x[0]!=x[y]])
 m.close()
