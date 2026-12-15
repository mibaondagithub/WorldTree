"""Inspect the offline learning content in the actual Unity 6000.7 players.

These checks target this build's uncompressed TextAsset, AudioClips and
assembly string literals. Presence does not establish reachability or learning.
"""
import hashlib
import json
import re
import struct
import sys
import wave
from pathlib import Path

from atlas_album import TRACKS, valley_quizzes
from atlas_proof import ROOT, need, verify_build
from letter_tours import read_letters

PRODUCTS = {
    "mac": "Mac/WorldTree.app/Contents/Resources/Data",
    "iosExport": "iOS/Data",
    "ios": "Derived/Build/Products/Release-iphoneos/ProductName.app/Data",
    "simExport": "Simulator/Data",
    "sim": "SimDerived/Build/Products/Release-iphonesimulator/ProductName.app/Data",
}


def sha(data):
    return hashlib.sha256(data).hexdigest()


def name_record(text):
    data = text.encode()
    return struct.pack("<I", len(data)) + data + bytes(-len(data) % 4)


def find_book(assets, book):
    # A music clip also has this name. Look for exactly one matching data length.
    prefix = name_record("Canopy") + struct.pack("<I", len(book))
    offset = assets.find(prefix)
    need(offset >= 0 and assets.find(prefix, offset + 1) == -1, "Canopy length or duplicate")
    start = offset + len(prefix)
    need(assets[start:start + len(book)] == book, "Embedded textbook differs")
    return start


def check_audio(assets, raw, durations):
    spans = []
    clips = {}
    ref = name_record("resources.resource")
    for name, seconds in durations.items():
        headers = [match.end() for match in re.finditer(re.escape(name_record(name)), assets)
                   if assets.startswith(ref, match.end() + 32)]
        need(len(headers) == 1, "Audio reference " + name)
        pos = headers[0]
        need(pos + 72 <= len(assets), "Truncated clip " + name)
        channels, rate, bits, duration = struct.unpack_from("<IIIf", assets, pos + 4)
        need((channels, rate, bits) == (2, 44100, 16) and abs(seconds - duration) < .001,
             "Format or duration " + name)
        offset, size = struct.unpack_from("<QQ", assets, pos + 56)
        need(size > 128 and offset + size <= len(raw) and raw.startswith(b"FSB5", offset),
             "Bad audio range " + name)
        spans.append((offset, offset + size))
        clips[name] = sha(raw[offset:offset + size])
    cursor = 0
    for start, end in sorted(spans):
        need(cursor == start, "Missing or overlapping audio")
        cursor = end
    need(cursor == len(raw) and len(set(clips.values())) == len(durations),
         "Incomplete or repeated audio")
    return clips


def references(root):
    book = (root / "Assets/Resources/Canopy.json").read_bytes()
    data = json.loads(book)
    chapters = [lesson for field in data["fields"] for lesson in field["lessons"]]
    need(len(data["fields"]) == 42 and len(chapters) == 336 and
         all(len(lesson["quiz"]) == 3 for lesson in chapters), "Textbook shape")
    valley = valley_quizzes((root / "Assets/Battle/Trials.cs").read_text(), data)
    cases = [case for unit in valley for case in unit["quiz"]]
    prompts = [value for q in cases for value in
               [q["id"], q["prompt"], q["hint"], q["answer"], *q["choices"]]]
    tales = read_letters((root / "Assets/Canopy/Tale.cs").read_text())
    dialogue = [pair[1] for story in tales for pair in [story["title"], *story["lines"]]]
    need(len(cases) == 12 and len(prompts) == 94 and len(dialogue) == 49, "Story size")
    lengths = {}
    for wav in sorted((root / "Assets/Resources/Music").glob("*.wav")):
        with wave.open(str(wav), "rb") as w:
            lengths[wav.stem] = w.getnframes() / w.getframerate()
    need(set(lengths) == set(TRACKS) | {"Click", "Loss", "Molt", "Step", "Warp", "Win"},
         "Soundtrack inventory")
    return book, prompts, dialogue, lengths


def check_strings(binary, strings, codec):
    for number, item in enumerate(strings):
        need(item and item.encode(codec) in binary, "Missing string at index " + str(number))


def inspect(d, root=ROOT, targets=tuple(PRODUCTS)):
    book, prompts, dialogue, lengths = references(root)
    records, baseline, tested = {}, None, set()
    for platform in targets:
        folder = d / PRODUCTS[platform]
        managed = platform == "mac"
        metadata = ("Managed/Assembly-CSharp.dll" if managed
                    else "Managed/Metadata/global-metadata.dat")
        files = [folder / item for item in ("resources.assets", "resources.resource", metadata)]
        need(all(f.is_file() and f.resolve() == f for f in files), "Unexpected files for " + platform)
        assets, sound, code = (file.read_bytes() for file in files)
        start = find_book(assets, book)
        clips = check_audio(assets, sound, lengths)
        if baseline is None:
            baseline = clips
        need(clips == baseline, "Audio clips differ by platform")
        codec = "utf-16le" if managed else "utf-8"
        digest = sha(code)
        if (digest, codec) not in tested:
            check_strings(code, prompts + dialogue, codec)
            tested.add((digest, codec))
        records[platform] = dict(bookOffset=start, resources=sha(assets), sound=sha(sound),
                                 literals=digest)
    for product in ("ios", "sim"):
        if product in records:
            need(records[product] == records[product + "Export"], product + " copy mismatch")
    return dict(products=records, book=sha(book), bookBytes=len(book), introStrings=len(prompts),
                storyStrings=len(dialogue), clips=baseline)


if __name__ == "__main__":
    build, _, _ = verify_build(sys.argv[1])
    report = inspect(build)
    print("Checked", ", ".join(report["products"]))
    print("Book", report["book"], report["bookBytes"], "bytes")
    print(report["introStrings"], "prologue strings,", report["storyStrings"],
          "story strings,", len(report["clips"]), "audio clips")
