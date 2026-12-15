#!/bin/bash
# Resume only this project's dedicated simulator, without gameplay automation or a forced restart.
set -euo pipefail
cd -P "$(dirname "$0")/.."
private="$PWD/Builds/Dev/Simulator"
if [[ ! -s "$private/device" ]]; then
    echo '테스트용 시뮬레이터가 없습니다. docs/beta/BUILD.md의 기기 모의 시험 절차를 먼저 실행하세요.'
    exit 2
fi
sim=$(cat "$private/device")
bundle=org.worldtree.knowledge.beta
xcrun simctl list devices -j | python3 -c '
import json,sys
matches=[s for items in json.load(sys.stdin)["devices"].values() for s in items if s["udid"]==sys.argv[1]]
if len(matches)!=1 or not matches[0]["isAvailable"] or matches[0]["name"] not in ("WorldTree Beta 0.1 QA","WorldTree Beta 0.1 QA 072023"):
    sys.exit("이 프로젝트에서 지정한 시뮬레이터가 아닙니다.")
' "$sim"
xcrun simctl bootstatus "$sim" -b >/dev/null
open -a Simulator --args -CurrentDeviceUDID "$sim"
xcrun simctl get_app_container "$sim" "$bundle" app >/dev/null
xcrun simctl launch "$sim" "$bundle" >/dev/null
# A simulator started without the UI test can retain its portrait bezel.
# Use only already-granted access, and only on the focused QA window.
if ! xcrun swift Tools/SimulatorLandscape.swift "${1:-}"; then
    printf '%s\n' '세로로 보이면 전용 가상 기기 창을 선택하고 ⌘→를 한 번 누르세요.'
fi
printf '%s\n' '가로 화면이 거꾸로 보이면 전용 가상 기기 창을 선택하고 ⌘←를 두 번 누르세요.'
printf '%s\n' 'iPad 시뮬레이터에 게임을 열었습니다. 「はじめる」를 누르세요. 실제 기기의 내용은 바뀌지 않습니다.'
