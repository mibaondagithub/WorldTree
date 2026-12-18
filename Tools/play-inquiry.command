#!/bin/bash
# Pin an immutable launcher beside a finished Mac build. No global Launch
# Services alias and no change to the player's existing save directories.
set -euo pipefail
here=$(cd -P "$(dirname "$0")" && pwd)
self="$here/$(basename "$0")"
revision=UNPINNED
if [[ "$revision" == UNPINNED ]]; then
    [[ "$#" == 2 && "$1" == --pin && "$2" =~ ^[a-z0-9-]+$ ]] || {
        echo "사용할 빌드 안의 Play-Inquiry.command를 열어 주세요." >&2
        exit 2
    }
    build="$here/../Builds/Beta/$2"
    version=$(cat "$build/revision")
    [[ "$version" =~ ^[a-f0-9]{40}$ && -d "$build/Mac/WorldTree.app" ]]
    codesign --verify --deep --strict "$build/Mac/WorldTree.app"
    pinned="$build/Play-Inquiry.command"
    [[ ! -e "$pinned" && ! -L "$pinned" ]]
    (set -C; sed "s/^revision=UNPINNED$/revision=$version/" "$self" > "$pinned")
    chmod u+x "$pinned"
    exec "$pinned" --check
fi
build="$here"
app="$build/Mac/WorldTree.app"
info="$app/Contents/Info.plist"
if [[ ! -x "$app/Contents/MacOS/WorldTree" || ! -f "$build/revision" || "$(cat "$build/revision")" != "$revision" ]]; then
    echo "이 폴더에서 검증한 실행본을 찾을 수 없습니다. 원래 빌드 폴더에서 실행하세요." >&2
    exit 2
fi
[[ $(/usr/libexec/PlistBuddy -c 'Print CFBundleShortVersionString' "$info") == 0.2 ]]
[[ $(/usr/libexec/PlistBuddy -c 'Print CFBundleIdentifier' "$info") == org.worldtree.knowledge.beta ]]
codesign --verify --deep --strict "$app"
case "${1:-}" in
    --check)
        echo "Ready $app  $revision" ;;
    --launch-check)
        job=$(mktemp -d "$build/Evidence/launcher.XXXXXXXX")
        /usr/bin/open -n -W --env "WT_PROOF=$job" --env WT_CASE=inqSaved --env WT_INQUIRY_SAVED=1 --env WT_FILM=0 \
            "$app" --args -screen-fullscreen 0 -screen-width 1120 -screen-height 840 -logFile "$job/player.log"
        grep -q ' 0.2 inqSaved$' "$job/pass.txt"
        grep -q 'WT playlist six private=True' "$job/play.log"
        grep -q 'WT finish PASS' "$job/play.log"
        echo "Launch and saved journey PASS  $job" ;;
    "")
        printf '%s\n' '「風の谷ではじめる」→「探究」'
        /usr/bin/open -n "$app" ;;
    *)
        echo "Play-Inquiry.command [--check | --launch-check]" >&2
        exit 2 ;;
esac
