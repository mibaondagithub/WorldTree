"""Independent code/edge/PDF audit and optional offline GEXF/data archive."""
from __future__ import annotations
from pathlib import Path
from collections import Counter, defaultdict
from xml.sax.saxutils import quoteattr
from xml.etree import ElementTree as ET
import argparse, base64, csv, gzip, hashlib, io, json, math, re, zipfile
import build

ROOT=build.ROOT
TAGS=['overview','heading','course','content','goal','guidance','kanji']
GEXF='http://gexf.net/1.3'
EDIT=['topic','trail']
def table(f):
    op=gzip.open if f.suffix=='.gz' else open
    with op(f,'rt',encoding='utf-8-sig',newline='') as fp:
        for row in csv.DictReader(fp):
            assert all(x is not None for x in row.values())
            yield row
def label(i,d):
    s=d['names'].get(str(i),[None])[0] or d['texts'][i].strip().splitlines()[0]
    v=re.sub(r'\s+',' ',s)
    return v[:45]+'…' if len(v)>46 else v
def check(out,cache):
    raw=(out/'index.html').read_text('utf-8')
    assert (out/'index.ko.html').read_text('utf-8')==raw
    d=json.loads(gzip.decompress(base64.b64decode(re.search(r'<span hidden data-packed>([A-Za-z0-9=/+]+)</span>',raw)[1])))
    info=json.loads((out/'coverage.json').read_text('utf-8'))
    assert d['info']==info
    source=build.get_inputs(cache,False)
    C=d['codes'];N=len(C)
    ids={c:i for i,c in enumerate(C)};assert len(ids)==N==16887
    sourceRows=[]
    for letter in 'ejh':
        values=list(csv.reader(io.StringIO(source[letter+'.csv'])))[2:]
        sourceRows.extend((c,name,int(no),body) for name,no,body,c in values)
    assert [r[0] for r in sourceRows]==C and [r[3] for r in sourceRows]==d['texts']
    nodes=list(table(out/'nodes.csv'));edges=list(table(out/'edges.csv'));coords=list(table(out/'coordinates.csv'))
    assert [r['Id'] for r in nodes]==[r['Id'] for r in coords]==C
    assert len(set((r['x'],r['y'],r['z']) for r in coords))==N
    for i,(c,name,no,body) in enumerate(sourceRows):
        row=nodes[i];v=coords[i]
        assert (name,no)==(row['area'],int(row['row']))
        assert row['gradeKey']==c[5] and row['category']==TAGS[int(d['types'][i])]
        assert row['scope']==C[d['units'][i]] and row['scope'][:3]==c[:3]
        assert v['areaId'][:3]==c[:3] and all(math.isfinite(float(v[x])) for x in ('x','y','z'))
        if row['category']=='course':
            assert row['ja'] and row['ko']
        p=d['parent'][i]
        assert p<i and (C[p] if p!=-1 else '')==row['parent']
    assert not any(r['Label'].startswith(('=','+','-','@')) for r in nodes)
    assert sum(row['category']=='content' for row in nodes)==9336
    base={(C[p],C[i],'tree') for i,p in enumerate(d['parent']) if p>=0}
    base.update((C[a],C[b],k) for a,b,k,n in d['edges'])
    observed={(e['Source'],e['Target'],e['kind']) for e in edges}
    assert base==observed and len(base)==len(edges)==18310
    assert Counter(e['kind'] for e in edges)==info['types']
    degree=Counter();lexdegree=Counter()
    for e in edges:
        a,b=e['Source'],e['Target'];t=e['kind']
        assert a!=b and a in ids and b in ids
        assert e['Type']==('Undirected' if t in EDIT else 'Directed')
        if t in ('order','parallel'):assert '履修' in d['texts'][ids[e['evidence']]]
        degree.update((a,b))
    citations=set()
    for line in source['cs-citations-20250817.ttl'].splitlines():
        if 'schema:citation' not in line:continue
        from_id,*targets=re.findall(r'jp-cos/([a-zA-Z0-9]{16})>',line)
        citations.update((from_id,c) for c in targets)
    assert citations=={(a,b) for a,b,k in observed if k=='cite'}
    # Validate the optional pair export independently against the compressed inverted term index.
    postings=defaultdict(list)
    for ja,ko,indices in d['terms']:
        assert indices==sorted(set(indices))
        for j,src in enumerate(indices):
            for dst in indices[j+1:]:postings[src*N+dst].append(ja)
    n=0
    for row in table(out/'term-edges.csv.gz'):
        a,b=row['Source'],row['Target'];i,j=ids[a],ids[b]
        assert i<j and row['kind']=='word' and row['Type']=='Undirected'
        assert row['Label']==' / '.join(postings.pop(i*N+j))
        n+=1;lexdegree.update((a,b))
    assert not postings and n==144184
    for row in coords:
        c=row['Id'];assert int(row['degree'])==degree[c]
        assert int(row['degree_with_shared_terms'])==degree[c]+lexdegree[c]
    matrix=list(table(out/'area-matrix.csv'))
    assert len(matrix)==52
    labels=[r['教科領域'] for r in matrix];assert len(set(labels))==52
    counts=Counter(tuple(sorted([a[:3],b[:3]])) for a,b,k in observed if k!='tree')
    for i,row in enumerate(matrix):
        for j,nm in enumerate(labels):
            assert int(row[nm])==counts[tuple(sorted((labels[i][:3],nm[:3])))]
    walks=[(w[0],w[1],str(k+1),C[i],*d['names'][str(i)]) for w in d['paths'] for k,i in enumerate(w[4])]
    assert [tuple(row.values()) for row in table(out/'walks.csv')]==walks
    assert len(list(table(out/'hierarchy-corrections.csv')))==31
    print('Verified MEXT row-by-row identity, 16,887 coordinates, 18,310 base edges, 144,184 optional pairs, 52 x 52 cells and',len(walks),'trail steps.')
    return d,nodes,edges,coords


