using System;

namespace WorldTree
{
    internal static class RunPack1
    {
        internal static Reading Run(string code, bool b)
        {
            switch (code)
            {
                case "1.2": return Bells(b ? "高低高高" : "高低高");
                case "2.2": return Waves(b ? 20 : 10);
                case "3.2": return Letters(b);
                case "4.1": return River(b ? 4 : 2);
                case "5.2": return Shop(6, b ? 8 : 4);
                case "6.1": return Floor(b ? "乙" : "甲", b ? 7 : 5);
                default: return null;
            }
        }

        static Reading Bells(string tones)
        {
            bool odd = false;
            var trace = new string[tones.Length + 1];
            trace[0] = "出発・偶数";
            for (int i = 0; i < tones.Length; i++)
            {
                if (tones[i] == '高') odd = !odd;
                trace[i + 1] = tones[i] + "→" + (odd ? "奇数" : "偶数");
            }
            string result = odd ? "奇数の部屋で扉が開く" : "偶数の部屋で扉が閉じる";
            return new Reading(tones + "の後は" + result, odd ? 1 : 0, "", trace);
        }

        static Reading Waves(int rate)
        {
            // At t=i/rate, equal cosine values have equal or reflected phases modulo one turn.
            int matches = 0;
            bool evenPositionsDiffer = true;
            var cells = new string[6];
            cells[0] = $"毎秒{rate}点";
            for (int i = 0; i < rate; i++)
            {
                int slow = 2 * i % rate, fast = 8 * i % rate;
                bool match = slow == fast || slow + fast == rate;
                if (match) matches++;
                if (match != (i % 2 == 0)) evenPositionsDiffer = false;
                if (i < 4) cells[i + 1] = $"{i + 1}点目" + (match ? "一致" : "相違");
            }
            cells[5] = $"{matches}点一致";
            bool same = matches == rate;
            string result = same ? "点列は一致" : "点列は不一致";
            if (evenPositionsDiffer) result += "（偶数番目が違う）";
            return new Reading($"毎秒{rate}点で{matches}点が重なり、" + result, same ? 1 : 0, "", cells);
        }

        static Reading Letters(bool allMissingAchieved)
        {
            const int total = 10, replies = 8, observed = 5;
            int missing = total - replies;
            int assumed = allMissingAchieved ? missing : 0;
            int achieved = observed + assumed;
            int percent = 100 * achieved / total;
            return new Reading($"未回答{missing}人中{assumed}人が達成と仮定。全{total}人中{achieved}人で{percent}％",
                percent, "％", new[] { $"回答{replies}人", $"達成{observed}人", $"未回答{missing}人",
                    $"仮に{assumed}人達成", $"{achieved}/{total}人", $"{percent}％" });
        }

        static Reading River(int field)
        {
            const int total = 12, forest = 6;
            int river = total - forest - field;
            return new Reading($"{total}杯のうち森に{forest}杯、田んぼに{field}杯、川に{river}杯", river, "杯",
                new[] { $"全部で{total}杯", $"森に{forest}杯", $"残り{total - forest}杯", $"田に{field}杯", $"川に{river}杯" });
        }

        static Reading Shop(int nap, int walk)
        {
            int cost = Math.Max(nap, walk);
            string best = nap == walk ? "昼寝も散歩も" : nap > walk ? "昼寝" : "散歩";
            return new Reading($"店番の代わりなら{best}（{cost}点）。機会費用は{cost}点",
                cost, "点", new[] { "店番を選択", $"昼寝{nap}点", $"散歩{walk}点", best, $"最高{cost}点" });
        }

        static Reading Floor(string record, int made)
        {
            const int photo = 10;
            int count = Math.Max(0, photo - made + 1);
            // Proposition: the floor was completed in the year of the photograph.
            string verdict = count == 0 ? "contradicted" : count == 1 ? "supported" : "undecided";
            string limit = count == 0 ? "資料が矛盾" : count == 1 ? "確定" : "特定できない";
            return new Reading($"{record}{made}年～丙{photo}年の{count}通り。床は{photo}年に完成？" + limit,
                count, "通り", new[] { $"{record}製作{made}年", $"丙撮影{photo}年", $"{made}～{photo}年", $"候補{count}通り" }, verdict);
        }
    }
}
