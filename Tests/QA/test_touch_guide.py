"""Validate the signed-off guide inputs without launching Unity or a browser."""
import json
from pathlib import Path
import sys
import tempfile
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "Tools"))
import touch_guide as guide


class TouchInstructions(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.text = guide.SOURCE.read_text()
        cls.routes = guide.parse(cls.text)

    def invalid(self, before, after):
        self.assertIn(before, self.text)
        with self.assertRaises(ValueError):
            guide.parse(self.text.replace(before, after, 1))

    def test_expected_scenes(self):
        self.assertEqual([r["id"] for r in self.routes], ["field", "market", "summit", "sky", "tutor"])
        steps = [s for r in self.routes for s in r["steps"]]
        self.assertEqual(len({s["photo"] for s in steps}), 71)
        self.assertEqual(sum(s["point"] is not None for s in steps), 64)
        self.assertEqual([s["photo"] for s in steps[-3:]],
                         ["resume/08-model-unavailable", "live/18-typed", "live/19-advice"])
        for step in steps:
            self.assertRegex(step["body"][0], "[가-힣]")
            self.assertRegex(step["body"][1], "[ぁ-ん]")

    def test_both_languages_and_routes_required(self):
        self.invalid("谷の散歩へ", "")
        self.invalid("초원과 수로", " 초원과 수로")
        self.invalid("# tutor|", "# field|")
        self.invalid("# field|", "# xyz|")
        self.invalid(self.text.splitlines()[1], "")
        self.invalid("# field|초원과 수로|草原と水路", "")

    def test_endpoints_and_input_order(self):
        self.invalid("live/19-advice|-", "live/19-advice|50,50,20,40")
        self.invalid("journey/01-title", "search/06-title")
        self.invalid("journey/02-saved-only", "journey/07-saved-only")
        self.invalid("live/18-typed", "resume/18-typed")
        self.invalid("26.4,66,29,8.4", "-")

    def test_screen_coordinates(self):
        for bounds in ("1,66,29,8.4", "97,66,29,8.4", "55,10,25,20", "nan,66,29,8.4",
                       "40,40,inf,20", "25,25,20,0", "25,50", "25,26,12,10,20"):
            with self.subTest(mark=bounds):
                self.invalid("26.4,66,29,8.4", bounds)

    def test_sources_whitelist(self):
        for name in ("../01-title", "/journey/01-title", "journey/../../01-title",
                     "journey/01-title.jpg", "unknown/01-title", "journey/02-saved-only"):
            with self.subTest(photo=name):
                self.invalid("journey/01-title", name)

    def test_recording_binding(self):
        brief = [{"steps": [{"photo": "live/19-advice"}]}]
        with tempfile.TemporaryDirectory() as tmp:
            d = Path(tmp).resolve()
            e = d / "Evidence"
            root = e / "live-r5"
            root.mkdir(parents=True)
            img = root / "19-advice.png"
            img.touch()
            alias = e / "live.accepted"
            label = "live-r5"
            def write_info(mode="live", name=label):
                data = dict(revision="build", edition="0.2",
                            mac=dict(live=dict(label=name, hint=dict(mode=mode))))
                (e / "verification.json").write_text(json.dumps(data))
            def read():
                return guide.sources(d, "build", "0.2", brief)
            write_info()
            with self.assertRaisesRegex(ValueError, "Changed run"):
                read()
            alias.write_text(label)
            with patch.object(guide, "check", return_value=dict(hint=dict(mode="live"))) as verify:
                self.assertEqual(read(), {"live/19-advice": img})
                verify.assert_called_once_with(root, "live", "0.2")
                with self.assertRaisesRegex(ValueError, "Guide and build differ"):
                    guide.sources(d, "wrong", "0.2", brief)
                write_info("saved")
                with self.assertRaisesRegex(ValueError, "mismatch"):
                    read()
                verify.return_value = dict(hint=dict(mode="saved"))
                with self.assertRaisesRegex(ValueError, "real Mac response"):
                    read()
                write_info(name="../other")
                with self.assertRaisesRegex(ValueError, "Unexpected run name"):
                    read()
