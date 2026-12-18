using System;

namespace WorldTree
{
    internal static class RunPack7
    {
        internal static Reading Run(string code, bool b)
        {
            switch (code)
            {
                case "1.7": return Stars(b ? 30 : 0);
                case "2.7": return Runoff(b ? 3 : 0);
                case "3.3": return Visits(b ? 2 : 1);
                case "4.5": return Freight(b ? 1 : 2);
                case "5.7": return Ferry(b ? 9 : 6);
                case "6.5": return Scrolls("ABCD", b ? "東2" : "東1", b ? "ABCE" : "ABE");
                default: return null;
            }
        }

        static Reading Stars(int clockwise)
        {
            // Example chart in grid units. A is the pivot, AB starts along the ridge.
            double radians = clockwise * Math.PI / 180;
            double cos = Math.Cos(radians), sin = Math.Sin(radians);
            double bx = 3 * cos, by = -3 * sin, cx = 4 * sin, cy = 4 * cos;
            string Length(double x, double y) => Reading.Number(Math.Sqrt(x * x + y * y));
            string ab = Length(bx, by), bc = Length(cx - bx, cy - by), ca = Length(cx, cy);
            int angle = (int)Math.Round(Math.Atan2(-by, bx) * 180 / Math.PI);
            return new Reading($"星図の辺は{ab}・{bc}・{ca}目盛り。稜線から時計回りに{angle}°", angle, "°",
                new[] { $"AB{ab}目盛", $"BC{bc}目盛", $"CA{ca}目盛", "稜線固定", $"辺AB{angle}°" });
        }

        static Reading Runoff(int held)
        {
            int early = 8 - held, late = 2 + held;
            int peak = Math.Max(early, late), total = early + late;
            return new Reading($"流出は前半{early}杯、後半{late}杯。最大{peak}杯、合計{total}杯", early, "杯",
                new[] { $"貯留{held}杯", $"前半{early}杯", $"後半{late}杯", $"最大{peak}杯", $"合計{total}杯" }, rest: late);
        }

        static Reading Visits(int frequency)
        {
            var stamps = new int[10];
            for (int i = 0; i < 4; i++) stamps[i] = frequency;
            int visits = 0, users = 0;
            foreach (int count in stamps)
            {
                visits += count;
                if (count > 0) users++;
            }
            double rate = 100.0 * users / stamps.Length;
            string percent = Reading.Number(rate) + "％";
            return new Reading($"延べ{visits}回。住民{stamps.Length}人のうち{users}人が利用し、利用率は{percent}", rate, "％",
                new[] { $"各{frequency}回", $"延べ{visits}回", $"実人数{users}人", $"住民{stamps.Length}人", percent });
        }

        static Reading Freight(int remaining)
        {
            const int initial = 2, km = 10;
            int first = initial * km, second = remaining * km, total = first + second;
            return new Reading($"前半{first}トンキロ、後半{second}トンキロで計{total}トンキロ", total, "トンキロ",
                new[] { $"{initial}t×{km}km", $"{first}トンキロ", $"{remaining}t×{km}km", $"{second}トンキロ", $"計{total}トンキロ" });
        }

        static Reading Ferry(int wait)
        {
            const int walk = 17, pier = 6, ride = 4;
            int departure = pier + wait, arrival = departure + ride, difference = arrival - walk;
            string order = difference == 0 ? "同着" : $"船が{Math.Abs(difference)}分" + (difference < 0 ? "早い" : "遅い");
            return new Reading($"市まで徒歩{walk}分、船経由で{arrival}分。{order}", arrival, "分",
                new[] { $"徒歩{walk}分", $"桟橋まで{pier}分", $"待ち{wait}分", $"乗船{ride}分", $"船経由{arrival}分", order },
                trace: new[] { "出発0分", $"桟橋着{pier}分", $"出航{departure}分", $"市に到着{arrival}分" });
        }

        static Reading Scrolls(string west, string eastId, string east)
        {
            string common = "";
            foreach (char scene in west)
                if (east.IndexOf(scene) >= 0 && common.IndexOf(scene) < 0) common += scene;
            // Neither scroll records who told the story to whom.
            return new Reading($"西1と{eastId}で共通の{common.Length}種は{common}。西から東へ伝わったかは記録がなく不明",
                common.Length, "種", new[] { "西1" + west, eastId + east, "共通" + common,
                    "語り手不明", "場所の詳細なし", "伝播記録なし" }, "undecided");
        }
    }
}
