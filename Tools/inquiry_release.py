"""Audit a local release in place. Store file hashes only in the private build.

Prerequisites are documented in docs/beta/INQUIRY_QA.md. No player is launched.
"""
import argparse
from collections import Counter
import csv
import json
from pathlib import Path
import re
import zipfile

from inquiry_receipt import digest, identity, proof_files

ROOT = Path(__file__).resolve().parents[1]
PRODUCTS = (
    'revision','Play-Inquiry.command','WorldTree-macOS.zip','WorldTree-Unity-source.zip',
    'WorldTree-Inquiry.html','WorldTree-Adventure.mp4','WorldTree-Inquiry.mp4','WorldTree-BGM.m4a',
    'iOS/Unity-iPhone.xcodeproj/project.pbxproj','Simulator/Unity-iPhone.xcodeproj/project.pbxproj',
)
FEATURES = {'04':1,'01':2,'18':3,'11':1}


def read(file):
    return json.loads(file.read_bytes())


def recorded(file, data):
    if file.exists():
        assert file.read_text()==data, file.name
        return
    with file.open('x', encoding='utf8') as target:
        target.write(data)


def apple(base, rev):
    result={}
    for sdk,project,derived,log in [('iphoneos','iOS','Derived','release-compile.log'),
                                     ('iphonesimulator','Simulator','SimDerived','sim-build.log')]:
        compiled=read(base/'Evidence'/('compiled-'+sdk+'.json'))
        assert compiled['build']==base.name and compiled['revision']==rev
        assert compiled['sdk']==sdk and compiled['deviceInstall'] is False
        product=base/derived/('Build/Products/Release-'+sdk)/'ProductName.app'
        checks={'project':base/project/'Unity-iPhone.xcodeproj/project.pbxproj',
                'log':base/log,'framework':product/'Frameworks/UnityFramework.framework/UnityFramework',
                'level0':product/'Data/level0'}
        for k,p in checks.items():
            assert digest(p)==compiled[k],(sdk,k)
        assert '** BUILD SUCCEEDED **' in (base/log).read_text(errors='replace')
        result[sdk]=compiled['framework']
    tablet=read(base/'Evidence/Tablet/checks.json')
    assert tablet['build']==base.name and tablet['revision']==rev
    assert tablet['input']=='XCUITest' and tablet['deviceInstall'] is False
    assert len(tablet['files'])==6
    for path,sha in tablet['files'].items():
        assert digest(product/path)==sha
    counts={}
    for case,run in tablet['sessions'].items():
        area=ROOT/run['source']
        assert run['scenario']==case and (ROOT/'Builds/Dev/Simulator02') in area.resolve().parents
        for name,sha in {**run['screenshots'],**run['traces']}.items():
            assert digest(area/name)==sha, (case,name)
        assert digest(area.parent/'install.json')==run['install']
        assert digest(area.parent/'test.log')==run['log']
        assert digest(area.parent/'WorldTreeUITests.swift')==run['driver']
        counts[case]=len(run['screenshots'])
    assert len(counts)==14 and sum(counts.values())==303
    result.update(deviceInstall=False,simulatorCaptures=counts)
    return result


