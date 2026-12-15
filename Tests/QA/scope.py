"""Cross-check all 42 map entries and all 12 scored practicum routes against independent keys."""
from pathlib import Path
import re
import sys

from proof import ANSWERS, OPTIONS, fields, ordered, parse, require

EXPECTED = [f"{k}.{i+1}" for k, count in enumerate((7,11,5,5,9,5),1) for i in range(count)]


def validate(directory):
    d = Path(directory)
    log = parse((d/'play.log').read_text().splitlines())
    require((d/'pass.txt').read_text().split()[-1] == 'catalog' and log[0].startswith('proof catalog '), 'run')
    ids = [line.split()[-1] for line in log if line.startswith('checked read ')]
    require(ids == EXPECTED, 'coverage')
    ordered(log, ['checked page wrap backward', 'checked page wrap forward', 'checked 42 listed two playable',
                  'checked index is read only', 'checked ring in molt view',
                  'checked all practice without exam or travel','checked ring in status view',
                  'checked four pages of notes', 'checked old note still linked', 'checked old retry no duplicate',
                  'checked all travel data cleared'])
    answers = [line for line in log if line.startswith('answer ')]
    require(len(answers)==25, 'attempt count')
    hints = [line for line in log if line.startswith('hint ')]
    require(len(hints)==13 and all(fields(h).get('mode')=='saved' for h in hints), 'offline hints')
    ordered(log, [f'checked molt caption fits {n}' for n in range(1,5)])
    seen=set()
    for i in range(12):
        loss,win=answers[2*i:2*i+2]
        qid=loss.split()[2].split('.')[0]
        require(qid not in seen and qid in ANSWERS, 'invalid lesson key')
        seen.add(qid)
        right=qid+'.'+'abcd'[OPTIONS[qid].index(ANSWERS[qid]['answer'])]
        require(loss.split()[3]!=right and loss.split()[4]=='lose' and win.split()[3:5]==[right,'win'], 'wrong grade')
        require(fields(loss)['new']=='False' and fields(win)['new']=='True' and fields(win)['hint']=='True',
                'reward or hint')
        require(fields(win)['notes']==str(i+1), 'duplicate note')
        require(int(fields(win)['stage']) == sum((i+1)>=n for n in (1,2,4,8)), 'molt threshold')
        if i >= 7:
            require('traits=Math, Physics' in win, 'acquired both marks')
        require(f'checked star ring threshold {i+1}' in log, 'visible ring transition')
        require(hints[i].split()[1]==loss.split()[1], 'hint target')
        ordered(log,['checked practice '+qid,loss,hints[i],'checked saved clue '+qid,win,'checked reviewed '+qid])
        file=d/('clue-'+qid+'.png')
        require(file.stat().st_size>10000 and file.read_bytes().startswith(b'\x89PNG\r\n\x1a\n'), 'clue screenshot')
    require(seen==set(ANSWERS) and fields(answers[-1])['new']=='False', 'duplication')
    require(hints[-1].split()[1]=='act1', 'old note recalled')
    require(not any(e.startswith(('warp ','session physics')) for e in log), 'course altered travel')
    require(all((d/path).stat().st_size>10000 for path in (
        'c-branch1.png','c-branch2.png','c-branch3.png','c-branch4.png','c-branch5.png','c-branch6.png',
        'c-more1.png','c-more2.png','c-more5.png','c-page1-1.png','c-page1-3.png','c-page2-10.png','c-complete.png',
        'c-star-molt.png','c-earned.png','c-outdoors.png')),
        'screenshots')
    print('PASS 6 broad fields, 42 individually opened entries, 2 prologue regions, 12 prologue successes and 13 saved hints.')


if __name__ == '__main__':
    validate(sys.argv[1])
