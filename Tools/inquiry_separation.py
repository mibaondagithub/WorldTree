"""A limited overlap and packaging check. Never print exam or practice utterances."""
from pathlib import Path
import json
import re
import sys
import unicodedata

from inquiry_receipt import digest, identity

ROOT=Path(__file__).resolve().parents[1]
EXAM=ROOT/'Tests/QA/Inquiry'
PRACTICE=ROOT/'Curriculum/Inquiry/Practice'
LABELS='missing_a missing_b both contradiction abstain'.split()


def normalized(s):
    return re.sub(r'[^\w]','',unicodedata.normalize("NFKC",s).lower())


def bag(values):
    return {normalized(x) for x in values}


def read(file):
    return json.loads(file.read_bytes())


def verify(d):
    package=d/'Mac/WorldTree.app/Contents/Resources/Inquiry'
    data=read(package/'library.json')
    teach=read(package/'concept-calibration.json')
    wheel=read(PRACTICE/'wheel_utterances.json')
    assert read(package/'wheel-calibration.json')['source']==digest(PRACTICE/'wheel_utterances.json')
    for key,sha in teach['practice'].items():
        assert digest(PRACTICE/key)==sha
    assert not any(({'transfer','wrong','answers','quiz','hint','key','accepted'} & r.keys())
                   for r in data['rows']+data['items'])
    assert len(data['items'])==42 and len(data['rows'])==336
    expected=set('library.json wheel-calibration.json concept-calibration.json search.npz concepts.npz vision.npz studio.npz examples.npz'.split())
    expected.update(k+'.py' for k in 'worker encoders corpus library generator solver spellings semantics water interpret'.split())
    assert {p.name for p in package.iterdir()}==expected
    practice=[s for group in teach['examples'] for col in group.values() for label in col for s in label]
    assert len(practice)==820
    wheel_practice=[s for k in LABELS for s in wheel[k]]
    assert len(wheel_practice)==110
    lex=[s for card in data['lexicon'].values() for key in ('a','b','falsehood') for s in card[key]]
    sources=[s for item in data['items'] for s in item['rubric']+[item['misconceptionJa']]]
    blind=[r for i in range(1,8) for r in read(EXAM/f'frozen{i}.json')]
    tests=dict(E11=[r[k] for r in blind for k in LABELS],
            B11=[r['q'] for r in read(EXAM/'exam.json')['B11']],
            QD5=[s for col in read(EXAM/'second_wheel.json').values() for s in col])
    assert [len(v) for v in tests.values()]==[210,30,50]
    exam=bag(s for part in tests.values() for s in part)
    report=dict(build=d.name,sha=identity(d)['sha'],package=dict(chapters=len(data['rows']),
        profiles=len(data['items'])),samples={k:len(v) for k,v in tests.items()},training={})
    for name,values in [('claims',practice),('wheel',wheel_practice),('authoredExamples',lex),('concepts',sources)]:
        samples=bag(values)
        report['training'][name]=dict(n=len(values),unique=len(samples),
            matches={k:sum(normalized(s) in samples for s in v) for k,v in tests.items()})
    report['testUnique']=len(exam)
    return report


if __name__=='__main__':
    assert re.fullmatch('[a-z0-9-]+',sys.argv[1])
    base=ROOT/'Builds/Beta'/sys.argv[1]
    report=verify(base)
    print(report)
    (base/'Evidence/overlap.json').write_text(json.dumps(report,indent=2)+'\n')
