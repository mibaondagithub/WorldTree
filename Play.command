#!/bin/bash
set -euo pipefail
cd -P "$(dirname "$0")"
if [[ ! -x Builds/Beta/iq-nomusic-01/Play-Inquiry.command ]]; then
    echo "先に bash Restore.command を実行してください。 / 먼저 bash Restore.command를 실행하세요."
    exit 1
fi
exec Builds/Beta/iq-nomusic-01/Play-Inquiry.command "$@"
