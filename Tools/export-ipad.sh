#!/bin/bash
set -eu
cd "$(dirname "$0")/.."
version=$(awk '/^m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
editor=${UNITY_EDITOR:-"/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity"}
test -x "$editor" || { echo "Missing Unity Editor with iOS Build Support: $editor"; exit 2; }
mkdir -p Builds
exec "$editor" -batchmode -quit -projectPath "$PWD" -buildTarget iOS -executeMethod WorldTreeBuild.ExportIPad -logFile "$PWD/Builds/ipad.log"
