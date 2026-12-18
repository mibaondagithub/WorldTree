"""Offline checks for the six FT6 semantic anchor sets."""

import json
from pathlib import Path
import unittest
from unicodedata import normalize


CLAIMS = {"a": "termsA", "b": "termsB", "falsehood": "termsFalse"}
CODES = ("1.6", "2.6", "3.1", "4.4", "5.6", "6.4")


class Lexicon6Tests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        path = Path(__file__).with_name("lexicon6.json")
        cls.rows = json.loads(path.read_text(encoding="utf-8"))

    def test_codes_and_shape(self):
        self.assertIsInstance(self.rows, list)
        self.assertCountEqual([row["code"] for row in self.rows], CODES)
        for row in self.rows:
            with self.subTest(code=row["code"]):
                self.assertEqual(set(row), {"code", "reading", *CLAIMS, *CLAIMS.values()})
                self.check_japanese(row["reading"], 75)
                for field in (*CLAIMS, *CLAIMS.values()):
                    values = row[field]
                    self.assertIsInstance(values, list)
                    low, high = (3, 5) if field in CLAIMS else (4, 10)
                    self.assertIn(len(values), range(low, high + 1))
                    for value in values:
                        self.check_japanese(value, 44)
                        if field not in CLAIMS:
                            self.assertTrue(value.isalnum(), value)

    def check_japanese(self, value, limit):
        self.assertIsInstance(value, str)
        self.assertEqual(value, value.strip())
        self.assertLessEqual(len(value), limit)
        self.assertRegex(value, r"[ぁ-んァ-ヶ一-龯]")
        self.assertNotRegex(value, r"[?？\r\n]")

    def test_distinct_entries(self):
        readings = {normalize("NFKC", row["reading"]) for row in self.rows}
        self.assertEqual(len(readings), len(CODES))
        for fields in (CLAIMS, CLAIMS.values()):
            seen = set()
            for row in self.rows:
                for field in fields:
                    for text in row[field]:
                        key = normalize("NFKC", text)
                        self.assertNotIn(key, seen)
                        seen.add(key)

    def test_claim_coverage_and_separation(self):
        for row in self.rows:
            terms = {claim: [normalize("NFKC", term) for term in row[field]]
                     for claim, field in CLAIMS.items()}
            for claim in CLAIMS:
                for phrase in row[claim]:
                    with self.subTest(code=row["code"], claim=claim, phrase=phrase):
                        text = normalize("NFKC", phrase)
                        hits = {label for label, words in terms.items()
                                if any(word in text for word in words)}
                        self.assertEqual(hits, {claim})


if __name__ == "__main__":
    unittest.main()
