"""Bind one isolated synthetic run to the player and the proof files used for QA."""
from pathlib import Path
from hashlib import sha256
import json,sys,os
def digest(p):
    h=sha256()
    with p.open('rb') as f:
        for block in iter(lambda:f.read(1<<20),b''):h.update(block)
    return h.hexdigest()
def identity(d):
    app=d/'Mac/WorldTree.app/Contents'
    index=app/'Resources/Inquiry'
    files=([app/'MacOS/WorldTree',app/'Resources/Data/Managed/Assembly-CSharp.dll',
            app/'PlugIns/libTreeWisdom.dylib',app/'Helpers/TreeTutor',app/'_CodeSignature/CodeResources']
           +sorted(p for p in index.glob('*') if p.is_file()))
    return dict(build=d.name,sha=(d/'revision').read_text().strip(),
                player={str(p.relative_to(app)):digest(p)for p in files})
def proof_files(folder):
    return {p.name:digest(p) for p in sorted(folder.iterdir()) if p.is_file() and (
            p.suffix in {'.tsv','.csv','.png','.sb'} or p.name in {'pass.txt','play.log','mix.f32le'})}
def record(d,folder,scenario):
    assert folder.parent==d/'Evidence' and (folder/'pass.txt').read_text().strip().endswith(scenario)
    details=identity(d)
    details.update(case=scenario,files=proof_files(folder),input='Unity Input System synthetic Touchscreen',
        networkDenied=(folder/'network.sb').exists(),savedOnly=os.environ.get('WT_INQUIRY_SAVED','')=='1',
        disabled=os.environ.get('WT_INQUIRY_OFF',''),resolution=sys.argv[4:6])
    with (folder/'receipt.json').open('x') as f:
        json.dump(details,f,indent=2)
if __name__=='__main__':record(Path(sys.argv[1]),Path(sys.argv[2]),sys.argv[3])