def coverage(e, player):
    base=e.parent
    book=read(ROOT/'Assets/Resources/Canopy.json')
    pairs={(row['code'],name,mode) for row in book['fields'] for name in FEATURES
           for mode in ('live','fallback')}
    assert len(pairs)==336 and read(e/'verdict/exceptions.json')==[]
    seen={}
    for platform,folder in [('Mac','verdict'),('iPad Pro Simulator','Tablet')]:
        rows=read(e/folder/'ledger.json')
        assert len(rows)==336 and {(r['code'],r['feature'],r['mode']) for r in rows}==pairs
        count=Counter()
        for row in rows:
            assert row['build']==base.name and row['platform']==platform
            source=ROOT/row['evidence']
            assert source.resolve().parent==e/folder
            event=read(source)
            live=row['mode']=='live'
            if platform=='Mac':
                assert event['sha']==player['sha'] and all(event['checks'].values())
                assert all(event[k]==v for k,v in row.items() if k!='evidence')
                assert event['stageCount']==(FEATURES[row['feature']] if live else 0)
                assert all((ROOT/item).is_file() for item in event['sources'])
                assert row['cases'] and row['status']=='pass'
            else:
                assert event['revision']==player['sha'] and not event['deviceInstall']
                assert event['source'].split('/')[0]==row['code'] and event['mode']=='saved'
                assert row['status']==('unsupported' if live else 'pass')
                assert bool(row['cases'])!=live
                capture=event['views'][row['feature']]
                assert digest(source.parent/capture['file'])==capture['sha256']
            count[row['mode']+'-'+row['status']]+=1
        seen[platform]=dict(count)
    return seen


def experiments(e, player):
    manifest=read(e/'aggregate/manifest.json')
    assert manifest['build']==player['build'] and manifest['sha']==player['sha']
    assert manifest['assembly']==player['player']['Resources/Data/Managed/Assembly-CSharp.dll']
    measured=read(e/'runtime.json')
    assert all(measured[k]==v for k,v in player.items())
    assert measured['modelFiles']==7 and measured['modelBytes']>0
    assert len(manifest['package'])==18
    for name,sha in manifest['package'].items():
        assert sha==player['player']['Resources/Inquiry/'+name]
    controls=read(e/'dialogue/context.json')
    assert controls['build']==player['build'] and controls['sha']==player['sha']
    assert controls['source']==digest(ROOT/'Assets/Resources/Inquiry.json')
    assert controls['checks']==84
    summary={}
    for folder,n in [('aggregate',530),('dialogue',84)]:
        rows=[json.loads(line) for line in (e/folder/'scores.jsonl').read_text().splitlines()]
        assert len(rows)==n and all(r['status'] in ('pass','fail') for r in rows)
        for name in sorted({r['test'] for r in rows}):
            group=[r for r in rows if r['test']==name]
            assert name not in summary
            summary[name]={'pass':sum(r['status']=='pass' for r in group),'total':len(group)}
    with (e/'live/stages.tsv').open() as f:
        stages=Counter(r[2] for r in csv.reader(f,delimiter='\t'))
        assert len(stages)==7 and set(stages.values())=={42}
    assert not (e/'manual/stages.tsv').exists()
    return dict(results=summary,macJourneyStages=stages,modelBytes=measured['modelBytes'])


def artifacts(base,player):
    e=base/'Evidence'
    hashes={name:digest(base/name) for name in PRODUCTS}
    copy=read(e/'portable/summary.json')
    assert copy['revision']==player['sha'] and copy['archiveSHA256']==hashes['WorldTree-macOS.zip']
    assert 'revision='+player['sha']+'\n' in (base/'Play-Inquiry.command').read_text()
    with zipfile.ZipFile(base/'WorldTree-Unity-source.zip') as src:
        assert src.comment==player['sha'].encode() and src.testzip() is None
        items=[s for s in src.namelist() if not s.endswith('/')]
        assert 'WorldTree/OPEN-ME.md' in items
        assert not any('PrivateScore/' in s or s.lower().endswith(('.gguf','.mp3','.onnx')) for s in items)
    gallery=(base/'WorldTree-Inquiry.html').read_text()
    payload=json.loads(gallery.split('id="payload">',1)[1].split('</script>',1)[0])
    assert payload['build']==base.name and payload['sha']==player['sha'][:9]
    assert len(payload['fields'])==42 and len(set(payload['songs']))==7
    photos={name for f in payload['fields'] for name in f['views']+f['tablet']}
    assert len(photos)==504 and all((base/name).is_file() for name in photos)
    assert [len(m['chapters']) for m in payload['movies']]==[9,13]
    assert hashes['WorldTree-BGM.m4a']==read(e/'inqMusic/audio-match.json')['clip']['sha256']
    webkit={name:digest(e/('review-'+name+'.png')) for name in ['desk','896','390']}
    return dict(files=hashes,webViews=webkit,photos=len(photos),sourceFiles=len(items)-1)


