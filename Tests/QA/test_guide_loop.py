import sys
import unittest
from pathlib import Path
from tempfile import TemporaryDirectory
sys.path.insert(0,str(Path(__file__).resolve().parent))
from guide_loop import byte_range, resolve, BOOK


class LocalPreview(unittest.TestCase):
    def test_guide_only(self):
        with TemporaryDirectory() as tmp:
            root=Path(tmp).resolve()
            page=root/"index.html"
            movie=root/"Journey.mp4"
            movie.touch()
            self.assertEqual(resolve(page,movie.name),movie)
            self.assertIsNone(resolve(root/BOOK,movie.name))
            for name in ("WorldTree-0.2-Touch.html","TutorAfterRestart.mp4"):
                item=root/name
                item.touch()
                self.assertEqual(resolve(page,name),item)
                self.assertIsNone(resolve(root/BOOK,name))
                self.assertIsNone(resolve(page,"../"+name))
            for path in ("","../index.html","%2E%2e/Journey.mp4","player.log","film/play.log","Music/../Journey.mp4"):
                self.assertIsNone(resolve(page,path))
            (root/"Music").mkdir()
            (root/"Music"/"Score.wav").symlink_to(movie)
            self.assertIsNone(resolve(page,"Music/Score.wav"))

    def test_seeking(self):
        self.assertEqual(byte_range(None,130),(0,129))
        self.assertEqual(byte_range("bytes=-82",130),(48,129))
        self.assertEqual(byte_range("bytes=30-",130),(30,129))
        self.assertEqual(byte_range("bytes=13-22",130),(13,22))
        self.assertEqual(byte_range("bytes=12-140",130),(12,129))
        for spec in ("bytes=-0","bytes=130-","bytes=40-30","items=1-2","bytes=3-7,9-12","bytes=-"):
            with self.assertRaises(ValueError):
                byte_range(spec,130)
