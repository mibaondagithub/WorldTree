import re
import unittest
from decimal import Decimal
from catalog import HERE, ROOT, TOPICS, load, region, trials_tables


class Catalog(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.blind = load(ROOT / "Tests/Blind/questions.json")
        cls.answers = load(HERE / "solutions.json")
        cls.fixture = load(ROOT / "docs/beta/fixture.json")
        cls.lessons, cls.keys = trials_tables()
        cls.ids = {f"{prefix}{i:02}" for prefix, count in zip("ulvd", (3, 3, 4, 2))
                   for i in range(1, count + 1)}

    def test_coverage(self):
        self.assertEqual(set(self.answers), self.ids)
        self.assertEqual(set(self.fixture["evaluation"]), self.ids)
        self.assertCountEqual([q["id"] for q in self.blind], self.ids)
        for rows in (self.fixture["rows"], self.lessons, self.keys):
            self.assertCountEqual([row[0] for row in rows], self.ids)

    def test_unique_choices(self):
        for q in self.blind:
            with self.subTest(q=q["id"]):
                self.assertEqual(set(q), {"id", "prompt", "options"})
                expected = self.answers[q["id"]]
                self.assertTrue(expected["why"].strip())
                self.assertEqual(q["options"].count(expected["answer"]), 1)
                if q["id"] == "v02":
                    self.assertCountEqual(q["options"], ["○", "×"])
                else:
                    self.assertEqual(len(q["options"]), 4)
                    self.assertEqual(len(set(map(Decimal, q["options"]))), 4)

    def test_grading_keys(self):
        for qid, answer, explanation in self.keys:
            with self.subTest(q=qid):
                self.assertEqual(answer, self.answers[qid]["answer"])
                self.assertEqual(answer, self.fixture["evaluation"][qid][0])
                self.assertTrue(explanation.strip())

    def test_lesson_parity_and_hints(self):
        blind = {q["id"]: q for q in self.blind}
        hints = {row[0]: row[-1] for row in self.fixture["review"]}
        records = {row[0]: row for row in self.fixture["rows"]}
        for qid, domain, topic, prompt, hint, *choices in self.lessons:
            with self.subTest(q=qid):
                self.assertEqual(topic, TOPICS[qid[0]])
                self.assertEqual(domain, region(qid))
                self.assertEqual([prompt, choices], [blind[qid]["prompt"], blind[qid]["options"]])
                _, area, text, options, wrong, question, prior = records[qid]
                self.assertEqual([area, text, options], [domain, prompt, choices])
                self.assertIn(wrong, options)
                self.assertNotEqual(wrong, self.answers[qid]["answer"])
                self.assertEqual(hint, hints[topic])
                self.assertNotRegex(hint, r"正解|答えは|[○×]|[=＝]")
                self.assertTrue(hint.strip())
                self.assertNotIn(question, hint)
                self.assertNotIn(prior, hint)

    def test_exam_and_book(self):
        def arrays(path, pattern):
            code = (ROOT / path).read_text(encoding="utf-8")
            block = re.search(pattern + r"\s*=\s*([^;]+);", code).group(1)
            return re.findall(r'"([^"]+)"', block)

        exam = arrays("Assets/Battle/Trials.cs", r"\bOrder")
        self.assertEqual(len(exam), 5)
        self.assertEqual(len(set(exam)), 5)
        self.assertTrue(set(exam) <= self.ids)
        self.assertCountEqual(arrays("Assets/Core/Adventure.cs", r"\bunits"), self.ids)

    def test_model_payload(self):
        guide = (ROOT / "Assets/Tutor/Guide.cs").read_text(encoding="utf-8")
        body = re.search(r"public\s+string\s+Begin\b(.*?)\n\s*}", guide, re.S).group(1)
        self.assertCountEqual(re.findall(r'\\"(\w+)\\"\s*:', body),
                              "prompt choices wrong question prior evidence candidates".split())
        self.assertNotRegex(body, r"\b(?:Solutions|Explain|hintJa|answer|correct)\b")
        for path in (ROOT / "Assets").rglob("*.cs"):
            self.assertNotRegex(path.read_text(encoding="utf-8"), r"Tests/QA|solutions\.json|fixture\.json")
