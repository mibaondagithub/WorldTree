"""In-memory parser unit inputs only. No captured run or evidence files."""
import unittest
from proof import Invalid, check_answers, fields, ordered, parse, validate


class TraceChecks(unittest.TestCase):
    def test_envelope(self):
        self.assertEqual(parse(["0,002 WT tap start -> Field", "1.3 WT finish PASS"])[0],
                         "tap start -> Field")
        for lines in ([], ["0 WT finish FAIL"], ["0 WT finish PASS"] * 2,
                      ["1 WT tap start -> Field", "0 WT finish PASS"],
                      ["0 unexpected", "1 WT finish PASS"]):
            with self.assertRaises(Invalid):
                parse(lines)
        with self.assertRaises(Invalid):
            validate(["0 WT finish PASS"])

    def test_order_and_duplicate_fields(self):
        with self.assertRaises(Invalid):
            ordered(["second", "first"], ["first", "second"])
        with self.assertRaises(Invalid):
            fields("gate=True gate=False")

    def test_answer_sequence(self):
        # Columns follow the short route, including the repeated exam items.
        steps = [
            ("v01.c", "lose", False, 1, False, 2, False, "0/0", 0, "None"),
            ("v01.c", "lose", True, 2, False, 3, False, "0/0", 0, "None"),
            ("v01.a", "win", True, 2, True, 4, True, "1/0", 1, "Math"),
            ("v03.b", "win", False, 2, True, 7, True, "1/1", 2, "Math, Physics"),
            ("v01.a", "win", False, 2, True, 8, False, "1/1", 2, "Math, Physics"),
            ("v02.a", "win", False, 2, True, 9, True, "1/2", 2, "Math, Physics"),
            ("v03.b", "win", False, 2, True, 10, False, "1/2", 2, "Math, Physics"),
            ("l03.d", "win", False, 2, True, 11, True, "1/3", 3, "Math, Physics"),
            ("d02.d", "lose", False, 3, True, 12, False, "1/3", 3, "Math, Physics"),
        ]
        rows = []
        for i, (choice, grade, hint, notes, gate, rev, gain, score, stage, traits) in enumerate(steps, 1):
            rows.append(f"answer act{i} {choice[:3]}.1 {choice} {grade} hint={hint} notes={notes} "
                        f"gate={gate} progress={rev} new={gain} points={score} stage={stage} traits={traits}")
        check_answers(rows, False, False)
        review = rows[:2] + [
            "answer act3 u01.1 u01.c win hint=False notes=2 gate=False progress=4 new=True points=1/0 stage=1 traits=Math"
        ]
        for i, row in enumerate(rows[2:], 3):
            revised = row.replace(f"act{i}", f"act{i+1}").replace("points=1/", "points=2/")
            revised = revised.replace(f"progress={steps[i-1][5]}", f"progress={steps[i-1][5]+1}")
            if i <= 5:
                revised = revised.replace("stage=1", "stage=2").replace("Math, Physics", "Math")
            else:
                revised = revised.replace("stage=2", "stage=3")
            review.append(revised)
        check_answers(review, True, False)
        for i, old, replacement in [(0, "gate=False", "gate=True"), (1, "act2", "act1"),
                                    (1, "hint=True", "hint=False"), (2, "v01.a", "v01.b"),
                                    (3, "Math, Physics", "Physics"), (4, "new=False", "new=True"),
                                    (5, "win", "lose"), (8, "notes=3", "notes=2")]:
            with self.subTest(field=old), self.assertRaises(Invalid):
                changed = rows.copy()
                changed[i] = changed[i].replace(old, replacement)
                check_answers(changed, False, False)
