"""Read two concepts separately, with independent Japanese training material.

All examples here are written by the curriculum teams. No model output or
learner text is cached. The readout only suggests the next teaching prompt.
It cannot set either seal, answer the transfer question or confer rewards.
"""
from __future__ import annotations

import json
import re
from pathlib import Path
import numpy as np
from semantics import LABELS, plain, seeds, signals
from library import digest, E5_REV
from generator import Generator

VERSION = "teaching-contrast/1"


def compact(model,question,p,record):
    prompt=(f"観測「{record}」\n観点ア：{p['rubric'][0]}\n観点イ：{p['rubric'][1]}"
            f"\n誤った説：{p['misconceptionJa']}\n\n発言「{question}」\n発言に書かれている内容だけを判定する。")
    model.choose("短い日本語の発言を五択で採点する。発言の一部でも誤りがあれば D とする。発言にない説明は補わない。",
                 prompt,["アだけに言及した","イだけに言及した","アとイを両方述べた",
                         "誤った説を支持した、または事実に反する","説明がない、興味がない、無関係、分からない"])
    return model.last_logits

def split(text):
    candidates=[(m.start(),m.end())for m in re.finditer('。|、|けど|ので|のに|それで|から|そして|だから|だからこそ|つまり|しかも|または|ならば|だけど|なので|でも',text)
        if min(m.start(),len(text)-m.end())>=6]
    if not candidates:return [text]
    i,j=min(candidates,key=lambda ij:abs(ij[0]+ij[1]-len(text))-8*int(text[ij[0]]in '。'))
    return [text,text[:i],text[j:]]

def grams(s,n):
    return {s[i:i+n] for i in range(len(s)-n+1)}
def exact_overlap(s,claims,n):
    q=grams(s,n)
    result=[]
    for bank in claims:
        best=0
        for t in bank:
            z=grams(plain(t),n)
            best=max(best,2*len(q&z)/max(1,len(q)+len(z)))
        result.append(best)
    return result

def assess(m,p,question,record,banks,vec):
    lex=m.lib.lexicon[p['profileId']]
    raw=np.asarray(m.last_logits)
    short=compact(m,question,p,record)
    parts=split(question)
    probs,words=signals(question,vec,lex,banks)
    if len(parts)==3:
        seg=m.enc.e5(parts[1:],True)
        halves=np.stack([signals(q,u,lex,banks)[0][0] for q,u in zip(parts[1:],seg)])
    else:halves=np.stack([probs[0],probs[0]])
    phrases=seeds(p,lex)
    s=plain(question)
    return dict(n=len(s),cut=int(len(parts)>1),words=words.tolist(),raw=raw.tolist(),short=list(short),
            peak=probs[0].tolist(),mean=probs[1].tolist(),halves=halves.tolist(),
            overlap=[exact_overlap(s,phrases,n) for n in [1,2]],
            flags=[int(bool(re.search(rule,s))) for rule in (
            'から|けど|ので|それで|だから|つまり|なので|ものの|けれど',
            'だけ|なら|必ず|絶対|全て|全部|しか|いつも|はず|すべて|いつでも|みんな|ずっと',
            'わから|分から|知りたい|かな$|質問|したい|ごめん|考え中|遊ぼ|気に|おしえて|教えて|分かりませ|気になる',
            '違う|なく|な[いかく]|できず|ならず|だめ|逆|足りな|下がる|少な|減る|いけな|ぬ$',
            '一方|それぞれ|あっても|二つ|どちら|それでも|しかも|両方|としても|一緒|同じ|ことは|別々')])


def compare(m,p,text,record):
    a,b=p['rubric'];f=p['misconceptionJa']
    lex=m.lib.lexicon[p['profileId']]
    bits=[]
    def take(instruction,prompt,options):
        m.choose(instruction,prompt,options)
        bits.append(m.last_logits)
    basis=f"観測：{record}\n要点①：{a}\n要点②：{b}\n"
    take("次の発言に明白な誤りはあるか？説明の不足と、説明の誤りを区別して。発言を資料に照らして判断。",
        basis+f"よくある誤解：{f}\n正しい例：{lex['a'][1]}{lex['b'][1]}\n誤った例：{lex['falsehood'][0]}\n発言「{text}」\nこの発言について、どちらが正確？",
        ["事実と矛盾している、または誤解を支持している","間違いはない。部分的な説明や回答の保留もここに含める"])
    take("Identify ONLY what the statement explicitly mentions in Japanese. Never fill in missing points using your own knowledge.",
        f"First point: {a} ({lex['a'][0]})\nSecond point: {b} ({lex['b'][0]})\nStatement: {text}\nWhich topics did the speaker actually address?",
        ["Both the first and second points","Neither point","Only the second point","Only the first point"])
    example=f"例\n{lex['a'][0]}→A\n{lex['b'][0]}→B\n{lex['b'][1]}{lex['a'][1]}→C\n{lex['falsehood'][1]}→D\n忘れちゃった。→E"
    take("日本語の文を例にならって分類し、英字一つで答えます。",
        basis+example+f"\n\n発言：{text}\n例と同じ分類はどれですか。",["①の説明","②の説明","①と②を説明","まちがい","不明"])
    return bits


def relation(m,p,text):
    lex=m.lib.lexicon[p['profileId']]
    out=[]
    for intent,paraphrase in zip(p['rubric']+[p['misconceptionJa']],(lex['a'],lex['b'],lex['falsehood'])):
        m.choose("生徒の言葉を読んで、指定した意味が含まれるかを判定します。言葉にない情報を勝手に補わず、数値や否定にも注意します。",
              f"判定する意味：{intent}\n同じ意味を伝える例：{paraphrase[1]}\n生徒の発言：「{text}」\n発言の中に、指定した意味が実際にありますか？",
              ["この意味を表している。言い換えを含む","この意味とは逆のことを主張した","この意味に関する言及がない・不明"])
        out.extend(m.last_logits)
    return out



