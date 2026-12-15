#!/bin/bash
# User-initiated. Operate on this local build and a single, already-paired iPad Pro.
# Check never signs. Install never replaces a previous app or auto-registers a device.
set -euo pipefail
cd -P "$(dirname "$0")/.."
id=0.2-78c1ba3
action=install
case "${1:-}" in
    "") ;;
    --check) action=check ;;
    *) echo "Use --check for a read-only preflight." >&2; exit 2 ;;
esac
app="$PWD/Builds/Beta/$id/iOS/Unity-iPhone.xcodeproj"
if [[ ! -s "$app/project.pbxproj" ]]; then
    printf '게임용 Xcode 프로젝트를 먼저 내보내세요.\n%s\n' "$app" >&2
    exit 2
fi
if ! python3 -B Tools/ipad.py "$id" "$action"; then
    printf '%s\n' '기기와 기존 개발 팀, 신뢰와 서명 상태를 확인하세요. 이전 앱이나 설정은 바꾸지 않습니다.' >&2
    printf '게임 프로젝트\n%s\n' "$app" >&2
    exit 1
fi
if [[ $action == install ]]; then
    printf '%s\n' '게임 시작을 감지했습니다. iPad에서 「学びの枝を選ぶ」를 눌러 주세요. 종료 후 재실행과 터치 완주는 따로 확인합니다.'
fi
