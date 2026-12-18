"""Ground Japanese statements against meter readings, then calibrate decoder
logits and semantic vectors on independent, author-written development data.
Only aggregate coefficients travel in the application. No runtime learning.
"""
import re, json
from pathlib import Path
import numpy as np
from semantics import plain, LABELS
from library import E5_REV
from generator import Generator
VERSION="1."+E5_REV+"."+Generator.revision
NUMBER=r"(\d+(?:\.\d+)?)"
UNKNOWN=r'わか[らん]|分から(?:な|ず|ん)|わかりません|自信がない|何秒|分からず|答えられな|見当も|説明できない|迷って|知らな|聞きたい|調べたい|でしょうか$|教えて|なんだろ|知りたい|って何|思い出せ|関係ある'
BALANCE=(r'(?<!落)(?<!高低)差|より.{0,6}少な|入力が大き|[一二三四五六七八九]割|分の[一二三四五六七八九]|'
         r'引(?:き|く|いた|け|いて|かれ)|ひ(?:く|き|い)|比べ|開き|少ない分|引算|釣り合|つり合|取り分|'
         r'マイナス|足りない|[0-9]w?[−-]')
FLOW=(r'熱|渦|うず|しぶき|水滴|温ま|温め|あたた|振動|震え|摩擦|こすれ|波|ぬくも|水が跳|'
      r'音[をもにへが]|水音|音$|音の|別の形|形を変|形が変|姿を変|温度が上|乱れ|揺れ|'
      r'くるくる|水に.{0,4}移|ぐるぐる|かき混ぜ|流れに|水の動き|周りの水|周囲に|周りに|水をかき')
NEGATION=(r'(?:消え(?:去っ|てしまっ|ちゃっ|てしまう|ちゃう|て|た|る)?|消滅(?:する|した|し)?|なくな(?:る|った|って|ら)?|'
          r'無くなる|無になる|足し算|足す|消失|失われ(?:た|る)?|ゼロになる)'
          r'(?:(?:じゃ|では|わけで[はも]|ので[はも]|のじゃ|わけ|はずが|て|ても|んじゃ)?'
          r'(?:ない|なく|無い|ありません|いない|いません|ならない|違う|誤り|おかしい|見え)|'
          r'というのは間違い|ことはない|ように見え|ず|ません|とは限ら|のでなく|はしない|ってわけじゃない)')
LOSS=(r'消え(?:た|て|ちゃ|ま|ちま|去|うせ|失|る)|消失|消滅|無くな[るっ]|なくな(?:る|っ)|存在しな|無にな|'
      r'何も残ら|失われて終|消し飛|なかったことにな|跡形もな|どこにも行かず|(?:残り|余り)(?:は|が)?負|負の値|'
      r'水.{0,7}より.{0,6}(?:多く|たくさん|多い).{0,6}軸|入力より.{0,6}(?:出力|軸).{0,5}(?:大き|多い)|'
      r'軸.{0,4}のほうが.{0,5}大き|出力のほうが大き|何もないところから|エネルギー.{0,3}持たない|'
      r'丸ごと熱|熱にも?.{0,3}ならない|(?:軸|出力)から.{0,7}(?:入力|受けた|水の).{0,6}引|'
      r'入力は.{0,4}出力から.{0,12}引|(?:残り|余り).{0,12}マイナス[1-9]|[0-9]を(?:足し|加え)')
