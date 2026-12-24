def wheel_signals(s,words,record=""):
    # Conservation is evaluated against the selected measurement, not a
    # memorised residual. In particular the ideal 100% case may have zero loss.
    s=s.replace('引き受け','受け取').replace('ワット','w').replace('じゅーる','ジュール').replace('引き受け','受け取')
    n=r'(\d+(?:\.\d+)?)'
    measured=re.search(r'入力'+n+r'w軸'+n+r'w残り'+n+'w',plain(record))
    negated=(r'(?:じゃ|では|わけで[はも]|ので[はも]|のじゃ|わけ|はずが|て|ても|んじゃ)?'
             r'(?:ない|なく|無い|ありません|いない|いません|ならない|違う|誤り|おかしい|見え)')
    denial=r'(?:消え(?:去っ|てしまっ|ちゃっ|てしまう|ちゃう|て|た|る|ず)?|消滅(?:する|した|し)?|なくな(?:る|った|って|ら)?|無くなる|無になる|足し算|足す|消失|失われ(?:た|る)?|ゼロになる)'
    # Defer to meaning rather than isolated mentions ("消えたように見えても").
    clean=re.sub(denial+'(?:'+negated+r'|というのは間違い|ことはない|ように見え|ず|ません|とは限ら|のでなく|はしない|ってわけじゃない)','',s)
    clean=re.sub(r'消えず|なくなっていない|消えていない|消えない|消えてない|なくならず|失われず|消えるのではなく|消えはしな','',clean)
    a=bool(re.search(r'(?<!落)(?<!高低)差|より.{0,6}少な|入力が大き|の[一二三四七八]割|四分の|足りない|引(?:き|く|いた|け|いて)|ひ(?:く|き|い)|比べ|開き|差し引|少ない分|引算|釣り合|つり合|取り分|引かれ|マイナス|足りない|−|-',s))
    a|=bool(re.search(r'(?:入力|入る|得た|水から|入って|もらっ|受けた|水の|全体|水が).{0,16}(?:出力|軸|使った|仕事|回転)',s)
         and re.search(r'残[っり]|余[っり]|違い|少な|から|減ら|ひい|大き|多い|うち|だけ',s))
    b=bool(re.search(r'熱|渦|うず|水しぶき|しぶき|水滴|温ま|温め|あたた|振動|震え|摩擦|こすれ|波|ぬくも|水が跳|音[をもにへが]|水音|音$|音の|別の形|形を変|形が変|姿を変|温度が上|乱れ|揺れ|くるくる|水に.{0,4}移|ぐるぐる|かき混ぜ|流れに|水の動き|周りの水|周囲に|周りに',s))
    contradiction=bool(re.search(r'消え(?:た|て|ちゃ|ま|ちま|去|うせ|失|る)|消失|消滅|無くな[るっ]|なくな(?:る|っ)|存在しな|無にな|何も残ら|失われて終|消し飛|なかったことにな|跡形もな|どこにも行かず|(?:残り|余り)(?:は|が)?負|負の値|水より.{0,7}(?:多く|たくさん|多い).{0,6}軸|水.{0,7}より.{0,5}(?:多く|たくさん|多い).{0,5}軸|入力より.{0,6}(?:出力|軸).{0,5}(?:大き|多い)|軸.{0,4}のほうが.{0,5}大き|出力のほうが大き|何もないところから|エネルギー.{0,3}持たない|丸ごと熱|仕事すら残ら|熱にも?.{0,3}ならない',clean))
    if re.search(r'足す|足し算|足した|足して|足せば|加える|たした|割れば|割る|をかけ',clean):
        contradiction|=not b and not re.search(r'足りな|元に|合わせて入力|あと何|和が入力|残り.{0,4}と軸|残りを足',s)
    if re.search(r'(?:軸の出力|出力)から.{0,5}(?:入力|入った|受けた|水の).{0,6}引',clean):contradiction=True
    if re.search(r'水.{0,5}入力は.{0,4}出力から.{0,12}引|(?:残り|余り).{0,7}マイナス[1-9]|(?:残り|余り).{0,7}負の数|[0-9]を足し|[0-9]を加え',clean):contradiction=True
    if not re.search('仮に|だったら|ならば|前の|例えば|たとえば|だとしたら|別の実験',s):
        match=re.search(n+r'w?(?:から|引く|ひく|[-−])'+n+r'w?(?:を?引(?:くと|けば|いて|いたら|いた)|をひくと|は|で|=)'+n,s)
        if match:
            x,y,z=map(float,match.groups())
            a=True
            if abs(x-y-z)>.001 or x<y:contradiction=True
        if measured:
            x,y,z=map(float,measured.groups())
            digits=[float(v) for v in re.findall(n,s)]
            if x in digits and y in digits and x!=y:a=True
            if z in digits and y in digits and y!=z:a=True
            if re.search('残り|余り|余っ|余る|差は|足りない',s) and len(digits)>=2:a=True
            for name,value in [(r'余り|残り|差|残った分|余る分|余った分|不足分',z),(r'軸|出力|軸出力',y),(r'入力',x)]:
                match=re.search('(?:'+name+r')(?:の(?:値|仕事率|分|エネルギー|ほう)|に出る|に届く|で使う|に回る)?(?:は|が|に|で|を|って|の|=)?(?:約|たった)?'+n+r'w(?!(?:か|じゃ|でなく|ではな|なら|よ[り]|のうち|とする|引|[+\-]))',s)
                if match and abs(float(match[1])-value)>.001:contradiction=True
            if z>0 and re.search(r'(?:残り|余り)(?:は|が)?(?:ゼロ|0w|ない)(?!じゃ|では|になら)|全部.{0,3}軸に(?!行くわけじゃ|伝わるわけじゃ)|余らない',clean):contradiction=True
            if x and (re.search('(?:残り|余り).{0,4}入力の半分',s) and abs(z/x-.5)>.001 or '四分の一が軸' in s and abs(y/x-.25)>.001):
                contradiction=True
            if x and re.search(r'効率(?:は|が)?'+n+'%',s):
                eff=float(re.search(r'効率(?:は|が)?'+n+'%',s)[1])
                if abs(100*y/x-eff)>.1:contradiction=True
    if re.search(r'分からない|わかんない|わからん|わかりません|気になっ|自信がない|何秒|分からな|分からず|冷たくて|聞きたい|答えられな|見当も|説明できない|迷って|よく知らな|聞きたい|調べたい|かな$|でしょうか$|教えて|なんだろ|知りたい|って何|思い出せ|関係ある|わかってない',s):
        a=b=contradiction=False
    return [int(a),int(b),int(contradiction)]
