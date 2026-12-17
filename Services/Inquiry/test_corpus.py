"""Run with python3 -B -m unittest discover -s Services/Inquiry -p test_corpus.py."""

import hashlib
import json
import unittest
from array import array
from pathlib import Path
from unittest.mock import patch

if __package__:
    from .corpus import load_corpus, manifest, validate_index
else:
    from corpus import load_corpus, manifest, validate_index

BOOK = Path(__file__).resolve().parents[2] / "Assets/Resources/Canopy.json"


class CorpusTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.raw = BOOK.read_bytes()
        cls.rows = load_corpus(BOOK)
        cls.meta = manifest(BOOK, "test", "r1", 2)
        cls.vectors = [[0.6, 0.8] for _ in cls.rows]

    def test_projection_and_order(self):
        fields = json.loads(self.raw)["fields"]
        self.assertEqual(len(self.rows), 336)
        for n, row in enumerate(self.rows):
            f, h = divmod(n, 8)
            lesson = fields[f]["lessons"][h]
            self.assertEqual(list(row), ["n", "ref", "title", "idea", "example", "link"])
            self.assertEqual(row["n"], n)
            self.assertEqual(row["ref"], f"{fields[f]['code']}/{h}")
            for key in ("title", "idea", "example", "link"):
                self.assertEqual(row[key], lesson[key])
        self.assertEqual(self.rows[56]["ref"], "2.1/0")
        self.assertEqual(self.rows[128]["ref"], "2.10/0")

    def test_invalid_book(self):
        for path, value in [
            (("edition",), 2.0), (("edition",), 1), (("fields",), []),
            (("heights",), []), (("fields", 0), None),
            (("fields", 7, "code"), 2.1), (("fields", 16, "code"), "2.1"),
            (("fields", 0, "lessons"), []), (("fields", 0, "lessons", 0), None),
            (("fields", 0, "lessons", 0, "title"), "  "),
            (("fields", 0, "lessons", 0, "idea"), 1),
        ]:
            book = json.loads(self.raw)
            target = book
            for key in path[:-1]:
                target = target[key]
            target[path[-1]] = value
            with self.subTest(path=path), patch.object(Path, "read_bytes", return_value=json.dumps(book).encode()):
                with self.assertRaises(ValueError):
                    load_corpus(BOOK)
                with self.assertRaises(ValueError):
                    manifest(BOOK, "test", "r1", 2)

    def test_manifest(self):
        self.assertEqual(self.meta, dict(sha256=hashlib.sha256(self.raw).hexdigest(),
                                        edition=2, model="test", revision="r1",
                                        dimension=2, count=336, preprocessing=2))
        with patch.object(Path, "read_bytes", return_value=self.raw + b" "):
            self.assertNotEqual(self.meta["sha256"], manifest(BOOK, "test", "r1", 2)["sha256"])
        for args in [("", "r1", 2), ("test", None, 2), ("test", "r1", True), ("test", "r1", 0)]:
            with self.assertRaises(ValueError):
                manifest(BOOK, *args)

    def test_index(self):
        validate_index(self.rows, self.vectors, self.meta.copy(), self.meta)
        validate_index(self.rows, [array("f", v) for v in self.vectors], self.meta, self.meta)

    def test_metadata_mismatch(self):
        for key, value in dict(sha256="0"*64, edition=2.0, model="other", revision="r2",
                               dimension=3, count=335, preprocessing=True, extra=1).items():
            with self.subTest(key=key), self.assertRaises(ValueError):
                validate_index(self.rows, self.vectors, self.meta | {key: value}, self.meta)
        with self.assertRaises(ValueError):
            validate_index(self.rows, self.vectors, {}, {})

    def test_bad_rows(self):
        for change in ({"n": False}, {"n": 1}, {"ref": "1.1/1"}, {"quiz": []}, {"link": ""}):
            with self.subTest(change=change), self.assertRaises(ValueError):
                validate_index([self.rows[0] | change, *self.rows[1:]], self.vectors, self.meta, self.meta)
        swapped = self.rows.copy()
        for i, j in ((56, 128), (128, 56)):
            swapped[i] = self.rows[j] | {"n": i}
        for rows in (swapped, self.rows[:-1], self.rows[::-1]):
            with self.assertRaises(ValueError):
                validate_index(rows, self.vectors, self.meta, self.meta)

    def test_bad_vectors(self):
        for vector in (None, "10", [1], [1, 0, 0], [True, 0], ["1", 0], [0, 0],
                       [float("nan"), 0], [0, float("inf")], [1, 1], [10**500, 0]):
            with self.subTest(vector=vector), self.assertRaises(ValueError):
                validate_index(self.rows, [vector, *self.vectors[1:]], self.meta, self.meta)
        with self.assertRaises(ValueError):
            validate_index(self.rows, self.vectors[:-1], self.meta, self.meta)


if __name__ == "__main__":
    unittest.main()
