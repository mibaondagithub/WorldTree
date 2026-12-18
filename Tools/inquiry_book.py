"""Rebuild the trusted Unity text assets. Checks explicit addresses, never floats."""
from pathlib import Path
import json, hashlib, argparse, re, uuid, runpy
ROOT=Path(__file__).resolve().parents[1]
SRC=ROOT/'Curriculum/Inquiry'
OUT=ROOT/'Assets/Resources'
STRS="objectJa detailJa linkJa assumptionJa resultSchema fallbackJa bossJa misconceptionJa experimentJa questionJa readoutJa sourceJa hintJa".split()
LISTS={"captions":4,"rubric":2,"wrong":2,"transfer":4,"variants":2}
KINDS={"QUANT","DATA","GRAPH","RULE","FORM","SOURCE"}
def read(p):
    return json.loads(p.read_text())
def text(s):
    return isinstance(s,str) and s==s.strip() and s and not re.search(r'[\x00-\x1f<>가-힣]',s)
def build(partial=False):
    bs=(OUT/'Canopy.json').read_bytes()
    book=json.loads(bs)
    routes=read(SRC/'routes.json')
    fields=book['fields']
    voices={}
    for page in range(1,4):
        parts=read(SRC/'Dialogue'/('voices%d.json'%page))
        assert len(parts)==14
        for row in parts:
            code=row['code']
            assert code not in voices and set(row)=={'code','askA','askB','challenge','again'}
            lines={key:value for key,value in row.items() if key!='code'}
            assert len(set(lines.values()))==4
            assert all(text(line) and 11<=len(line)<=33 for line in lines.values()),code
            voices[code]=lines
    assert set(voices)=={t['code'] for t in fields}
    assert len(routes)==len(fields)==42 and book['edition']==2
    assert len({p['fieldCode'] for p in routes})==42
    assert {r["labKind"] for r in routes}==KINDS
    assert [sum(r["batch"]==i for r in routes) for i in range(1,8)]==[6]*7
    refs={f["code"]+"/"+str(i) for f in fields for i in range(8)}
    profiles=[]
    keys=[]
    for f,(p,t) in enumerate(zip(routes,fields)):
        code=t['code']
        assert p['fieldCode']==code and p['anchorLeaf'] in refs and p['linkRef'] in refs
        assert p['anchorLeaf'].split('/')[0]==code and p['linkRef'].split('/')[0]!=code
        assert len(t['lessons'])==8 and text(p['promptJa'])
        base=SRC/code
        if partial and not (base/'answer.json').is_file(): continue
        x=read(base/'episode.json')
        assert set(x)==set(STRS)|set(LISTS),(code,set(x)^(set(STRS)|set(LISTS)))
        for k in STRS:assert text(x[k]),(code,k)
        for k,n in LISTS.items():
            if code=='1.3' and k=='variants': n=8
            assert isinstance(x[k],list) and len(x[k])==n and all(map(text,x[k])) and len(set(x[k]))==n,(code,k)
        assert len(x["experimentJa"].encode('utf-16-le'))<=148 and len(x["captions"][0])<230
        assert not set(x['rubric'])&set(x['wrong'])
        assert re.fullmatch(r'[\x20-\x7e]+',x['captions'][0])
        anchor=p['anchorLeaf']
        profile="inq."+code+".v1"
        item=dict(x,**voices[code],**{k:v for k,v in p.items() if k!='batch'},profileId=profile,revision=1,
            propId="prop."+code,evidenceIds=[anchor+"#idea",anchor+"#example"])
        key=read(base/'answer.json')
        ok=key['accepted']
        assert len(key)==1 and isinstance(ok,list) and 1<=len(ok)<=2 and len(set(ok))==len(ok)
        assert all(type(a)==int and 0<=a<3 for a in ok)
        keys.append(dict(profileId=profile,accepted=ok))
        profiles.append(item)
    assert len(profiles)==42 or partial
    return {'version':1,'bookHash':hashlib.sha256(bs).hexdigest(),'profiles':profiles},{'answers':keys}
def word_list(doc):
    """Index public spelling variants and subject headings, never quiz or model labels."""
    service=ROOT/'Services/Inquiry'
    kanji=runpy.run_path(str(service/'spellings.py'))['READING']
    readings={}
    for file in sorted(service.glob('lexicon[1-7].json')):
        for term in read(file):
            assert term['code'] not in readings and text(term['reading'])
            readings[term['code']]=term['reading']
    entries=read(SRC/'headwords.json')
    routes=read(SRC/'routes.json')
    addresses={p['anchorLeaf'] for p in routes}
    assert set(entries)==addresses and len(entries)==42
    assert set(readings)=={r['fieldCode'] for r in routes}
    assert set(kanji)=={k+'/0' for k in readings}
    glossary=[]
    index=[]
    for field in read(OUT/'Canopy.json')['fields']:
        code=field['code']
        for level in range(8):
            ref=code+'/'+str(level)
            heading=entries.get(ref,[])
            assert not heading or (len(set(heading))==len(heading)==4 and
                all(text(t) and len(t)<=10 and '・' not in t for t in heading))
            glossary.append('・'.join(heading))
            index.append(' '.join(filter(None,(kanji.get(ref),readings[code] if heading else ''))))
    return dict(bookHash=doc['bookHash'],headwords=glossary,readings=index)

def bake(check,partial):
    doc,key=build(partial)
    for k,x in [('Inquiry',doc),('InquiryAnswers',key),('InquiryWords',word_list(doc))]:
        p=OUT/(k+'.json')
        raw=json.dumps(x,ensure_ascii=False,indent=2)+'\n'
        if check: assert p.read_text()==raw,p
        else:p.write_text(raw)
        meta=Path(str(p)+'.meta')
        if not meta.exists() and not check:
            meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData:\n  assetBundleName:\n  assetBundleVariant:\n')
        assert meta.is_file()
    print('Inquiry episodes',len(doc['profiles']),'book',doc['bookHash'])
if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('--check',action='store_true')
    ap.add_argument('--partial',action='store_true')
    a=ap.parse_args()
    bake(a.check,a.partial)
