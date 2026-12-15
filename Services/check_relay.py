"""Mac-only anonymous subprocess test. No listening socket or log of questions."""
from pathlib import Path
import argparse
import json
import subprocess
import time

REQUEST = dict(prompt="120 mを2分で進んだ。平均の速さは何 m/s？",
               choices=["1","2","60","240"], wrong="60", question="60じゃだめなの？ どこで間違えたの？",
               prior="", evidence="1分は60秒。分を秒に直すときは60を掛ける。",
               candidates=["time.seconds","length.meters","speed.average","motion.distance"])


def check(ok, message):
    if not ok:
        raise ValueError(message)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("service", type=Path)
    ap.add_argument("--live", action="store_true")
    args = ap.parse_args()
    helper = args.service.resolve(strict=True)

    def invoke(obj):
        blob = json.dumps(obj, ensure_ascii=False).encode() if isinstance(obj, dict) else obj
        return subprocess.run([str(helper)], input=blob, timeout=20, capture_output=True,
                              env={"PATH":"/usr/bin:/bin", "LANG":"ja_JP.UTF-8"})

    reject = [b'', b'a'*9000, b'{}', dict(REQUEST, evaluation='grading-only'),
              dict(REQUEST, question='bad\ninput'), dict(REQUEST, choices=['2','2']),
              dict(REQUEST, wrong='99'), dict(REQUEST, candidates=['unknown']),
              dict(REQUEST, evidence=''), dict(REQUEST, question='な'*75)]

    # Same on-device session type, different bounded Japanese payload. Discard
    # invalid examples before the Apple model is requested.
    branch=dict(prompt='本と時間　何と何を比べる？', choices=list('甲乙丙丁'), wrong='甲',
                question='どこに注目するの？', prior='大きさ', evidence='対象の条件に注目しよう。',
                candidates=['leaf.clue','leaf.lesson','leaf.example'])
    for change in (dict(prompt=''),dict(prompt='木'*169),dict(choices=list('甲乙丁丙')),
                   dict(wrong='戊'),dict(prior=''),dict(prior='長'*37),dict(evidence='木'*236),
                   dict(question='教えて？\n'),dict(candidates=['leaf.lesson','leaf.clue','leaf.example']),
                   dict(candidates=['leaf.clue']),dict(key=1),dict(id='trial')):
        reject.append(dict(branch,**change))
    for bad in reject:
        got = invoke(bad)
        check(got.returncode == 65 and not got.stdout, 'invalid query not rejected')
    print(f'PASS {len(reject)} malformed or out-of-scope requests rejected')
    if args.live:
        start = time.perf_counter()
        got = invoke(REQUEST)
        if got.returncode == 69:
            raise SystemExit('Japanese model unavailable')
        check(got.returncode == 0, 'model or content failure')
        value = json.loads(got.stdout)
        check(set(value) == {'hintJa','suggestedId'}, 'reply schema')
        check(value['suggestedId'] == 'time.seconds', 'first topic')
        check('秒' in value['hintJa'] and '分' in value['hintJa'], 'hint topic')
        print('PASS real local response, synthetic v01, time.seconds,', round((time.perf_counter()-start)*1000), 'ms')


if __name__ == '__main__':
    main()
