#!/bin/bash
# This probe uses a temporary echo executable in its own bundle. It is not a language model test.
set -eu
cd -P "$(dirname "$0")/../.."
test -s Tests/QA/EchoChild.swift
mkdir -p Builds/Dev/Tutor02
folder=$(mktemp -d "$PWD/Builds/Dev/Tutor02/pipe.XXXXXXXX")
echo "$folder"
fixture="$folder/RelayCheck.app"
mkdir -p "$fixture/Contents/Helpers" "$fixture/Contents/MacOS"
cp Tests/QA/RelayTest.swift "$folder/main.swift"
cat > "$fixture/Contents/Info.plist" <<'XML'
<?xml version="1.0" encoding="UTF-8"?>
<plist version="1.0"><dict><key>CFBundleExecutable</key><string>RelayCheck</string>
<key>CFBundleIdentifier</key><string>org.worldtree.qa.relay</string>
<key>CFBundlePackageType</key><string>APPL</string></dict></plist>
XML
touch "$fixture/seen.bin" "$fixture/invoked.bin"
awk '/^ +try task[.]run\(\) *$/ {print "                try recordStart()"; k++} {print} END {if(k!=1) exit 1}' \
    Tools/Native/PipeBridge.swift > "$folder/PipeBridge.swift"
ulimit -c 0
xcrun swiftc -swift-version 5 Tests/QA/EchoChild.swift -o "$fixture/Contents/Helpers/TreeTutor"
xcrun swiftc -swift-version 5 "$folder/main.swift" "$folder/PipeBridge.swift" -o "$fixture/Contents/MacOS/RelayCheck"
/usr/bin/sandbox-exec -p '(version 1) (allow default) (deny network*)' "$fixture/Contents/MacOS/RelayCheck" --debounced
