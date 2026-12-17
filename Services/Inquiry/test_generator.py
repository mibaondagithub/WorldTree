"""Decoder boundary regression. No model or personal text is needed."""
import unittest
from generator import complete_text

class TokenBoundary(unittest.TestCase):
    def test_partial_utf8_at_limit(self):
        for char in ("鈴","学","𠮷"):
            raw=("問い"+char).encode()
            self.assertEqual(complete_text(raw),"問い"+char)
            for cut in range(1,len(char.encode())):
                self.assertEqual(complete_text(raw[:-cut]),"問い")
    def test_invalid_interior_rejected(self):
        with self.assertRaises(UnicodeDecodeError):
            complete_text(b"ABC\xe7\x94x")
