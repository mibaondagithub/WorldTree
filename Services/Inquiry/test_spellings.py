import unittest

if __package__:
    from .spellings import READING
else:
    from spellings import READING


class SpellingTests(unittest.TestCase):
    def test_introductory_lessons_only(self):
        expected = {
            f"{group}.{field}/0"
            for group, count in enumerate((7, 11, 5, 5, 9, 5), start=1)
            for field in range(1, count + 1)
        }
        self.assertEqual(set(READING), expected)
        self.assertEqual(len(set(READING.values())), len(expected))

    def test_single_compact_sentence(self):
        for key, sentence in READING.items():
            with self.subTest(key=key):
                self.assertTrue(10 <= len(sentence) <= 64)
                self.assertRegex(sentence, r"\A[^。?？\s]+。\Z")
                self.assertRegex(sentence, r"[一-鿿]")
                self.assertNotRegex(sentence, r"章|[0-9０-９][.．/／]")

    def test_distinct_meanings_of_hashi(self):
        for term in ("橋の脚", "川", "板", "両端", "下から支える"):
            self.assertIn(term, READING["2.1/0"])
