"""Unsigned iPad or local simulator compile, keeping the app and log only.
No physical target, provisioning, storage cleanup or project edits.
"""
from pathlib import Path
import argparse
import json
import os
import plistlib
import re
import subprocess
import tempfile

import ipad
from inquiry_receipt import digest


def build(tag,platform):
    if not re.fullmatch('[a-z0-9-]+',tag):
        raise ValueError('Invalid build ID')
    root=ipad.ROOT/'Builds/Beta'/tag
    device=platform=='iOS'
    project=root/platform/ipad.PROJECT
    pbx=project/'project.pbxproj'
    source=digest(pbx)
    sdk='iphoneos' if device else 'iphonesimulator'
    products=Path('Build/Products')/('Release-'+sdk)/ipad.PRODUCT
    keep=root/('Derived' if device else 'SimDerived')
    log=root/('release-compile.log' if device else 'sim-build.log')
    report=root/'Evidence'/('compiled-'+sdk+'.json')
    if keep.exists() or log.exists() or report.exists():
        raise FileExistsError('Select an uncompiled export')
    with tempfile.TemporaryDirectory(dir=root,prefix='objects-'+sdk+'-') as temp:
        target='generic/platform=iOS' if device else 'generic/platform=iOS Simulator'
        options=(['CODE_SIGNING_ALLOWED=NO','CODE_SIGNING_REQUIRED=NO'] if device
                 else ['ARCHS=arm64','ONLY_ACTIVE_ARCH=YES'])
        args=['xcodebuild','-project',str(project),'-scheme',ipad.TARGET,'-configuration','Release',
              '-sdk',sdk,'-derivedDataPath',temp,'-destination',target,'-jobs','3',
              '-disableAutomaticPackageResolution','COMPILER_INDEX_STORE_ENABLE=NO',*options,'build']
        with log.open('xb') as out:
            result=subprocess.run(args,cwd=project.parent,stdout=out,stderr=subprocess.STDOUT)
        if result.returncode or b'** BUILD SUCCEEDED **' not in log.read_bytes():
            raise RuntimeError('Inspect local log: '+log.name)
        app=Path(temp)/products
        metadata=plistlib.loads((app/'Info.plist').read_bytes())
        title=re.search(r'const string Title\s*=\s*"([^"]+)"',(ipad.ROOT/'Assets/Core/Beta.cs').read_text())[1]
        if (metadata['DTPlatformName']!=sdk or metadata['UIDeviceFamily']!=[2] or
            metadata['CFBundleIdentifier']!=ipad.APP_ID or metadata['CFBundleDisplayName']!=title):
            raise ValueError('Unexpected game or target')
        if device:
            ipad.verify(app)
        binary=app/'Frameworks/UnityFramework.framework/UnityFramework'
        if not (app/'Data/level0').stat().st_size or 'arm64' not in ipad.capture(['xcrun','lipo','-archs',str(binary)]).decode():
            raise ValueError('Missing payload')
        if digest(pbx)!=source:raise ValueError('Project changed during compile')
        facts=dict(build=tag,revision=(root/'revision').read_text().strip(),sdk=sdk,deviceInstall=False,
                   project=source,framework=digest(binary),level0=digest(app/'Data/level0'),log=digest(log))
        keep.mkdir()
        (keep/products).parent.mkdir(parents=True)
        app.rename(keep/products)
    with report.open('x') as out:
        json.dump(facts,out,indent=2)
    print(platform,'verified arm64',keep/products)


if __name__=='__main__':
    os.umask(0o077)
    ap=argparse.ArgumentParser()
    ap.add_argument('build')
    ap.add_argument('platform',choices=['iOS','Simulator'])
    args=ap.parse_args()
    build(args.build,args.platform)
