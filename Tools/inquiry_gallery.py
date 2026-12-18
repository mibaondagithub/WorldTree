"""Build a private offline review page using the actual player's evidence only."""
import argparse
import csv
import html
import json
from pathlib import Path
import re
import subprocess
from inquiry_receipt import digest, identity, proof_files
from atlas_proof import png

ROOT=Path(__file__).resolve().parents[1]


def read(path):
    return json.loads(path.read_bytes())


def audited(base, location, case, player):
    receipt=read(base/location/'receipt.json')
    assert all(receipt[k]==v for k,v in player.items()) and receipt['case']==case
    assert receipt['files']==proof_files(base/location) and receipt['networkDenied']
    return receipt


def frame(folder,name):
    path=folder/(name+'.png')
    assert path.is_file() and png(path)==(1194,834)
    return str(path.relative_to(folder.parent.parent))


def create(base,sim=False,preview=None):
    identity_fields=identity(base)
    game=identity_fields['sha']
    def source(file):
        return subprocess.check_output(['git','show',game+':'+file],cwd=ROOT).decode('utf-8')
    title=re.search(r'const string Title\s*=\s*"([^"]+)"',source('Assets/Core/Beta.cs'))[1]
    book=json.loads(source('Assets/Resources/Canopy.json'))
    profiles=json.loads(source('Assets/Resources/Inquiry.json'))['profiles']
    fields={f['code']:f for f in book['fields']}
    e=base/'Evidence'
    for k in ('live','vision','manual','inqMusic'):
        scenario={'live':'inqLive','vision':'inqVision','manual':'inqManual','inqMusic':'inqMusic'}[k]
        audited(e,k,scenario,identity_fields)
    cases=read(e/'verdict/ledger.json')
    assert len(cases)==336
    status={(q['code'],q['feature'],q['mode']):q['status'] for q in cases
            if q['build']==base.name and q['platform']=='Mac' and (ROOT/q['evidence']).exists()}
    assert len(status)==336
    with (e/'live/journey.tsv').open() as data:
        results={(r[0],r[1]):r for r in csv.reader(data,delimiter='\t')}
    with (e/'live/stages.tsv').open() as data:
        calls=list(csv.reader(data,delimiter='\t'))
    with (e/'live/passages.tsv').open() as data:
        passages={r[0]:r for r in csv.reader(data,delimiter='\t')}
    assert len(passages)==42
    notes={}
    review=ROOT/'docs/beta/INQUIRY_REVIEW.md'
    if review.is_file():
        markdown=review.read_text()
        if game[:7] in markdown and base.name in markdown:
            for record in markdown.splitlines():
                if not re.match(r'^\| [1-6]\.\d+ \|',record):continue
                k,visual,first,second,comment=[s.strip() for s in record.strip('|').split('|')]
                notes[k]=comment
            assert set(notes)==set(fields)
    collection=[]
    if sim:
        tablet=read(e/'Tablet/ledger.json')
        assert len(tablet)==336 and all(q['build']==base.name and q['platform']=='iPad Pro Simulator'
            and q['status']==('unsupported' if q['mode']=='live' else 'pass') for q in tablet)
        assert len({(q['code'],q['feature'],q['mode']) for q in tablet})==336
    for p in profiles:
        code=p['fieldCode']
        field=fields[code]
        height=int(p['anchorLeaf'].split('/')[1])
        lesson=field['lessons'][height]
        target,tier=p['linkRef'].split('/')
        feature_ids=('04','01','18','11')
        states={k:[status[code,k,m] for m in ['live','fallback']] for k in feature_ids}
        references={k:'Evidence/verdict/'+code+'-'+k+'-live.json' for k in feature_ids}
        citation=results[code,'01'][4]
        anchor,_,section=citation.partition('#')
        evidence=(lesson[section] if section in ('idea','example') and anchor==p['anchorLeaf'] else '')
        _,proof_id,offset,length,kind=passages[code]
        assert proof_id==citation and kind in ('focus','quote')
        quote=evidence[int(offset):int(offset)+int(length)]
        assert len(quote)==int(length) and '。'+quote+'。' in '。'+evidence
        ids=next((r[18] for r in calls if r[0]==p['profileId'] and r[2]=='lookup'),'')
        ranks=[]
        for raw in filter(None,ids.split(',')):
            f,h=divmod(int(raw),8)
            row=book['fields'][f]
            ranks.append(row['code']+'/'+str(h)+'　'+row['lessons'][h]['title'])
        stages=[dict(step=r[2],engine=r[4],ms=int(r[9])) for r in calls if r[0]==p['profileId']]
        images=[frame(e/k,code+'-'+view) for k,view in (
            ('vision','front'),('vision','side'),('live','search'),('live','lab'),('live','trace'),
            ('live','teach'),('live','advice'),('live','transfer'))]
        collection.append(dict(code=code,name=field['name'],group=field['group'],title=lesson['title'],
            level=book['heights'][height],lead=p['promptJa'],object=p['objectJa'],what=p['detailJa'],
            boss=p['bossJa'],challenge=p['questionJa'],profession=p['labKind'],
            plan=p['experimentJa'],condition=p['assumptionJa'],quantity=p['readoutJa'],
            result=results[code,'18'][4:6],link=p['linkRef'],other=fields[target]['lessons'][int(tier)]['title'],
            via=p['linkJa'],citation=citation,excerpt=evidence,quote=quote,kind=kind,states=states,times=stages,
            views=images,proof=references,ranks=ranks,section=section,offset=int(offset),
            idea=lesson['idea'],example=lesson['example'],note=notes.get(code,'')))
        if sim:
            info=read(e/'Tablet'/(code+'.json'))
            assert info['build']==base.name and info['revision']==game and info['source']==p['anchorLeaf']
            assert not info['deviceInstall'] and info['mode']=='saved'
            images=[]
            for key in feature_ids:
                capture=info['views'][key]
                rel=frame(e/'Tablet',code+'-'+dict(zip(feature_ids,['exhibit','source','experiment','taught']))[key])
                assert capture['file']==Path(rel).name and digest(base/rel)==capture['sha256']
                images.append(rel)
            collection[-1].update(tablet=images,touchProof='Evidence/Tablet/'+code+'.json')
    audio=read(e/'inqMusic/audio-match.json')
    assert audio['clip']['sha256']==digest(base/'WorldTree-BGM.m4a')
    labels=read(ROOT/'Builds/Dev/Score/tracklist.json')
    songs=[labels[int(track[4:]) if track!='Title' else 0] for track in audio['clip']['order']]
    movie=base/'WorldTree-Inquiry.mp4'
    assert movie.stat().st_size>500000
    opening=frame(e/'demo','01-hub')
    assert len(collection)==42
    payload=dict(fields=collection,sha=game[:9],build=base.name,songs=songs,opening=opening)
    template=Path(__file__).with_name('inquiry_gallery.html').read_text()
    output=template.replace('@@TITLE@@',html.escape(title)).replace('@@DATA@@',
            json.dumps(payload,ensure_ascii=False,separators=(',',':')).replace('<',r'\u003c'))
    dest=(preview or base)/'WorldTree-Inquiry.html'
    if dest.exists():
        assert dest.read_text()==output,'Use an unused release directory'
    else:
        with dest.open('x') as f:f.write(output)
    print(base.name,len(collection),'fields',sum(len(x['views'])+len(x.get('tablet',[])) for x in collection),'screens',len(songs),'tracks',digest(dest))


if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('build')
    ap.add_argument('--tablet',action='store_true')
    args=ap.parse_args()
    assert re.fullmatch('[a-z0-9-]+',args.build)
    create(ROOT/'Builds/Beta'/args.build,args.tablet)
