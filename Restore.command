#!/bin/bash
set -euo pipefail
cd -P "$(dirname "$0")"
export PATH="/opt/homebrew/bin:/usr/local/bin:$PATH"
python3 -B Tools/Recovery/restore.py "$@"
if [[ -d Builds/Beta/iq-nomusic-01/Mac/WorldTree.app ]]; then
    bash Builds/Beta/iq-nomusic-01/Play-Inquiry.command --check
fi
