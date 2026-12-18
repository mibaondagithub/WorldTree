"""Observe the game and its own helper processes during a Mac play test."""
import csv
import pathlib
import subprocess
import sys
import time


def children(pid):
    # Query only direct children of this player. Do not record process names,
    # paths, launch arguments, or PIDs. RSS is not a measure of private GPU RAM.
    ids = subprocess.run(['/usr/bin/pgrep', '-P', str(pid)],
                         capture_output=True, text=True)
    if ids.returncode == 1:
        return 0, 0
    ids.check_returncode()
    pids = ids.stdout.split()
    assert pids and all(t.isdigit() for t in pids)
    readings = subprocess.run(['/bin/ps', '-o', 'rss=', '-p', ','.join(pids)],
                              capture_output=True, text=True).stdout.split()
    return len(readings), sum(int(n) for n in readings)


def run():
    base = pathlib.Path(sys.argv[1]).resolve(strict=True)
    thermometer = base / 'Thermal'
    subprocess.run(['xcrun', 'swiftc', '-O', 'Tools/Native/Thermal.swift', '-o', str(thermometer)], check=True)
    start = time.monotonic()
    with (base / 'host.csv').open('x') as handle:
        writer = csv.writer(handle)
        writer.writerow(['seconds', 'rssKiB', 'thermalState', 'helpers', 'helperRssKiB'])
        with subprocess.Popen(sys.argv[2:]) as game:
            while game.poll() is None:
                # Keep the original game-only RSS column comparable across builds.
                rss = subprocess.run(['/bin/ps', '-o', 'rss=', '-p', str(game.pid)],
                                     capture_output=True, text=True).stdout.strip()
                if rss.isdigit():
                    thermal = subprocess.run([str(thermometer)], capture_output=True, text=True, check=True)
                    writer.writerow([f'{time.monotonic()-start:.3f}', int(rss), thermal.stdout.strip(), *children(game.pid)])
                    handle.flush()
                try:
                    game.wait(timeout=5)
                except subprocess.TimeoutExpired:
                    if time.monotonic() - start > 1800:
                        print('Local endurance test exceeded 30 minutes.', file=sys.stderr)
                        game.terminate()
                        return 2
            return game.returncode


if __name__ == '__main__':
    sys.exit(run())