def gexf(out,d,nodes,edges,coords,xsd):
    """GEXF 1.3. Keep relation kind, direction and evidence plus the viewer's XYZ coordinates."""
    dest=out/'curriculum-3d.gexf'
    light=['#096B9D','#AE5817','#287746','#B92F53','#7046A2','#007E73','#526A7B']
    groups=['56JZ','CPQITX','1HLd','234KR','89ABbc','7FGUWYa','MN0no']
    attributes={'area':'string','category':'string','stage':'string','gradeKey':'string','scope':'string','row':'integer',
                'parent':'string','ko':'string','degree':'integer','x':'double','y':'double','z':'double'}
    def attrs(obj):
        return '<attvalues>'+''.join('<attvalue for='+quoteattr(k)+' value='+quoteattr(v)+'/>' for k,v in obj.items() if v)+'</attvalues>'
    with dest.open('w',encoding='utf-8') as f:
        f.write('<?xml version="1.0" encoding="UTF-8"?>\n')
        f.write('<gexf xmlns="'+GEXF+'" version="1.3">\n')
        f.write('<meta><creator>'+build.TITLE+'</creator><description>Adapted from MEXT 82V12, 83V11, 84V10 and JP-COS 3.0 (CC BY 4.0, 教育データプラス研究会). See README.md for definitions and attribution.</description></meta>\n')
        f.write('<graph mode="static" defaultedgetype="directed" idtype="string">\n<attributes class="node">')
        for k,t in attributes.items():f.write(f'<attribute id="{k}" title="{k}" type="{t}"/>')
        f.write('</attributes>\n<attributes class="edge"><attribute id="relation" title="relation" type="string"/><attribute id="evidence" title="evidence" type="string"/></attributes>\n<nodes>\n')
        for i,(node,coords_i) in enumerate(zip(nodes,coords)):
            cid=node['Id'];row={**node,**coords_i}
            f.write(f'<node id="{cid}" label={quoteattr(label(i,d))}>')
            f.write(attrs({key:row[key] for key in attributes}))
            f.write('<position x="{x}" y="{y}" z="{z}"/>'.format(**row))
            hx=light[next(i for i,x in enumerate(groups) if cid[2] in x)]
            r,g,b=[int(hx[j:j+2],16) for j in (1,3,5)]
            rad=[.7,1.75,2.5,5.5][int(row['marker'])]
            f.write(f'<color r="{r}" g="{g}" b="{b}"/><size value="{rad}"/></node>\n')
        f.write('</nodes>\n<edges>\n')
        for i,e in enumerate(edges):
            f.write('<edge id="e'+str(i)+'" source="'+e['Source']+'" target="'+e['Target']+'" kind="'+e['kind']+'" type="'+e['Type'].lower()+'" label='+quoteattr(e['Label'])+'>')
            f.write(attrs({'relation':e['kind'],'evidence':e['evidence']})+'</edge>\n')
        f.write('</edges>\n</graph></gexf>\n')
    doc=ET.parse(dest)
    ns='{'+GEXF+'}'
    elements=doc.findall('.//'+ns+'node')
    assert [r.attrib['id'] for r in elements]==d['codes']
    assert all(item.find(ns+'position').attrib=={k:xyz[k] for k in 'xyz'} for item,xyz in zip(elements,coords))
    assert [(a.get('source'),a.get('target'),a.get('kind'),a.get('type')) for a in doc.findall('.//'+ns+'edge')]==[(e['Source'],e['Target'],e['kind'],e['Type'].lower()) for e in edges]
    if xsd:
        from lxml import etree
        schema=etree.XMLSchema(etree.parse(str(xsd)))
        schema.assertValid(etree.parse(str(dest)))
        print('Validated GEXF 1.3 with the published XSD.')
    print('GEXF verified',dest.stat().st_size)


