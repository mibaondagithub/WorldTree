"""Small in-memory negative controls for the player-content check."""
import struct
import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "Tools"))
import payload_check as p


def text_record(body):
    return p.name_record("Canopy") + struct.pack("<I", len(body)) + body


def sound_record(name, offset=0, seconds=2):
    settings = struct.pack("<IIIIf", 0, 2, 44100, 16, seconds).ljust(32, b"\0")
    return (p.name_record(name) + settings + p.name_record("resources.resource")
            + struct.pack("<QQ", offset, 160))


def tone(byte=0):
    return b"FSB5" + bytes([byte]) * 156


class TestPackagedContent(unittest.TestCase):
    def test_ambiguous_name(self):
        body = "春の山道".encode()
        assets = sound_record("Canopy") + text_record(body)
        self.assertEqual(p.find_book(assets, body), len(assets) - len(body))
        self.assertEqual(len(p.check_audio(assets, tone(), {"Canopy": 2})), 1)

    def test_wrong_text_asset(self):
        sample = text_record(b"abc")
        for assets in [sample * 2, text_record(b"abd"), sample[:-1], sound_record("Canopy")]:
            with self.subTest(case=len(assets)), self.assertRaises(ValueError):
                p.find_book(assets, b"abc")

    def test_missing_text_and_wrong_encoding(self):
        for codec in ("utf-8", "utf-16le"):
            payload = "始まり　終わり".encode(codec)
            p.check_strings(payload, ["始まり", "終わり"], codec)
            with self.assertRaises(ValueError):
                p.check_strings(payload, ["始まり", "つづく"], codec)
            with self.assertRaises(ValueError):
                p.check_strings(payload, ["始まり"], "utf-16le" if codec == "utf-8" else "utf-8")

    def test_unique_non_overlapping_clips(self):
        sounds = {"Bell": 2, "Chime": 2}
        record = sound_record("Bell") + sound_record("Chime", 160)
        sample = tone(1) + tone(2)
        self.assertEqual(len(p.check_audio(record, sample, sounds)), 2)
        for assets, binary in [
                (record, sample[1:]), (record, sample[:160]),
                (record, tone(1) + tone(1)), (record, sample + b"\0"),
                (record + sound_record("Bell"), sample),
                (sound_record("Bell") + sound_record("Chime", 160, 3), sample),
                (sound_record("Bell") + sound_record("Chime"), sample),
                (sound_record("Bell") + sound_record("Chime", 164), sample[:160] + b"    " + sample[160:])]:
            with self.subTest(length=len(binary)), self.assertRaises(ValueError):
                p.check_audio(assets, binary, sounds)


if __name__ == "__main__":
    unittest.main()
