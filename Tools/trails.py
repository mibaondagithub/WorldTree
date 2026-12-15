#!/usr/bin/env python3
"""Lint original field trails, returning objects ready for the Unity book binder."""
from pathlib import Path
import re
import sys
import unicodedata

ROOT = Path(__file__).resolve().parents[1]
TRAILS = ROOT / 'Curriculum' / 'Trails'
CODES = [f'{k}.{i+1}' for k,n in enumerate([7,11,5,5,9,5],1) for i in range(n)]
RULES = {
    'F': [(3,4),(2,10),(12,64)],
    'L': [(1,1),(2,17),(25,125),(26,132),(3,4),(15,76)],
    'Q': [(9,108),(1,36),(1,36),(1,36),(1,36),(9,78),(16,118)]
}

def parse(path, sample=False):
    errors = []
    rows = path.read_text(encoding='utf-8').splitlines()
    def error(msg):
        errors.append(f'{path.name} line {line}: {msg}')
    def check(ok, msg):
        if not ok: error(msg)
    depth = -1
    field = None
    seen = set()
    def fresh(s):
        key = re.sub(r'\s+', '', unicodedata.normalize('NFKC',s))
        check(key not in seen, 'repeat '+s[:26])
        seen.add(key)
    for line, row in enumerate(rows,1):
        tag = 'F' if line == 1 else 'L' if (line-2)%4 == 0 else 'Q'
        parts = row.split('|')
        if parts[0] != tag or len(parts) != 1+len(RULES[tag]):
            error(f'expected {tag} with {len(RULES[tag])+1} cells, got {parts[0][:4]} {len(parts)}')
            continue
        cells = parts[1:]
        for j, (cell, (lo,hi)) in enumerate(zip(cells,RULES[tag]),1):
            check(lo <= len(cell) <= hi, f'cell {j} has {len(cell)}, expect {lo}..{hi} {cell[:18]}')
            check(cell == cell.strip() and not re.search('[<>\\\\{}]|https?://',cell) and
                  all(unicodedata.category(c)[0] not in 'CM' for c in cell), f'bad text cell {j}')
        if tag == 'F':
            code, place, mystery = cells
            check(code in CODES and (sample or code == path.stem),'field code')
            field = dict(code=code,place=place,mystery=mystery,lessons=[])
        if tag == 'L' and field:
            d, title, idea, example, other, link = cells
            depth = (line-2)//4
            check(d == str(depth),'depth')
            check(other in CODES and other != field['code'],'bridge destination')
            for t in [title,idea,example,link]: fresh(t)
            field['lessons'].append(dict(title=title,idea=idea,example=example,other=other,link=link,quiz=[]))
        if tag == 'Q' and field and field['lessons']:
            prompt, right, b,c,d, hint, answer = cells
            choices = [right,b,c,d]
            check(len({re.sub(r'\s+', '', unicodedata.normalize('NFKC',x)) for x in choices}) == 4, 'duplicate choice')
            for t in [prompt,hint,answer]: fresh(t)
            field['lessons'][-1]['quiz'].append(dict(prompt=prompt,choices=choices,hint=hint,answer=answer))
        if depth == 0:
            kanji = re.findall(r'[\u3400-\u9fff]',row)
            check(not kanji,'depth zero kana requested '+''.join(dict.fromkeys(kanji)))
    line = len(rows)
    check(line == (5 if sample else 33),'expected header plus 8 levels of LQQQ (sample one level)')
    if field and not sample:
        dest = {l['other'] for l in field['lessons']}
        check(len(dest) >= 4,'use >=4 bridge destinations')
        check(len({s for s in dest if s[:1]!=field['code'][:1]})>=2,'use >=2 destinations outside broad field')
    if errors:
        raise ValueError('\n'.join(errors))
    return field

def main(args):
    paths = [Path(p) for p in args] if args else [TRAILS/(c+'.txt') for c in CODES]
    issues = []
    count = 0
    for p in paths:
        try:
            doc = parse(p,sample=p.name=='sample.txt')
            count += len(doc['lessons'])
        except (ValueError,OSError) as e:
            issues.append(str(e))
    if issues: sys.exit('\n'.join(issues))
    print(f'OK {len(paths)} files, {count} levels, {count*3} four-way questions')

if __name__=='__main__': main(sys.argv[1:])
