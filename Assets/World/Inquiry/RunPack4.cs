using System.Collections.Generic;

namespace WorldTree
{
    internal static class RunPack4
    {
        internal static Reading Run(string code, bool b)
        {
            switch (code)
            {
                case "1.4": return Glass(b ? Green | Blue : Red);
                case "2.4": return Juice(100, 30, b ? 300 : 100, 10);
                case "2.10": return Cubes(2, b ? 1 : 2);
                case "4.2": return Meadow(10, 30, b ? 75 : 50);
                case "5.4": return Squares(4, b ? 3 : 2, 1);
                case "6.2": return Beats("さくら", b ? "ゆうやけ" : "とんぼ");
                default: return null;
            }
        }

        // Value is the mask of channels reaching the screen.
        const int Red = 1, Green = 2, Blue = 4;

        static string Channels(int mask)
        {
            var names = new List<string>();
            if ((mask & Red) != 0) names.Add("赤");
            if ((mask & Green) != 0) names.Add("緑");
            if ((mask & Blue) != 0) names.Add("青");
            return string.Join("と", names);
        }

        static Reading Glass(int second)
        {
            const int incident = Red | Green | Blue, yellow = Red | Green;
            int first = incident & yellow, screen = first & second;
            string pane = second == (Green | Blue) ? "青緑" : Channels(second);
            string result = Channels(screen);
            return new Reading($"黄を通るのは{Channels(first)}。次が{pane}なら幕には{result}だけ", screen, "",
                new[] { "光" + Channels(incident), "黄の後" + Channels(first), "次の窓" + pane, "幕" + result });
        }

        static Reading Juice(int rich, int richPercent, int thin, int thinPercent)
        {
            double first = rich * richPercent / 100.0, second = thin * thinPercent / 100.0;
            int total = rich + thin;
            double sugar = first + second, percent = 100 * sugar / total;
            string share = Reading.Number(percent) + "%";
            return new Reading($"果汁{total}gに糖が{Reading.Number(sugar)}g。糖の割合は{share}", percent, "%",
                new[] { $"濃い方{rich}g", $"糖{Reading.Number(first)}g", $"薄い方{thin}g", $"糖{Reading.Number(second)}g",
                    $"{Reading.Number(sugar)}÷{total}", share });
        }

        static Reading Cubes(int original, int side)
        {
            int across = original / side;
            int count = across * across * across;
            int face = side * side, volume = face * side * count, area = 6 * face * count;
            return new Reading($"立方体{count}個の総体積は{volume}、外に出た面積は計{area}", area, "",
                new[] { $"一辺{side}", $"{count}個", $"体積計{volume}", $"面積{face}ずつ", $"{6 * count}面", $"面積計{area}" });
        }

        static Reading Meadow(int low, int high, int highPercent)
        {
            const int intervals = 4;
            int tall = intervals * highPercent / 100, shortGrass = intervals - tall;
            double area = (low + high) / 2.0, time = (low * shortGrass + high * tall) / (double)intervals;
            string hill = Reading.Number(area) + "cm", cow = Reading.Number(time) + "cm";
            return new Reading($"平均草丈は丘全体で{hill}、牛の滞在時間で重みをつけると{cow}", time, "cm",
                new[] { $"丘{hill}", $"時間を{intervals}等分", $"{low}cm×{shortGrass}", $"{high}cm×{tall}", $"牛{cow}" });
        }

        static int Pairs(int people) => people * (people - 1) / 2;

        static Reading Squares(int west, int east, int bridges)
        {
            int left = Pairs(west), right = Pairs(east), possible = Pairs(west + east);
            int edges = left + right + bridges;
            string fraction = $"{edges}/{possible}";
            return new Reading($"西{west}人と東{east}人で線は{edges}本、密度は{fraction}", (double)edges / possible, "",
                new[] { $"西{left}本", $"東{right}本", $"東西間{bridges}本", $"計{edges}本", $"全{possible}組", fraction });
        }

        static List<string> Morae(string word)
        {
            var beats = new List<string>();
            foreach (char kana in word)
            {
                if (beats.Count > 0 && "ゃゅょ".IndexOf(kana) >= 0) beats[beats.Count - 1] += kana;
                else beats.Add(kana.ToString());
            }
            return beats;
        }

        static Reading Beats(string first, string second)
        {
            var prefix = Morae(first);
            var cells = Morae(second);
            int total = prefix.Count + cells.Count;
            string facts = $"{first}は{prefix.Count}拍、{second}は{cells.Count}拍で計{total}拍";
            cells.Insert(0, $"{first}{prefix.Count}拍");
            cells.Add($"計{total}拍");
            prefix.AddRange(Morae(second));
            return new Reading(facts, total, "拍", cells.ToArray(), trace:prefix.ToArray());
        }
    }
}
