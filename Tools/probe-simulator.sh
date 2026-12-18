#!/bin/bash
# XCUITest harness for a private iPad simulator only. Pass an unused test label.
set -euo pipefail
cd -P "$(dirname "$0")/.."
tag=$1
run=$2
kind=${3:-journey}
[[ $tag =~ ^[a-zA-Z0-9][a-zA-Z0-9._-]*$ && $run =~ ^[a-zA-Z0-9][a-zA-Z0-9._-]*$ ]] || exit 2
case "$kind" in
    journey) testname=testJourney ;;
    inquiry) testname=testInquiry ;;
    group[1-6]) testname=testInquiryFields ;;
    canopy) testname=testCanopy ;;
    search) testname=testSearch ;;
    sky) testname=testSky ;;
    launch) testname=testLaunch ;;
    canal) testname=testCanal ;;
    resume) testname=testResumeAndEntry ;;
    *) exit 2 ;;
esac
private="$PWD/Builds/Dev/Simulator02"
job="$private/$run"
build="$PWD/Builds/Beta/$tag"
app="$build/SimDerived/Build/Products/Release-iphonesimulator/ProductName.app"
bundle=org.worldtree.knowledge.beta
[[ ! -e "$job" && -s "$app/Info.plist" ]] || exit 3
[[ $(/usr/libexec/PlistBuddy -c 'Print CFBundleIdentifier' "$app/Info.plist") == "$bundle" ]] || exit 4
[[ $(/usr/libexec/PlistBuddy -c 'Print DTPlatformName' "$app/Info.plist") == iphonesimulator ]] || exit 4
mkdir -p "$private"
if [[ ! -f "$private/device" ]]; then
    xcrun simctl create "WorldTree Beta 0.2 QA" "iPad Pro (11-inch) (4th generation)" "com.apple.CoreSimulator.SimRuntime.iOS-26-5" > "$private/device"
fi
sim=$(cat "$private/device")
xcrun simctl list devices -j | python3 -c '
import json,sys
entries=[v for devices in json.load(sys.stdin)["devices"].values() for v in devices if v["udid"]==sys.argv[1]]
assert len(entries)==1 and entries[0]["name"]=="WorldTree Beta 0.2 QA" and entries[0]["isAvailable"]
' "$sim"
python3 -B Tests/Tablet/make_project.py "$job" "$kind"
xcrun simctl bootstatus "$sim" -b > "$job/boot.log" 2>&1
xcrun simctl install "$sim" "$app"
python3 -B Tests/Tablet/bind.py "$build" "$job" "$app" "$(xcrun simctl get_app_container "$sim" "$bundle" app)" "$kind"
rc=0
xcodebuild test -project "$job/Tablet.xcodeproj" -scheme Tablet -destination "platform=iOS Simulator,id=$sim" \
    -derivedDataPath "$private/UI" -parallel-testing-enabled NO -jobs 3 \
    -only-testing:"Tablet/WorldTreeUITests/$testname" -resultBundlePath "$job/Run.xcresult" > "$job/test.log" 2>&1 || rc=$?
grep -E 'WTUI|error:|Test Case|SUCCE|FAIL|failed.' "$job/test.log" | tail -8 | sed "s/$sim/id/g" | cut -c1-220 || true
if test -d "$job/Run.xcresult"; then
    xcrun xcresulttool export attachments --path "$job/Run.xcresult" --output-path "$job/export" > "$job/exports.log"
fi
if [[ "$rc" != 0 ]]; then exit "$rc"; fi
python3 -B Tests/Tablet/evidence.py "$job" "$kind" "$(xcrun simctl get_app_container "$sim" "$bundle" data)"
echo "$job/Screens"
