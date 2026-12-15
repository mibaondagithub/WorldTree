#!/usr/bin/env python3
"""Produce a second order of alternatives for independent, key-hidden content reviews.

A sheet is compact simulated reviewer output, never player data. Work against
the published review revision, then compare individual changes in the errata.
"""
import argparse
import hashlib
import json
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
BOOK = ROOT / 'Assets/Resources/Canopy.json'
BATCHES = {
  "prism": ["1.1", "1.2", "1.3", "1.4", "1.5", "1.6", "1.7"],
  "gear": ["2.1", "2.2", "2.3", "2.4", "2.5", "2.7", "2.10"],
  "harbor": ["3.1", "3.2", "3.3", "3.4", "3.5", "2.6", "2.8"],
  "forest": ["4.1", "4.2", "4.3", "4.4", "4.5", "2.9", "2.11"],
  "ballot": ["5.1", "5.2", "5.3", "5.4", "5.5", "5.6", "5.7"],
  "studio": ["5.8", "5.9", "6.1", "6.2", "6.3", "6.4", "6.5"]
}

def digest(s):
    return hashlib.sha256(s.encode('utf8')).digest()

def forms(doc, section):
    out = {}
    for f in doc['fields']:
        code = f['code']
        if code not in section:
            continue
        subsets = []
        for i,l in enumerate(f['lessons']):
            for j,q in enumerate(l['quiz']):
                slots = sorted(range(4), key=lambda k:digest('Q2:'+q['id']+':'+str(k)))
                options = '  '.join(ch+' '+q['choices'][k] for ch,k in zip('ABCD',slots))
                tag = f"{code}/{i}/{j}"
                if tag!=q['id']: raise ValueError(tag)
                solution = 'ABCD'[slots.index(q['key'])]
                stem = f"{i}/{j}  {q['prompt']}  {options}"
                subsets.append((tag,stem,solution,q['answer']))
        if len(subsets)!=24: raise ValueError(code)
        out[code] = subsets
    if set(out)!=set(section): raise ValueError("Incomplete book or unknown section")
    return out

def read_sheet(path, section):
    results = {}
    for s in path.read_text(encoding='utf8').splitlines():
        code,raw = s.split('|')
        picks = raw.replace(' ','')
        if len(picks)!=24 or set(picks)-set('ABCD') or code not in section or code in results:
            raise ValueError('Expected code|24 letters ABCD: '+code)
        results[code] = picks
    if set(results)!=set(section): raise ValueError('Missing codes '+str(set(section)-set(results)))
    return results

def audit(doc, name, path, reveal=True):
    section = BATCHES[name]
    answers = read_sheet(path, section)
    misses = []
    if reveal:
        for code,rows in forms(doc,section).items():
            for (tag,stem,solution,explanation),choice in zip(rows,answers[code]):
                if solution!=choice:
                    print(f'{tag} picked {choice}, key {solution} | {stem}\n{explanation}')
                    misses.append(tag)
    print(name,len(answers)*24,'questions,', ('discrepancies: '+str(len(misses))) if reveal else 'format only')
    return misses

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('action',choices=['blind','format','compare','summary'])
    parser.add_argument('batch',nargs='?',choices=BATCHES)
    parser.add_argument('field',nargs='?')
    args = parser.parse_args()
    all_codes = sum(BATCHES.values(),[])
    if len(set(all_codes))!=42 or len(all_codes)!=42: raise ValueError("Assignment")
    data = BOOK.read_bytes()
    doc = json.loads(data)
    if args.action!='summary' and not args.batch: parser.error('specify batch')
    if args.action=='blind':
        section=BATCHES[args.batch]
        if args.field and args.field not in section: raise ValueError('Field outside batch')
        for code in section:
            if not args.field or args.field==code:
                print('\n'+code)
                for _,prompt,_,_ in forms(doc,[code])[code]:
                    print(prompt)
        return
    results=[]
    for name in [args.batch] if args.batch else BATCHES:
        results+=audit(doc,name,ROOT/'docs/quality'/(name+'.txt'),args.action!='format')
    if args.action=='summary':
        print('Batches',len(BATCHES),'questions',len(all_codes)*24,'mismatches',len(results),'book SHA-256',hashlib.sha256(data).hexdigest())

if __name__=='__main__':
    try:
        main()
    except (ValueError,OSError) as e:
        sys.exit(str(e))
