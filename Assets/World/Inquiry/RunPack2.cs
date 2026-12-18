namespace WorldTree
{
    internal static class RunPack2
    {
        internal static Reading Run(string code, bool b)
        {
            switch (code)
            {
                case "1.1": return Mosaic(b ? 4 : 1);
                case "2.8": return Mud(6, b ? 3 : 2);
                case "3.4": return Review("夢の研究", b ? "B班" : "A班");
                case "5.1": return Bell(10, 10, 8, b ? 3 : 1);
                case "5.8": return Film(b ? Cut.Sailboat : Cut.Lighthouse);
                default: return null;
            }
        }

        static Reading Mosaic(int groups)
        {
            int white = 2 * groups, blue = 3 * groups;
            int gap = blue - white;
            string ratio = $"{white}対{blue}";
            string reduced = $"{white / groups}対{blue / groups}";
            string reduction = groups > 1 ? $"（約分すると{reduced}）" : "";
            return new Reading($"白と青は{ratio}{reduction}、差は{gap}個", gap, "個",
                new[] { $"{groups}組", $"白{white}個", $"青{blue}個", ratio, $"÷{groups}で{reduced}", $"差{gap}個" });
        }

        static Reading Mud(int grams, int litres)
        {
            double concentration = (double)grams / litres;
            string density = Reading.Number(concentration) + " g/L";
            return new Reading($"全体が{litres} Lで泥の濃度は{density}、総量は{grams} g", concentration, " g/L",
                new[] { $"泥{grams} g", $"全体{litres} L", $"{grams}÷{litres}", density });
        }

        static Reading Review(string purpose, string team)
        {
            bool purposeMatches = purpose == "夢の研究";
            bool teamMatches = team == "A班";
            bool advance = purposeMatches && teamMatches;
            string decision = advance ? "次の審査へ" : "保留";
            return new Reading($"{team}の{purpose}は{decision}。利用許可は未定", advance ? 1 : 0, "",
                new[] { purpose, purposeMatches ? "目的一致" : "目的不一致", team,
                    teamMatches ? "利用者一致" : "利用者不一致", decision });
        }

        static Reading Bell(int ringing, int silent, int hits, int falseAlarms)
        {
            int rejections = silent - falseAlarms;
            int correct = hits + rejections, total = ringing + silent;
            return new Reading($"的中{hits}回、誤警報{falseAlarms}回。正解は{total}回中{correct}回", correct, "回",
                new[] { $"鐘あり{ringing}回", $"的中{hits}回", $"鐘なし{silent}回", $"誤警報{falseAlarms}回",
                    $"正しく棄却{rejections}回", $"正解{correct}回" });
        }

        enum Cut { Profile = 1, Lighthouse, Sailboat }

        static Reading Film(Cut second)
        {
            string[] frames = { "横顔", "灯台", "帆船" };
            string firstFrame = frames[(int)Cut.Profile - 1], nextFrame = frames[(int)second - 1];
            return new Reading($"{firstFrame}の次に{nextFrame}が映る。視線の先は推測にすぎない", (int)second, "",
                new[] { $"1枚目は{firstFrame}", $"2枚目は{nextFrame}", "視線は不明" });
        }
    }
}
