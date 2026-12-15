#!/bin/bash
set -euo pipefail
umask 077
cd -P "$(dirname "$0")/.."
dir="$PWD/.git/worldtree-sync"
label=org.worldtree.git-sync
dest="$HOME/Library/LaunchAgents/$label.plist"
mkdir -p "$dir"
test -s .git/hostinger_known_hosts
test -f "$HOME/.ssh/worldtree_ed25519"
cp Tools/sync-main.sh "$dir/run.sh"
cat > "$dir/$label.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<plist version="1.0"><dict>
<key>Label</key><string>$label</string>
<key>ProgramArguments</key><array><string>/bin/bash</string><string>-c</string><string>exec /bin/bash "\$1/run.sh" "\$2" &gt;"\$1/latest.log" 2&gt;&amp;1</string><string>sync</string><string>$dir</string><string>$PWD</string></array>
<key>RunAtLoad</key><true/>
<key>StartInterval</key><integer>120</integer>
<key>ProcessType</key><string>Background</string>
</dict></plist>
PLIST
plutil -lint "$dir/$label.plist"
[[ ${1:-} != --prepare ]] || exit 0
mkdir -p "$HOME/Library/LaunchAgents"
if [[ -e "$dest" ]] && ! cmp -s "$dir/$label.plist" "$dest"; then echo "Existing job differs, stopped"; exit 1; fi
install -m 600 "$dir/$label.plist" "$dest"
domain="gui/$(id -u)"
if launchctl print "$domain/$label" >/dev/null 2>&1; then launchctl kickstart "$domain/$label"; else launchctl bootstrap "$domain" "$dest"; fi
