from pathlib import Path
import sys
sys.path.insert(0,"Tools")
import inquiry_music_proof as m
from inquiry_music_proof import *
m.RATE=RATE=24000
id=sys.argv[1]if len(sys.argv)>1 else 'iq-all42-01'
d=Path("Builds/Beta")/id/'Evidence/inqMusic'
raw=d/'mix.f32le'
mix=decoder(raw, ['-f','f32le','-ar','48000','-ac','2'])
data=json.loads((DATA/'manifest.json').read_text())
masters=[decoder(DATA/(t+'.mp3'))[round(a['fromSec']*RATE):]for t,a in zip(IDS,data)]
for ident,lo,hi,offset in csv.reader((d/'takes.tsv').open(),delimiter='\t'):
    start=round((float(lo)+.8)*RATE)
    part=mix[start:start+6*RATE]
    from frequency import coherence
    vals=[]
    for tag,b in zip(IDS,masters):
        s,lag=peak(b,part,float(offset)+.8)
        i=round((float(offset)+.8+lag)*RATE)
        val=coherence(part,b[i:i+len(part)],RATE)
        vals.append((round(val,4),tag))
    print(ident,sorted(vals,reverse=True)[:2])
