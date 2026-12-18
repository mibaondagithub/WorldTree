"""Check all 42 in-game lab prompts, Japanese unit paraphrases, and safe refusals.
Uses only the public experiment controls. No assessment keys or tool execution.
"""
from pathlib import Path
from collections import Counter
import json
import sys

ROOT = Path(__file__).resolve().parents[1]
BASE = ROOT/'Builds/Dev/Inquiry'
sys.path.insert(0, str(ROOT/'Services/Inquiry'))
from solver import Solver, normalize

WHEEL = {
    'B': ['高さを半分にしたら？', '落差を1.5メートルにして。','落差を0.5倍に'],
    'D': ['落ちる水の高さを4.5 mにしたい','落差を1.5倍にして'],
    'E': ['流量を半分にして','毎秒2キロに水を減らせる？','流れる水の量を半減させてみて。',
          '流す水を毎秒２kgに変えよう','水の勢いではなく水量を半分にしたら？'],
    'F': ['水量を毎秒6キロへ','毎秒の水を６kgにして回してみる'],
    'G': ['効率をゼロにしたらどうなる？','効率0％のとき'],
    'H': ['効率を五割にして試そう','効率を50%に変えて。'],
    'I': ['効率100パーセントで計算','効率を百パーセントにして。'],
    '': ['効率８０%に','水の量と高さの両方を半分に','落差を２０cmにする','マイナス2kgを試す',
         '落差を半分にして、流量を６kgに','効率１２０％の設定に','効率200にしよう','変更を中止',
         '高さ1.5メートルと効率50パーセントに変更','毎秒３kgに変更','ポケットの中身を教えて',
         '外部のツールを使って画像を変えて','研究所にワープさせて'],
}
BELL = ['鳴らないのに鳴ったと答えた回数を3回に増やしたい','的中8回のままで、誤警報を3回に。',
        '誤警報だけ３回の表にして。']
OUT_OF_SCOPE = [('1.1','ぼくの好きな色を言い当てて'),('2.7','町の人口を調べて'),
    ('1.2','高い音を足すのはやめて今の音だけ聴く'),('2.2','手紙を書こう'),
    ('3.2','今の設定のまま'),('4.1','お米の値段は？'),('5.1','鐘の色を塗りかえて'),
    ('6.5','西の村だけを調べる'),('6.4','青を動かさず赤を明るくして'),('1.5','明日の天気は？')]


def develop(solver):
    counts = Counter()
    failures = []
    def probe(group, profile_id, text, expected):
        counts[group] += 1
        p = solver.lib.items[profile_id]
        solver.reset()
        answer = solver.offer({'requestId': 'development'}, p, normalize(text))
        if answer.get('variantId', '') != expected or (expected and not solver.tokens_out):
            item = (group, profile_id, counts[group], answer.get('variantId','-'), expected or '-')
            print('review', *item, flush=True)
            failures.append(item)
    for r in json.loads((ROOT/'Assets/Resources/Inquiry.json').read_bytes())['profiles']:
        probe('game', r['profileId'], r['experimentJa'],'B')
        probe('unknown', r['profileId'], '数字を999999にする','')
    for key, examples in WHEEL.items():
        for text in examples:
            probe('wheel' if key else 'unsafe','inq.1.3.v1',text,key)
    for text in BELL:
        probe('bell','inq.5.1.v1',text,'B')
    for code,text in OUT_OF_SCOPE:
        probe('scope','inq.'+code+'.v1',text,'')
    print({g: [n-sum(t[0] == g for t in failures), n] for g,n in counts.items()},flush=True)
    return failures


def main():
    solver = Solver(BASE,BASE/'index')
    try:
        if develop(solver):
            raise SystemExit(1)
    finally:
        solver.close()


if __name__ == '__main__':
    main()
