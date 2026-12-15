#!/usr/bin/env python3
"""Bind the complete Japanese trail manuscripts into the one offline Resources book."""
import argparse
from collections import Counter
from hashlib import sha256
import json
from pathlib import Path
import re
import sys

from trails import parse, CODES, ROOT, TRAILS

BOOK = ROOT/'Assets/Resources/Canopy.json'
FIELDS = ROOT/'Assets/Map/Fields.cs'
READINGS = ROOT/'Curriculum/Readings.txt'
HEIGHTS = ('小学校','中学校','高校','学部基礎','学部応用','修士','博士','研究の最前線')

def require(ok, message):
    if not ok:
        raise ValueError(message)

def field_names():
    pairs = re.findall(r'new Entry\("(\d\.\d+)","([^"]+)"',FIELDS.read_text(encoding='utf-8'))
    require([k for k,v in pairs]==CODES,'map and curriculum IDs differ')
    return dict(pairs)

def read_order():
    """Freeze which option appears where so a copy edit cannot silently move the key."""
    lines = (ROOT/'Curriculum/Order.txt').read_text(encoding='ascii').splitlines()
    orders = {}
    for row in lines:
        code, data = row.split('|')
        parts = data.split()
        require(code not in orders and len(parts)==24 and
                all(sorted(part)==list('0123') for part in parts), 'option order '+code)
        orders[code] = parts
    require(list(orders)==CODES,'missing or unordered answer sheet')
    return orders

def reorder(field, order):
    """Map the four source slots to the fixed display positions of this edition."""
    items = [q for lesson in field['lessons'] for q in lesson['quiz']]
    require(len(items)==len(order), field['code'])
    for q,perm in zip(items, order):
        q['choices'] = [q['choices'][int(i)] for i in perm]
        q['key'] = perm.index('0')
    require(Counter(q['key'] for q in items)==Counter({i:6 for i in range(4)}),field['code'])

def read_refs():
    refs = {}
    for i,row in enumerate(READINGS.read_text(encoding='utf-8').splitlines(),1):
        code,credit,why,url = row.split('|')
        require(code in CODES and code not in refs and 7<=len(credit)<=94 and 14<=len(why)<=108 and
                all(s.strip()==s for s in (code,credit,why,url)) and
                re.fullmatch(r'https://[a-zA-Z0-9.-]+/[a-zA-Z0-9./#?_%+~&=():,-]*',url),f'reading {i} {code}')
        refs[code] = dict(credit=credit,why=why,url=url)
    require(list(refs)==CODES,'missing or unordered reading')
    return refs

def bind():
    names = field_names()
    sources = read_refs()
    orders = read_order()
    fields = []
    seen = set()
    for i,code in enumerate(CODES):
        field = parse(TRAILS/(code+'.txt'))
        field.update(name=names[code],group=int(code[0])-1,reading=sources[code])
        for d,l in enumerate(field['lessons']):
            l['destination'] = CODES.index(l.pop('other'))
            for j,q in enumerate(l['quiz']):
                q['id'] = f'{code}/{d}/{j}'
                p = ''.join(q['prompt'].split())
                require(p not in seen,f"duplicate {q['id']}")
                seen.add(p)
        reorder(field, orders[code])
        fields.append(field)
    require(len(seen)==1008 and len({f['place'] for f in fields})==42,'size or duplicate place')
    for name in ('title','idea','example','link'):
        require(len({l[name] for f in fields for l in f['lessons']})==336,"duplicate lesson "+name)
    for name in ('hint','answer'):
        require(len({q[name] for f in fields for l in f['lessons'] for q in l['quiz']})==1008,"duplicate question "+name)
    graph=[[l['destination'] for l in f['lessons']] for f in fields]
    incoming=Counter(k for row in graph for k in row)
    require(min(incoming[i] for i in range(len(fields)))>=2,"field with too few inbound paths")
    for i in range(len(fields)):
        seen={i}
        pending=[i]
        while pending:
            for j in graph[pending.pop()]:
                if j not in seen:
                    pending.append(j)
                    seen.add(j)
        require(len(seen)==len(fields),"not all fields reachable with vertical travel from "+CODES[i])
    return {'edition':2,'heights':list(HEIGHTS),'fields':fields}

def encoded():
    return (json.dumps(bind(),ensure_ascii=False,separators=(',',':'))+'\n').encode()

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--write',action='store_true',help='write the deterministic Unity text asset')
    args = parser.parse_args()
    data = encoded()
    if args.write: BOOK.write_bytes(data)
    require(BOOK.read_bytes()==data,'Unity book is stale. Run python3 -B Tools/bind_trails.py --write')
    print(f'6 branches / 42 fields / 336 lessons / 1008 questions / 42 readings | {sha256(data).hexdigest()}')

if __name__=='__main__':
    try:
        main()
    except (ValueError,OSError) as e:
        sys.exit(str(e))
