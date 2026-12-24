import sys
sys.path.insert(0,'Services/Inquiry')
from solver import *
home=Path("Builds/Dev/Inquiry")
m=Solver(home,home/'index')
p=m.lib.items["inq.1.3.v1"]
r=p["rubric"]
q=["水が持っていた分と軸の出力の差が熱に移るんだ。","入れた分と軸へ出た分を引き算する。","うずに変わったよ。","軸以外のエネルギーは消滅する。","木の実を見かけたよ。","水から得た分と軸の出力の差が、渦や熱に回るんだ","熱になったんだよ","入力と出力の差は消えたよ",*r,"。".join(r),p["misconceptionJa"],"思い出せません。"]
exp="CABDECBDABCDE"
for variant in [0,1,2,3,4]:
  row=""
  for a in q:
    example="例：『板の色は青い』は無関係なので、E。\n" if variant in [1,3] else ""
    system="You are an expert in Japanese semantic classification. Use ONLY what is stated in the student answer. No guessing." if variant<=1 else "你是严格的日语句子分类专家。仅判断学生回答中实际提到的内容，不能补充答案。"
    prompt=example+f"Claim 1: {r[0]}。 Claim 2: {r[1]}。 False: {p['misconceptionJa']}。\nStudent response: {a}\nWhich claim is mentioned by the student? Never infer omitted information." if variant<=1 else example+f"知识点①：{r[0]}。\n知识点②：{r[1]}。\n错误观点：{p['misconceptionJa']}。\n学生回答：「{a}」\n这句话具体讲了哪些知识点？"
    options=[f"Only 1 ({r[0]})",f"Only 2 ({r[1]})","Both 1 and 2 explicitly mentioned","False answer or contradiction","Unrelated or unsure"] if variant<=1 else [f"只提到①：{r[0]}",f"只提到②：{r[1]}","明确说了①和②两个内容","错误或与知识点矛盾","完全无关或者不清楚"]
    if variant==4:
      system="日本語で発言の意味を分類する。省略された要素を勝手に補わない。"
      prompt=f"水車の実験で子どもが言った一言「{a}」は次の分類のどれ？"
      options=[r[0]+"ことだけを言った",r[1]+"ことだけを言った","差の計算と熱などの移動先を両方とも言った","残った分が消えると間違えた","わからない・無関係な話"]
    k=m.choose(system,prompt,options)
    row+=chr(65+k)
  print(variant,exp,row,sum(a==b for a,b in zip(row,exp)),flush=True)
m.close()
