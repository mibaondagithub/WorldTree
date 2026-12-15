"""A regional boundary should time the neighbouring frames, not the initial load."""
from pathlib import Path
import csv
import sys
import tempfile
import unittest

sys.path.insert(0,str(Path(__file__).resolve().parents[2]/"Tools"))
import atlas_proof


class BridgeMeasurements(unittest.TestCase):
    def setUp(self):
        temp=tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.p=Path(temp.name)
        (self.p/"play.log").write_text(
            "10 WT checked all five visible ridges complete\n"
            "12 WT checked all five visible ridges complete\n"
            "13 WT edges prepared=2 late=0 resumed=1 peakMs=6.103\n")
        with (self.p/"frames.csv").open("w",newline="") as f:
            rows=csv.writer(f)
            rows.writerow(("seconds","ms","page","region"))
            rows.writerows([(1,200,"Field","math"),(2,1400,"Field","1.1"),
                            (9.8,89,"Field","1.1"),(9.9,16,"Field","1.2"),
                            (10.2,18,"Field","1.2"),(11.0,811,"Courses","1.2"),
                            (11.6,22,"Field","1.2"),(11.9,17,"Field","1.1"),
                            (12,181,"Field","1.1")])

    def test_peak_covers_either_side_but_excludes_initial_course_load(self):
        report=atlas_proof.bridges(self.p,2)
        self.assertEqual((report["maxMs"],report["medianMs"],report["over100ms"]),(181,135,1))
        self.assertEqual(report["destination"],"1.1")
        self.assertEqual(report["prepared"],2)
        self.assertEqual(report["resumed"],1)

    def test_missing_edges_are_not_silent(self):
        with self.assertRaisesRegex(ValueError,"Missing bridge"):
            atlas_proof.bridges(self.p,3)

    def test_prefetch_proof_required_even_with_valid_timestamps(self):
        (self.p/"play.log").write_text("")
        with self.assertRaisesRegex(ValueError,"Incomplete edge"):
            atlas_proof.bridges(self.p,2)
        baseline=atlas_proof.bridges(self.p,2,require_prefetch=False)
        self.assertNotIn("prepared",baseline)


if __name__=="__main__":
    unittest.main()
