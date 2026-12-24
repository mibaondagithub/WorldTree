from rehearse import m,wheel,LABELS,np
import semantics
p=m.lib.items["inq.1.3.v1"]
a,b=p['rubric']
for i in [0,1]:
 for k,cases in wheel.items():
    for x in cases:
        m.reset()
        if i==0:
            q=m.choose('日本語の文の分類。回答者が自分で書いた内容だけを見る。足りない情報を足さない。',
               f"次の生徒のひとことを分類する。『{x}』\nどんな話？",["収支の求め方のみ　"+a,"行き先のみ　"+b,"求め方と行き先を両方言った","明らかな間違い、消えてしまう","説明しない、雑談"])
            print(k,q,end=";")
        else:
            vals=[]
            for y in [a,b,p['misconceptionJa']]:
                q=m.choose('文章読解。書かれていない内容は不明。書き手の答えの正しさは問わない。',f"文「{x}」\nこの文は「{y}」と同じ意味を含みますか？",
                 ["同じ意味を含む","反対のことを言っている","書かれていない"])
                vals.append(str(q))
            print(k,''.join(vals),end=';')
    print(flush=True)
m.close()
