#!/bin/bash
set -euo pipefail
v=$(awk '/^m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
dir="/Applications/Unity/Hub/Editor/$v/Unity.app/Contents"
base="$dir/Resources/Scripting"
o=Builds/Dev/Inquiry/baseline
csc="$base/MonoBleedingEdge"
r=Library/Bee/artifacts/200b0aP.dag/Assembly-CSharp.rsp
grep -Ev '^(-out:|-refout:|-analyzer:|"Assets/|/additionalfile:|/analyzerconfig:)' "$r" > "$o/compile.rsp"
echo "-out:$o/all.dll" >> "$o/compile.rsp"
find Assets -name '*.cs' -not -path 'Assets/Editor/*' |sort|sed -E 's/^(.*)$/"\1"/' >> "$o/compile.rsp"
"$csc/bin/mono" "$csc/lib/mono/4.5/csc.exe" -nologo @"$o/compile.rsp"
