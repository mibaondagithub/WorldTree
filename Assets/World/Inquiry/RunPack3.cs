using System.Collections.Generic;

namespace WorldTree
{
    internal static class RunPack3
    {
        internal static Reading Run(string code, bool b)
        {
            switch (code)
            {
                case "2.3": return ExternalGears(10, 3, b ? 60 : 30);
                case "2.9": return Packaging(8, 10, b ? 10 : 0);
                case "3.5": return Recital(b ? Channel.Audio | Channel.Text : Channel.Audio);
                case "5.3": return Answers(10, 4, 7, b ? 2 : 4);
                case "5.9": return Festival(b);
                default: return null;
            }
        }

        static Reading ExternalGears(int driver, int clockwiseTurns, int driven)
        {
            int passed = driver * clockwiseTurns;
            double signedTurns = -(double)passed / driven;
            string direction = signedTurns < 0 ? "左" : "右";
            double turns = System.Math.Abs(signedTurns);
            string result = direction + "に" + Reading.Number(turns) + "回転";
            return new Reading($"歯が{passed}枚通過。{driven}枚の歯車は{result}", turns, "回転",
                new[] { $"歯{driver}枚", $"右に{clockwiseTurns}回転", $"通過{passed}枚", $"{passed}÷{driven}", result });
        }

        static Reading Packaging(int plant, int body, int lid)
        {
            int total = body + lid;
            double percent = 100.0 * plant / total;
            string share = Reading.Number(percent) + "％";
            return new Reading($"全{total}gのうち植物由来は{plant}gで{share}", percent, "％",
                new[] { $"本体{body}g", $"ふた{lid}g", $"計{total}g", $"植物由来{plant}g", $"{plant}÷{total}", share });
        }

        [System.Flags] enum Channel { Audio = 1, Text = 2 }

        static Reading Recital(Channel offered)
        {
            var audience = new[] { Channel.Text, Channel.Text };
            int reached = 0;
            foreach (Channel usable in audience)
                if ((usable & offered) != 0) reached++;
            string mode = (offered & Channel.Text) == 0 ? "音声だけ" : "音声と字幕";
            return new Reading($"{mode}で情報を受け取れるのは{reached}人。理解度は不明", reached, "人",
                new[] { $"文字のみ{audience.Length}人", mode, $"手段なし{audience.Length - reached}人", $"利用可{reached}人" });
        }

        static Reading Answers(int total, int first, int second, int common)
        {
            int gained = second - common, lost = first - common;
            string followUp = lost > 0 ? "。理由は不明" : "";
            return new Reading($"共通の正解は{common}問。新たに{gained}問正解、初回だけは{lost}問" + followUp,
                gained, "問", new[] { $"全{total}問", $"初回{first}点", $"次は{second}点", $"共通{common}問",
                    $"初回のみ{lost}問", $"新たに{gained}問" });
        }

        static Reading Festival(bool showSecond)
        {
            var experiences = new HashSet<string>();
            var cells = new List<string>();
            var records = new[]
            {
                new { Id = "甲", Speaker = "観客", Experience = "楽しい", Visible = true },
                new { Id = "乙", Speaker = "準備係", Experience = "大変", Visible = showSecond }
            };
            bool evidence = false;
            foreach (var record in records)
            {
                if (!record.Visible) continue;
                experiences.Add(record.Experience);
                cells.Add(record.Id + record.Speaker + "・" + record.Experience);
                if (record.Speaker == "準備係" && record.Experience == "大変") evidence = true;
            }
            int kinds = experiences.Count;
            cells.Add($"{kinds}種類");
            string answer = evidence ? "乙が支持" : "不明";
            string ids = showSecond ? "甲と乙" : "甲";
            return new Reading($"{ids}で{kinds}種類。準備係は苦労した？{answer}。全体の評判は不明",
                kinds, "種類", cells.ToArray(), evidence ? "supported" : "undecided");
        }
    }
}
