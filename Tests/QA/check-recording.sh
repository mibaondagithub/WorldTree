#!/bin/bash
# Test typography on a synthetic, non-user recording, without opening any app.
set -euo pipefail
cd -P "$(dirname "$0")/../.."
python3 -B - <<'PY'
from pathlib import Path
import struct, subprocess as sub, tempfile
with tempfile.TemporaryDirectory(prefix="worldtree-caption-") as stage:
    path=Path(stage)
    exe=path/"labels"
    sub.run(["xcrun","swiftc","Tools/Recording.swift","-o",str(exe)],check=True)
    for w in (896,1120,1194,1280):
        for k,legend in enumerate(("端末内で生成した応答","保存済みヒント","ゲーム内の表示を参照")):
            png=path/(str(w)+"-"+str(k)+".png")
            sub.run([str(exe),str(w),legend,"0.2  /  101d2efc",str(png)],check=True)
            assert struct.unpack(">II",png.read_bytes()[16:24])==(w,52)
    for w,legend in ((680,"端末内で生成した応答"),(896,"入力"*38)):
        png=path/"overlap.png"
        proc=sub.run([str(exe),str(w),legend,"0.2  /  101d2efc",str(png)])
        assert proc.returncode==4 and not png.exists()
    print("12 valid captions, 2 text collisions rejected")
PY