def read_evidence(m, profile, question, record, banks, vec):
    """The decoder's inclusive reading is checked against three entailment problems."""
    row = assess(m, profile, question, record, banks, vec)
    binary, details, examples = compare(m, profile, question, record)
    return dict(row, errors=binary, detail=details, examples=examples,
                pair=relation(m, profile, question))


def prototypes(encoder, library):
    """Independent authors provide two phrasings per concept in each set."""
    return {
        code: encoder.e5([s for group in groups for s in group], False).reshape(5, 2, 384)
        for code, groups in library.items()
    }


def compare_prototypes(text, vec, phrases, vectors):
    # Neither a keyword match nor a nearest paragraph is an answer. These
    # scores, evidence from the lesson itself, and decoder logits are joint
    # inputs to the same learned projection for every non-wheel discipline.
    similarity = vectors @ vec
    return dict(otherP=similarity.max(1), otherM=similarity.mean(1),
                otherG=[exact_overlap(plain(text), phrases, n) for n in (1, 2)])


def centred(values):
    return values - values.mean(1, keepdims=True)


def probability(values):
    relative = np.exp(values - values.max(1, keepdims=True))
    return relative / relative.sum(1, keepdims=True)


def design(rows, *, entailment=True, examples=True, auxiliary=True):
    """Fixed input scaling and bounded votes keep the logits comparable."""
    def col(name):
        return np.array([r[name] for r in rows], dtype=np.float64)

    parts = [np.ones(len(rows))]
    for key in ('peak', 'mean'):
        values = col(key)
        parts.extend([(values - .84)*17, centred(values)*50, probability(values*85)])
    for key in ('raw', 'short'):
        values = col(key)
        parts.extend([centred(values)*.14, probability(values)])
    terms = col('words')
    parts.extend([np.minimum(1, terms), np.minimum(terms, 3)*.37,
                  (col('n')-25)*.044, col('flags'), col('cut')])
    for values in col('overlap').transpose(1, 0, 2):
        parts.extend([values*2, centred(values)*3, probability(values*10)])
    left, right = col('halves').transpose(1, 0, 2)
    peak = np.maximum(left, right)
    parts.extend([centred(peak)*43, probability(peak*85),
                  np.abs(centred(left)-centred(right))*18])
    if auxiliary:
        for key in ('errors', 'detail', 'examples'):
            values = col(key)
            parts.extend([centred(values)*.14, probability(values)])
    if entailment:
        for values in col('pair').reshape(len(rows), 3, 3).transpose(1, 0, 2):
            parts.extend([centred(values)*.17, probability(values)])
    if examples:
        for key in ('otherP', 'otherM'):
            values = col(key)
            parts.extend([centred(values)*35, probability(values*72)])
        for values in col('otherG').transpose(1, 0, 2):
            parts.extend([centred(values)*3, probability(values*10)])
    result = np.column_stack(parts)
    if not np.isfinite(result).all():
        raise ValueError("non-finite calibration input")
    return result


def bank_texts(rows):
    return {item['code']: [item[key] for key in LABELS] for item in rows}


def contract(lib):
    # The binary C# observer supplies the actual comparison. It is never
    # replaced by the conclusions, marks or choices of an exam.
    return digest([dict(key=key, anchors=p['anchorLeaf'], claim=p['misconceptionJa'],
                        criteria=p['rubric'], variants=p['variants'], lex=lib.lexicon[key])
                   for key, p in sorted(lib.items.items()) if key != 'inq.1.3.v1'])


def load(path, lib):
    root = Path(path)
    data = json.loads((root/'concept-calibration.json').read_text())
    if (data['revision'] != VERSION or data['labels'] != list(LABELS)
            or data['n'] != 820 or data['e5'] != E5_REV or data['qwen'] != Generator.revision
            or data['contract'] != contract(lib)):
        raise ValueError("teaching calibration edition")
    weights = np.asarray(data['weights'], dtype=np.float64)
    if weights.ndim != 2 or weights.shape[1] != 5 or not np.isfinite(weights).all():
        raise ValueError("teaching calibration weights")
    sets = []
    with np.load(root/'examples.npz', allow_pickle=False) as samples:
        if str(samples['edition']) != digest(data['examples']) or str(samples['e5']) != E5_REV:
            raise ValueError("teaching example edition")
        for i, phrases in enumerate(data['examples']):
            keys = sorted(phrases)
            vectors = samples['group'+str(i)]
            if (len(keys) != 41 or vectors.shape != (41, 5, 2, 384)
                    or not np.allclose(np.linalg.norm(vectors, axis=-1), 1., atol=.0001)):
                raise ValueError("teaching example matrix")
            sets.append((phrases, dict(zip(keys, vectors))))
    if len(sets) != 2:
        raise ValueError("teaching example sets")
    return weights, sets


def classify(model, m, profile, text, record, banks, vec):
    weights, sets = model
    code = profile["profileId"][4:-3]
    row = read_evidence(m, profile, text, record, banks, vec)
    rows = [dict(row, **compare_prototypes(text, vec, phrases[code], vectors[code]))
            for phrases, vectors in sets]
    # Two author sets give independent, equally weighted readings. A user
    # still confirms the criteria and completes the transfer by touch.
    scores = (design(rows) @ weights).mean(0)
    if not np.isfinite(scores).all():
        raise ValueError("invalid teaching prediction")
    return int(scores.argmax())
