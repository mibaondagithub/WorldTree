"""Create missing Unity metadata for newly authored sources before first import."""
from pathlib import Path
from uuid import uuid4
import sys
for root in sys.argv[1:]:
    root = Path(root)
    assert root.parts[0] == 'Assets' and root.exists()
    for p in [root, *sorted(root.rglob('*'))]:
        meta = Path(str(p) + '.meta')
        if p.name.startswith('.') or p.suffix == '.meta' or meta.exists(): continue
        if p.is_dir(): body = 'folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n'
        elif p.suffix == '.cs': body = 'MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n'
        else: continue
        meta.write_text('fileFormatVersion: 2\nguid: '+uuid4().hex+'\n'+body+'  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
