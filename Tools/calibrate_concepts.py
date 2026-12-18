"""Fit a shared explanation classifier using independently authored practice data.

Usage from the matching player checkout, inside the offline model environment:
    python -B Tools/calibrate_concepts.py BUILD --out /new/path.json
Only synthetic training probes, scores, and opaque hashes go into the local
checkpoint. The 210 reserved tests and all player text are outside this script.
"""

from pathlib import Path
from hashlib import sha256
import argparse
import inspect
import json
import os
import sys

import numpy as np

ROOT = Path(__file__).resolve().parents[1]
HOME = ROOT/'Builds/Dev/Inquiry'
SRC = ROOT/'Services/Inquiry'
sys.path.insert(0, str(SRC))
import interpret as ix
import semantics
from generator import Generator
from inquiry_experiment import Observer
from library import digest, E5_REV, Library
from solver import Solver, normalize


def sha(path):
    return sha256(path.read_bytes()).hexdigest()


def sources():
    return [ROOT/'Curriculum/Inquiry/Practice'/f'claims{i}.json' for i in range(1, 12)]


def groups():
    authors = [{}, {}]
    unique = set()
    for i, path in enumerate(sources()):
        bank = authors[int(i >= 5)]
        items = json.loads(path.read_bytes())
        part = ix.bank_texts(items)
        assert len(items) == len(part) and not set(part).intersection(bank)
        for code, row in part.items():
            assert code != '1.3' and len(row) == 5
            for texts in row:
                assert len(texts) == 2
                for j, text in enumerate(texts):
                    assert 9 <= len(text) <= 61
                    key = semantics.plain(text)
                    assert key not in unique, (i, code)
                    unique.add(key)
                    texts[j] = normalize(text)
        bank.update(part)
    assert set(authors[0]) == set(authors[1]) and len(authors[0]) == 41 and len(unique) == 820
    return authors


def specification(lib):
    return dict(revision=ix.VERSION, examples=groups(), labels=list(semantics.LABELS),
                contract=ix.contract(lib), n=820, e5=E5_REV, qwen=Generator.revision,
                code={p.name: sha(p) for p in [SRC/'interpret.py', SRC/'semantics.py',
                      SRC/'generator.py', SRC/'encoders.py', ROOT/'Tools/Native/InquiryModel.cpp']},
                decoder=digest([inspect.getsource(m) for m in (Solver.teach_logits, Solver.choose, normalize)]),
                practice={p.name: sha(p) for p in sources()})


def verify(lib, data):
    for key, expected in specification(lib).items():
        if data.get(key) != expected:
            raise ValueError('Recalibrate teaching classifier: '+key)


def pack(encoder, dest, data):
    arrays = {}
    for i, phrases in enumerate(data['examples']):
        vectors = ix.prototypes(encoder, phrases)
        arrays['group'+str(i)] = np.stack([vectors[key] for key in sorted(phrases)])
    np.savez_compressed(dest/'examples.npz', e5=E5_REV, edition=digest(data['examples']), **arrays)


def tags(examples):
    for g, bank in enumerate(examples):
        for code, groups in bank.items():
            for label, texts in enumerate(groups):
                for j, t in enumerate(texts):
                    yield f'{g}.{code}.{label}.{j}', g, code, label, t


