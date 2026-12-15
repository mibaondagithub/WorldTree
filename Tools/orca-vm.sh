#!/bin/bash
# Run on fresh x86_64 Ubuntu as root. No public listener or credential transfer.
set -euo pipefail
[[ $(id -u) == 0 && $(uname -m) == x86_64 ]]
target=/opt/worldtree-orca
[[ ! -e "$target" && ! -e /etc/systemd/system/worldtree-orca.service ]]
if id worldtree >/dev/null 2>&1; then echo "Existing user, review first"; exit 1; fi
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
cd "$work"
base=https://github.com/stablyai/orca/releases/latest/download
pkg=orca-server-linux-x64.tar.gz
curl --fail --location --retry 3 -o "$pkg" "$base/$pkg"
curl --fail --location --retry 3 -o sums "$base/orca-server-sha256sums.txt"
grep -E '^[a-f0-9]{64} +[*]?orca-server-linux-x64[.]tar[.]gz$' sums | sha256sum -c -
mkdir "$target"
tar --no-same-owner -xzf "$pkg" -C "$target" --strip-components=1
test -x "$target/bin/orca-ide"
useradd --create-home --shell /bin/bash worldtree
install -d -o worldtree -g worldtree /home/worldtree/projects
cat >/etc/systemd/system/worldtree-orca.service <<'UNIT'
[Unit]
Description=WorldTree Orca server
After=network.target
[Service]
User=worldtree
WorkingDirectory=/home/worldtree/projects
Environment=HOME=/home/worldtree
Environment=PATH=/opt/worldtree-orca/bin:/usr/local/bin:/usr/bin:/bin
ExecStart=/opt/worldtree-orca/bin/orca-ide serve --supervise --no-pairing --bind 127.0.0.1 --port 6768 --pairing-address 127.0.0.1
Restart=on-failure
RestartSec=10
NoNewPrivileges=true
PrivateTmp=true
[Install]
WantedBy=multi-user.target
UNIT
systemctl daemon-reload
systemctl enable --now worldtree-orca
for i in {1..30}; do
 if ss -lntH | grep -q '127.0.0.1:6768 '; then systemctl is-active worldtree-orca; exit 0; fi
 sleep 1
done
exit 1
