"""Offline checks for the six FT7 Japanese retrieval and explanation entries."""

import json
from pathlib import Path
import unittest


CODES = {"1.7", "2.7", "3.3", "4.5", "5.7", "6.5"}
CLAIMS = {"a": "termsA", "b": "termsB", "falsehood": "termsFalse"}


class Lexicon7Test(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        path = Path(__file__).with_name("lexicon7.json")
        cls.rows = json.loads(path.read_text(encoding="utf-8"))

    def test_codes_and_fields(self):
        self.assertIsInstance(self.rows, list)
        self.assertCountEqual([row["code"] for row in self.rows], CODES)
        for row in self.rows:
            self.assertEqual(set(row), {"code", "reading", *CLAIMS, *CLAIMS.values()})

    def test_japanese_text_and_limits(self):
        for row in self.rows:
            with self.subTest(code=row["code"]):
                reading = row["reading"]
                self.assertIsInstance(reading, str)
                self.assertRegex(reading, r"[ぁ-んァ-ヶ一-龯]")
                self.assertLessEqual(len(reading), 75)
                self.assertNotRegex(reading, r"[?？]")
                for field in (*CLAIMS, *CLAIMS.values()):
                    values = row[field]
                    self.assertIsInstance(values, list)
                    low, high = (3, 5) if field in CLAIMS else (4, 10)
                    self.assertTrue(low <= len(values) <= high, field)
                    for value in values:
                        self.assertIsInstance(value, str)
                        self.assertEqual(value.strip(), value)
                        self.assertRegex(value, r"[ぁ-んァ-ヶ一-龯]")
                        if field in CLAIMS:
                            self.assertLessEqual(len(value), 44)
                        else:
                            self.assertNotRegex(value, r"[.*+?^$|(){}\[\]\\]")

    def test_distinct_claims_and_keyword_coverage(self):
        for row in self.rows:
            phrases = [p for key in CLAIMS for p in row[key]]
            terms = [t for key in CLAIMS.values() for t in row[key]]
            self.assertEqual(len(phrases), len(set(phrases)), row["code"])
            self.assertEqual(len(terms), len(set(terms)), row["code"])
            for claim, field in CLAIMS.items():
                with self.subTest(code=row["code"], claim=claim):
                    for phrase in row[claim]:
                        hits = {key for key, name in CLAIMS.items()
                                if any(term in phrase for term in row[name])}
                        self.assertEqual(hits, {claim}, phrase)
                    for other in CLAIMS.values():
                        if other != field:
                            for term in row[field]:
                                self.assertFalse(any(term in t for t in row[other]), term)


if __name__ == "__main__":
    unittest.main()
