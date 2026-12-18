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
import semantics, water, interpret
import calibrate_concepts
import inquiry_runtime
from hashlib import sha256
def build(dest,items,force=False):
    dest.mkdir(parents=True,exist_ok=True)
    frozen=SRC/'wheel-calibration.json'
    meta=json.loads(frozen.read_text())
    for key,file in [('featureSha',SRC/'water.py'),('source',ROOT/'Curriculum/Inquiry/Practice/wheel_utterances.json')]:
        if sha256(file.read_bytes()).hexdigest()!=meta[key]:raise ValueError("recalibrate the wheel model: "+key)
    water.load(SRC)
    shutil.copyfile(frozen,dest/frozen.name)
    book=ROOT/'Assets/Resources/Canopy.json'
    rows=load_corpus(book)
    info=manifest(book,E5,E5_REV,384)
    subset=[{key:p[key] for key in ["profileId","revision","anchorLeaf","propId","captions","variants","labKind","rubric","misconceptionJa","assumptionJa"]} for p in items]
    lex={}
    for item,entry in zip(items,subset):
        entry["quantities"]=sorted(numerals(" ".join([*item["variants"],item["assumptionJa"],item["sourceJa"],item["experimentJa"]])))
    available={p["profileId"] for p in subset}
    for file in sorted(SRC.glob("lexicon[1-7].json")):
        for entry in json.loads(file.read_text()):
            key="inq."+entry["code"]+".v1"
            if key in available:
                assert key not in lex
                assert set(entry)==set("code reading a b falsehood termsA termsB termsFalse".split())
                lex[key]=entry
    if "inq.1.3.v1" in available:
        w=semantics.wheel()
        if 'inq.1.3.v1' in lex:w['reading']=lex['inq.1.3.v1']['reading']
        lex['inq.1.3.v1']=w
    d=dict(bookHash=info["sha256"],rows=rows,items=subset,lexicon=lex)
    (dest/'library.json').write_text(json.dumps(d,ensure_ascii=False,separators=(',',':')))
    enc=Encoders(HOME/'models')
    lib=Library(dest)
    if len(subset)==42:
        source=SRC/'concept-calibration.json'
        weights=json.loads(source.read_bytes())
        calibrate_concepts.verify(lib,weights)
        shutil.copyfile(source,dest/source.name)
        try:
            if force:raise FileNotFoundError
            interpret.load(dest,lib)
        except (ValueError,KeyError,FileNotFoundError):
            calibrate_concepts.pack(enc,dest,weights)
            interpret.load(dest,lib)
    try:
        if force:raise FileNotFoundError
        semantics.unpack(dest,subset,lex)
    except (FileNotFoundError,ValueError,KeyError):
        semantics.pack(dest,subset,lex,enc)
    for name in ['search','vision']:
        try:
            if force:raise FileNotFoundError
            (lib.documents if name=='search' else lib.candidates)()
        except (FileNotFoundError,ValueError,KeyError):
            t=time.perf_counter()
            if name=='search':
                ds=[document(r,lib.readings) for r in rows]
                vectors=enc.e5(ds,False)
                save_index(dest,name,info,vectors,rows=digest(rows),prep=digest(ds))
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
    receipt=inquiry_runtime.verify()
    print("Pinned offline model files",receipt['modelFiles'],"bytes",receipt['modelBytes'])
    dest.mkdir(exist_ok=False,parents=True)
    here=HOME/'index'
    data=json.loads((ROOT/'Assets/Resources/Inquiry.json').read_text())
    build(here,data['profiles'])
    for name in ['library.json','search.npz','vision.npz','concepts.npz','wheel-calibration.json',
                 'concept-calibration.json','examples.npz']:
        shutil.copyfile(here/name,dest/name)
    for name in ['worker','encoders','corpus','library','generator','solver','spellings','semantics','water','interpret']:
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
