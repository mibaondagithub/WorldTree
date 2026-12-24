import sys,json
from pathlib import Path
sys.path[:0]=['Tools','Services/Inquiry']
from check_inquiry_controls import WHEEL,BELL,BASE
from solver import Solver,normalize,unacceptable,proposed_quantity_ok
s=Solver(BASE,BASE/'index')
d=Path('Builds/Dev/Inquiry/setup/controlpack.jsonl')
def templates(p,q):
 a,b=p['variants']
 cand=[b,"どれにも当てはまらない。変更しない"]
 yield ("研究所の操作係。現在と依頼を照合し、希望通りに一条件だけ変えられる操作を選ぶ。範囲外は変更しない。",
            f"今は「{a}」。\n依頼「{q}」に合う run_case 操作を一つ選んで。",cand)
 yield ("日本語の実験依頼です。同じ意味の表現や比較を認めます。",
      f"操作前「{a}」\n変更後「{b}」\nこのように設定を変えて、結果を観察できる。\n依頼：「{q}」\nこの依頼に合う操作は？",
      [f"{b}に変えて実験する","実験と無関係、禁止、範囲外"])
 yield ("研究所の操作係。条件が合えば実験を提案し、実行する前に利用者に確認します。",
        f"現在の条件：{a}\n依頼：「{q}」\n希望に合わせた変更を一つ選んでください。",
        [f"run_case：{b}",f"変更なし：{a}","条件外、または実験と無関係"])
 yield ("Choose the appropriate tool for a Japanese experiment request. Allow paraphrases. Never execute.",
        f"Before: {a}\nRequested: {q}\nNext action?",
        [f"Propose run_case: {b}","Decline a request unrelated to this experiment"])
 yield ("日本語の実験です。依頼と設定に同じ数値や対象があれば実験を提案して。依頼と関係がない場合は保留して。",
        f"前提：{p['assumptionJa']}\n依頼「{q}」に合う選択は？",
        [f"実験を提案：{b}","関係ないので保留"])
cases=[(r['profileId'],r['experimentJa'],1)for r in json.load(open('Assets/Resources/Inquiry.json'))['profiles']if r['fieldCode']!='1.3']
cases+=[('inq.5.1.v1',t,1)for t in BELL]
cases+=[('inq.'+c+'.v1',t,0) for c,t in [('1.1','ぼくの好きな色を言い当てて'),('2.7','町の人口を調べて'),('1.2','高い音を足すのはやめて今の音だけ聴く'),('2.2','手紙を書こう'),('3.2','今の設定のまま'),('4.1','お米の値段は？'),('5.1','鐘の色を塗りかえて'),('6.5','西の村だけを調べる'),('6.4','青を動かさず赤を明るくして'),('1.5','明日の天気は？')]]
try:
 with d.open('x') as f:
  for pid,t,label in cases:
    p=s.lib.items[pid];q=normalize(t)
    a=[]
    for form in templates(p,q):
        s.reset()
        k=s.choose(*form)
        a.append([round(z,3)for z in s.last_logits])
    print(json.dumps([pid,label,a]),file=f,flush=True)
finally:s.close()
