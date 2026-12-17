#!/bin/bash
set -euo pipefail
cd -P "$(dirname "$0")/.."
version=$(awk '/^m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
mono="/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge"
out="$PWD/Builds/Dev/Inquiry/baseline"
mkdir -p "$out"
exe="$out/observer-$$.exe"
"$mono/bin/mono" "$mono/lib/mono/4.5/csc.exe" -nologo -langversion:latest -out:"$exe" \
  -r:"$mono/lib/mono/4.5/System.Web.Extensions.dll" Tests/QA/Inquiry/Observer.cs
player="$PWD/Builds/Beta/$1/Mac/WorldTree.app/Contents/Resources/Data/Managed"
exec "$mono/bin/mono" "$exe" "$player/Assembly-CSharp.dll" Assets/Resources/Canopy.json Assets/Resources/Inquiry.json
