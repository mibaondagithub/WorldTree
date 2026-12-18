"""Verify local dependencies. Optionally exercise non-destructive index fault cases."""
import argparse
import hashlib
import importlib.metadata
import io
import json
import platform
import shutil
import struct
import sys
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
HOME = ROOT/'Builds/Dev/Inquiry'
SRC = ROOT/'Services/Inquiry'


def sha(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()


def verify():
    spec = json.loads((SRC/'runtime-lock.json').read_bytes())
    if platform.python_version() != spec['python']:
        raise RuntimeError('Use the isolated inquiry Python version in runtime-lock.json')
    for package, version in spec['dependency'].items():
        if importlib.metadata.version(package) != version:
            raise ValueError('Dependency version mismatch: '+package)
    llama = HOME/'setup/llama'/('llama-'+spec['llama'])
    binary = [HOME/'libInquiryModel.dylib'] + [llama/(name+'.dylib') for name in ('libggml','libllama','libmtmd')]
    seen = set()
    for row in spec['models']:
        name = row['local']
        path = HOME/'models'/name
        if (name in seen or not path.resolve(strict=True).is_relative_to(HOME/'models')
            or path.stat().st_size != row['bytes'] or sha(path) != row['sha256']):
            raise ValueError('Model mismatch: '+name)
        seen.add(name)
    if len(seen) != 7:
        raise ValueError('Incomplete model manifest')
    return dict(lock=sha(SRC/'runtime-lock.json'), modelFiles=len(seen),
                modelBytes=sum(p['bytes'] for p in spec['models']),
                runtime={path.name:sha(path) for path in binary})


def probe(index):
    # Feed the same framed request through the real E5 retrieval worker for
    # each copy. The original catalog and user data are never opened for write.
    import numpy as np
    from worker import transaction, Solver
    q = dict(v=1,sessionId='synthetic',requestId='q1',requestRevision=1,
             profileId='inq.1.3.v1',profileRevision=1,runId='fault-test',frameId='',
             feature='01',step='lookup',questionJa='落ちる水から軸の仕事を取り出すには？')
    data = json.dumps(q).encode()
    request = struct.pack('<I',len(data))+data
    def ask(folder):
        model = Solver(HOME,folder)
        try:
            with io.BytesIO() as dest:
                transaction(io.BytesIO(request),dest,model)
                reply=dest.getvalue()
        finally:
            model.close()
        assert struct.unpack('<I',reply[:4])[0] == len(reply)-4
        a = json.loads(reply[4:])
        assert all(a[k] == q[k] for k in q if k != 'questionJa')
        return a
    results = {}
    with np.load(index/'search.npz', allow_pickle=False) as archive:
        original = dict(archive)
    for case in ('edition','sha256','revision','preprocessing','matrix','missing','intact'):
        with tempfile.TemporaryDirectory(prefix='index-check-', dir=HOME) as path:
            folder = Path(path)
            shutil.copyfile(index/'library.json', folder/'library.json')
            if case != 'missing':
                packed = dict(original)
                if case == 'matrix':
                    packed['matrix'] = original['matrix'].copy()
                    packed['matrix'][0,0] = np.nan
                elif case != 'intact':
                    meta = json.loads(str(packed['meta']))
                    meta[case] = 'invalid'
                    packed['meta'] = json.dumps(meta)
                np.savez(folder/'search.npz', **packed)
            msg = ask(folder)
            if case == 'intact':
                assert msg['status']=='ok' and msg['source']=='local_model' and msg['leaves'][0] == 19
            else:
                assert msg['status']=='failed' and msg['source']=='unavailable' and 'leaves' not in msg
            results[case] = msg['status']+'/'+msg['source']
    return results


if __name__ == '__main__':
    cli = argparse.ArgumentParser()
    cli.add_argument('--faults',action='store_true')
    cli.add_argument('--build')
    options = cli.parse_args()
    info = verify()
    index = HOME/'index'
    if options.build:
        from inquiry_receipt import identity
        import re
        assert re.fullmatch(r'[a-z0-9-]+',options.build)
        d = ROOT/'Builds/Beta'/options.build
        index = d/'Mac/WorldTree.app/Contents/Resources/Inquiry'
        info.update(identity(d))
    if options.faults:
        sys.path.insert(0,str(index if options.build else SRC))
        info['searchCheck'] = probe(index)
    if options.build:
        with (d/'Evidence/runtime.json').open('x') as stream:
            json.dump(info,stream,indent=2)
    print(info['modelFiles'], 'model resources', info['modelBytes'], 'bytes', info.get('searchCheck',''))
