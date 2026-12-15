#!/bin/bash
# Open this precise build even if another release shares the bundle identifier.
set -euo pipefail
cd -P "$(dirname "$0")/.."
revision=79c406b0359c9390f99570fa0650f9102146990d
build="$PWD/Builds/Beta/0.2-79c406b"
app="$build/Mac/WorldTree.app"
info="$app/Contents/Info.plist"

if [[ ! -x "$app/Contents/MacOS/WorldTree" || ! -f "$build/revision" || "$(cat "$build/revision")" != "$revision" ]]; then
    printf '%s\n' "이 Mac에서 해당 0.2 실행본을 찾을 수 없습니다. docs/beta/BUILD_02.md를 확인하세요." >&2
    exit 2
fi
[[ $(/usr/libexec/PlistBuddy -c 'Print CFBundleShortVersionString' "$info") == 0.2 ]]
[[ $(/usr/libexec/PlistBuddy -c 'Print CFBundleIdentifier' "$info") == org.worldtree.knowledge.beta ]]
/usr/bin/codesign --verify --strict --deep "$app"

case "${1:-}" in
    --check)
        printf 'Ready %s\n' "$app" ;;
    --launch-check)
        # Run only an isolated developer check on an unused, non-player shelf.
        mkdir -p "$PWD/Builds/Dev/Launcher02"
        job=$(mktemp -d "$PWD/Builds/Dev/Launcher02/launch.XXXXXXXX")
        /usr/bin/open -n -W --env "WT_PROOF=$job" --env WT_CASE=portrait --env WT_FILM=0 "$app" \
            --args -screen-fullscreen 0 -screen-width 1120 -screen-height 840 -logFile "$job/player.log"
        grep -q ' 0.2 portrait$' "$job/pass.txt"
        grep -q 'WT checked six inactive canopy marks inherit traveller layer in valley' "$job/play.log"
        grep -q 'WT finish PASS' "$job/play.log"
        printf 'Launch and portrait PASS  %s\n' "$job" ;;
    "")
        printf '%s\n' '0.2  「学びの枝を選ぶ」から始められます。'
        /usr/bin/open -n "$app" ;;
    *)
        printf '%s\n' 'play-mac.command [--check | --launch-check]' >&2
        exit 2 ;;
esac
