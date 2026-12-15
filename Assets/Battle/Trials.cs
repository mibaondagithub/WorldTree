using System;
using System.Collections.Generic;

namespace WorldTree
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class Trials
    {
        // Only prompts, choices and teaching hints from beta-fixture-1 belong in lessons.
        static readonly Lesson[] Lessons =
        {
            Make("u01", "math", "time.seconds", "2分は何秒？",
                "時計の長い針が1目盛り進む間に、秒針は何周するかな？", "20", "60", "120", "200"),
            Make("u02", "math", "time.seconds", "1分30秒は何秒？",
                "時計の長い針が1目盛り進む間に、秒針は何周するかな？", "30", "60", "90", "130"),
            Make("u03", "math", "time.seconds", "240秒は何分？",
                "時計の長い針が1目盛り進む間に、秒針は何周するかな？", "2.4", "4", "24", "40"),
            Make("l01", "math", "length.meters", "1.2 kmは何 m？",
                "出発点とゴールで、長さの単位をそろえよう。", "12", "120", "1200", "12000"),
            Make("l02", "math", "length.meters", "350 cmは何 m？",
                "出発点とゴールで、長さの単位をそろえよう。", "0.35", "3.5", "35", "3500"),
            Make("l03", "physics", "length.meters", "川の上流から500 m、さらに1 km進んだ。合計何 m？",
                "出発点とゴールで、長さの単位をそろえよう。", "501", "600", "1050", "1500"),
            Make("v01", "math", "speed.average", "120 mを2分で進んだ。平均の速さは何 m/s？",
                "1秒あたり、または1分あたりに進む距離を考えよう。", "1", "2", "60", "240"),
            Make("v02", "physics", "speed.average", "180 mを3分で進むと、平均の速さは1 m/sである。",
                "1秒あたり、または1分あたりに進む距離を考えよう。", "○", "×"),
            Make("v03", "physics", "speed.average", "180 mを2分で進んだ。平均の速さは何 m/s？",
                "1秒あたり、または1分あたりに進む距離を考えよう。", "1", "1.5", "3", "90"),
            Make("v04", "physics", "speed.average", "舟が24 mを6秒で進んだ。平均の速さは何 m/s？",
                "1秒あたり、または1分あたりに進む距離を考えよう。", "0.25", "4", "18", "144"),
            Make("d01", "physics", "motion.distance", "秒速3 mで8秒間進むと、道のりは何 m？",
                "求めるのは道のりかな、それとも時間かな？ 単位も見てみよう。", "5", "11", "24", "32"),
            Make("d02", "physics", "motion.distance", "秒速4 mで36 m進むには何秒かかる？",
                "求めるのは道のりかな、それとも時間かな？ 単位も見てみよう。", "9", "32", "40", "144"),
        };

        static Lesson Make(string id, string region, string concept, string prompt, string hint,
                           params string[] choices)
        {
            var ids = new string[choices.Length];
            for (int i = 0; i < ids.Length; i++)
                ids[i] = id + "." + (char)('a' + i);
            return new Lesson {
                id = id, version = 1, region = region, conceptId = concept,
                promptJa = prompt, hintJa = hint, choices = choices, choiceIds = ids
            };
        }

        static readonly Dictionary<string, (string answer, string explanation)> Solutions =
            new Dictionary<string, (string, string)>
        {
            { "u01", ("120", "1分は60秒。2分は60秒×2＝120秒だよ。") },
            { "u02", ("90", "1分を60秒に直して、60秒＋30秒＝90秒だよ。") },
            { "u03", ("4", "1分は60秒。240秒には60秒が4回分あるから、4分だよ。") },
            { "l01", ("1200", "1 kmは1000 m。1.2 kmは1000 m×1.2＝1200 mだよ。") },
            { "l02", ("3.5", "100 cmで1 m。350 cmはその3.5倍だから、3.5 mだよ。") },
            { "l03", ("1500", "1 kmを1000 mに直して、500 m＋1000 m＝1500 mだよ。") },
            { "v01", ("1", "2分は120秒。道のりを時間で割ると、120 m÷120 s＝1 m/sだよ。") },
            { "v02", ("○", "3分は180秒。180 m÷180 s＝1 m/sだから、文は正しいよ。") },
            { "v03", ("1.5", "2分は120秒。平均の速さは180 m÷120 s＝1.5 m/sだよ。") },
            { "v04", ("4", "1秒あたりの道のりを求めると、24 m÷6 s＝4 m/sだよ。") },
            { "d01", ("24", "道のりは速さと時間の積だよ。3 m/s×8 s＝24 mになるね。") },
            { "d02", ("9", "時間は道のりを速さで割って求めるよ。36 m÷（4 m/s）＝9秒だね。") }
        };

        readonly HashSet<string> submitted = new HashSet<string>();
        readonly HashSet<string> solved = new HashSet<string>();
        readonly List<Attempt> errors = new List<Attempt>();
        readonly Dictionary<string, int> failures = new Dictionary<string, int>();

        public string[] Ids => Array.ConvertAll(Lessons, lesson => lesson.id);
        public bool Unlocked => solved.Contains("v01");

        static Lesson Find(string id) => Array.Find(Lessons, lesson => lesson.id == id);

        public Lesson Get(string id)
        {
            var item = Find(id);
            if (item == null) return null;
            return new Lesson {
                id = item.id, version = item.version, region = item.region, conceptId = item.conceptId,
                promptJa = item.promptJa, hintJa = item.hintJa,
                choices = (string[])item.choices.Clone(), choiceIds = (string[])item.choiceIds.Clone()
            };
        }

        public string Explain(string id) => solved.Contains(id) ? Solutions[id].explanation : null;

        public int Failures(string id) =>
            id != null && failures.TryGetValue(id, out int count) ? count : 0;

        public bool NoteHint(string attemptId)
        {
            var match=errors.Find(a=>a.attemptId==attemptId);
            if(match==null)return false;
            match.hintUsed=true;return true;
        }

        public string Review(string id)
        {
            if (Failures(id) < 2) return null;
            switch (id)
            {
                case "u02": case "u03": case "v01": case "v02": case "v03": return "u01";
                case "l02": case "l03": return "l01";
                case "v04": return "v01";
                case "d01": case "d02": return "v04";
                default: return null;
            }
        }

        // Core DTOs are mutable. Neither Submit nor Errors hands out a stored reference.
        static Attempt Copy(Attempt a) => new Attempt {
            attemptId = a.attemptId, questionId = a.questionId, choiceId = a.choiceId,
            version = a.version, outcome = a.outcome, correct = a.correct, hintUsed = a.hintUsed
        };

        public IReadOnlyList<Attempt> Errors => errors.ConvertAll(Copy).AsReadOnly();

        static Attempt Grade(string attemptId, string questionId, string choiceId, bool hintUsed)
        {
            if (string.IsNullOrWhiteSpace(attemptId)) return null;
            var lesson = Find(questionId);
            if (lesson == null) return null;
            int index = Array.IndexOf(lesson.choiceIds, choiceId);
            if (index < 0) return null;
            bool correct = lesson.choices[index] == Solutions[questionId].answer;
            return new Attempt {
                attemptId = attemptId, questionId = questionId, choiceId = choiceId,
                version = lesson.version, correct = correct, hintUsed = hintUsed,
                outcome = correct ? "win" : "lose"
            };
        }

        internal static bool Valid(Attempt a)
        {
            var expected = Grade(a.attemptId, a.questionId, a.choiceId, a.hintUsed);
            return expected != null && a.version == expected.version &&
                   a.correct == expected.correct && a.outcome == expected.outcome;
        }

        internal static bool Valid(Attempt a,string region) =>
            Valid(a) && Find(a.questionId).region==region;

        public Attempt Submit(string attemptId, string questionId, string choiceId, bool hintUsed)
        {
            var result = Grade(attemptId, questionId, choiceId, hintUsed);
            if (result == null || !submitted.Add(attemptId)) return null;
            if (result.correct)
                solved.Add(questionId);
            else
            {
                errors.Add(Copy(result));
                failures[questionId] = Failures(questionId) + 1;
            }
            return result;
        }

        static void Check(bool ok, string context)
        {
            if (!ok) throw new InvalidOperationException("Trials.SelfTest " + context);
        }

        public static void SelfTest()
        {
            var trials = new Trials();
            string[] ids = trials.Ids;
            Check(string.Join(",", ids) == "u01,u02,u03,l01,l02,l03,v01,v02,v03,v04,d01,d02" &&
                  Solutions.Count == ids.Length, "catalog");
            var choices = new HashSet<string>();
            foreach (string id in ids)
            {
                var lesson = trials.Get(id);
                Check(lesson.choices.Length == (id == "v02" ? 2 : 4) &&
                      lesson.choiceIds.Length == lesson.choices.Length &&
                      new HashSet<string>(lesson.choices).Count == lesson.choices.Length, id);
                int wins = 0;
                foreach (string choice in lesson.choiceIds)
                {
                    Check(!string.IsNullOrWhiteSpace(choice) && choices.Add(choice), id);
                    var attempt = trials.Submit(choice, id, choice, false);
                    if (attempt.correct) wins++;
                    Check(trials.Submit(choice, id, choice, true) == null, "duplicate " + id);
                }
                Check(wins == 1 && trials.Failures(id) == lesson.choices.Length - 1 &&
                      !string.IsNullOrEmpty(trials.Explain(id)) && trials.Explain(id) != lesson.hintJa, id);
            }

            trials = new Trials();
            var speed = trials.Get("v01");
            speed.choices[0] = "";
            speed.choiceIds[0] = "";
            Check(trials.Get(null) == null && trials.Get("missing") == null &&
                  trials.Submit(" ", "v01", "v01.a", false) == null &&
                  trials.Submit("a", null, null, false) == null &&
                  trials.Submit("a", "v01", "u01.a", false) == null &&
                  trials.Submit("a", "v01", null, false) == null, "invalid input");
            var miss = trials.Submit("a", "v01", "v01.c", true);
            Check(!miss.correct && trials.Review("v01") == null &&
                  trials.Submit("a", "u01", "u01.c", false) == null, "first miss");
            miss.correct = true;
            trials.Errors[0].hintUsed = false;
            trials.Submit("b", "v01", "v01.c", false);
            var log = trials.Errors;
            Check(log.Count == 2 && !log[0].correct && log[0].hintUsed && !log[1].hintUsed &&
                  trials.Review("v01") == "u01" && trials.Explain("v01") == null &&
                  !trials.Unlocked, "review and isolation");
            Check(trials.Submit("c", "v01", "v01.a", false).correct && trials.Unlocked &&
                  trials.Failures("v01") == 2 && trials.Errors.Count == 2, "unlock");

            for (int target = 3; target <= 5; target++)
            {
                var exam = new Exam();
                Check(string.Join(",", exam.Ids) == "v01,v02,v03,l03,d02" &&
                      !exam.Add(null) && !exam.Add(miss) &&
                      !exam.Add(trials.Submit("early" + target, "v02", "v02.a", false)), "exam order");
                foreach (string id in exam.Ids)
                {
                    var lesson = trials.Get(id);
                    int index = Array.IndexOf(lesson.choices, Solutions[id].answer);
                    if (exam.Count >= target) index = (index + 1) % lesson.choices.Length;
                    var a = trials.Submit(id + target, id, lesson.choiceIds[index], false);
                    Check(!exam.Mastered && exam.Add(a) && !exam.Add(a), "exam step " + id);
                    a.correct = !a.correct;
                }
                Check(exam.Count == 5 && exam.Score == target && exam.Mastered == (target >= 4),
                      "exam score " + target);
            }
        }
    }

    public sealed class Exam
    {
        static readonly string[] Order = { "v01", "v02", "v03", "l03", "d02" };
        readonly HashSet<string> accepted = new HashSet<string>();

        public string[] Ids => (string[])Order.Clone();
        public int Count => accepted.Count;
        public int Score { get; private set; }
        public bool Mastered => Count == Order.Length && Score >= 4;

        public bool Add(Attempt a)
        {
            if (a == null || Count == Order.Length || Order[Count] != a.questionId ||
                !Trials.Valid(a) || !accepted.Add(a.attemptId)) return false;
            if (a.correct) Score++;
            return true;
        }
    }
}
