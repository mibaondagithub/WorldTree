"""Power recovery checks use isolated fixtures, no apps, learner data or signing."""
import hashlib
import json
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch
import zipfile

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "Tools"))
import roundtrip_source as recovery


class RecheckRecovery(unittest.TestCase):
    def setUp(self):
        tmp = TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        root = Path(tmp.name).resolve()
        self.build, self.job, self.copy = root / "release", root / "job", root / "copy"
        self.game = self.job / "game"
        for p in (self.build, self.game, self.copy):
            p.mkdir(parents=True)
        self.archive = self.build / "WorldTree-Unity-source.zip"
        with zipfile.ZipFile(self.archive, "x") as z:
            z.writestr("WorldTree/OPEN-ME.md", "Synthetic archive")
        self.digest = hashlib.sha256(self.archive.read_bytes()).hexdigest()
        self.play = {"captures": 1, "checked": 3}
        self.resources = dict(book="fake", bookBytes=4, introStrings=2, storyStrings=2, clips=3)
        self.meta = dict(revision="fixed", sourceSHA256=self.digest, tracked=1,
                         game=self.play, embedded=self.resources)
        (self.job / "status.txt").write_text("")
        (self.job / "driver.log").write_text("WT built StandaloneOSX synthetic")
        (self.game / "network.sb").write_text(
            f"(deny network*) {recovery.ROOT} /Assets /Library /Packages /ProjectSettings /.git")
        for name in ("play.log", "shot.png"):
            for folder in (self.game, self.copy):
                (folder / name).write_bytes(b"fixture " + name.encode())

    def verify(self):
        (self.copy / "summary.json").write_text(json.dumps(self.meta))
        with patch.object(recovery, "check", return_value=self.play), \
             patch.object(recovery, "inspect", return_value=self.resources), \
             patch.object(recovery.subprocess, "run", side_effect=AssertionError("Unexpected child process")), \
             patch("builtins.print"):
            recovery.validate_saved(self.build, "fixed", "0.2", self.copy, self.job)

    def test_valid_saved_run_does_not_rebuild(self):
        self.verify()

    def test_truncated_zip_rejected_before_unpacking(self):
        self.archive.write_bytes(self.archive.read_bytes()[:-5])
        with self.assertRaisesRegex(ValueError, "Different source ZIP"):
            self.verify()

    def test_mixed_revision_or_payload(self):
        original = dict(self.meta)
        for key, value, reason in (
            ("revision", "earlier", "Wrong restored build"),
            ("tracked", 10, "Different ZIP contents"),
            ("game", {"captures": 2}, "Different gameplay trace"),
            ("embedded", dict(self.resources, clips=0), "Restored content differs clips"),
        ):
            with self.subTest(key=key):
                self.meta = dict(original, **{key: value})
                with self.assertRaisesRegex(ValueError, reason):
                    self.verify()

    def test_missing_isolation(self):
        (self.game / "network.sb").write_text("no policy")
        with self.assertRaisesRegex(ValueError, "Unisolated test"):
            self.verify()

    def test_replaced_capture(self):
        (self.copy / "shot.png").write_bytes(b"different")
        with self.assertRaisesRegex(ValueError, "Different capture"):
            self.verify()

    def test_import_changed_sources(self):
        (self.job / "status.txt").write_text(" M Assets/Test.cs")
        with self.assertRaisesRegex(ValueError, "Import changed"):
            self.verify()
