"""Japanese lessons remain canonical when the bilingual study companion is built."""
from pathlib import Path
import sys
import unittest

ROOT=Path(__file__).resolve().parents[2]
sys.path.insert(0,str(ROOT/"Tools"))
import atlas_album as album


class CompanionTests(unittest.TestCase):
    def setUp(self):
        self.raw=album.read_json(ROOT/"Assets/Resources/Canopy.json")
        self.titles=album.read_json(ROOT/"docs/beta/titles_02.json")

    def test_all_labels_and_pages(self):
        album.guide_titles(self.raw,self.titles)
        seen=set()
        for i,field in enumerate(self.raw["fields"]):
            self.assertEqual({"credit","why"},set(field["reading"]))
            for k,unit in enumerate(field["lessons"]):
                self.assertEqual(unit["page"],7+i*9+k)
                self.assertTrue(7<=unit["page"]<=383)
                self.assertEqual(unit["ko"],self.titles[8*i+k][2])
                self.assertEqual(len(unit["quiz"]),3)
                seen.add(unit["ko"])
        self.assertEqual(len(seen),336)

    def test_handbook_preserves_original_references(self):
        before=[f["reading"]["url"] for f in self.raw["fields"]]
        album.guide_titles(self.raw,self.titles,local_only=False)
        self.assertEqual(before,[f["reading"]["url"] for f in self.raw["fields"]])

    def test_changing_or_reordering_lesson_requires_review(self):
        self.titles[24],self.titles[25]=self.titles[25],self.titles[24]
        with self.assertRaisesRegex(ValueError,"Outdated label"):
            album.guide_titles(self.raw,self.titles)

    def test_empty_heading_and_short_index_rejected(self):
        self.titles[3][2]=""
        with self.assertRaisesRegex(ValueError,"Korean label"):
            album.guide_titles(self.raw,self.titles)
        with self.assertRaisesRegex(ValueError,"eight labels"):
            album.guide_titles(self.raw,self.titles[:-1])

    def test_common_subject_spellings(self):
        album.guide_titles(self.raw,self.titles)
        fields={f["code"]:f for f in self.raw["fields"]}
        self.assertFalse(set(album.SUBJECTS)-set(fields))
        for code,query in (("1.3","물리학"),("5.1","심리학"),("2.2","전기공학"),("5.2","경제학"),("6.3","윤리학")):
            self.assertTrue(all(query in l["tags"] for l in fields[code]["lessons"]))

    def test_bilingual_examples(self):
        def keys(keyword):
            return {key for key,_,heading,tags in self.titles if keyword in heading+" "+tags}
        self.assertEqual(keys("다수결"),{"5.6/4","6.3/7"})
        self.assertEqual(keys("기회비용"),{"4.2/7","5.2/1"})
        self.assertEqual(keys("공정성"),{"2.1/7","2.6/7","3.3/4","5.3/5","5.7/5","6.3/3"})

    def test_walkthrough_checks_all_reading_links(self):
        rows=(ROOT/"docs/beta/RESEARCH_02.md").read_text().splitlines()
        names,_=album.extract()
        album.guide_titles(self.raw,self.titles,local_only=False)
        album.discussion(self.raw,names,rows)
        self.assertEqual(len({f["reading"]["prompt"] for f in self.raw["fields"]}),42)
        for field in self.raw["fields"]:
            self.assertNotIn("url",field["reading"])

    def test_wrong_paper_is_rejected(self):
        text=(ROOT/"docs/beta/RESEARCH_02.md").read_text()
        names,_=album.extract()
        album.guide_titles(self.raw,self.titles,local_only=False)
        expected=self.raw["fields"][0]["reading"]["url"]
        with self.assertRaisesRegex(ValueError,"Reading mismatch"):
            album.discussion(self.raw,names,text.replace(expected,"incorrect").splitlines())

    def test_eight_tours_reach_named_topics(self):
        routes=album.read_json(ROOT/"docs/beta/tours_02.json")
        self.assertEqual(len(routes),8)
        album.guide_titles(self.raw,self.titles)
        for h,r in enumerate(routes):
            start=self.raw["fields"][r["seq"]//8]
            self.assertEqual(r["seq"]%8,h)
            unit=start["lessons"][h]
            end=self.raw["fields"][unit["destination"]]
            next_chapter=end["lessons"][h]
            self.assertEqual((r["code"],r["src"],r["p"]),(start["code"],unit["title"],unit["page"]))
            self.assertEqual((r["dest"],r["goal"],r["other"]),(end["code"],next_chapter["title"],next_chapter["page"]))


if __name__=="__main__":
    unittest.main()
