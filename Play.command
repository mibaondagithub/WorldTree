#!/bin/bash
set -euo pipefail
cd -P "$(dirname "$0")"
if [[ ! -x Builds/Beta/iq-nomusic-01/Play-Inquiry.command ]]; then
    echo "Restore.command를 먼저 실행하세요."
    exit 1
fi
exec Builds/Beta/iq-nomusic-01/Play-Inquiry.command "$@"
