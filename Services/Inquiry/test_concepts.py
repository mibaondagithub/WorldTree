"""Synthetic checks for the non-wheel teaching readout, unrelated to test utterances."""
import json
from pathlib import Path
import unittest
import numpy as np
import interpret as model
from semantics import LABELS


def observation(seed):
    rng = np.random.default_rng(seed)
    def x(*shape):
        return rng.uniform(.74,.94,size=shape).tolist()
    return dict(peak=x(5), mean=x(5), raw=x(5), short=x(5), n=24, flags=[0,1,0,1,0], cut=1,
                words=[1,2,0], overlap=x(2,5), halves=x(2,5), errors=x(2), detail=x(4),
                examples=x(5), pair=x(9), otherP=x(5), otherM=x(5), otherG=x(2,5))


class Readout(unittest.TestCase):
    def test_no_other_players_affect_vote(self):
        a,b=observation(11),observation(12)
        x=model.design([a,b])
        self.assertTrue(np.isfinite(x).all())
        np.testing.assert_allclose(x[0],model.design([a])[0])
        np.testing.assert_allclose(x[1],model.design([b])[0])
        np.testing.assert_allclose(x[::-1],model.design([b,a]))
        with self.assertRaises(ValueError):
            model.design([dict(a, n=float('nan'))])

    def test_ablations(self):
        a=observation(0)
        full=model.design([a]).shape[1]
        with_relations=model.design([a],examples=False).shape[1]
        single=model.design([a],entailment=False,examples=False,auxiliary=False).shape[1]
        self.assertTrue(full>with_relations>single)
        for field,flag in [('pair','entailment'),('otherM','examples'),('detail','auxiliary')]:
            alternative=dict(a)
            alternative[field]=list(reversed(a[field]))
            self.assertFalse(np.allclose(model.design([a]),model.design([alternative])))
            self.assertTrue(np.allclose(*model.design([a,alternative],**{flag:False})))

    def test_author_set_shapes_and_projection(self):
        path=Path(__file__).with_name('concept-calibration.json')
        data=json.loads(path.read_bytes())
        self.assertEqual(list(LABELS),data['labels'])
        self.assertEqual(model.VERSION,data['revision'])
        self.assertEqual(len(data['examples']),2)
        self.assertEqual(data['examples'][0].keys(),data['examples'][1].keys())
        phrases=set()
        for group in data['examples']:
            self.assertNotIn('1.3',group)
            self.assertEqual(len(group),41)
            for sample in group.values():
                self.assertEqual(list(map(len,sample)),[2]*5)
                phrases.update(t for pair in sample for t in pair)
        self.assertEqual(len(phrases),820)
        w=np.asarray(data['weights'])
        self.assertTrue(np.isfinite(w).all())
        a=model.design([observation(4)])
        self.assertEqual((a.shape[1],5),w.shape)
        self.assertEqual((a@w).shape,(1,5))

    def test_exclusion_and_semantic_similarity(self):
        texts=[['要点'+str(i),'説明'+str(i)] for i in range(5)]
        banks=np.repeat(np.eye(5,384)[:,None,:],2,axis=1)
        q=model.compare_prototypes('説明２',banks[2,0],texts,banks)
        for k in ['otherP','otherM']:
            self.assertEqual(q[k].tolist(),[0,0,1,0,0])
        self.assertEqual(q['otherG'][0][2],1)
        self.assertEqual(q['otherG'][1][2],1)
        self.assertEqual(model.split("もう少し考える。"),["もう少し考える。"])
        self.assertEqual(len(model.split("片方だけについて述べた。ここからは別の見方を話そう。")),3)
