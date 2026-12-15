#!/bin/bash
# Build the separate simulator target. Never change the provisioning state of the device project.
set -euo pipefail
cd -P "$(dirname "$0")/.."
tag=$1
[[ $tag =~ ^[a-zA-Z0-9][a-zA-Z0-9._-]*$ ]] || exit 2
bash Tools/build-game.sh Simulator "$tag"
d="$PWD/Builds/Beta/$tag"
cd "$d/Simulator"
xcodebuild -project Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Release \
    -destination 'generic/platform=iOS Simulator' -sdk iphonesimulator \
    -derivedDataPath "$d/SimDerived" ARCHS=arm64 ONLY_ACTIVE_ARCH=YES \
    -jobs 5 build > "$d/sim-build.log" 2>&1 || {
        grep -E 'error: |Undefined symbols|BUILD FAILED|failed with' "$d/sim-build.log" | cut -c1-250 | tail -16
        exit 1
    }
grep 'BUILD SUCCEEDED' "$d/sim-build.log"
test -s "$d/SimDerived/Build/Products/Release-iphonesimulator/ProductName.app/Info.plist"
