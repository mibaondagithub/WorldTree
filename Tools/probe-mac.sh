#!/bin/bash
set -euo pipefail
cd -P "$(dirname "$0")/.."
d=$1
[[ "$2" =~ ^[a-zA-Z0-9][a-zA-Z0-9._-]*$ && -s "$d/revision" ]] || exit 2
dir="$d/Evidence/$2"
[[ -d "$d/Mac/WorldTree.app" && ! -e "$dir" ]] || exit 2
mkdir -p "$dir"
export WT_PROOF="$(cd "$dir" && pwd -P)" WT_CASE="${3:-offline}"
app="$d/Mac/WorldTree.app"
name=$(/usr/libexec/PlistBuddy -c 'Print CFBundleExecutable' "$app/Contents/Info.plist")
exe="$app/Contents/MacOS/$name"
test -x "$exe"
run=("$exe")
if [[ ${WT_NO_NETWORK:-0} == 1 ]]; then
    # Supplement the game's saved-only option with a process-local network denial.
    # No preference or network interface on the host is changed.
    test -x /usr/bin/sandbox-exec
    profile='(version 1) (allow default) (deny network*)'
    run=(/usr/bin/sandbox-exec -p "$profile" "$exe")
    printf '%s\n' "$profile" > "$WT_PROOF/network.sb"
fi
if [[ "$WT_CASE" == endurance || "$WT_CASE" == inqCycle ]]; then
    run=(python3 -B Tools/monitor.py "$WT_PROOF" "${run[@]}")
fi
"${run[@]}" -screen-fullscreen 0 -screen-width "${4:-1280}" -screen-height "${5:-800}" -logFile "$WT_PROOF/player.log" > "$WT_PROOF/launch.log" 2>&1 || {
    grep -E 'Exception:|error:|Error:|WT |missing|Shader error' "$WT_PROOF/player.log" | tail -22
    exit 1
}
test -s "$WT_PROOF/pass.txt"
if grep -E 'Exception:|WT test failure|Shader error:|Crash!!!|error CS' "$WT_PROOF/player.log" | head -6 | grep .; then exit 1; fi
case "$WT_CASE" in
  inq*) python3 -B Tools/inquiry_receipt.py "$d" "$dir" "$WT_CASE" "${4:-1280}" "${5:-800}";;
  economics|philosophy|matrix|trek|bridges|landmarks|stories|spirit|index|wind) test -s "$WT_PROOF/01-routes.png";;
  offline)
    test -s "$WT_PROOF/01-meadow.png"
    if [[ -s "$d/revision" && -f "$d/Mac/WorldTree.app/Contents/Resources/Inquiry/library.json" ]]; then
        python3 -B Tools/inquiry_receipt.py "$d" "$dir" "$WT_CASE" "${4:-1280}" "${5:-800}"
    fi;;
  *) test -s "$WT_PROOF/01-meadow.png";;
esac
tail -5 "$WT_PROOF/play.log"
