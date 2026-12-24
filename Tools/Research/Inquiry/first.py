import sys,time
from pathlib import Path
from PIL import Image
sys.path.insert(0,'Services/Inquiry')
from generator import Generator
t=time.perf_counter()
home=Path('Builds/Dev/Inquiry')
m=Generator(home)
print('Loaded in',round(time.perf_counter()-t,3),flush=True)
print(m.generate('日本語で短く答える。','入力120 Wで出力90 W。差はどこへ？'),flush=True)
print(m.generate('選択肢から一つだけ選ぶ。','落差だけを半分にする操作はどれ？ A:流量を倍にする B:落差を1.5 mにする C:やめる',letters='ABC'),flush=True)
im=Image.open('Builds/Beta/0.2-101d2ef/Evidence/film/04-mill.png').convert('RGB')
im.thumbnail((480,320))
print(m.generate('日本語で写っている形だけを答える。','水辺で見える大きな物体は何ですか？',image=im,limit=40),flush=True)
m.close()
