#!/bin/bash
# Reproduce the beta's film, automated input trials and review materials.
# The Simulator identifier is private to Builds/Dev. No physical device commands.
set -euo pipefail
cd -P "$(dirname "$0")/.."
id=${1:?Supply a build ID}
action=${2:-check}
[[ "$id" =~ ^[a-zA-Z0-9][a-zA-Z0-9._-]*$ ]] || exit 2
case $action in check|mac|simulator|album) ;; *) echo 'Use check, mac, simulator or album.' >&2; exit 2 ;; esac
d="$PWD/Builds/Beta/$id"
e="$d/Evidence"
python3 -B Tools/audit-products.py "$id"
python3 -B Tools/ipad.py "$id" verify
umask 077
mac_trials() {
    local row tag mode q movie w h film
    for row in film:offline second:offline2 live:live catalog:catalog regression:regression portrait:portrait interrupt:interrupt endurance:endurance; do
        tag=${row%:*}
        mode=${row#*:}
        q="$e/$tag"
        movie=''
        film=0
        w=1120
        h=840
        case "$tag" in
            film) movie=Journey ;;
            live) movie=Tutor ;;
        esac
        if [[ -n "$movie" ]];then film=1; w=1194; h=834; fi
        if [[ "$action" == mac && ! -e "$q" ]]; then
            WT_NO_NETWORK=1 WT_FILM=$film bash Tools/probe-mac.sh "$d" "$tag" "$mode" "$w" "$h"
        fi
        test -s "$q/pass.txt" || { echo "Missing or incomplete Mac test $tag" >&2; exit 3; }
        grep -Fq '(deny network*)' "$q/network.sb"
        grep -Fq "WT proof $mode ${w}x${h} " "$q/play.log"
        case "$mode" in
            catalog) python3 -B Tests/QA/scope.py "$q" ;;
            portrait|regression|interrupt) python3 -B Tests/QA/edges.py "$q" "$mode" ;;
            *) python3 -B Tests/QA/proof.py "$q" --case "$mode" ;;
        esac
        if [[ "$action" == mac && -n "$movie" && ! -e "$e/$movie.mp4" ]]; then
            python3 -B Tools/film.py "$q" "$e/$movie.mp4"
        fi
        if [[ "$action" == mac && "$tag" == endurance && ! -e "$q/metrics.json" ]]; then
            python3 -B Tools/performance.py "$q" --out "$q/metrics.json"
        fi
    done
    test -s "$e/endurance/metrics.json"
    for movie in Journey Tutor; do
        ffmpeg -nostdin -v error -xerror -i "$e/$movie.mp4" -f null -
    done
}
tablet_trials() {
    local kind testtag src dest
    for kind in launch journey resume canal; do
        dest="$e/Tablet/$kind"
        if [[ "$action" == simulator && ! -e "$dest" ]]; then
            testtag="$id-$kind-$(date -u +%Y%m%dT%H%M%SZ)"
            bash Tools/probe-simulator.sh "$id" "$testtag" "$kind"
            src="Builds/Dev/Simulator/$testtag/Screens"
            test -s "$src/states1.txt"
            mkdir -p "$dest"
            cp -R "$src" "$dest/"
        fi
        test -s "$dest/Screens/states1.txt" || { echo "Missing simulator test $kind" >&2; exit 4; }
        python3 -B Tests/Tablet/evidence.py "$dest" "$kind"
    done
}
if [[ "$action" != simulator ]]; then mac_trials; fi
if [[ "$action" != mac ]]; then tablet_trials; fi
if [[ "$action" == check || "$action" == album ]]; then
    xcrun swift Tests/Tablet/PortraitPixels.swift \
        "$e/portrait/water-fin.png" "$e/portrait/repeat-win.png" \
        "$e/Tablet/canal/Screens/15-body.png" "$e/Tablet/canal/Screens/05-repeat.png"
    xcrun swift Tests/Tablet/ConfirmedEntry.swift \
        "$e/Tablet/resume/Screens/06-input.png" "$e/Tablet/resume/Screens/07-entry.png" \
        "$e/Tablet/resume/Screens/08-model-unavailable.png"
    python3 -B Tools/performance.py "$e/endurance" | cmp - "$e/endurance/metrics.json"
fi
if [[ "$action" == album ]]; then
    python3 -B Tools/evidence.py "$d" --pack
elif [[ "$action" == check ]]; then
    if [[ -e "$d/WorldTree-Unity-source.zip" ]]; then
        python3 -B Tools/source-snapshot.py "$id" --verify
    fi
    if [[ -e "$e/cadence" ]]; then
        python3 -B Tools/cadence.py "$id" --read
    fi
    if [[ -e "$e/index.html" || -e "$d/index-presentation.zip" ]]; then
        python3 -B Tools/evidence.py "$d" --pack --verify
    fi
fi
printf 'Verified %s (%s)\n' "$id" "$action"
