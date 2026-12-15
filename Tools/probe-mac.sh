#!/bin/bash
set -euo pipefail
cd -P "$(dirname "$0")/.."
d=$1
dir="$d/Evidence/$2"
[[ -d "$d/Mac/WorldTree.app" && ! -e "$dir" ]] || exit 2
mkdir -p "$dir"
export WT_PROOF="$(cd "$dir" && pwd -P)" WT_CASE="${3:-offline}"
app="$d/Mac/WorldTree.app"
name=$(/usr/libexec/PlistBuddy -c 'Print CFBundleExecutable' "$app/Contents/Info.plist")
exe="$app/Contents/MacOS/$name"
test -x "$exe"
"$exe" -screen-fullscreen 0 -screen-width "${4:-1280}" -screen-height "${5:-800}" -logFile "$WT_PROOF/player.log" > "$WT_PROOF/launch.log" 2>&1 || {
    grep -E 'Exception:|error:|Error:|WT |missing|Shader error' "$WT_PROOF/player.log" | tail -22
    exit 1
}
test -s "$WT_PROOF/pass.txt"
test -s "$WT_PROOF/01-meadow.png"
tail -5 "$WT_PROOF/play.log"
