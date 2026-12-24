#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
v=$(awk '/^m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
base="/Applications/Unity/Hub/Editor/$v/Unity.app/Contents/Resources/Scripting"
mono="$base/MonoBleedingEdge"
build=${1:-iq-nomusic-01}
[[ "$build" =~ ^[a-zA-Z0-9][a-zA-Z0-9._-]*$ ]] || exit 2
player="$PWD/Builds/Beta/$build/Mac/WorldTree.app/Contents/Resources/Data/Managed"
[[ -f "$player/UnityEngine.CoreModule.dll" ]] || { echo "Restore the Mac app or pass your Mac build name."; exit 2; }
out="$PWD/Builds/Dev/Inquiry/baseline"
mkdir -p "$out"
"$mono/bin/mono" "$mono/lib/mono/4.5/csc.exe" -nologo -nowarn:0649 -langversion:latest -r:"$mono/lib/mono/4.7.2-api/Facades/netstandard.dll" \
  -r:"$player/UnityEngine.CoreModule.dll" -r:"$player/UnityEngine.JSONSerializeModule.dll" -r:"$player/UnityEngine.PhysicsModule.dll" -out:"$out/test.exe" \
  Assets/Core/InquiryContracts.cs Assets/Core/Beta.cs Assets/Core/ScoreBag.cs Assets/Canopy/Canopy.cs Assets/Map/Fields.cs \
  Assets/Tutor/Inquiry/InquiryCitation.cs Assets/Tutor/Inquiry/InquiryWords.cs Tests/QA/Inquiry/Words.cs \
  Assets/World/Inquiry/*.cs Assets/Battle/Inquiry/*.cs Tests/QA/Inquiry/Domain.cs Tests/QA/Inquiry/ToolChecks.cs Tests/QA/Inquiry/CheckPack*.cs
python3 -B Tests/QA/Inquiry/word_input.py | MONO_PATH="$player" "$mono/bin/mono" "$out/test.exe"
py=Builds/Dev/Inquiry/runtime/bin/python
if [[ ! -x "$py" ]]; then py=python3; fi
"$py" -B -m unittest discover -s Services/Inquiry
python3 -B Tests/QA/Inquiry/check_exam.py
python3 -B Tests/QA/Inquiry/practice_audit.py
