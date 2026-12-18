using System;
using System.Collections.Generic;

namespace WorldTree
{
    internal static class RunPack6
    {
        internal const int RedLight=50;
        internal static int BlueLight(bool changed)=>changed?80:50;
        internal static Reading Run(string code, bool b)
        {
            switch (code)
            {
                case "1.6": return Islands("ABC", b ? "ABC" : "ABD");
                case "2.6": return Projection(b ? 4 : 3);
                case "3.1": return Elbow(b ? 3 : 2);
                case "4.4": return Beans(b ? 6 : 5);
                case "5.6": return Election(b ? 1 : 0);
                case "6.4": return Lantern(RedLight,BlueLight(b));
                default: return null;
            }
        }

        static Reading Islands(string east, string west)
        {
            var shared = new HashSet<char>(east);
            shared.IntersectWith(west);
            var all = new HashSet<char>(east);
            all.UnionWith(west);
            string fraction = shared.Count + "/" + all.Count;
            return new Reading($"全{all.Count}種のうち共通は{shared.Count}種。ジャカード指数は{fraction}",
                (double)shared.Count / all.Count, "", new[] {
                    "東島" + east, "西島" + west, $"共通{shared.Count}種", $"全{all.Count}種", fraction });
        }

        static Reading Projection(int topLeft)
        {
            const int top = 7, bottom = 3, left = 5, right = 5;
            int topRight = top - topLeft;
            int bottomLeft = left - topLeft;
            int bottomRight = bottom - bottomLeft;
            int row1 = topLeft + topRight, row2 = bottomLeft + bottomRight;
            int col1 = topLeft + bottomLeft, col2 = topRight + bottomRight;
            if (col2 != right) throw new InvalidOperationException("Inconsistent projection");
            // Count the marbles once. The two projections show the same box.
            return new Reading($"上段{topLeft}・{topRight}、下段{bottomLeft}・{bottomRight}。行の和は{row1}・{row2}、列の和は{col1}・{col2}",
                row1 + row2, "個", new[] {
                    $"左上{topLeft}個", $"右上{topRight}個", $"左下{bottomLeft}個", $"右下{bottomRight}個",
                    $"行和{row1}・{row2}", $"列和{col1}・{col2}" });
        }

        static Reading Elbow(int distance)
        {
            const int leftForce = 2, rightForce = 3, rightDistance = 2;
            int left = leftForce * distance, right = rightForce * rightDistance;
            string tilt = left == right ? "つり合う" : left > right ? "左が下がる" : "右が下がる";
            return new Reading($"左は{left}N・cm、右は{right}N・cmで{tilt}", left, "N・cm",
                new[] { $"左{leftForce}N", $"{distance}cm", $"左{left}N・cm", $"右{rightForce}N", $"{rightDistance}cm", $"右{right}N・cm" },
                rest: right);
        }

        static Reading Beans(int threshold)
        {
            int[] widths = { 4, 5, 6 };
            int count = 0;
            var cells = new List<string> { $"{threshold}mm以上" };
            foreach (int width in widths)
            {
                bool large = width >= threshold;
                if (large) count++;
                cells.Add(width + "mm" + (large ? "○" : "×"));
            }
            cells.Add($"大粒{count}個");
            return new Reading($"幅{threshold}mm以上の大粒は{widths.Length}個のうち{count}個", count, "個", cells.ToArray());
        }

        static Reading Election(int moved)
        {
            int red = 5 + moved, blue = 4, yellow = 2 - moved;
            int total = red + blue + yellow, majority = total / 2 + 1;
            int votes = Math.Max(red, Math.Max(blue, yellow));
            string leader = votes == red ? "赤" : votes == blue ? "青" : "黄";
            string decision = votes >= majority ? leader + "が当選" : "決選投票へ";
            return new Reading($"首位の{leader}は{total}票中{votes}票。過半数は{majority}票以上で、{decision}", votes, "票",
                new[] { $"赤{red}票", $"青{blue}票", $"黄{yellow}票", $"全{total}票", $"過半数{majority}票", decision });
        }

        static Reading Lantern(int red, int blue)
        {
            int gap = Math.Abs(red - blue);
            string boundary = gap == 0 ? "境目が消える" : "境目が残る";
            return new Reading($"赤{red}と青{blue}の明度差は{gap}。白黒では{boundary}", gap, "",
                new[] { $"赤の明度{red}", $"青の明度{blue}", $"明度差{gap}", boundary });
        }
    }
}
