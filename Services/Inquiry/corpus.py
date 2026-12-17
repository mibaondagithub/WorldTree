"""Read edition 2 retrieval rows and check a cached index without inference."""

import hashlib
import json
import math
import re
from collections.abc import Sequence
from pathlib import Path

# Canopy.Bounds fixes the field order used by saved leaf numbers.
_CODES = tuple(f"{group}.{field}"
               for group, size in enumerate((7, 11, 5, 5, 9, 5), 1)
               for field in range(1, size + 1))
_HEIGHTS = 8
_COUNT = len(_CODES) * _HEIGHTS
_TEXT = ("title", "idea", "example", "link")
_PREPROCESSING = 2


def _text(value):
    return isinstance(value, str) and bool(value.strip())


def _array(value, size):
    return (isinstance(value, Sequence)
            and not isinstance(value, (str, bytes, bytearray))
            and len(value) == size)


def _rows(raw: bytes) -> list[dict]:
    book = json.loads(raw.decode("utf-8"))
    if (not isinstance(book, dict) or type(book.get("edition")) is not int
            or book["edition"] != 2 or not _array(book.get("fields"), len(_CODES))):
        raise ValueError("Expected edition 2 with 42 fields")
    if "heights" in book and not _array(book["heights"], _HEIGHTS):
        raise ValueError("Expected eight heights")

    rows = []
    for code, field in zip(_CODES, book["fields"]):
        if (not isinstance(field, dict) or field.get("code") != code
                or not _array(field.get("lessons"), _HEIGHTS)):
            raise ValueError(f"Expected field {code} with eight lessons")
        for h, lesson in enumerate(field["lessons"]):
            ref = f"{code}/{h}"
            if not isinstance(lesson, dict) or not all(_text(lesson.get(k)) for k in _TEXT):
                raise ValueError(f"Invalid retrieval text at {ref}")
            rows.append({"n": len(rows), "ref": ref, **{k: lesson[k] for k in _TEXT}})
    return rows


def load_corpus(path: str | Path) -> list[dict]:
    """Return 336 rows in Canopy order or raise ValueError for invalid content.

    n is the zero-based leaf number and ref is the exact string code/height.
    Only title, idea, example and link are copied, preserving their original text.
    """
    return _rows(Path(path).read_bytes())


def _check_metadata(model, revision, dim):
    if not _text(model) or not _text(revision) or type(dim) is not int or dim <= 0:
        raise ValueError("Expected model and revision strings and a positive integer dimension")


def manifest(path: str | Path, model: str, revision: str, dim: int) -> dict:
    """Bind a validated book's raw SHA-256 to the model and preprocessing version."""
    _check_metadata(model, revision, dim)
    raw = Path(path).read_bytes()
    return {"sha256": hashlib.sha256(raw).hexdigest(), "edition": 2,
            "model": model, "revision": revision, "dimension": dim,
            "count": len(_rows(raw)), "preprocessing": _PREPROCESSING}


def validate_index(rows, vectors, actual, expected) -> None:
    """Check cached metadata against a fresh manifest and rows against leaf order.

    Supply load_corpus rows and a parallel sequence of numeric sequences. Each
    L2 norm must be within 1e-5 of one. Raise ValueError on invalid input.
    """
    if not isinstance(expected, dict) or not isinstance(actual, dict):
        raise ValueError("Missing index manifest")
    dim = expected.get("dimension")
    _check_metadata(expected.get("model"), expected.get("revision"), dim)
    fixed = {"edition": 2, "count": _COUNT, "preprocessing": _PREPROCESSING}
    if (expected.keys() != fixed.keys() | {"sha256", "model", "revision", "dimension"}
            or any(type(expected[k]) is not int or expected[k] != v for k, v in fixed.items())
            or not isinstance(expected["sha256"], str)
            or not re.fullmatch("[0-9a-f]{64}", expected["sha256"])
            or actual != expected
            or any(type(actual[k]) is not type(v) for k, v in expected.items())):
        raise ValueError("Invalid or mismatched index manifest")
    if not _array(rows, _COUNT) or not _array(vectors, _COUNT):
        raise ValueError("Expected 336 rows and vectors")
    for n, (row, vector) in enumerate(zip(rows, vectors)):
        f, h = divmod(n, _HEIGHTS)
        if (not isinstance(row, dict) or row.keys() != {"n", "ref", *_TEXT}
                or type(row["n"]) is not int or row["n"] != n
                or row["ref"] != f"{_CODES[f]}/{h}"
                or not all(_text(row[k]) for k in _TEXT)):
            raise ValueError(f"Invalid or out-of-order row {n}")
        if not _array(vector, dim) or any(type(x) not in (int, float) for x in vector):
            raise ValueError(f"Invalid vector shape or component at {n}")
        try:
            norm = math.hypot(*vector)
        except OverflowError as exc:
            raise ValueError(f"Vector overflow at {n}") from exc
        if not math.isclose(norm, 1.0, abs_tol=1e-5):
            raise ValueError(f"Expected a finite unit vector at {n}")
