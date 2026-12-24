from stories import *
import solver
def exercise(title):
    scores=[]
    for a in model.lib.rows:
        text=a['title']
        r=model.retrieve(text)
        hits=[model.lib.rows[j]['ref']for j in r['leaves']]
        scores.append((a['ref']in hits,bool(hits and a['ref']==hits[0])))
    print(title,np.array(scores).sum(0).tolist(),flush=True)
if __name__=='__main__':
    exercise('titles')
    for s in ['機会費用','経済学の機会費用とはどんな概念ですか？','店番をした場合の機会費用とは？','選択肢を捨てると何を失う？','限界費用と価格について','機会費用の例が知りたい','機会費用を知りたいよ。','機会コストとは？','時間の使い方と機会費用を教えて','店を手伝うことと機会費用の関係','なぜお店を手伝うと機会費用が生まれるの？','ある選択をする時の機会費用はどう考えるの？']:
        r=model.retrieve(s)
        print(s,[model.lib.rows[i]['ref']for i in r['leaves']])