def run(base, record=False):
    player=identity(base)
    e=base/'Evidence'
    result={'build':base.name,'sha':player['sha'],'platforms':apple(base,player['sha']),
            'coverage':coverage(e,player),'experiments':experiments(e,player),
            'products':artifacts(base,player)}
    print(base.name,player['sha'],result['coverage'])
    print('Sources',result['products']['sourceFiles'],'photos',result['products']['photos'])
    print('Trials',result['experiments']['results'])
    if record:
        report=read(e/'quality.json')
        assert report['build']==base.name and report['sha']==player['sha']
        assert len(report['legacy'])==14 and len(report['isolated'])==9
        assert len(report['music']['changes'])==6
        assert all(report[k]['seconds']>=600 for k in ('cycleOn','cycleOff'))
        for trial,run_info in report['music']['sessions']['observed'].items():
            assert digest(e/trial/'player.log')==run_info['log'],trial
        result['checks']={p:digest(e/p) for p in ('quality.json','quality.md','verdict/ledger.json','Tablet/checks.json',
            'Tablet/ledger.json','comparison/results.md','comparison/saved-search.md','comparison/confusion.json',
            'comparison/citations.tsv','inqMusic/audio-match.json','scene-audio.json','mix.json','orca.md')}
        for trial in ('inqMusicFull','inqMusic','inqCycleOff','inqCycleOn','live','manual','routes','demo','vision','valley'):
            name=trial+'/receipt.json'
            receipt=read(e/name)
            assert all(receipt[k]==v for k,v in player.items()), trial
            assert receipt['files']==proof_files(e/trial),trial
            result['checks'][name]=digest(e/name)
        if 'homeLoops' in report['music']:
            name='idleTitle/receipt.json'
            receipt=read(e/name)
            assert all(receipt[k]==v for k,v in player.items()),'idleTitle'
            assert receipt['intervals']==report['music']['homeLoops']['intervals']
            assert all(digest(e/'idleTitle'/k)==v for k,v in receipt['files'].items())
            result['checks'][name]=digest(e/name)
        for trial in sorted(report['additional']):
            for item in ('pass.txt','play.log','network.sb'):
                name=trial+'/'+item
                result['checks'][name]=digest(e/name)
        for samples in report['guardian'].get('probes',{}).values():
            assert digest(e/samples['file'])==samples['sha256']
            result['checks'][samples['file']]=samples['sha256']
        if 'trek' in report['music']:
            walk=report['music']['trek']
            assert len(walk['pictures'])==42 and report['additional']['trek']['sites']==336
            captures={pic['file']:pic['sha256'] for pic in walk['pictures'].values()}
            captures['90-ledger.png']=walk['ledger']
            for filename,expected in captures.items():
                path='trek/'+filename
                assert digest(e/path)==expected,path
                result['checks'][path]=expected
        recorded(e/'release.json',json.dumps(result,indent=2,ensure_ascii=False)+'\n')
        hashes=result['products']['files'].copy()
        hashes['Evidence/release.json']=digest(e/'release.json')
        hashes.update({'Evidence/'+name:sha for name,sha in result['checks'].items()})
        recorded(base/'SHA256SUMS',''.join(f'{v}  {k}\n' for k,v in hashes.items()))
        print('Local release manifest and checksums verified')


if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('build')
    ap.add_argument('--record',action='store_true')
    args=ap.parse_args()
    assert re.fullmatch('[a-z0-9-]+',args.build)
    run(ROOT/'Builds/Beta'/args.build,args.record)
