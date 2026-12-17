"""Assemble a non-executable, trusted subset for an isolated inference helper."""
from pathlib import Path
import sys, json, argparse, shutil, time
ROOT=Path(__file__).resolve().parents[1]
HOME=ROOT/'Builds/Dev/Inquiry'
SRC=ROOT/'Services/Inquiry'
sys.path.insert(0,str(SRC))
from corpus import load_corpus,manifest
from encoders import Encoders
from library import *
def build(dest,items,force=False):
    dest.mkdir(parents=True,exist_ok=True)
    book=ROOT/'Assets/Resources/Canopy.json'
    rows=load_corpus(book)
    info=manifest(book,E5,E5_REV,384)
    subset=[{key:p[key] for key in ["profileId","revision","anchorLeaf","propId","captions","variants","labKind","rubric","misconceptionJa","assumptionJa"]} for p in items]
    d=dict(bookHash=info["sha256"],rows=rows,items=subset)
    (dest/'library.json').write_text(json.dumps(d,ensure_ascii=False,separators=(',',':')))
    enc=Encoders(HOME/'models')
    lib=Library(dest)
    for name in ['search','vision']:
        try:
            if force:raise FileNotFoundError
            (lib.documents if name=='search' else lib.candidates)()
        except (FileNotFoundError,ValueError,KeyError):
            t=time.perf_counter()
            if name=='search':
                vectors=enc.e5([document(r) for r in rows],False)
                save_index(dest,name,info,vectors,rows=digest(rows),prep=digest([document(r) for r in rows]))
            else:
                labels=captions(subset)
                vectors=enc.clip_text(list(labels.values()))
                save_index(dest,name,vision_meta(labels),vectors,names=list(labels))
            print(name,vectors.shape,round(time.perf_counter()-t,2),'s',flush=True)
    check=Library(dest)
    check.documents()
    check.candidates()
    print("Index",digest(rows),len(subset),"episodes")
def package(dest):
    # Reuse the verified, content-bound embeddings. A moved app remains playable
    # without weights or Python. Asset data and helper source travel with the app.
    dest.mkdir(exist_ok=False,parents=True)
    here=HOME/'index'
    data=json.loads((ROOT/'Assets/Resources/Inquiry.json').read_text())
    build(here,data['profiles'])
    for name in ['library.json','search.npz','vision.npz']:
        shutil.copyfile(here/name,dest/name)
    for name in ['worker','encoders','corpus','library','generator','solver','spellings']:
        shutil.copyfile(SRC/(name+'.py'),dest/(name+'.py'))
    if (here/'studio.npz').is_file():
        with np.load(here/'studio.npz',allow_pickle=False) as z:
            if str(z['caption_digest'])==digest(Library(here).labels) and str(z['revision'])==CLIP_REV:
                shutil.copyfile(here/'studio.npz',dest/'studio.npz')
if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('--package',type=Path)
    ap.add_argument('--force',action='store_true')
    a=ap.parse_args()
    if a.package: package(a.package)
    else:
        reg=ROOT/'Assets/Resources/Inquiry.json'
        build(HOME/'index',json.loads(reg.read_text())['profiles'] if reg.exists() else [],a.force)
