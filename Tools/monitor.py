"""Observe the exact Mac game process for the local ten-minute play test."""
import csv
import pathlib
import subprocess
import sys
import time


def run():
    base = pathlib.Path(sys.argv[1]).resolve(strict=True)
    thermometer = base / 'Thermal'
    subprocess.run(['xcrun', 'swiftc', '-O', 'Tools/Native/Thermal.swift', '-o', str(thermometer)], check=True)
    start = time.monotonic()
    with (base / 'host.csv').open('x') as handle:
        writer = csv.writer(handle)
        writer.writerow(['seconds', 'rssKiB', 'thermalState'])
        with subprocess.Popen(sys.argv[2:]) as game:
            while game.poll() is None:
                # Query only this process, never the other apps on this machine.
                rss = subprocess.run(['/bin/ps', '-o', 'rss=', '-p', str(game.pid)],
                                     capture_output=True, text=True).stdout.strip()
                if rss.isdigit():
                    thermal = subprocess.run([str(thermometer)], capture_output=True, text=True, check=True)
                    writer.writerow([f'{time.monotonic()-start:.3f}', int(rss), thermal.stdout.strip()])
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
