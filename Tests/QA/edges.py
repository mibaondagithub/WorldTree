"""Check generated user-visible regression and cancellation traces, including frames."""
import pathlib
import re
import sys


def require(ok, msg):
    if not ok:
        raise ValueError(msg)


def check(root, mode):
    root = pathlib.Path(root)
    data = (root / 'play.log').read_text()
    require(mode in ('regression', 'interrupt', 'portrait'), 'unrecognized mode')
    require((root / 'pass.txt').read_text().split()[-1] == mode, 'incorrect run mode')
    require(data.strip().endswith('WT finish PASS') and data.count('WT finish') == 1, 'incomplete run')
    require('Exception:' not in data and 'WT finish FAIL' not in data, 'runtime errors')
    verified = re.findall(r'WT checked (.+)', data)
    frames = dict(re.findall(r'WT snapshot (\S+) True [^\n]+field=(\w+)', data))
    if mode == 'regression':
        needed = ['H hides', 'H restores', 'pinch zoom Field', 'pinch zoom Map',
                  *[tag for i in range(7) for tag in (f'layer {i}', f'eight visible labels {i}')],
                  'pick a field from the register', 'one label at close range',
                  'eight labels when orbited', 'map returns to close-up',
                  'reach stele on foot', 'return from lesson to stele', 'walk to owl',
                  'other finger cannot answer', 'one grade for two touches',
                  'loss during prerequisite', 'long Japanese input capped',
                  'saved hint leaves typed question intact', 'tutor retry returns from unit to v01',
                  'decline warp after win', 'notebook chronology after relapse',
                  'replayed v01 never rewards twice', 'exam abort', 'three of five is not mastery',
                  'three tails after exam', 'affinity totals', 'latest gaps and walking history',
                  'one-way after warp is not a walking tour', 'all travel data cleared',
                  'canal first yields fins without warp', 'half bridge and rescue never earns round trip',
                  'forced fall returns to safe position', 'all travel data cleared']
        pages = {f'r0{i}-map': 'Map' for i in range(7)}
        pages.update({'r07-focused': 'Map', 'r08-orbit': 'Map', 'r18-gaps': 'Map',
                      'r19-study': 'Map', 'r23-three': 'Field', 'r24-detail': 'Status',
                      'r25-newborn': 'Status', 'r26-total': 'Status', 'r10-stone': 'Stone', 'r11-long': 'Tutor', 'r12-help': 'Tutor',
                      'r13-order': 'Notes', 'r14-page': 'Notes', 'r15-results': 'Results',
                      'r16-canal-molt': 'Molt', 'r17-rescue': 'Field'})
        require(verified.count('pinch released') == 2, 'pinch cancellation')
        require(verified.count('one tail in new session') == 2, 'appearance reset')
    elif mode == 'portrait':
        needed = ['one tail in new session', 'victory v03', 'molt 1', 'visible tails 1',
                  'portrait sky and platform', 'body in view mask and carp excluded',
                  'return to field mask', 'portrait preserves wheel position, camera and fins',
                  'portrait never grants an extra level', 'carp yields to the camera', 'carp visible from the path']
        pages = {'canal-win': 'Victory', 'canal-molt': 'Molt', 'by-wheel': 'Field',
                 'water-fin': 'Status', 'body-compare': 'Compare', 'water-return': 'Status',
                 'back-to-wheel': 'Field', 'repeat-win': 'Victory', 'through-carp': 'Field', 'carp-restored': 'Field'}
        coords = re.findall(r'WT snapshot (?:by-wheel|water-fin|body-compare|water-return|back-to-wheel|repeat-win) True (\([^)]+\) yaw=[^ ]+) region=physics', data)
        require(len(coords) == 6 and len(set(coords)) == 1, 'inconsistent camera or region')
        require(40 < float(coords[0].split('yaw=')[1]) < 47, 'wrong starting view')
        gains = re.findall(r'WT answer act\d+ v03\.1 v03\.b win .*gate=False .*new=(\w+) points=0/1 stage=1 traits=Physics', data)
        require(gains == ['True', 'False'], 'repeated victory, path or trait')
    else:
        needed = ['model query pending', 'leave cancels inference', 'second request distinct',
                  'injected timeout uses saved hint', 'model retries after fallback',
                  'opt out while in flight', 'fresh answer on following request',
                  'all travel data cleared', 'no stale answer in fresh session']
        pages = {'r20-timeout': 'Tutor', 'r21-reconnected': 'Tutor', 'r22-clean': 'Tutor'}
        replies = re.findall(r'WT hint \S+ request=(\S+) mode=(\w+) source=time.seconds suggested=time.seconds ms=(\d+)', data)
        require(len(replies) == data.count('WT hint ') == 3, 'wrong number of replies')
        require([item[:2] for item in replies] == [('ask-2', 'saved'), ('ask-3', 'saved'),
                                                   ('ask-4', 'live')], 'request binding')
        # The player timeout is part of the build contract. Preserve the
        # original cut-off on the archived valley and test the full injected
        # timeout as well as the fresh, bounded reply on the expanded client.
        version=(root / 'pass.txt').read_text().split()[1]
        limit={"0.1":15000,"0.2":32000}[version]
        if version=="0.2":
            source=(pathlib.Path(__file__).resolve().parents[2]/"Assets/Core/Mentor.cs").read_text()
            secs=re.search(r'const float ReplyLimit\s*=\s*([\d.]+)f;',source)
            require(secs and int(float(secs[1])*1000)==limit,"unrecognized timeout")
        require(int(replies[0][2])>=limit and 0<int(replies[2][2])<limit,'deadline')
    offset = 0
    for phrase in needed:
        offset = verified.index(phrase, offset) + 1
    for shot, page in pages.items():
        require(frames.get(shot) == page, shot + ' page')
        png = root / (shot + '.png')
        require(png.stat().st_size > 10000 and png.read_bytes().startswith(b'\x89PNG\r\n\x1a\n'), shot + ' PNG')
    print(f'{mode} PASS. {len(needed)} ordered checks, {len(pages)} required frames.')


if __name__ == '__main__':
    check(*sys.argv[1:])
