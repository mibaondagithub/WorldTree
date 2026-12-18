import json
from pathlib import Path
import unittest


CODES = {"1.5", "2.5", "2.11", "4.3", "5.5", "6.3"}
CLAIMS = {"a": "termsA", "b": "termsB", "falsehood": "termsFalse"}


class Lexicon5Test(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        path = Path(__file__).with_name("lexicon5.json")
        cls.rows = json.loads(path.read_text(encoding="utf-8"))

    def test_fields(self):
        self.assertIsInstance(self.rows, list)
        self.assertCountEqual([row["code"] for row in self.rows], CODES)
        for row in self.rows:
            self.assertEqual(set(row), {"code", "reading", *CLAIMS, *CLAIMS.values()})

    def check_text(self, text, maximum):
        self.assertIsInstance(text, str)
        self.assertEqual(text, text.strip())
        self.assertRegex(text, r"[ぁ-んァ-ヶ一-龯]")
        self.assertNotRegex(text, r"[?？\r\n]")
        self.assertLessEqual(len(text), maximum)

    def test_japanese_and_bounds(self):
        for row in self.rows:
            with self.subTest(code=row["code"]):
                self.check_text(row["reading"], 75)
                for claim, terms in CLAIMS.items():
                    for key, lower, upper in ((claim, 3, 5), (terms, 4, 10)):
                        self.assertIsInstance(row[key], list)
                        self.assertIn(len(row[key]), range(lower, upper + 1))
                        for text in row[key]:
                            self.check_text(text, 44)
                            if key == terms:
                                self.assertGreaterEqual(len(text), 3)
                                self.assertNotRegex(text, r"[.*+^$|(){}\[\]\\]")

    def test_distinct_claims_and_keyword_coverage(self):
        for row in self.rows:
            with self.subTest(code=row["code"]):
                phrases = [p for claim in CLAIMS for p in row[claim]]
                terms = [t for key in CLAIMS.values() for t in row[key]]
                self.assertEqual(len(phrases), len(set(phrases)))
                self.assertEqual(len(terms), len(set(terms)))
                for claim, key in CLAIMS.items():
                    for phrase in row[claim]:
                        matches = {k for k in CLAIMS.values() if any(t in phrase for t in row[k])}
                        self.assertEqual(matches, {key}, phrase)
                    for other in CLAIMS.values():
                        if other != key:
                            for term in row[key]:
                                self.assertFalse(any(term in t for t in row[other]), term)


if __name__ == "__main__":
    unittest.main()
