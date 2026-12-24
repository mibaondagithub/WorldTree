import sys
sys.path.insert(0,'Services/Inquiry')
from solver import *
home=Path("Builds/Dev/Inquiry")
m=Solver(home,home/'index')
p=m.lib.items["inq.1.3.v1"]
r=p["rubric"]
q=["水が持っていた分と軸の出力の差が熱に移るんだ。","入れた分と軸へ出た分を引き算する。","うずに変わったよ。","軸以外のエネルギーは消滅する。","木の実を見かけたよ。","水から得た分と軸の出力の差が、渦や熱に回るんだ","熱になったんだよ","入力と出力の差は消えたよ",*r,"。".join(r),p["misconceptionJa"],"思い出せません。"]
exp="CABDECBDABCDE"
for v in range(3):
  for target in r+[p['misconceptionJa']]:
    s1=""
    for a in q:
      if v==0:
        s="You are a semantic textual entailment classifier. Answer yes only if hypothesis follows directly from the student's Japanese text, never use world knowledge."
        t=f"Student: {a}\nHypothesis: {target}。\nDoes the student's sentence express this?"
        opts=["Yes","No"]
      if v==1:
        s="学生の答えに、特定の意味が含まれているかどうかを判定。書かれていないことを補わない。"
        t=f"判定対象「{target}」\n生徒の答え「{a}」\nこの生徒は判定対象の内容を述べていますか？"
        opts=["述べている、類似表現","述べていない、内容が違う、またはその逆"]
      if v==2:
        s="你是一位日语教师。判断学生的回答是否包含指定的意思，绝对不要推测未提到的内容。"
        t=f"要求表达的意思：「{target}」\n学生回答：「{a}」\n学生提到这个意思了吗？"
        opts=["是，表达了这个意思","否，没有提到或意思相反"]
      k=m.decode(s,t+'\n'+join_options(opts)+'\nAnswer:',letters="AB")
      s1+=str(round(k.scores[0]-k.scores[1],1))+" "
    print(v,target,s1,flush=True)
m.close()
