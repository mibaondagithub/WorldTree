"""Dependency-free project sanity checks on the Mac and Hostinger."""
from pathlib import Path
import json, subprocess, shutil
root=Path(__file__).resolve().parents[1]
docs=list((root/'docs').glob('*.md'))
assert all(any(p.name.startswith(f"{i:02d}_") for p in docs) for i in range(1,8))
title="エーツ・ハッダアット・トーヴ・ヴァーラー"
assert title in (root/'README.md').read_text()
assert (root/'Assets/Scenes/FirstWalk.unity').is_file()
for path in root.glob('Packages/*.json'):
    json.loads(path.read_text())
for path in ['.env','Builds/game.ipa','Library/a','private.pem']:
    subprocess.run(['git','check-ignore','-q',path],cwd=root,check=True)
print('PASS',root.name,'docs',len(docs))
for tool in ['git','node','codex','orca-ide','xcodebuild']:
    print(tool,shutil.which(tool) or 'not on PATH')
