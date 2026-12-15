#!/bin/bash
# Run from a private installed copy. No auto-commit, reset, force push or merge commits.
set -euo pipefail
umask 077
export PATH=/usr/bin:/bin:/usr/sbin:/sbin GIT_TERMINAL_PROMPT=0
cd "$1"
host=${WORLDTREE_SSH_HOST:?Set WORLDTREE_SSH_HOST to the authorized user@host}
url=$host:/home/worldtree/worldtree.git
[[ "$(git remote get-url hostinger)" = "$url" && "$(git remote get-url --push hostinger)" = "$url" ]] || { echo 'STOP unexpected remote'; exit 1; }
opts=(-o BatchMode=yes -o IdentitiesOnly=yes -o StrictHostKeyChecking=yes -o ConnectTimeout=8 -o ServerAliveInterval=10 -o ServerAliveCountMax=2 -o "UserKnownHostsFile=\"$PWD/.git/hostinger_known_hosts\"" -i "$HOME/.ssh/worldtree_ed25519")
printf -v quoted '%q ' "${opts[@]}"
export GIT_SSH_COMMAND="ssh $quoted"
sync_one() {
  local remote=$1 side=$2 here there changes
  [[ $(git symbolic-ref -q --short HEAD) == main ]] || { echo "$side paused: not main"; return 1; }
  for op in MERGE_HEAD CHERRY_PICK_HEAD REVERT_HEAD rebase-merge rebase-apply sequencer index.lock; do
    [[ ! -e ".git/$op" ]] || { echo "$side paused: git busy"; return 1; }
  done
  git fetch -q --no-tags "$remote" "refs/heads/main:refs/remotes/$remote/main"
  here=$(git rev-parse HEAD)
  there=$(git rev-parse "refs/remotes/$remote/main")
  if [[ "$here" = "$there" ]]; then :
  elif git merge-base --is-ancestor "$there" "$here"; then
    git push -q "$remote" "$here:refs/heads/main"
  elif git merge-base --is-ancestor "$here" "$there"; then
    changes=$(git status --porcelain --untracked-files=normal)
    [[ ! -e Temp/UnityLockfile && -z "$changes" ]] || { echo "$side paused: local changes or open Unity"; return 1; }
    git -c merge.autoStash=false merge --ff-only -q "$there"
  else
    echo "$side STOP: diverged $here $there"; return 1
  fi
  echo "$side $(git rev-parse HEAD)"
}
vm() {
  { echo 'set -euo pipefail'; declare -f sync_one; cat <<'REMOTE'
shopt -s nullglob
repos=()
for repo in "$HOME"/projects/*; do
  [[ -d "$repo/.git" ]] || continue
  origin=$(git -C "$repo" remote get-url origin 2>/dev/null || true)
  [[ "$origin" = "$HOME/worldtree.git" || "$origin" = "file://$HOME/worldtree.git" ]] && repos+=("$repo")
done
if [[ ${#repos[@]} != 1 ]]; then echo "Expected one checkout of worldtree.git"; ls -1 "$HOME/projects"; exit 1; fi
cd "${repos[0]}"

pushurl=$(git remote get-url --push origin)
[[ "${pushurl#file://}" = "$HOME/worldtree.git" ]] || { echo "Unexpected push URL"; exit 1; }
sync_one origin VM
REMOTE
  } | ssh "${opts[@]}" "$host" bash -s
}
date -u
vm
sync_one hostinger Mac
result=$(vm)
echo "$result"
[[ "$result" == "VM $(git rev-parse HEAD)" ]] || { echo "Retry next cycle"; exit 1; }
echo "cycle complete"
