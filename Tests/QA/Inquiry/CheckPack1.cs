using System;
using WorldTree;

internal static class CheckPack1
{
    static void Check(bool ok, string context)
    {
        if (!ok) throw new Exception("Pack1 " + context);
    }

    internal static void Run()
    {
        Check(RunPack1.Run(null, false) == null && RunPack1.Run("1.3", true) == null, "unsupported");
        foreach (bool b in new[] { false, true })
        {
            var bells = Read("1.2", b, b ? 1 : 0, "", b ? "奇数の部屋で扉が開く" : "偶数の部屋で扉が閉じる");
            Check(string.Join("/", bells.Cells) == "出発・偶数/高→奇数/低→奇数/高→偶数" +
                (b ? "/高→奇数" : ""), "bell trace");

            int rate = b ? 20 : 10;
            int matches = 0;
            for (int i = 0; i < rate; i++)
            {
                double phase = 2 * Math.PI * i / rate;
                if (Math.Abs(Math.Cos(2 * phase) - Math.Cos(8 * phase)) < 1e-10) matches++;
            }
            var waves = Read("2.2", b, b ? 0 : 1, "", $"毎秒{rate}点で{matches}点", b ? "点列は不一致（偶数番目が違う）" : "点列は一致");
            Check(waves.Cells[2] == (b ? "2点目相違" : "2点目一致"), "second sample");

            Read("3.2", b, b ? 70 : 50, "％", b ? "未回答2人中2人" : "未回答2人中0人",
                "仮定", b ? "全10人中7人で70％" : "全10人中5人で50％");
            Read("4.1", b, b ? 2 : 4, "杯", "12杯", "森に6杯", b ? "田んぼに4杯、川に2杯" : "田んぼに2杯、川に4杯");
            var shop = Read("5.2", b, b ? 8 : 6, "点", b ? "散歩" : "昼寝", b ? "機会費用は8点" : "機会費用は6点");
            Check(shop.Cells[1] == "昼寝6点" && shop.Cells[2] == (b ? "散歩8点" : "散歩4点"), "alternatives");
            Read("6.1", b, b ? 4 : 6, "通り", b ? "乙7年～丙10年の4通り" : "甲5年～丙10年の6通り",
                "床は10年に完成？", "特定できない");
        }

        Context("1.2", "GRAPH", "elements", 1);
        Context("2.2", "FORM", "elements", 2);
        Context("3.2", "DATA", "other", 0);
        Context("4.1", "QUANT", "half", 2);
        Context("5.2", "RULE", "elements", 0);
        Context("6.1", "SOURCE", "undecided", 1);
    }

    static Reading Read(string code, bool b, double value, string unit, params string[] fragments)
    {
        var r = RunPack1.Run(code, b);
        var again = RunPack1.Run(code, b);
        string id = code + (b ? " B" : " A");
        Check(r != null && r.Value == value && r.Unit == unit && r.Facts.Length <= 35, id);
        Check(r.Verdict == (code == "6.1" ? "undecided" : ""), id + " verdict");
        foreach (string fragment in fragments) Check(r.Facts.Contains(fragment), id + " " + fragment);
        Check(r.Cells.Length >= 2 && r.Cells.Length <= 6 && !Array.Exists(r.Cells, c => c.Length > 7), id + " playback");
        Check(r.Facts == again.Facts && r.Amount == again.Amount && r.Verdict == again.Verdict &&
            r.Cells != again.Cells && string.Join("/", r.Cells) == string.Join("/", again.Cells), id + " repeat");
        return r;
    }

    static void Context(string code, string kind, string change, int transfer)
    {
        var profile = new InquiryProfile { profileId = "inq." + code + ".v1", fieldCode = code, labKind = kind };
        Check(CaseStudy.Compare(profile, RunPack1.Run(code, false), RunPack1.Run(code, true), out _) == change, code);
        for (int a = 0; a <= 1; a++)
        for (int b = 0; b <= 1; b++)
        {
            var duel = new InquiryDuel(profile.profileId, "run" + a + b, a, b, new[] { transfer });
            Check(!duel.Choose(0, 1 - a) && !duel.Choose(1, 1 - b) && !duel.SealA && !duel.SealB, code + " wrong cards");
            Check(!duel.Transfer(transfer) && duel.Choose(0, a) && !duel.Transfer(transfer), code + " early transfer");
            Check(!duel.Choose(1, 1 - b) && duel.SealA && !duel.SealB && duel.Choose(1, b), code + " retry");
            for (int i = 0; i < 3; i++)
                if (i != transfer) Check(!duel.Transfer(i) && !duel.Complete, code + " wrong transfer");
            Check(duel.Transfer(transfer) && duel.Complete && !duel.Transfer(transfer) && duel.Turns == 0, code + " finish");
        }
    }
}
