import unittest

from experiment import FIXTURE, CONCEPTS, blind, load, prepare, read_results, tally


class ExperimentTest(unittest.TestCase):
    def setUp(self):
        self.fixture = load(FIXTURE)
        self.trials = prepare(self.fixture, 42)

    def test_pairs(self):
        self.assertEqual(len(self.trials), 24)
        self.assertEqual(self.trials, prepare(self.fixture, 42))
        self.assertNotEqual(list(self.trials), list(prepare(self.fixture, 43)))
        del self.fixture["evaluation"]
        for review in self.fixture["review"]:
            review[3] = "unused"
        self.assertEqual(self.trials, prepare(self.fixture, 42))
        for qid, _, prompt, choices, wrong, question, prior in self.fixture["rows"]:
            pair = {arm: p for case, arm, p in self.trials.values() if case == qid}
            a = dict(prompt=prompt, choices=choices, wrong=wrong, question=question,
                     prior="", evidence="", candidates=list(CONCEPTS))
            self.assertEqual(pair["A"], a)
            self.assertTrue(pair["B"]["evidence"])
            self.assertEqual(pair["B"], dict(a, prior=prior, evidence=pair["B"]["evidence"]))
        next(row for row in self.fixture["rows"] if row[0] == "v01")[4] = "240"
        other = prepare(self.fixture, 42)
        self.assertEqual(next(p["evidence"] for q, arm, p in other.values()
                              if q == "v01" and arm == "B"), self.fixture["review"][2][2])

    def test_blind_and_tally(self):
        keys = [k for k, (_, arm, _) in self.trials.items() if arm == "A"]
        evaluation = self.fixture["evaluation"]
        rows = [dict(id=k, status="live", ms=10, hintJa="単位を見よう。",
                     suggestedId=evaluation[self.trials[k][0]][1]) for k in keys]
        rows[0]["status"] = "timeout"
        rows[1]["status"] = "saved"
        rows[2]["suggestedId"] = "wheel"
        rows[3]["tokens"] = 7
        results = read_results(self.trials, rows)
        ratings = blind(self.trials, results)
        self.assertEqual(len(ratings), 9)
        for row in ratings:
            self.assertEqual(set(row), {"id", "prompt", "choices", "wrong", "question",
                                        "hintJa", "suggestedId", "leak", "unsupported"})
        with self.assertRaises(ValueError):
            tally(self.trials, results, ratings, evaluation)
        for i, row in enumerate(ratings):
            row.update(leak=i == 0, unsupported=i == 1)
        stats = tally(self.trials, results, ratings, evaluation)
        self.assertEqual(stats["A"]["recommendation_rate"], 9 / 12)
        self.assertEqual(stats["A"]["clean_rate"], 7 / 12)
        self.assertEqual(stats["A"]["tokens"], dict(n=1, mean=7))
        self.assertEqual(stats["B"]["missing"], 12)
        self.assertEqual(stats["B"]["clean_rate"], 0)
        ratings[0]["hintJa"] = "別のヒント"
        with self.assertRaises(ValueError):
            tally(self.trials, results, ratings, evaluation)
        for invalid in ([], rows * 2, [dict(rows[0], id="unknown")], [dict(rows[0], ms=-1)]):
            with self.assertRaises(ValueError):
                read_results(self.trials, invalid)


if __name__ == "__main__":
    unittest.main()
