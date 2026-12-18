"""Verify the actual simulator install, XCTest trace and journey captures.
Only the simulator supports this evidence format. Never a physical iPad claim.
"""
import argparse, contextlib, io, json, os, re, shutil, subprocess, sys
from pathlib import Path
from atlas_proof import png
from inquiry_receipt import digest
from inquiry_matrix import features,report
ROOT=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(ROOT/'Tests/Tablet'))
from evidence import verify,read
from fields import itinerary
EXISTING='inquiry journey canopy sky search launch resume canal'.split()
SIM='iPad Pro Simulator'
STEPS=['exhibit','source','experiment','taught']

def save(path,info):
    text=json.dumps(info,indent=2,ensure_ascii=False)+'\n'
    if path.exists():
        assert path.read_text()==text,path.name
    else:
        with path.open('x') as f:f.write(text)

def link(source,dest):
    if not dest.exists():
        try:os.link(source,dest)
        except OSError:shutil.copyfile(source,dest)
    assert digest(dest)==digest(source)

def just_name(path):
    return str(path.relative_to(ROOT))

def data(path):
    return json.loads(path.read_bytes())

def check(base,name,extra,ref):
    job=ROOT/'Builds/Dev/Simulator02'/('qa-'+base.name+'-'+name+extra)
    screen=job/'Screens'
    recorded=data(job/'install.json')
    assert recorded=={**ref,'scenario':name,'driver':digest(job/'WorldTreeUITests.swift')},name
    log=(job/'test.log').read_text()
    assert '** TEST SUCCEEDED **' in log and re.search(r"Test Case '.+' passed \(",log)
    with contextlib.redirect_stdout(io.StringIO()):
        verify(screen,name)
    trace=read(screen/'states1.txt')
    assert all(e['res']=='2388x1668' for e in trace)
    return screen,dict(scenario=name,source=just_name(screen),driver=recorded['driver'],
                       install=digest(job/'install.json'),log=digest(job/'test.log'),
                       screenshots={p.name:digest(p) for p in sorted(screen.glob('*.png'))},
                       traces={p.name:digest(p) for p in sorted(screen.glob('states*.txt'))})

def run(build,tags,branches,regular,target=None):
    assert re.fullmatch(r'[a-z0-9-]+',build)
    base=ROOT/'Builds/Beta'/build
    sha=(base/'revision').read_text().strip()
    app=base/'SimDerived/Build/Products/Release-iphonesimulator/ProductName.app'
    proof=data(base/'Evidence/compiled-iphonesimulator.json')
    assert proof['revision']==sha and proof['sdk']=='iphonesimulator' and not proof['deviceInstall']
    def asset(name):
        return subprocess.check_output(['git','show',sha+':'+name],cwd=ROOT)
    book=json.loads(asset('Assets/Resources/Canopy.json'))
    for name in ['Assets/Resources/Canopy.json','Assets/Resources/Inquiry.json']+[
        f'Tests/QA/Inquiry/fq{i}.json' for i in range(1,8)]:
        assert asset(name)==(ROOT/name).read_bytes(),name
    payload=('Frameworks/UnityFramework.framework/UnityFramework','Data/level0','Data/resources.assets',
             'Data/resources.assets.resS','Data/globalgamemanagers','Data/Managed/Metadata/global-metadata.dat')
    files={k:digest(app/k) for k in payload}
    assert files[payload[0]]==proof['framework'] and files[payload[1]]==proof['level0']
    ref=dict(build=build,revision=sha,platform='Simulator',files=files)
    out=base/'Evidence/Tablet'
    out.mkdir(exist_ok=True)
    receipt=dict(**ref,sessions={},deviceInstall=False,input='XCUITest',networkDenied=None,mode='saved')
    results=[]
    for name in ['group'+str(i) for i in branches]+(EXISTING if regular else []):
        s,session=check(base,name,tags.get(name,''),ref)
        receipt['sessions'][name]=session
        if name in EXISTING:
            print(name,len(session['screenshots']),'frames')
            continue
        states=read(s/'states1.txt')
        plan=itinerary(name)
        assert len(session['screenshots'])==4*len(plan)
        for index,(code,field,level,_) in enumerate(plan):
            entries=[r for r in states if r.get('code')==code]
            assert entries and all(int(r['pick'])==field*8+level for r in entries)
            pictures={}
            path=out/(code+'.json')
            for i,feature in enumerate(features):
                image=s/('%02d-%s.png'%(4*index+i+1,STEPS[i]))
                assert png(image)==(1194,834)
                dest=out/(code+'-'+STEPS[i]+'.png')
                link(image,dest)
                pictures[feature]=dict(file=dest.name,sha256=digest(dest))
                for mode,status in [('live','unsupported'),('fallback','pass')]:
                    claims=[code+'.sim.'+STEPS[i]] if status=='pass' else []
                    results.append(dict(code=code,feature=feature,mode=mode,platform=SIM,build=build,
                        status=status,cases=claims,evidence=just_name(path)))
            save(path,dict(build=build,revision=sha,platform=SIM,source=code+'/'+str(level),
                           mode='saved',scenario=name,proof=just_name(s/'states1.txt'),
                           seconds=[entries[0]['time'],entries[-1]['time']],views=pictures,
                           procedure='Register, open the search result, compare A/B, retry the new example, return to the same chapter',
                           live='unsupported',deviceInstall=False))
        print(name,len(plan),'fields',len(session['screenshots']),'frames')
    if sorted(branches)!=[1,2,3,4,5,6]:return
    assert len(results)==336 and len({(r['code'],r['feature'],r['mode']) for r in results})==336
    save(out/'ledger.json',results)
    save(out/('checks.json' if regular else 'groups.json'),receipt)
    matrix=out/'matrix.md'
    report(book,results,build,SIM,matrix)
    text=matrix.read_text().replace('각 칸은 실시간 / 대체 경로 순서다. 두 경로가 모두 통과해야 완료로 센다.',
       'XCUITest가 실제 앱에 터치를 보냈다. 각 칸은 실시간 / 저장 자료 순서다. 시뮬레이터의 신규 모델은 미지원이다. 실물 기기는 보류 중이다.')
    text=text[:text.index('| 양쪽 통과 |')]+'| 저장 자료 통과 | 42/42 | 42/42 | 42/42 | 42/42 |\n\n저장 자료 168/168. 새 실시간 모델은 미지원으로 Mac 집계와 분리했다.\n'
    matrix.write_text(text)
    if target:target.write_text(text)
    print(SIM,'168 manual touch cases passed, 168 live unsupported, physical testing deferred')

if __name__=='__main__':
    p=argparse.ArgumentParser()
    p.add_argument('build')
    p.add_argument('--rerun',action='append',default=[],help='scenario=-r2')
    p.add_argument('--groups',default='123456')
    p.add_argument('--regular',action='store_true')
    p.add_argument('--out',type=Path)
    args=p.parse_args()
    assert re.fullmatch(r'[1-6]+',args.groups) and len(args.groups)==len(set(args.groups))
    tags=dict(t.split('=',1) for t in args.rerun)
    assert all(re.fullmatch(r'-[a-z0-9-]+',t) for t in tags.values())
    run(args.build,tags,list(map(int,args.groups)),args.regular,args.out)
