using System;
using System.Collections.Generic;

namespace WorldTree
{
    // One foreground session. Battle owns grading and lesson-to-region lookup.
    public sealed class Evolution
    {
        sealed class History
        {
            public int points;
            public double genome, recent;
        }

        readonly History math = new History(), physics = new History();
        readonly HashSet<string> attempts = new HashSet<string>();
        readonly HashSet<string> solved = new HashSet<string>();
        const double HalfLife = 180;
        // Keep two regional totals safely summable even for extreme finite dt.
        const double Limit = double.MaxValue / 4;

        public double BodyXp { get; private set; }
        public int Stage { get; private set; }
        public Marks Traits { get; private set; }

        History Find(string region)
        {
            return region == Beta.Math ? math : region == Beta.Physics ? physics : null;
        }

        public int Level(string region) => Find(region)?.points ?? 0;
        public double Genome(string region) => Find(region)?.genome ?? 0;
        public double Expression(string region) => Find(region)?.recent ?? 0;
        public double Share(string region)
        {
            double total = math.recent + physics.recent;
            return total > 0 ? Expression(region) / total : 0;
        }

        static int Clamp(int value) => Math.Max(0, Math.Min(7, value));

        static void Learn(History history, double amount)
        {
            history.genome = Math.Min(Limit, history.genome + amount);
            history.recent = Math.Min(Limit, history.recent + amount);
        }

        public bool Apply(Attempt a, string region)
        {
            History history = Find(region);
            if (history == null || !Trials.Valid(a,region) || a.version != 1 ||
                string.IsNullOrWhiteSpace(a.attemptId) || string.IsNullOrWhiteSpace(a.questionId) ||
                string.IsNullOrWhiteSpace(a.choiceId) || a.outcome != (a.correct ? "win" : "lose") ||
                !attempts.Add(a.attemptId) || solved.Contains(a.questionId))
                return false;

            if (!a.correct)
            {
                // Feedback affects affinity only. Retries cannot advance a molt.
                Learn(history, 64);
                return true;
            }

            solved.Add(a.questionId);
            if (history.points < int.MaxValue) history.points++;
            Tick(1, region, 1, 6);
            return true;
        }

        // Call only for elapsed foreground time. Passive time and walking add
        // mass and age both histories, but cannot select a mark or start a molt.
        public void Tick(double seconds, string region, int h, int activity)
        {
            History history = Find(region);
            if (history == null || !(seconds > 0) || double.IsInfinity(seconds)) return;

            int a = Clamp(activity);
            double gain = Math.Min(Limit, seconds * (1 << (Clamp(h) + 2 * a)));
            BodyXp = Math.Min(Limit, BodyXp + gain);
            double decay = Math.Pow(2, -seconds / HalfLife);
            math.recent *= decay;
            physics.recent *= decay;
            if (a < 2) return;

            Learn(history, gain);
            // Visiting the two domains in blocks must not strand a learner at
            // three tails forever. Only distinct wins count towards the star ring.
            bool joined = BodyXp >= 64000 && solved.Count >= 8 && math.points > 0 && physics.points > 0;
            int next = joined ? 4 : BodyXp >= 32000 ? 3 : BodyXp >= 16000 ? 2 : BodyXp >= 8000 ? 1 : 0;
            if (next <= Stage) return;

            // First molt follows the dominant history. Later molts can add the
            // newly studied domain even if earlier study still dominates.
            Marks current = region == Beta.Math ? Marks.Math : Marks.Physics;
            if (Stage == 0)
                Traits |= math.recent == physics.recent ? current :
                    math.recent > physics.recent ? Marks.Math : Marks.Physics;
            if (next > 1) Traits |= current;
            if (joined) Traits |= Marks.Math | Marks.Physics;
            Stage = next;
        }

        // Accelerated presentation example only. Both histories end with the
        // same 64 XP math activity, crossing the first boundary at exactly 8000.
        public static Evolution Example(string domain)
        {
            var demo = new Evolution();
            if (demo.Find(domain) == null) throw new ArgumentException(nameof(domain));
            demo.Tick(31, domain, 0, 4);
            demo.Tick(1, Beta.Math, 0, 3);
            return demo;
        }

        static void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException("Evolution: " + name);
        }

        public static void SelfTest()
        {
            const string m = Beta.Math, p = Beta.Physics;
            var left = new Evolution();
            var right = new Evolution();
            left.Tick(0.5, m, 2, 3);
            right.Tick(0.5, p, 2, 3);
            Check(left.BodyXp == 128 && right.BodyXp == left.BodyXp, "regional rate");
            left.Tick(1, m, int.MaxValue, int.MaxValue);
            Check(left.BodyXp == 128 + (1 << 21) && left.Stage == 3, "cap");
            left.Tick(double.MaxValue, m, 7, 7);
            Check(left.BodyXp == Limit && left.Genome(m) == Limit && left.Share(m) == 1, "saturation");

            var idle = new Evolution();
            idle.Tick(double.NaN, m, 7, 7);
            idle.Tick(double.PositiveInfinity, m, 7, 7);
            idle.Tick(-1, m, 7, 7);
            idle.Tick(1, null, 7, 7);
            idle.Tick(9000, m, -1, -1);
            idle.Tick(1, p, 0, 1);
            Check(idle.BodyXp == 9004 && idle.Stage == 0 && idle.Traits == Marks.None &&
                idle.Share(m) == 0 && idle.Level(p) == 0, "passive time");

            var session = new Evolution();
            var answer = new Attempt { attemptId = "1", questionId = "v01", version = 1 };
            Check(!session.Apply(answer, m) && session.Genome(m) == 0, "unresolved click");
            answer.choiceId = "v01.c";
            answer.outcome = "lose";
            Check(session.Apply(answer, m) && !session.Apply(answer, m) && session.Level(m) == 0 &&
                session.BodyXp == 0 && session.Genome(m) > 0 && session.Genome(m) < 8192, "feedback");
            double initial = session.Genome(m);
            session.Tick(HalfLife, p, 0, 0);
            Check(session.Expression(m) == initial / 2 && session.Genome(m) == initial, "half-life");
            answer.choiceId = "v01.a";
            answer.correct = true;
            answer.outcome = "win";
            Check(!session.Apply(answer, m), "changed replay");
            answer.attemptId = "2";
            Check(session.Apply(answer, m) && session.BodyXp == 180 + 8192 &&
                session.Stage == 1 && session.Traits == Marks.Math, "first molt");
            answer.attemptId = "3";
            Check(!session.Apply(answer, m) && session.Level(m) == 1 &&
                session.BodyXp == 180 + 8192, "solved replay");
            answer.attemptId = "4";
            answer.questionId = "v03";
            Check(!session.Apply(answer,p),"cross-lesson spoof");
            answer.choiceId = "v03.b";
            Check(!session.Apply(answer,m),"wrong regional attribution");
            Check(session.Apply(answer, p) && session.Stage == 2 && session.Level(p) == 1 &&
                session.Traits == (Marks.Math | Marks.Physics) &&
                Math.Abs(session.Share(m) + session.Share(p) - 1) < 1e-12, "preserved marks");

            left = Example(m);
            right = Example(p);
            Check(left.BodyXp == right.BodyXp && left.Stage == 1 && right.Stage == 1 &&
                left.Traits == Marks.Math && right.Traits == Marks.Physics, "history");
        }
    }
}
