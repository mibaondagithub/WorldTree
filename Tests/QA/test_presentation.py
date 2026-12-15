"""Offline checks on synthetic media and timestamps. No games or devices are used."""
import contextlib
import csv
import io
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch
from zipfile import ZipFile

from Tools import cadence, evidence


class Presentation(unittest.TestCase):
    def setUp(self):
        temp=TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root=Path(temp.name).resolve()
        self.e=self.root/"Evidence"
        self.e.mkdir()
        self.out=self.e/"test.html"
        self.zip=self.root/"test-presentation.zip"
        self.payload={"tablet":["Tablet/frame.png"],"cards":[{"images":["film/answer.png"]}]}
        for name in ("test.html","Badge.png","Tutor.mp4","Journey.mp4","film/00-title.png",
                     "Tablet/frame.png","film/answer.png","Tablet/raw.log","secret.env"):
            file=self.e/name
            file.parent.mkdir(exist_ok=True)
            file.write_bytes(name.encode("ascii"))

    def pack(self,verify=False):
        with contextlib.redirect_stdout(io.StringIO()):
            evidence.album(self.e,self.out,self.payload,verify)

    def test_allowlist_and_same_size_substitution(self):
        self.pack()
        self.pack(True)
        with ZipFile(self.zip) as z:
            self.assertEqual(set(z.namelist()),{"Beta/index.html","Beta/Badge.png","Beta/Tutor.mp4",
                "Beta/Journey.mp4","Beta/film/00-title.png","Beta/Tablet/frame.png","Beta/film/answer.png"})
        with self.assertRaises(FileExistsError):
            self.pack()
        self.out.write_bytes(b"fake.html")
        with self.assertRaisesRegex(ValueError,"changed"):
            self.pack(True)

    def test_no_extra_file(self):
        self.pack()
        with ZipFile(self.zip,"a") as z:
            z.writestr("Beta/extra.bin",b"private")
        with self.assertRaisesRegex(ValueError,"entries"):
            self.pack(True)

    def test_rejects_symlink_traversal_and_logs(self):
        (self.e/"link.png").symlink_to(self.e/"secret.env")
        for name in ("link.png","../escape.png","/tmp/shot.png","Tablet/raw.log","film//answer.png"):
            with self.subTest(name=name):
                self.payload["tablet"]=[name]
                with self.assertRaises(ValueError):
                    self.pack()
                self.assertFalse(self.zip.exists())

    def test_fallback_has_its_own_caption(self):
        (self.e/"interrupt").mkdir()
        (self.e/"interrupt/play.log").write_text("request=ask-4 mode=live source=time.seconds ms=455")
        shots=evidence.tutor_images(self.e,987)
        self.assertEqual(len(shots),5)
        self.assertIn("시험 시계",shots[-2][1])
        (self.e/"live-timeout").mkdir()
        history=self.e/"live-timeout/play.log"
        history.write_text("request=ask-1 mode=saved source=time.seconds ms=15010\nWT finish FAIL\n")
        shots=evidence.tutor_images(self.e,987)
        self.assertEqual(len(shots),6)
        self.assertIn("15,010",shots[3][1])
        self.assertIn("実際の時間切れ",shots[3][2])
        self.assertIn("455",shots[-1][1])
        history.write_text("request=ask-1 mode=saved source=time.seconds ms=50\nWT finish FAIL\n")
        with self.assertRaisesRegex(ValueError,"earlier"):
            evidence.tutor_images(self.e,987)

    def test_graph_drops_unfinished_second_and_detects_empty_one(self):
        with (self.e/"frames.csv").open("w",newline="") as f:
            w=csv.writer(f)
            w.writerow(("seconds","ms","page"))
            for s in range(601):
                if s!=8:
                    w.writerow((s+.03,1020 if s==9 else 20,"Field"))
        expected=dict(lowestCompleteSecondFPS=0,count=599,maxMs=1020,
                      fpsMean=.998,over100ms=1,p99Ms=20)
        r=evidence.per_second(self.e,expected)
        self.assertEqual(len(r["count"]),600)
        self.assertEqual(r["count"][8:10],[0,1])
        self.assertEqual(r["ms"][9],1020)
        self.assertEqual(r["page"][8],"")
        self.assertEqual(r["cross"].get(8),1020)
        with self.assertRaisesRegex(ValueError,"mismatch"):
            evidence.per_second(self.e,dict(expected,count=600))

    def test_independent_timer_overlap_and_missing_record(self):
        (self.e/"metrics.json").write_text("{}")
        (self.e/"frames.csv").write_text(
            "seconds,ms,page\n1,150,Title\n13,200,Field\n23,100,Notes\n602,200,Field\n")
        with (self.e/"timer.csv").open("w",newline="") as f:
            w=csv.writer(f)
            w.writerow(("seconds","wakeMs"))
            for i in range(12002):
                if i!=19:
                    w.writerow((i*.05,100 if i==20 else 50))
        with patch.object(cadence,"analyze",return_value={}):
            result=cadence.compare(self.e)
            self.assertEqual(result["withWakeOver80ms"],1)
            self.assertEqual([ev["screen"] for ev in result["events"]],["Title","Field"])
            with (self.e/"timer.csv").open("a") as f:
                f.write("600.25,50\n")
            with self.assertRaisesRegex(ValueError,"timer ordering"):
                cadence.compare(self.e)


if __name__=="__main__":
    unittest.main()
