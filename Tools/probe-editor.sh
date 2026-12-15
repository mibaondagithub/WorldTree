#!/bin/bash
set -euo pipefail
cd -P "$(dirname "$0")/.."
version=$(awk '/^m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
editor=${UNITY_EDITOR:-"/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity"}
tag=${1:-"play-$(date -u +%Y%m%dT%H%M%SZ)"}
[[ "$tag" =~ ^[a-zA-Z0-9._-]+$ && ! -e "Builds/Dev/$tag" && ! -e Temp/UnityLockfile ]] || exit 2
mkdir -p Builds/Dev
export WT_PROOF="$PWD/Builds/Dev/$tag" WT_CASE=${2:-walk}
"$editor" -projectPath "$PWD" -buildTarget StandaloneOSX -executeMethod PlayProbe.Run -logFile "$WT_PROOF.log" || { grep -E 'error CS|Exception:|WT |Shader error|error:' "$WT_PROOF.log" | tail -20; exit 1; }
if grep -E 'Exception:|error CS|Shader error:|WT test failure' "$WT_PROOF.log" | tail -8 | grep .; then exit 1; fi
test -s "$WT_PROOF/pass.txt"
grep 'WT ' "$WT_PROOF/play.log" | tail -6
case "$WT_CASE" in
  economics|philosophy|matrix|trek|landmarks|stories|spirit|index) test -s "$WT_PROOF/01-routes.png";;
  *) test -s "$WT_PROOF/01-meadow.png";;
esac
