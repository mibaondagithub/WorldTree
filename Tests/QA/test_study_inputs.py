"""Rebuilding a study index should only require its own revision's modules."""
import importlib.util
from pathlib import Path
import unittest
from unittest.mock import patch


ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location("worldtree_source",ROOT/"Tools/source-snapshot.py")
source=importlib.util.module_from_spec(spec)
spec.loader.exec_module(source)


class StudyInputs(unittest.TestCase):
    def test_older_archives_keep_their_exact_manifest(self):
        with patch.object(source,"git",return_value=b""):
            self.assertEqual(source.source_paths("old"),source.PATHS)
        with patch.object(source,"git",side_effect=[b"Tools/bilingual_book.py",b"",b""]):
            self.assertEqual(source.source_paths("game"),source.PATHS+source.STUDY)

    def test_later_readings_need_the_companion_sources(self):
        album=(ROOT/"Tools/atlas_album.py").read_bytes()
        with patch.object(source,"git",side_effect=[b"Tools/bilingual_book.py",album,b""]):
            chosen=source.source_paths("with-companion")
        for path in ("Tools/player_guide.py","Tools/letter_tours.js","Tools/letter_tours.py","Tools/council.html",
                     "Tools/touch_guide.py","Tools/touch.html","Tools/study_page.py",
                     "docs/beta/touch_02.txt","Tests/Tablet/evidence.py"):
            self.assertIn(path,chosen)
            self.assertTrue((ROOT/path).is_file())
        self.assertNotIn("Tools/payload_check.py",chosen)
        self.assertEqual(len(chosen),len(set(chosen)))

    def test_packaged_checker_is_bundled_from_its_first_import(self):
        album=(ROOT/"Tools/atlas_album.py").read_bytes()
        proof=(ROOT/"Tools/atlas_proof.py").read_bytes()
        with patch.object(source,"git",side_effect=[b"Tools/bilingual_book.py",album,proof]) as call:
            chosen=source.source_paths("with-packed")
        call.assert_called_with("show","with-packed:Tools/atlas_proof.py")
        self.assertEqual(chosen.count("Tools/payload_check.py"),1)
        self.assertTrue((ROOT/"Tools/payload_check.py").is_file())