def meter(s,record):
    """Return balance evidence and conflicts with the supplied W readout."""
    if re.search('仮に|だったら|ならば|前の|例えば|たとえば|だとしたら|別の実験',s):return False,False
    a=error=False
    n=NUMBER
    match=re.search(n+r'w?(?:から|引く|ひく|[-−])'+n+r'w?(?:を?引(?:くと|けば|いて|いたら|いた)|をひくと|は|で|=)'+n,s)
    if match:
        x,y,z=map(float,match.groups())
        a=True
        error=abs(x-y-z)>.001 or x<y
    measured=re.search(r'入力'+n+r'w軸'+n+r'w残り'+n+'w',plain(record))
    if not measured:return a,error
    x,y,z=map(float,measured.groups())
    digits=[float(v)for v in re.findall(n,s)]
    a=a or (x in digits and y in digits and x!=y) or (z in digits and y in digits and y!=z)
    if re.search('残り|余り|余っ|余る|差は|足りない',s) and len(digits)>=2:a=True
    for noun,value in [('余り|残り|差|残った分|余る分|余った分|不足分',z),('軸|出力|軸出力',y),('入力',x)]:
        token=('(?:'+noun+r')(?:の(?:値|仕事率|分|エネルギー|ほう)|に出る|に届く|で使う|に回る)?'
               r'(?:は|が|に|で|を|って|の|=)?(?:約|たった)?'+n+r'w(?!(?:か|じゃ|でなく|ではな|なら|より|のうち|とする|引|[+\-]))')
        for m in re.finditer(token,s):
            if abs(float(m[1])-value)>.001:error=True
    if z>0 and re.search(r'(?:残り|余り)(?:は|が)?(?:ゼロ|0w|ない)(?!じゃ|では|になら)|全部.{0,3}軸に(?!行くわけ|伝わるわけ)|余らない',s):
        error=True
    if x and re.search('(?:残り|余り).{0,4}入力の半分',s) and abs(z/x-.5)>.001:error=True
    match=re.search('効率(?:は|が)?'+n+'%',s)
    if x and match and abs(100*y/x-float(match[1]))>.1:error=True
    return a,error

def ratios(s,record):
    m=re.search(r'入力'+NUMBER+r'w軸'+NUMBER+r'w残り'+NUMBER+'w',plain(record))
    if not m:return False
    x,y,z=map(float,m.groups())
    if not x:return False
    numerals='零一二三四五六七八九'
    for k in re.finditer(r'([一二三四五六七八九])分の([一二三四五六七八九])(?:が|を|は)(軸|残り|余り)',s):
        if k[1] not in numerals:continue
        fraction=numerals.index(k[2])/numerals.index(k[1])
        if abs((y if k[3]=='軸' else z)/x-fraction)>.0001:return True
    return False

def evidence(text,record):
    s=plain(text).replace('引き受け','受け取').replace('ワット','w')
    a,error=meter(s,record)
    a|=bool(re.search(BALANCE,s))
    a|=bool(re.search(r'(?:入力|入る|得た|水から|入って|もらっ|受けた|水の|全体|水が).{0,16}(?:出力|軸|使った|仕事|回転)',s)
            and re.search(r'残[っり]|余[っり]|違い|少な|から|減ら|ひい|大き|多い|うち|だけ',s))
    b=bool(re.search(FLOW,s))
    clean=re.sub(NEGATION,'',s)
    c=error or ratios(s,record) or bool(re.search(LOSS,clean))
    if re.search(r'足す|足し算|足した|足して|足せば|加える|たした|割れば|割る|をかけ',clean):
        c|=not b and not re.search(r'足りな|元に|合わせて入力|あと何|和が入力|残り.{0,4}と軸|残りを足',s)
    if re.search(UNKNOWN,s):a=b=c=False
    return int(a),int(b),int(c)

def features(text,record,vec,logits):
    a,b,c=evidence(text,record)
    domain=np.array([a,b,a*b,c,not(a or b or c)],float)
    z=np.asarray(logits,dtype=float)
    if z.shape!=(5,) or not np.isfinite(z).all():raise ValueError('evidence logits')
    return np.r_[vec*2.5, (z-z.mean())*.13, domain, 1.]

def train(rows,labels,penalty=.64):
    # Closed-form regularized least squares, with zero evidence centring
    # learned implicitly by the bias column. No free-form decoding or keys.
    y=np.eye(len(LABELS))[np.asarray(labels)]
    x=np.asarray(rows,dtype=float)
    return x.T@np.linalg.solve(x@x.T+np.eye(len(x))*penalty,y)

def load(path):
    with (Path(path)/"wheel-calibration.json").open() as f:
        data=json.load(f)
    if data['revision']!=VERSION or tuple(data['labels'])!=LABELS:raise ValueError("wheel model mismatch")
    w=np.asarray(data['weights'],float)
    if w.shape!=(395,5) or not np.isfinite(w).all():raise ValueError("wheel weights")
    return w

def classify(weights,text,record,vec,logits):
    scores=features(text,record,vec,logits)@weights
    return int(np.argmax(scores))
