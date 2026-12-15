"""Mutate only in-memory data. Do not start Unity or access a learning record."""
import copy
import json
from pathlib import Path
import sys
import unittest

ROOT=Path(__file__).resolve().parents[2]
sys.path.insert(0,str(ROOT/"Tools"))
from atlas_proof import reachability


class Routes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.atlas=json.loads((ROOT/"Assets/Resources/Canopy.json").read_bytes())["fields"]

    def setUp(self):
        self.rows=copy.deepcopy(self.atlas)
        self.ch=self.rows[0]["lessons"][0]

    def test_whole_world(self):
        stats=reachability(self.rows)
        self.assertEqual(stats["byFoot"],dict(directedPairs=336*335,maximumSteps=28))
        self.assertEqual(stats["verticalPlusGates"]["directedPairs"],336*335)
        self.assertTrue(all(stats["incoming"]))

    def test_repeated_statement(self):
        self.ch["quiz"][1]["hint"]=self.ch["quiz"][0]["hint"]
        with self.assertRaisesRegex(ValueError,"Repeated hint"):
            reachability(self.rows)

    def test_repeated_choice(self):
        self.ch["quiz"][1]["choices"][1]=self.ch["quiz"][1]["choices"][0]
        with self.assertRaisesRegex(ValueError,"Question"):
            reachability(self.rows)

    def test_cut_off_gate_cycles(self):
        for i,f in enumerate(self.rows):
            for unit in f["lessons"]:
                unit["destination"]=i^1
        with self.assertRaisesRegex(ValueError,"Disconnected"):
            reachability(self.rows)

    def test_gate_on_same_path(self):
        self.ch["destination"]=0
        with self.assertRaisesRegex(ValueError,"Self-link"):
            reachability(self.rows)

    def test_long_answer_in_clue(self):
        q=self.ch["quiz"][1]
        q["choices"][q["key"]]="長い正解のことば"
        q["hint"]="これは長い正解のことばです。"
        with self.assertRaisesRegex(ValueError,"Long answer"):
            reachability(self.rows)

    def test_wrong_identifier(self):
        self.ch["quiz"][0]["id"]="1.1/0/1"
        with self.assertRaisesRegex(ValueError,"ID"):
            reachability(self.rows)


if __name__=="__main__":unittest.main()
