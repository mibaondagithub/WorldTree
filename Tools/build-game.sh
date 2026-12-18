#!/bin/bash
set -euo pipefail
cd -P "$(dirname "$0")/.."
platform=$1
version=$(awk '/^m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
editor=${UNITY_EDITOR:-"/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity"}
inputs=(Assets ProjectSettings Packages Curriculum Services/Inquiry Tools/Native Tools/build-game.sh Tools/trails.py Tools/bind_trails.py Tools/inquiry_book.py Tools/inquiry_index.py Tools/inquiry_runtime.py Tools/inquiry_music.py Tools/calibrate_concepts.py)
if [[ ${WT_SOURCE_ONLY:-0} == 1 && ! -e Assets/Resources/PrivateScore ]]; then
    echo 'Source-only import. Using the built-in score.'
else
    python3 -B Tools/inquiry_music.py --check
fi
python3 -B Tools/inquiry_book.py --check
python3 -B Tools/bind_trails.py
check_state() {
    if [[ -n $(git status --porcelain --untracked-files=all -- "${inputs[@]}") ]]; then
        echo "Commit the Unity and native source inputs before creating a reproducible build."
        git status --short -- "${inputs[@]}"
        exit 6
    fi
}
check_state
sha=$(git rev-parse HEAD)
id=${2:-"beta-$(date -u +%Y%m%dT%H%M%SZ)-${sha:0:8}"}
[[ "$id" =~ ^[A-Za-z0-9][A-Za-z0-9._-]*$ && -x "$editor" && ! -e Temp/UnityLockfile ]] || { echo "Invalid tag or editor unavailable"; exit 2; }
out="$PWD/Builds/Beta/$id"
[[ ! -e "$out/$platform" && ! -e "$out/$platform.log" && -s Assets/Scenes/FirstWalk.unity ]] || { echo 'Supply an unused build ID and check FirstWalk'; exit 3; }
mkdir -p "$out/Evidence"
if [[ -e "$out/revision" ]]; then [[ "$(cat "$out/revision")" = "$sha" ]] || { echo "Mixed revisions"; exit 4; }; else echo "$sha" > "$out/revision"; fi
if [[ "$platform" == Mac ]]; then
    target=StandaloneOSX
    method=Mac
    export WT_OUTPUT="$out/Mac/WorldTree.app"
    mkdir "$out/Mac"
    swift=(xcrun swiftc -O -swift-version 5 -target arm64-apple-macosx13.0 -parse-as-library)
    "${swift[@]}" Tools/Native/Wisdom.swift Tools/Native/LocalRelay.swift -o "$out/TreeTutor"
    "${swift[@]}" -emit-library Tools/Native/PipeBridge.swift Tools/Native/InquiryPipe.swift -o "$out/libTreeWisdom.dylib" -Xlinker -install_name -Xlinker @rpath/libTreeWisdom.dylib
elif [[ "$platform" == iOS || "$platform" == Simulator ]]; then
    target=iOS
    method=Pad
    if [[ "$platform" == Simulator ]]; then method=Simulator; fi
    export WT_OUTPUT="$out/$platform"
else exit 5; fi
"$editor" -batchmode -quit -buildTarget "$target" -projectPath "$PWD" -executeMethod "BetaBuild.$method" -logFile "$out/$platform.log" || {
    grep -E 'error CS|Exception:|Shader error|BuildFailed|error:|Build completed' "$out/$platform.log" | tail -22
    exit 1
}
if [[ "$platform" == Mac ]]; then
    test -s "$WT_OUTPUT/Contents/Info.plist"
    executable=$(/usr/libexec/PlistBuddy -c 'Print CFBundleExecutable' "$WT_OUTPUT/Contents/Info.plist")
    test -x "$WT_OUTPUT/Contents/MacOS/$executable"
    # A non-ASCII executable can be sealed twice under macOS. Keep the display name in Japanese.
    if [[ "$executable" != WorldTree ]]; then
        test ! -e "$WT_OUTPUT/Contents/MacOS/WorldTree"
        mv -n "$WT_OUTPUT/Contents/MacOS/$executable" "$WT_OUTPUT/Contents/MacOS/WorldTree"
        /usr/libexec/PlistBuddy -c 'Set CFBundleExecutable WorldTree' "$WT_OUTPUT/Contents/Info.plist"
    fi
    mkdir -p "$WT_OUTPUT/Contents/PlugIns" "$WT_OUTPUT/Contents/Helpers"
    cp "$out/TreeTutor" "$WT_OUTPUT/Contents/Helpers/"
    codesign --force --sign - --timestamp=none "$WT_OUTPUT/Contents/Helpers/TreeTutor"
    codesign --verify --strict "$WT_OUTPUT/Contents/Helpers/TreeTutor"
    cp "$out/libTreeWisdom.dylib" "$WT_OUTPUT/Contents/PlugIns/"
    if [[ -x Builds/Dev/Inquiry/runtime/bin/python ]]; then
        Builds/Dev/Inquiry/runtime/bin/python -B Tools/inquiry_index.py --package "$WT_OUTPUT/Contents/Resources/Inquiry"
    fi
    codesign --force --sign - --timestamp=none "$WT_OUTPUT/Contents/PlugIns/libTreeWisdom.dylib"
    codesign --force --sign - --timestamp=none "$WT_OUTPUT"
    codesign --verify --deep --strict "$WT_OUTPUT"
else
    test -s "$WT_OUTPUT/Unity-iPhone.xcodeproj/project.pbxproj"
    xcodebuild -list -json -project "$WT_OUTPUT/Unity-iPhone.xcodeproj" > "$out/Evidence/$platform-schemes.json"
fi
check_state
[[ "$(git rev-parse HEAD)" = "$sha" ]] || { echo 'Source revision changed during build'; exit 7; }
grep 'WT built' "$out/$platform.log"
echo "$WT_OUTPUT"
