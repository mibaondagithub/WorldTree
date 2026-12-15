#!/bin/bash
set -euo pipefail
cd -P "$(dirname "$0")/.."
platform=$1
version=$(awk '/^m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
editor=${UNITY_EDITOR:-"/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity"}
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
    xcrun swiftc -O -swift-version 5 -target arm64-apple-macosx13.0 -parse-as-library -emit-library Tools/Native/Wisdom.swift -o "$out/libTreeWisdom.dylib" -Xlinker -install_name -Xlinker @rpath/libTreeWisdom.dylib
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
    mkdir -p "$WT_OUTPUT/Contents/PlugIns"
    cp "$out/libTreeWisdom.dylib" "$WT_OUTPUT/Contents/PlugIns/"
    codesign --force --sign - --timestamp=none "$WT_OUTPUT/Contents/PlugIns/libTreeWisdom.dylib"
    codesign --force --sign - --timestamp=none "$WT_OUTPUT"
    codesign --verify --deep --strict "$WT_OUTPUT"
else
    test -s "$WT_OUTPUT/Unity-iPhone.xcodeproj/project.pbxproj"
    xcodebuild -list -json -project "$WT_OUTPUT/Unity-iPhone.xcodeproj" > "$out/Evidence/$platform-schemes.json"
fi
grep 'WT built' "$out/$platform.log"
echo "$WT_OUTPUT"
