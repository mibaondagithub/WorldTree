"""Offline checks for the six FT4 tutor entries."""

import json
from pathlib import Path
import unittest
import unicodedata


CODES = {"1.4", "2.4", "2.10", "4.2", "5.4", "6.2"}
CLAIMS = {"a": "termsA", "b": "termsB", "falsehood": "termsFalse"}


def normalized(text):
    return "".join(c for c in unicodedata.normalize("NFKC", text) if c.isalnum())


class Lexicon4Test(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        path = Path(__file__).with_name("lexicon4.json")
        cls.rows = json.loads(path.read_text(encoding="utf-8"))

    def test_codes_and_shape(self):
        self.assertIsInstance(self.rows, list)
        self.assertCountEqual([row["code"] for row in self.rows], CODES)
        for row in self.rows:
            with self.subTest(code=row["code"]):
                self.assertEqual(set(row), {"code", "reading", *CLAIMS, *CLAIMS.values()})
                self.check_text(row["reading"], 75)
                for key in (*CLAIMS, *CLAIMS.values()):
                    values = row[key]
                    self.assertIsInstance(values, list)
                    low, high = (3, 5) if key in CLAIMS else (4, 10)
                    self.assertTrue(low <= len(values) <= high, key)
                    for value in values:
                        self.check_text(value, 44)
                        if key in CLAIMS.values():
                            self.assertGreaterEqual(len(normalized(value)), 3)
                            self.assertNotRegex(value, r"[.*+?^$|(){}\[\]\\]")

    def check_text(self, value, limit):
        self.assertIsInstance(value, str)
        self.assertEqual(value, value.strip())
        self.assertLessEqual(len(value), limit)
        self.assertRegex(value, r"[ぁ-んァ-ヶ一-龯]")
        self.assertNotRegex(value, r"[?？\r\n]")

    def test_distinct_claims_and_terms(self):
        for row in self.rows:
            for keys in (CLAIMS, CLAIMS.values()):
                with self.subTest(code=row["code"], keys=list(keys)):
                    texts = [normalized(s) for key in keys for s in row[key]]
                    self.assertEqual(len(texts), len(set(texts)))

    def test_claim_coverage(self):
        for row in self.rows:
            for claim, key in CLAIMS.items():
                with self.subTest(code=row["code"], claim=claim):
                    for phrase in row[claim]:
                        self.assertTrue(any(t in phrase for t in row[key]), phrase)
                    for other, other_key in CLAIMS.items():
                        if other == claim:
                            continue
                        for term in row[key]:
                            for text in row[other] + row[other_key]:
                                self.assertNotIn(normalized(term), normalized(text))


if __name__ == "__main__":
    unittest.main()
