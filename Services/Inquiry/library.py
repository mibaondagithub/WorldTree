"""Read-only dictionaries for offline inference. No quizzes, keys, logs or transfer data."""
from pathlib import Path
from hashlib import sha256
import json
import re, unicodedata
import numpy as np
from corpus import validate_index
from spellings import READING

E5 = "Xenova/multilingual-e5-small"
E5_REV = "761b726dd34fb83930e26aab4e9ac3899aa1fa78"
CLIP_REV = "6b7c523703ae26e39be4b03774966f8571c7f523"
CLIP = "Xenova/clip-vit-base-patch32"
BACKGROUND = {"sky":"open blue sky, fluffy clouds and bright sunlight",
    "water":"a river of blue water with waves", "land":"green forest, meadows, pebbles, hills and mountains",
    "empty":"an empty pedestal in front of a plain wall, nothing on display"}
SCENES = {"wheel": "a large wooden watermill wheel with spokes and many paddles by a river",
          "bridge": "a wooden footbridge crossing a river, wood deck and two rows of railings"}
def digest(obj):
    return sha256(json.dumps(obj,sort_keys=True,ensure_ascii=False).encode()).hexdigest()
def numerals(s):
    """Typed quantities explicitly printed in the exhibit's A/B controls and legend."""
    return set(re.findall(r'[0-9]+(?:\.[0-9]+)?',unicodedata.normalize('NFKC',s)))
def document(row,readings=None):
    original="　".join(row[k] for k in ("title","idea","example","link"))
    return "　".join(filter(None,((readings or {}).get(row["ref"]),READING.get(row['ref']),original)))
def search_meta(book_hash):
    return dict(sha256=book_hash,edition=2,model=E5,revision=E5_REV,dimension=384,count=336,preprocessing=2)
def vision_meta(labels):
    return dict(captions=digest(labels),model=CLIP,revision=CLIP_REV,dimension=512,preprocessing=1)
def captions(items):
    return {**SCENES, **{p["propId"]:p["captions"][0] for p in items}, **BACKGROUND}
def unit(x):
    v=np.asarray(x,dtype=np.float32)
    l=np.linalg.norm(v,axis=-1,keepdims=True)
    if not np.isfinite(l).all() or (l<=1e-8).any():
        raise ValueError("invalid norm")
    return v/l
def save_index(path,name,meta,matrix,**extras):
    np.savez_compressed(path/(name+".npz"),meta=json.dumps(meta),matrix=matrix,**extras)
class Library:
    def __init__(self,path):
        self.path=Path(path)
        data=json.loads((self.path/"library.json").read_text())
        self.rows=data["rows"]
        self.items={p["profileId"]:p for p in data["items"]}
        self.book=data["bookHash"]
        self.lexicon=data.get("lexicon",{})
        self.readings={self.items[k]["anchorLeaf"]:v["reading"] for k,v in self.lexicon.items()}
        self.labels=captions(self.items.values())
        self.search=None
        self.vision=None
    def documents(self):
        if self.search is None:
            with np.load(self.path/"search.npz",allow_pickle=False) as z:
                v=z["matrix"]
                validate_index(self.rows,v.tolist(),json.loads(str(z["meta"])),search_meta(self.book))
                if digest(self.rows)!=str(z["rows"]):raise ValueError("corpus changed")
                if digest([document(r,self.readings) for r in self.rows])!=str(z['prep']):raise ValueError('text changed')
                self.search=v
        return self.search
    def candidates(self):
        if self.vision is None:
            with np.load(self.path/"vision.npz",allow_pickle=False) as z:
                v=z["matrix"]
                if json.loads(str(z["meta"]))!=vision_meta(self.labels) or v.shape!=(len(self.labels),512) or list(z["names"])!=list(self.labels):
                    raise ValueError("vision labels changed")
                if not np.allclose(v,unit(v),atol=0.00001):raise ValueError("vision norm")
                self.vision=v
        return self.vision
