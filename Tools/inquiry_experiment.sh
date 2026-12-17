#!/bin/bash
set -euo pipefail
cd -P "$(dirname "$0")/.."
export WT_INQUIRY_PROFILE='(version 1) (allow default) (deny network*)'
export PYTHONDONTWRITEBYTECODE=1 TOKENIZERS_PARALLELISM=false HF_HUB_OFFLINE=1
exec /usr/bin/sandbox-exec -p "$WT_INQUIRY_PROFILE" Builds/Dev/Inquiry/runtime/bin/python -B Tools/inquiry_experiment.py "$@"
