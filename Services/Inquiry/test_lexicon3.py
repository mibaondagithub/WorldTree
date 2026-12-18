import json
from pathlib import Path
import unicodedata
import unittest


CODES = {"1.3", "2.3", "2.9", "3.5", "5.3", "5.9"}
CLAIMS = {"a": "termsA", "b": "termsB", "falsehood": "termsFalse"}


def normalized(text):
    return unicodedata.normalize("NFKC", text).replace(" ", "").rstrip("。")


class Lexicon3Test(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        path = Path(__file__).with_name("lexicon3.json")
        cls.rows = json.loads(path.read_text(encoding="utf-8"))

    def check_japanese(self, value, limit):
        self.assertIsInstance(value, str)
        self.assertEqual(value, value.strip())
        self.assertRegex(value, r"[ぁ-んァ-ン一-龯]")
        self.assertLessEqual(len(value), limit)

    def test_codes_and_shape(self):
        self.assertIsInstance(self.rows, list)
        self.assertCountEqual([row["code"] for row in self.rows], CODES)
        for row in self.rows:
            self.assertEqual(set(row), {"code", "reading", *CLAIMS, *CLAIMS.values()})
            self.check_japanese(row["reading"], 75)
            self.assertNotRegex(row["reading"], r"[?？]")
            for field in (*CLAIMS, *CLAIMS.values()):
                with self.subTest(code=row["code"], field=field):
                    values = row[field]
                    self.assertIsInstance(values, list)
                    low, high = (3, 5) if field in CLAIMS else (4, 10)
                    self.assertTrue(low <= len(values) <= high)
                    for value in values:
                        self.check_japanese(value, 44)
                        if field not in CLAIMS:
                            self.assertNotRegex(value, r"[.*+?^$(){}|\[\]\\]")

    def test_distinct_claims_and_term_coverage(self):
        for row in self.rows:
            terms = {key: [normalized(t) for t in row[field]] for key, field in CLAIMS.items()}
            all_terms = [t for group in terms.values() for t in group]
            self.assertEqual(len(all_terms), len(set(all_terms)), row["code"])
            seen = set()
            for key in CLAIMS:
                with self.subTest(code=row["code"], claim=key):
                    for other in CLAIMS.keys() - {key}:
                        for term in terms[key]:
                            self.assertFalse(any(term in t for t in terms[other]), term)
                    for sentence in row[key]:
                        phrase = normalized(sentence)
                        self.assertNotIn(phrase, seen)
                        seen.add(phrase)
                        matches = {k for k, group in terms.items() if any(t in phrase for t in group)}
                        self.assertEqual(matches, {key}, sentence)


if __name__ == "__main__":
    unittest.main()
