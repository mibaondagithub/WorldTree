# WorldTree 0.2 | 八つの高さ

This branch extends the original two starting grounds with a walkable course in every field. The FORD index is navigation, not a claim to exhaust the literature or a national syllabus. Use the eight levels in docs/02. All lessons, cases and questions must be original Japanese. Mac lead owns Unity baking, cross-field routing, citations and the build. Worker delivers ONLY assigned plain text files. No need to touch STATUS or metas on a content task.

## One UTF-8 file per field

Curriculum/Trails/5.2.txt (actual field code with dot). Separate cells with ASCII |, no markup, comments, tabs, empty cells, surrounding spaces or extra rows. Keep normal Japanese punctuation and single-line cells. See Curriculum/sample.txt for one level. Run python3 -B Tools/trails.py Curriculum/Trails/5.2.txt ... for your files. It checks lengths in Unicode characters and shape. Correct any errors. Count bytes only with the validator's character counts. Cross-check your mathematics and Japanese manually. No URL or citation in these files. Provide bibliographic reading suggestions in your Orca report if useful. Do not browse or send project data to third parties.

* F|code|vivid Japanese place name (2–10)|a one-sentence mystery anchored to this place and discipline (12–64)
* L|depth number 0–7|specific concept title (2–17)|a teaching explanation (25–125)|a different worked example or mini-case with reasoning (26–132)|other field code|how to transfer the idea to that field with a concrete observation or question (15–76)
* Q|stem (9–108)|correct|wrong|wrong|wrong|Socratic hint (9–78)|worked feedback (16–118)
* Q|... as above
* Q|... as above

One F header, then exactly eight L blocks in order with three Q lines each. Four different choices each 1–36 characters. Key first in source, automatically shuffled in the game. Never refer to a position or letter in the hint or feedback. Use 4+ different destinations per file, all must be valid codes from Assets/Map/Fields.cs, at least two outside this broad domain. Choose concepts that really transfer. No circular requirement. The bridge is an invitation, no assumed content of other files. No repeated questions, options within a question, hints, feedback or titles. Short and precise. Keep to common Japanese characters, no rare symbols, TeX, emoji, half-width katakana, brackets used as markup, vertical bars within cells, or dependent combining marks. Write formulas inline in plain text. Numerals, + - × ÷ = / % and normal punctuation work. Japanese terms with kana in parentheses can help.

## Teaching and challenge

0 小学校. Age six entry point, read aloud naturally. Familiar objects and simple counts. Write EVERYTHING at depth 0, including choices, hints and bridge, in easy kana with spaces to aid segmentation, simple Arabic numerals OK. Do not assume technical vocabulary.
1 中学校. Concrete comparison, first named rule, explain the term.
2 高校. A model, interpret a short text or solve a problem with explicit assumptions.
3 学部基礎. Teach a discipline-specific analytic tool by working through a small case.
4 学部応用. Apply it critically with counterexamples, competing constraints, genuine calculation or textual evidence.
5 修士. Evaluate methods on a well specified problem, distinguish assumptions and limitations.
6 博士. A real technical subtlety or theoretical debate, test alternatives against discriminating evidence.
7 研究の最前線. A distinct frontier topic connected to active scholarship. Use an explicit hypothetical model, dataset, interpretation or open problem. Derive something precise under given conditions. Name the concept, separate inference from unknowns. Do not invent recent findings, quotations, authorities, purported solutions or data from real people.

Develop a thematic journey with increasing intellectual depth and variation, using scenes, numbers, dialogue, examples, formal arguments or narratives appropriate to the field. Teach the particular discipline rather than reskinning the same generic statistical cautions in every lesson. Every activity must be solvable from its own conditions plus what the lesson taught. A standalone first attempt is allowed, so do not say "the example above", "as explained", "same as last question". The first question should check understanding, the second use a new situation, the third test a transfer, boundary or a misconception. Use convincing distractors of similar length that represent natural mistakes. Ensure exactly one defensible answer, including ethical and interpretive topics by specifying the criteria. Avoid giveaways such as all, none, never, absolute outliers. Hints guide a next step without spelling out the answer. Feedback should justify and where possible diagnose a common wrong answer.

Safety: teach abstract reasoning with explicitly fictional examples. No medical, legal, financial, security or personal advice. No actionable lab or biological procedures, pathogen details, genetic engineering, treatment, diagnosis, dosing, weapons, exploitation or technical security mechanisms. Use historical, conceptual, mathematical, interpretive or ethical analysis for relevant fields, no operational workflow. Do not include real school materials, personal logs, proprietary characters or copied prose. Do not access the network except for the requested private Git handoff.
