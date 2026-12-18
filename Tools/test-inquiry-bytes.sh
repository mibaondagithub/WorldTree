#!/bin/bash
# Compile a single transport source from the game revision with synthetic callbacks.
set -euo pipefail
cd -P "$(dirname "$0")/.."
[[ "$1" =~ ^[a-z0-9-]+$ ]]
build="Builds/Beta/$1"
revision=$(cat "$build/revision")
[[ "$revision" =~ ^[a-f0-9]{40}$ ]]
source=Assets/Core/InquiryPipe.cs
fixture=Tests/QA/Inquiry/PipeBytes.cs
git show "$revision:$source" | cmp - "$source"
v=$(awk '/^m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
mono="/Applications/Unity/Hub/Editor/$v/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge"
dir=$(mktemp -d "$build/Evidence/pipe.XXXXXXXX")
"$mono/bin/mono" "$mono/lib/mono/4.5/csc.exe" -nologo -langversion:latest \
  -define:WT_STANDALONE_PIPE_TEST,UNITY_STANDALONE_OSX -out:"$dir/test.exe" "$source" "$fixture"
{
    echo "$revision"
    shasum -a 256 "$source" "$fixture"
    "$mono/bin/mono" "$dir/test.exe"
} | tee "$dir/result.txt"
echo "$dir/result.txt"
