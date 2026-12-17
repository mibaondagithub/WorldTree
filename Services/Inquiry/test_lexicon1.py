"""Offline checks for the six FT1 tutor entries."""

import json
from pathlib import Path
import unicodedata
import unittest


CODES = {"1.2", "2.2", "3.2", "4.1", "5.2", "6.1"}
CLAIMS = {"a": "termsA", "b": "termsB", "falsehood": "termsFalse"}


def normalize(text):
    return unicodedata.normalize("NFKC", text).rstrip("。")


class Lexicon1Test(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        path = Path(__file__).with_name("lexicon1.json")
        cls.rows = json.loads(path.read_text(encoding="utf-8"))

    def test_codes_and_shape(self):
        self.assertIsInstance(self.rows, list)
        self.assertCountEqual([row["code"] for row in self.rows], CODES)
        for row in self.rows:
            self.assertEqual(set(row), {"code", "reading", *CLAIMS, *CLAIMS.values()})
            self.assertJapanese(row["reading"])
            self.assertLessEqual(len(row["reading"]), 75)
            for key in (*CLAIMS, *CLAIMS.values()):
                with self.subTest(code=row["code"], key=key):
                    items = row[key]
                    self.assertIsInstance(items, list)
                    low, high = (3, 5) if key in CLAIMS else (4, 10)
                    self.assertTrue(low <= len(items) <= high)
                    for item in items:
                        self.assertJapanese(item)
                        if key in CLAIMS:
                            self.assertLessEqual(len(item), 44)
                        else:
                            self.assertGreaterEqual(len(item), 3)
                            self.assertTrue(item.isalnum(), item)

    def assertJapanese(self, text):
        self.assertIsInstance(text, str)
        self.assertEqual(text, text.strip())
        self.assertRegex(text, r"[ぁ-んァ-ン一-龯]")
        self.assertNotRegex(text, r"[?？\r\n]")

    def test_distinct_claims_and_term_coverage(self):
        for row in self.rows:
            with self.subTest(code=row["code"]):
                terms = {key: list(map(normalize, row[field])) for key, field in CLAIMS.items()}
                for group in (CLAIMS, CLAIMS.values()):
                    values = [normalize(item) for key in group for item in row[key]]
                    self.assertEqual(len(values), len(set(values)))
                for claim in CLAIMS:
                    for phrase in row[claim]:
                        matches = {key for key, words in terms.items()
                                   if any(word in normalize(phrase) for word in words)}
                        self.assertEqual(matches, {claim}, phrase)
                    for word in terms[claim]:
                        for other in CLAIMS.keys() - {claim}:
                            for rival in terms[other]:
                                self.assertNotIn(word, rival)


if __name__ == "__main__":
    unittest.main()
