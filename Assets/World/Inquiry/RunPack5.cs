namespace WorldTree
{
    internal static class RunPack5
    {
        internal static Reading Run(string code, bool b)
        {
            switch (code)
            {
                case "1.5": return Basin(30, 10, b ? 50 : 20);
                case "2.5": return Cord(10, 14, b ? 11 : 10);
                case "2.11": return Spotlight(4, 3, b ? 2 : 1);
                case "4.3": return Agreement(8, 4, b ? 2 : 1);
                case "5.5": return Proposal(4, 1, b);
                case "6.3": return Council(b);
                default: return null;
            }
        }

        static Reading Basin(int rain, int evap, int runoff)
        {
            int change = rain - evap - runoff;
            string amount = Reading.Number(change) + "mm";
            return new Reading($"流出が{runoff}mmの月は、貯水量の増減が{amount}", change, "mm",
                new[] { $"降水{rain}mm", $"蒸発散{evap}mm", $"流出{runoff}mm", "増減" + amount });
        }

        static Reading Cord(int initial, int peak, int settled)
        {
            int recovered = peak - settled, residual = settled - initial;
            return new Reading($"放すと{settled}cm。{recovered}cm戻り、残った伸びは{residual}cm", recovered, "cm",
                new[] { $"初め{initial}cm", $"最大{peak}cm", $"放すと{settled}cm", $"戻り{recovered}cm", $"残り{residual}cm" },
                rest: residual);
        }

        static Reading Spotlight(int windows, int target, int seconds)
        {
            var trace = new string[target];
            for (int step = 0; step < target; step++)
                trace[step] = $"{step * seconds}秒に{step % windows + 1}番";
            int entry = (target - 1) * seconds;
            return new Reading($"ひと枠{seconds}秒なら、{target}番目が初めて光るのは{entry}秒後", entry, "秒", trace);
        }

        static Reading Agreement(int total, int rest, int other)
        {
            int matches = rest + other;
            string rate = $"{matches}/{total}";
            return new Reading($"判定の一致率は{rate}。正解の基準がなく正答率は不明", (double)matches / total, "",
                new[] { $"全{total}枚", $"共に休息{rest}枚", $"共にその他{other}枚", $"不一致{total - matches}枚", "一致" + rate });
        }

        static Reading Proposal(int days, int witnesses, bool either)
        {
            bool notice = days >= 4, testimony = witnesses >= 2;
            bool adopted = either ? notice || testimony : notice && testimony;
            string join = either ? "または" : "かつ";
            string decision = adopted ? "採択" : "保留";
            return new Reading($"告知{days}日、証人{witnesses}人。例外なしで「{join}」なら{decision}", adopted ? 1 : 0, "",
                new[] { $"告知{days}日" + (notice ? "○" : "×"), $"証人{witnesses}人" + (testimony ? "○" : "×"),
                    join, "例外なし", decision });
        }

        static Reading Council(bool byPerson)
        {
            var upper = new[] { true, true, false };
            var lower = new[] { false, true, true };
            int top = 0, bottom = 0, both = 0;
            for (int seat = 0; seat < upper.Length; seat++)
            {
                if (upper[seat]) top++;
                if (lower[seat]) bottom++;
                if (upper[seat] && lower[seat]) both++;
            }
            int majority = upper.Length / 2 + 1;
            bool passed = byPerson ? both >= majority : top >= majority && bottom >= majority;
            string decision = passed ? "可決" : "否決";
            string tally = byPerson ? $"両段に賛成は{both}人" : $"上段は{top}票、下段は{bottom}票";
            return new Reading($"{tally}。過半数は{majority}人以上で、案は{decision}", passed ? 1 : 0, "",
                new[] { $"上段{top}票", $"下段{bottom}票", $"両段{both}人", byPerson ? "人ごとに集計" : "段ごとに集計", decision });
        }
    }
}
