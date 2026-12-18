"""Offline checks for the six FT2 tutor entries."""

import json
from pathlib import Path
import unittest
import unicodedata


CODES = {"1.1", "2.1", "2.8", "3.4", "5.1", "5.8"}
CLAIMS = {"a": "termsA", "b": "termsB", "falsehood": "termsFalse"}


def normalize(text):
    return unicodedata.normalize("NFKC", text).strip(" 。、")


class Lexicon2Test(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        path = Path(__file__).with_name("lexicon2.json")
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
                    if key in CLAIMS:
                        self.assertIn(len(values), range(3, 6))
                        for phrase in values:
                            self.check_text(phrase, 44)
                    else:
                        self.assertIn(len(values), range(4, 11))
                        for term in values:
                            self.assertIsInstance(term, str)
                            self.assertGreaterEqual(len(term), 2)
                            self.assertRegex(term, r"^[ぁ-んァ-ヶー一-龯々0-9]+$")

    def check_text(self, text, limit):
        self.assertIsInstance(text, str)
        self.assertEqual(text, text.strip())
        self.assertLessEqual(len(text), limit)
        self.assertRegex(text, r"[ぁ-んァ-ヶ一-龯]")
        self.assertNotRegex(text, r"[?？\r\n]")

    def test_distinct_entries(self):
        for keys in (("reading",), tuple(CLAIMS), tuple(CLAIMS.values())):
            values = [
                normalize(value)
                for row in self.rows
                for key in keys
                for value in ([row[key]] if key == "reading" else row[key])
            ]
            self.assertEqual(len(values), len(set(values)), keys)

    def test_each_phrase_matches_only_its_claim(self):
        for row in self.rows:
            for claim in CLAIMS:
                for phrase in row[claim]:
                    with self.subTest(code=row["code"], claim=claim, phrase=phrase):
                        matches = {
                            label for label, key in CLAIMS.items()
                            if any(normalize(term) in normalize(phrase) for term in row[key])
                        }
                        self.assertEqual(matches, {claim})


if __name__ == "__main__":
    unittest.main()
