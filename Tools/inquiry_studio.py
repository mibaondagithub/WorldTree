"""Build a CLIP image-reference matrix only from synthetic development poses."""
from pathlib import Path
import sys, json
import numpy as np
from collections import Counter
from hashlib import sha256
root=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(root/'Services/Inquiry'))
from library import Library,CLIP_REV,unit,digest
def prepare(folder,dest):
    lib=Library(dest)
    labels,vectors=[],[]
    assert folder.name and (folder/"pass.txt").stat().st_size
    assert (folder/"network.sb").exists()
    for line in (folder/"development.tsv").read_text().splitlines():
        key,*vals=line.split('\t')
        assert key in lib.labels and len(vals)==512
        v=np.asarray(vals,dtype=np.float32)
        assert np.isfinite(v).all() and abs(np.linalg.norm(v)-1)<1e-4
        labels.append(key);vectors.append(v)
    counts=Counter(labels)
    for name in lib.labels:
        if name.startswith('prop.'):assert counts[name]==3,name
    assert counts['wheel']==counts['bridge']==5 and counts['sky'] and counts['land'] and counts['empty']
    src=(folder.parents[1]/'revision').read_text().strip()
    np.savez_compressed(dest/'studio.npz',revision=CLIP_REV,labels=labels,vectors=unit(vectors),source=src,
        caption_digest=digest(lib.labels),sha256=sha256((folder/"development.tsv").read_bytes()).hexdigest())
    print(src,len(labels),'development views',len(counts),'classes')
if __name__=='__main__':prepare(Path(sys.argv[1]),root/'Builds/Dev/Inquiry/index')
