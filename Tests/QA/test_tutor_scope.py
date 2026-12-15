import unittest
import json
import re
from compare_responses import DRAFTS,ROOT,samples


class SynthesisInput(unittest.TestCase):
    def test_fixtures_match_automated_journey(self):
        source=(ROOT/"Assets/Canopy/ProofRidges.cs").read_text()
        for i,h,q in DRAFTS:
            self.assertIn(str(i)+"*8+"+str(h),source)
            self.assertIn('"'+q+'"',source)
        seen=set()
        for k in ("main","held","valley"):
            for qid,data,extra in samples(k):
                self.assertNotIn(qid,seen)
                seen.add(qid)
                if k!="valley":
                    self.assertEqual(data["choices"],list("甲乙丙丁"))
                    self.assertEqual(data["prior"],extra[2+data["choices"].index(data["wrong"])])
                self.assertLessEqual(len(data["question"]),74)
                self.assertRegex(data["question"],"[ぁ-んァ-ヶ]")
                self.assertEqual(sorted(data),["candidates","choices","evidence","prior","prompt","question","wrong"])
        self.assertEqual(len(seen),14)

    def test_full_envelope(self):
        def size(s):
            self.assertFalse(re.search(r"[\x00-\x1f]",s))
            return len(s.encode("utf-16-le"))//2
        inputs=0
        book=json.loads((ROOT/"Assets/Resources/Canopy.json").read_bytes())
        for f in book["fields"]:
            for chapter in f["lessons"]:
                for q in chapter["quiz"]:
                    self.assertNotIn("　",q["hint"])
                    self.assertTrue(1<=size(q["hint"]+"　"+chapter["idea"])<=235)
                    self.assertTrue(1<=size(chapter["title"]+"　"+q["prompt"])<=168)
                    for j,answer in enumerate(q["choices"]):
                        if j!=q["key"]:
                            self.assertTrue(1<=size(answer)<=36)
                            inputs+=1
        self.assertEqual(inputs,3024)
