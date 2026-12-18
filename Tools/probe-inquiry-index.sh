#!/bin/bash
# Test the actual worker and keyword retry against an intentionally stale
# search index. The source bundle is never modified, launched or re-signed.
set -euo pipefail
cd -P "$(dirname "$0")/.."
id=$1
[[ "$id" =~ ^[a-z0-9-]+$ ]]
src="Builds/Beta/$id"
out="Builds/Beta/$id-badindex"
[[ -f "$src/revision" && ! -e "$out" ]]
app=Mac/WorldTree.app
codesign --verify --deep --strict "$src/$app"
mkdir "$out"
cp -cR "$src/Mac" "$out/Mac"
cp -p "$src/revision" "$out/revision"
Builds/Dev/Inquiry/runtime/bin/python -B - "$src" "$out" <<'PY'
from pathlib import Path
import hashlib, json, sys
import numpy as np
base, diagnostic = (Path(p)/'Mac/WorldTree.app/Contents/Resources/Inquiry/search.npz' for p in sys.argv[1:])
assert not base.samefile(diagnostic)
sha=lambda file:hashlib.sha256(file.read_bytes()).hexdigest()
source=sha(base)
with np.load(diagnostic,allow_pickle=False) as archive:
    packed=dict(archive)
meta=json.loads(str(packed['meta']))
meta['edition']-=1
packed['meta']=json.dumps(meta)
np.savez_compressed(diagnostic,**packed)
assert source==sha(base) and source!=sha(diagnostic)
(Path(sys.argv[2])/'fault.json').write_text(json.dumps(dict(originalSha=source,probeSha=sha(diagnostic),modified='edition'),indent=2))
PY
codesign --force --sign - --timestamp=none "$out/$app"
codesign --verify --strict --deep "$out/$app"
WT_NO_NETWORK=1 bash Tools/probe-mac.sh "$out" retry inqBadIndex 896 630
codesign --verify --strict --deep "$src/$app"
