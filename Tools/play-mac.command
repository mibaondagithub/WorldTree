#!/bin/bash
# Open this precise build even if another release shares the bundle identifier.
set -euo pipefail
here=$(cd -P "$(dirname "$0")" && pwd)
source_path="$here/$(basename "$0")"
if [[ -f "$here/revision" && -d "$here/Mac/WorldTree.app" ]]; then
    cd -P "$here/../../.."
else
    cd -P "$here/.."
fi
revision=78c1ba343415f0b25ea70113d167be06a8bb7c59
build="$PWD/Builds/Beta/0.2-78c1ba3"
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
    --pin)
        launcher="$build/Play-0.2.command"
        if [[ ! -e "$launcher" && ! -L "$launcher" ]]; then
            /bin/cp -pn "$source_path" "$launcher"
        fi
        [[ -x "$launcher" && ! -L "$launcher" ]]
        /usr/bin/cmp -s "$launcher" "$source_path"
        printf 'Pinned %s\n' "$launcher" ;;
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
        printf '%s\n' 'play-mac.command [--check | --launch-check | --pin]' >&2
        exit 2 ;;
esac
