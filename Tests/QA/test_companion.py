"""Japanese lessons remain canonical when the bilingual study companion is built."""
from pathlib import Path
import sys
import unittest

ROOT=Path(__file__).resolve().parents[2]
sys.path.insert(0,str(ROOT/"Tools"))
import atlas_album as album
import prepare_tutor
from atlas_proof import journey_pictures


class CompanionTests(unittest.TestCase):
    def setUp(self):
        self.raw=album.read_json(ROOT/"Assets/Resources/Canopy.json")
        self.titles=album.read_json(ROOT/"docs/beta/titles_02.json")

    def test_view_height_comes_from_the_walk(self):
        text=("4 WT snapshot peak-00 True (0.000, 46.234, 1178.005) yaw=0\n"
              "9 WT snapshot peak-01 True (43.741, 0.034, 1023.934) yaw=0")
        self.assertEqual(journey_pictures(text,2),[7,0])
        for old,new in (("0.034","46.234"),("peak-01","peak-07"),("1023.934","1178.000"),("43.741","55.000")):
            with self.assertRaises(ValueError):
                journey_pictures(text.replace(old,new),2)
        with self.assertRaises(ValueError):
            journey_pictures(text,3)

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

    def test_preparation_uses_only_a_synthetic_history_case(self):
        request=prepare_tutor.sample(self.raw)
        question=self.raw["fields"][37]["lessons"][2]["quiz"][1]
        self.assertIn(question["prompt"],request["prompt"])
        self.assertEqual(request["choices"],list("甲乙丙丁"))
        self.assertNotEqual(request["prior"],question["choices"][question["key"]])
        self.assertNotIn(question["answer"],request.values())
        self.assertEqual(request["candidates"],["leaf.clue","leaf.lesson","leaf.example"])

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

    def test_portable_and_media_edition_share_the_same_1020_questions(self):
        levels=[7,0]*21
        data,pdfs,digest=album.lessons("a"*40,"0.2",levels,lambda i:"peak-"+str(i))
        self.assertEqual(len(digest),64)
        self.assertEqual(len(pdfs),4)
        self.assertEqual([f["viewHeight"] for f in data["book"]["fields"]],levels)
        annotated=[unit for row in data["book"]["fields"] for unit in row["lessons"]]+data["valley"]
        self.assertEqual(len(annotated),340)
        self.assertEqual(sum(len(row["quiz"]) for row in annotated),1020)
        original=album.render(data)
        self.assertIn('id="movie"',original)
        self.assertIn('href="Study/4.pdf"',original)
        self.assertIn('PDF · 410 pp',original)
        self.assertEqual(album.extract()[1][3],"WorldTree_0.2_플레이가이드와학습서.pdf")
        portable=album.render(dict(data,workbook=True))
        self.assertIn("img-src data:",portable)
        self.assertNotIn('id="movie"',portable)
        self.assertNotIn('id="letterMap"',portable)
        self.assertIn('id="letterMap"',original)
        self.assertIn('誰が市の鐘を鳴らす？',original)
        self.assertNotIn('@@LETTERS@@',original+portable)
        self.assertNotIn('href="Study/',portable)
        self.assertNotIn("<!--FULL-->",portable)
        self.assertNotIn("<!--FULL-->",original)
        journeys=album.render(dict(data,workbook=True,journeys=True))
        self.assertIn('id="letterMap"',journeys)
        self.assertIn('id="council"',journeys)
        self.assertIn('href="#council"',journeys)
        self.assertIn('href="#letterMap"',journeys)
        self.assertIn('旅の練習帳',journeys)
        self.assertNotIn('id="movie"',journeys)
        self.assertNotIn('href="Study/',journeys)
        self.assertNotIn('id="council"',portable)
        for html in (portable,original,journeys):
            self.assertNotIn("<!--ACTIVITY-->",html)
            self.assertNotIn("<!--JOURNEYS-->",html)
            self.assertNotIn("@@COUNCIL",html)
            self.assertIn("connect-src 'none'",html)
            self.assertNotIn("@@ROUTER@@",html)
            self.assertIn("店番の機会費用",html)
            self.assertIn("集団認識論と判断の集約",html)
            self.assertIn("120 mを2分で進んだ。平均の速さは何 m/s？",html)

    def test_seven_letters_are_exactly_the_six_fields_in_each_game_story(self):
        source=(ROOT/"Assets/Canopy/Tale.cs").read_text()
        letters=album.read_letters(source)
        self.assertEqual(len(letters),7)
        self.assertEqual(letters[0]["fields"],[29,31,32,33,39,35])
        chapters=sorted(f*8+h for row in letters for f in row["fields"] for h in range(8))
        self.assertEqual(chapters,list(range(336)))
        for letter in letters:
            self.assertEqual(len(letter["lines"]),6)
            self.assertIn(letter["title"][1],source)
            for ko,ja in letter["lines"]:
                self.assertRegex(ko,"[가-힣]")
                self.assertIn(ja,source)
        for bad in (source.replace("29,31","29,32"),source.replace("影絵の踊り子","影絵"),source[:-1900]):
            with self.assertRaises(ValueError):album.read_letters(bad)

    def test_all_introductory_items_including_binary(self):
        units=album.valley_quizzes((ROOT/"Assets/Battle/Trials.cs").read_text(),self.raw)
        self.assertEqual([u["page"] for u in units],[4,4,5,5])
        qs={q["id"]:q for u in units for q in u["quiz"]}
        self.assertEqual(len(qs),12)
        for pid,answer in (("u01","120"),("v01","1"),("v02","○"),("d02","9")):
            q=qs[pid]
            self.assertEqual(q["choices"][q["key"]],answer)
        self.assertEqual(qs["v02"]["choices"],["○","×"])

    def test_reject_ambiguous_key_and_colliding_review_id(self):
        source=(ROOT/"Assets/Battle/Trials.cs").read_text()
        with self.assertRaisesRegex(ValueError,"Prologue item v02"):
            album.valley_quizzes(source.replace('"○", "×"','"○", "○"'),self.raw)
        self.raw["fields"][0]["lessons"][0]["quiz"][0]["id"]="u01"
        with self.assertRaisesRegex(ValueError,"Question IDs"):
            album.valley_quizzes(source,self.raw)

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
