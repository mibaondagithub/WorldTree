"""Dependency-free project sanity checks on the Mac and Hostinger."""
from pathlib import Path
import json, subprocess, shutil
root=Path(__file__).resolve().parents[1]
docs=list((root/'docs').glob('*.md'))
assert len(docs)>=8
title="エーツ・ハッダアット・トーヴ・ヴァーラー"
assert title in (root/'README.md').read_text()
assert title in (root/'docs/08_Presentation_JA.md').read_text()
for path in root.glob('Packages/*.json'):
    json.loads(path.read_text())
for path in ['.env','Builds/game.ipa','Library/a','private.pem']:
    subprocess.run(['git','check-ignore','-q',path],cwd=root,check=True)
print('PASS',root.name,'docs',len(docs))
for tool in ['git','node','codex','orca-ide','xcodebuild']:
    print(tool,shutil.which(tool) or 'not on PATH')
