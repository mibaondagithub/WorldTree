using System;
using WorldTree;

internal static class CheckPack4
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception("Pack4 " + message);
    }

    internal static void Run()
    {
        Check(RunPack4.Run(null, false) == null && RunPack4.Run("2.1", true) == null, "unsupported");
        foreach (bool b in new[] { false, true })
        {
            var beat=RunPack4.Run("6.2",b);
            Check(beat.Trace.Length==beat.Value&&string.Concat(beat.Trace)==(b?"さくらゆうやけ":"さくらとんぼ"),"one cell per beat");
            Read("1.4", b, b ? 2 : 1, "",
                b ? "黄を通るのは赤と緑。次が青緑なら幕には緑だけ" : "黄を通るのは赤と緑。次が赤なら幕には赤だけ",
                "光赤と緑と青", "黄の後赤と緑", b ? "次の窓青緑" : "次の窓赤", b ? "幕緑" : "幕赤");
            Read("2.4", b, b ? 15 : 20, "%",
                b ? "果汁400gに糖が60g。糖の割合は15%" : "果汁200gに糖が40g。糖の割合は20%",
                "濃い方100g", "糖30g", b ? "薄い方300g" : "薄い方100g", b ? "糖30g" : "糖10g",
                b ? "60÷400" : "40÷200", b ? "15%" : "20%");
            Read("2.10", b, b ? 48 : 24, "",
                b ? "立方体8個の総体積は8、外に出た面積は計48" : "立方体1個の総体積は8、外に出た面積は計24",
                b ? "一辺1" : "一辺2", b ? "8個" : "1個", "体積計8", b ? "面積1ずつ" : "面積4ずつ",
                b ? "48面" : "6面", b ? "面積計48" : "面積計24");
            Read("4.2", b, b ? 25 : 20, "cm",
                b ? "平均草丈は丘全体で20cm、牛の滞在時間で重みをつけると25cm" :
                    "平均草丈は丘全体で20cm、牛の滞在時間で重みをつけると20cm",
                "丘20cm", "時間を4等分", b ? "10cm×1" : "10cm×2", b ? "30cm×3" : "30cm×2",
                b ? "牛25cm" : "牛20cm");
            Read("5.4", b, b ? 10.0 / 21 : 8.0 / 15, "",
                b ? "西4人と東3人で線は10本、密度は10/21" : "西4人と東2人で線は8本、密度は8/15",
                "西6本", b ? "東3本" : "東1本", "東西間1本", b ? "計10本" : "計8本",
                b ? "全21組" : "全15組", b ? "10/21" : "8/15");
        }
        Read("6.2", false, 6, "拍", "さくらは3拍、とんぼは3拍で計6拍", "さくら3拍", "と", "ん", "ぼ", "計6拍");
        Read("6.2", true, 7, "拍", "さくらは3拍、ゆうやけは4拍で計7拍", "さくら3拍", "ゆ", "う", "や", "け", "計7拍");

        Context("1.4", "FORM", "elements", 1);
        Context("2.4", "QUANT", "other", 2);
        Context("2.10", "QUANT", "double", 0);
        Context("4.2", "DATA", "other", 1);
        Context("5.4", "GRAPH", "elements", 2);
        Context("6.2", "FORM", "elements", 0);
    }

    static void Read(string code, bool b, double value, string unit, string facts, params string[] cells)
    {
        string id = code + (b ? " B" : " A");
        var r = RunPack4.Run(code, b);
        Check(r != null && r.Value == value && r.Unit == unit && r.Verdict == "", id + " metric");
        Check(r.Facts == facts && facts.Length <= 35, id + " facts");
        Check(r.Cells.Length == cells.Length && cells.Length >= 2 && cells.Length <= 6, id + " count");
        for (int i = 0; i < cells.Length; i++)
            Check(r.Cells[i] == cells[i] && cells[i].Length <= 7, id + " cell " + i);
        var repeat = RunPack4.Run(code, b);
        Check(repeat.Value == value && repeat.Facts == facts && repeat.Unit == unit && repeat.Cells != r.Cells &&
              string.Join("|", repeat.Cells) == string.Join("|", cells), id + " repeat");
    }

    static void Context(string code, string kind, string change, int answer)
    {
        var p = new InquiryProfile { fieldCode = code, profileId = "inq." + code + ".v1", labKind = kind };
        Check(CaseStudy.Compare(p, RunPack4.Run(code, false), RunPack4.Run(code, true), out _) == change, code);
        for (int a = 0; a < 2; a++)
        for (int b = 0; b < 2; b++)
        {
            var duel = new InquiryDuel(p.profileId, "d4-" + code + "-" + a + b, a, b, new[] { answer });
            Check(!duel.Choose(0, 1 - a) && !duel.Choose(1, 1 - b) && !duel.SealA && !duel.SealB, code + " wrong");
            Check(!duel.Transfer(answer) && duel.Choose(0, a) && !duel.Transfer(answer), code + " early");
            Check(!duel.Choose(1, 1 - b) && duel.SealA && !duel.SealB && duel.Choose(1, b), code + " retry");
            for (int i = 0; i < 3; i++)
                if (i != answer) Check(!duel.Transfer(i) && !duel.Complete, code + " wrong transfer");
            Check(duel.Transfer(answer) && duel.Complete && !duel.Transfer(answer) && duel.Turns == 0, code + " finish");
        }
    }
}