def bundle(out,d):
    from pypdf import PdfReader
    files={'README.md':build.HERE/'Guide.ko.md','index.html':out/'index.html','index.ko.html':out/'index.ko.html'}
    for fname in ['nodes.csv','edges.csv','coordinates.csv','area-matrix.csv','walks.csv','term-edges.csv.gz',
                  'coverage.json','graph-statistics.json','hierarchy-corrections.csv','curriculum-3d.gexf']:
        files['data/'+fname]=out/fname
    courses={c for c,t in zip(d['codes'],d['types']) if t=='2'}
    for who in ['ja','ko']:
        pdf=out.parent/'pdf'/('japan-3d-curriculum-'+who+'.pdf')
        r=PdfReader(str(pdf))
        assert len(r.pages)==5
        linked=set()
        for j,p in enumerate(r.pages):
            assert abs(float(p.mediabox.width)-1190.55)<1 and abs(float(p.mediabox.height)-841.89)<1
            text=p.extract_text()
            assert '82V12' in text and '84V10' in text and '\ufffd' not in text
            if j>=3:
                for annot in p.get('/Annots',[]):
                    uri=annot.get_object()['/A']['/URI']
                    if re.search('[A-Za-z0-9]{16}$',uri):linked.add(uri.split('/')[-1])
        assert linked==courses,(len(linked),len(courses))
        files['pdf/'+pdf.name]=pdf
    sums={k:hashlib.sha256(v.read_bytes()).hexdigest() for k,v in files.items()}
    manifest=''.join(f'{v}  {k}\n' for k,v in sorted(sums.items()))
    dest=out/'japan-curriculum-3d.zip'
    with zipfile.ZipFile(dest,'w',compression=zipfile.ZIP_DEFLATED,compresslevel=9) as z:
        for k,file in files.items():
            z.write(file,'japan-curriculum-3d/'+k)
        z.writestr('japan-curriculum-3d/SHA256SUMS.txt',manifest)
    with zipfile.ZipFile(dest) as z:
        assert z.testzip() is None
        for name,hexsum in sums.items():
            assert hashlib.sha256(z.read('japan-curriculum-3d/'+name)).hexdigest()==hexsum
    print('Checked PDF page boxes, course links, file CRCs and SHA256 for',len(sums),'files in',dest,dest.stat().st_size,'bytes.')


if __name__=='__main__':
    cli=argparse.ArgumentParser()
    cli.add_argument('--cache',type=Path,required=True)
    cli.add_argument('--out',type=Path,default=ROOT/'output'/'SchoolGraph')
    cli.add_argument('--schema',type=Path)
    cli.add_argument('--bundle',action='store_true')
    a=cli.parse_args()
    d,nodes,edges,coords=check(a.out,a.cache)
    gexf(a.out,d,nodes,edges,coords,a.schema)
    if a.bundle:bundle(a.out,d)

