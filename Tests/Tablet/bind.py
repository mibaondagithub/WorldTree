"""Record only proof of which simulator build was installed, no device data."""
import hashlib,json,sys
from pathlib import Path

def digest(path):
    h=hashlib.sha256()
    with path.open('rb') as f:
        for chunk in iter(lambda:f.read(1024*1024),b''):
            h.update(chunk)
    return h.hexdigest()

def bind(build,job,app,installed,scenario):
    revision=(build/'revision').read_text().strip()
    payload=('Frameworks/UnityFramework.framework/UnityFramework','Data/level0','Data/resources.assets',
             'Data/resources.assets.resS','Data/globalgamemanagers','Data/Managed/Metadata/global-metadata.dat')
    marks={k:digest(app/k) for k in payload}
    if any(marks[k]!=digest(installed/k) for k in payload):
        raise ValueError('The installed simulator app differs from the local build')
    source=build/'Evidence/compiled-iphonesimulator.json'
    if source.is_file():
        report=json.loads(source.read_text())
        if (report['build']!=build.name or revision!=report['revision'] or report['sdk']!='iphonesimulator'
            or report['framework']!=marks[payload[0]] or report['level0']!=marks[payload[1]]):
            raise ValueError('The export does not match the simulator receipt')
    with (job/'install.json').open('x') as output:
        json.dump(dict(build=build.name,revision=revision,platform='Simulator',scenario=scenario,
             files=marks,driver=digest(job/'WorldTreeUITests.swift')),output,indent=2)
if __name__=='__main__':
    bind(*map(Path,sys.argv[1:5]),sys.argv[5])
