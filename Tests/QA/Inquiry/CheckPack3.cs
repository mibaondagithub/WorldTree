using System;
using WorldTree;

internal static class CheckPack3
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception("Pack3 " + message);
    }

    internal static void Run()
    {
        Check(RunPack3.Run(null, false) == null && RunPack3.Run("2.1", true) == null, "unsupported");
        foreach (bool b in new[] { false, true })
        {
            Read("2.3", b, b ? 0.5 : 1, "回転", "",
                b ? "歯が30枚通過。60枚の歯車は左に0.5回転" : "歯が30枚通過。30枚の歯車は左に1回転",
                "歯10枚", "右に3回転", "通過30枚", b ? "30÷60" : "30÷30", b ? "左に0.5回転" : "左に1回転");
            Read("2.9", b, b ? 40 : 80, "％", "",
                b ? "全20gのうち植物由来は8gで40％" : "全10gのうち植物由来は8gで80％",
                "本体10g", b ? "ふた10g" : "ふた0g", b ? "計20g" : "計10g", "植物由来8g",
                b ? "8÷20" : "8÷10", b ? "40％" : "80％");
            Read("3.5", b, b ? 2 : 0, "人", "",
                b ? "音声と字幕で情報を受け取れるのは2人。理解度は不明" : "音声だけで情報を受け取れるのは0人。理解度は不明",
                "文字のみ2人", b ? "音声と字幕" : "音声だけ", b ? "手段なし0人" : "手段なし2人", b ? "利用可2人" : "利用可0人");
            Read("5.3", b, b ? 5 : 3, "問", "",
                b ? "共通の正解は2問。新たに5問正解、初回だけは2問。理由は不明" : "共通の正解は4問。新たに3問正解、初回だけは0問",
                "全10問", "初回4点", "次は7点", b ? "共通2問" : "共通4問", b ? "初回のみ2問" : "初回のみ0問",
                b ? "新たに5問" : "新たに3問");
        }
        Read("5.9", false, 1, "種類", "undecided", "甲で1種類。準備係は苦労した？不明。全体の評判は不明",
            "甲観客・楽しい", "1種類");
        Read("5.9", true, 2, "種類", "supported", "甲と乙で2種類。準備係は苦労した？乙が支持。全体の評判は不明",
            "甲観客・楽しい", "乙準備係・大変", "2種類");

        Context("2.3", "QUANT", "half", 1);
        Context("2.9", "QUANT", "half", 2);
        Context("3.5", "RULE", "elements", 0);
        Context("5.3", "DATA", "other", 2);
        Context("5.9", "SOURCE", "supported", 1);
    }

    static void Read(string code, bool b, double value, string unit, string verdict, string facts, params string[] cells)
    {
        string id = code + (b ? " B" : " A");
        Reading r = RunPack3.Run(code, b);
        Check(r != null && r.Value == value && r.Unit == unit && r.Verdict == verdict, id + " metric");
        Check(r.Facts == facts && facts.Length <= 35, id + " facts");
        Check(r.Cells.Length == cells.Length && cells.Length >= 2 && cells.Length <= 6, id + " count");
        for (int i = 0; i < cells.Length; i++)
            Check(r.Cells[i] == cells[i] && cells[i].Length <= 7, id + " cell " + i);
        Reading repeat = RunPack3.Run(code, b);
        Check(repeat.Facts == facts && repeat.Amount == r.Amount && repeat.Verdict == verdict &&
            repeat.Cells != r.Cells && string.Join("|", repeat.Cells) == string.Join("|", cells), id + " repeat");
    }

    static void Context(string code, string kind, string tag, int answer)
    {
        var profile = new InquiryProfile { fieldCode = code, labKind = kind, profileId = "inq." + code + ".v1" };
        Check(CaseStudy.Compare(profile, RunPack3.Run(code, false), RunPack3.Run(code, true), out _) == tag, code);
        for (int a = 0; a < 2; a++)
        for (int b = 0; b < 2; b++)
        {
            var duel = new InquiryDuel(profile.profileId, "d3-" + a + b, a, b, new[] { answer });
            Check(!duel.Choose(0, 1 - a) && !duel.Choose(1, 1 - b) && !duel.SealA && !duel.SealB, code + " wrong");
            Check(!duel.Transfer(answer) && duel.Choose(0, a) && !duel.Transfer(answer), code + " early");
            Check(!duel.Choose(1, 1 - b) && duel.SealA && !duel.SealB && duel.Choose(1, b), code + " retry");
            for (int i = 0; i < 3; i++)
                if (i != answer) Check(!duel.Transfer(i) && !duel.Complete, code + " wrong transfer");
            Check(duel.Transfer(answer) && duel.Complete && !duel.Transfer(answer) && duel.Turns == 0, code + " finish");
        }
    }
}
