from rehearse import m,wheel,LABELS,np
import semantics
for k,cases in wheel.items():
    for x in cases:
        m.reset()
        p=m.lib.items["inq.1.3.v1"]
        a=m.teach(dict(observationB="入力 120 W　軸 90 W　残り 30 W"),p,x)
        code=p['profileId']
        signals=semantics.signals(x,m.enc.e5([x],True)[0],m.lib.lexicon[code],m.rubrics[code])
        z=signals[0][0]
        print(k,LABELS.index(a['label']),''.join(str(int(q)) for q in signals[1]),','.join(str(round(v*1000)-800)for v in z),','.join(str(round(float(v-max(m.last_logits)),1))for v in m.last_logits))
m.close()