def measure(player, out, spec, solver):
    registry = ROOT/'Assets/Resources/Inquiry.json'
    man = HOME/'index'
    cs = Observer(player)
    try:
        banks = semantics.unpack(man,solver.lib.items.values(),solver.lib.lexicon)
        records = {k: cs('run', k, 'B')['observationB'] for k in spec['examples'][0]}
        stamp = digest([spec, sha(registry), records, sha(man/'concepts.npz'),
                        sha(HOME/'libInquiryModel.dylib')])
        rows = {}
        if out.is_file():
            for line in out.open():
                r = json.loads(line)
                assert r['stamp'] == stamp and r['id'] not in rows, 'Use a fresh probe file'
                rows[r['id']] = r
        out.parent.mkdir(exist_ok=True, parents=True)
        with out.open('a') as log:
            for key, g, code, label, t in tags(spec['examples']):
                if key in rows:
                    continue
                pid = 'inq.'+code+'.v1'
                p = solver.lib.items[pid]
                solver.reset()
                record = records[code]
                solver.teach_logits(dict(observationB=record), p, t)
                vec = solver.enc.e5([t], True)[0]
                features = ix.read_evidence(solver, p, t, record, banks[pid], vec)
                assert solver.tokens_out == 8 and solver.tokens_in > 0
                r = dict(id=key, code=code, stamp=stamp, gold=label, **features)
                rows[key] = r
                print(json.dumps(r, allow_nan=False, separators=(',', ':')), flush=True, file=log)
                if len(rows) % 10 == 0:
                    print(code, len(rows), flush=True)
    finally:
        cs.close()
    return rows


def add_context(encoder, examples, measurements):
    """Exclude the current author's examples from the practice comparison."""
    banks = [ix.prototypes(encoder, phrases) for phrases in examples]
    rows = []
    for key, g, code, label, text in tags(examples):
        r = measurements[key]
        assert r['gold'] == label and r['code'] == code and r['id'] == key
        vector = encoder.e5([text], True)[0]
        other = ix.compare_prototypes(text, vector, examples[1-g][code], banks[1-g][code])
        rows.append(dict(r, **other))
    return rows


def fit(x, y, reg):
    return np.linalg.solve(x.T@x + reg*np.eye(x.shape[1]), x.T@np.eye(5)[y])


def validate(x, y, fields, reg):
    # Omit all 20 utterances of the field when fitting its fold. As in
    # production the reference corpus still includes that field's concepts.
    labels = np.empty_like(y)
    for held in np.unique(fields):
        test = fields == held
        w = fit(x[~test], y[~test], reg)
        labels[test] = (x[test] @ w).argmax(1)
    return dict(hits=int(np.sum(labels == y)), count=len(y),
                confusion=np.bincount(5*y+labels,minlength=25).reshape(5, 5).tolist())


def train(rows, spec):
    assert len(rows) == spec['n']
    y = np.array([r['gold'] for r in rows])
    fields = np.array([r['code'] for r in rows])
    assert len(np.unique(fields)) == 41 and np.all(np.bincount(y)==164)
    reg = 9.
    results = {'raw': int(np.sum(np.array([r['raw'] for r in rows]).argmax(1)==y))}
    for name, flags in [('single', dict(entailment=False, examples=False, auxiliary=False)),
                        ('readings', dict(examples=False)), ('all', {})]:
        x = ix.design(rows, **flags)
        results[name] = validate(x, y, fields, reg)
    print('Development only:', {k: v if isinstance(v,int) else v['hits'] for k,v in results.items()})
    return dict(spec, penalty=reg, development=results, weights=fit(x,y,reg).round(10).tolist())


def main():
    cmd = argparse.ArgumentParser()
    cmd.add_argument('player')
    cmd.add_argument('--out', required=True, type=Path)
    cmd.add_argument('--probes', type=Path, help='Resume matching numeric-only training probes')
    a = cmd.parse_args()
    assert a.out.suffix == '.json' and not a.out.exists()
    solver = Solver(HOME, HOME/'index')
    try:
        spec = specification(solver.lib)
        probes = a.probes or HOME/'calibration'/(digest(spec)+'.jsonl')
        measurements = measure(a.player, probes, spec, solver)
        rows = add_context(solver.enc, spec['examples'], measurements)
        data = train(rows, spec)
        with a.out.open('x') as out:
            json.dump(data, out, separators=(',', ':'), allow_nan=False, ensure_ascii=False)
            out.write('\n')
    finally:
        solver.close()


if __name__ == '__main__':
    main()
