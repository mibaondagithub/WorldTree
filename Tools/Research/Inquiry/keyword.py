from collections import Counter
import json,re,glob,runpy,unicodedata,math
data=json.load(open('Assets/Resources/Canopy.json'))
bank=json.load(open('Assets/Resources/Inquiry.json'))['profiles']
gloss={r['code']:r['reading'] for f in glob.glob('Services/Inquiry/lexicon*.json') for r in json.load(open(f))}
refs={p['anchorLeaf']:gloss[p['fieldCode']] for p in bank}
reading=runpy.run_path('Services/Inquiry/spellings.py')['READING']
def chars(s):
 s=unicodedata.normalize('NFKC',s.lower())
 s=''.join(chr(ord(c)-96) if 'ァ'<=c<='ヶ' else c for c in s)
 return re.findall('[ぁ-んー一-龠a-z0-9々]+',s)
def keys(s):
 out=set()
 for w in chars(s):
  for n in range(1,4):
   for i in range(len(w)-n+1):
    t=w[i:i+n]
    if n==1 and t<'一':continue
    out.add(t)
 return out
docs=[]
for f in data['fields']:
 for i,t in enumerate(f['lessons']):
  ref=f['code']+'/'+str(i)
  title=keys(t['title'])
  docs.append((ref,t['title'],title,title|keys(' '.join([t['idea'],t['example'],reading.get(ref,''),refs.get(ref,'')])),keys(refs.get(ref,''))))
df=Counter(t for d in docs for t in d[3])
def test(s):
 q=keys(s)
 scores=[]
 for k,(ref,t,title,body,gl) in enumerate(docs):
  sc=sum((math.log(337/(1+df[g])))**1.6*(1.7 if g in title else 1)*(.58 if len(g)==1 else 1)*(1 if any(c>='一' for c in g) else .24) for g in body&q if df[g]<136)
  scores.append((round(sc,1),ref,t,','.join(sorted(body&q))))
 return sorted(scores, key=lambda v:-v[0])
if __name__=='__main__':
 cnt=Counter()
 for p in bank:
  a=test(p['promptJa'])
  rank=[r[1] for r in a].index(p['anchorLeaf'])
  cnt[min(rank,3)]+=1
  if rank>0: print(p['fieldCode'],rank+1,a[rank],a[0])
 print(cnt)
 for s in ['落ちる水から軸の仕事を取り出すには？','別のことを選んで手放した価値は？','何がどうなる？','紅茶を飲みたい','電車の時刻表を調べて','ペンギンはどこ','日本の首都を教えて']:
  print(s,test(s)[:1])
