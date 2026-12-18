using System;
using WorldTree;

internal static class CheckPack5
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception("Pack5 " + message);
    }

    internal static void Run()
    {
        foreach (bool b in new[] { false, true })
        {
            Check(RunPack5.Run(null, b) == null && RunPack5.Run("2.1", b) == null, "unsupported");
            Read("1.5", b, b ? -30 : 0, "mm", 0,
                b ? "流出が50mmの月は、貯水量の増減が-30mm" : "流出が20mmの月は、貯水量の増減が0mm",
                "降水30mm", "蒸発散10mm", b ? "流出50mm" : "流出20mm", b ? "増減-30mm" : "増減0mm");
            Read("2.5", b, b ? 3 : 4, "cm", b ? 1 : 0,
                b ? "放すと11cm。3cm戻り、残った伸びは1cm" : "放すと10cm。4cm戻り、残った伸びは0cm",
                "初め10cm", "最大14cm", b ? "放すと11cm" : "放すと10cm", b ? "戻り3cm" : "戻り4cm", b ? "残り1cm" : "残り0cm");
            Read("2.11", b, b ? 4 : 2, "秒", 0,
                b ? "ひと枠2秒なら、3番目が初めて光るのは4秒後" : "ひと枠1秒なら、3番目が初めて光るのは2秒後",
                "0秒に1番", b ? "2秒に2番" : "1秒に2番", b ? "4秒に3番" : "2秒に3番");
            Read("4.3", b, b ? 0.75 : 0.625, "", 0,
                b ? "判定の一致率は6/8。正解の基準がなく正答率は不明" : "判定の一致率は5/8。正解の基準がなく正答率は不明",
                "全8枚", "共に休息4枚", b ? "共にその他2枚" : "共にその他1枚", b ? "不一致2枚" : "不一致3枚", b ? "一致6/8" : "一致5/8");
            Read("5.5", b, b ? 1 : 0, "", 0,
                b ? "告知4日、証人1人。例外なしで「または」なら採択" : "告知4日、証人1人。例外なしで「かつ」なら保留",
                "告知4日○", "証人1人×", b ? "または" : "かつ", "例外なし", b ? "採択" : "保留");
            Read("6.3", b, b ? 0 : 1, "", 0,
                b ? "両段に賛成は1人。過半数は2人以上で、案は否決" : "上段は2票、下段は2票。過半数は2人以上で、案は可決",
                "上段2票", "下段2票", "両段1人", b ? "人ごとに集計" : "段ごとに集計", b ? "否決" : "可決");
        }

        Context("1.5", "QUANT", "other", 1);
        Context("2.5", "DATA", "other", 2);
        Context("2.11", "GRAPH", "elements", 0);
        Context("4.3", "DATA", "other", 2);
        Context("5.5", "RULE", "elements", 0);
        Context("6.3", "RULE", "elements", 1);
    }

    static void Read(string code, bool b, double value, string unit, double rest, string facts, params string[] cells)
    {
        string id = code + (b ? " B" : " A");
        var r = RunPack5.Run(code, b);
        Check(r != null && r.Value == value && r.Unit == unit && r.Rest == rest && r.Verdict == "", id + " metric");
        Check(r.Facts == facts && facts.Length <= 35, id + " facts");
        Check(cells.Length >= 2 && cells.Length <= 6 && r.Cells.Length == cells.Length, id + " size");
        for (int i = 0; i < cells.Length; i++)
            Check(r.Cells[i] == cells[i] && cells[i].Length <= 7, id + " cell " + i);
        if (code == "2.11") Check(string.Join("|", r.Trace) == string.Join("|", cells), id + " trace");
        var again = RunPack5.Run(code, b);
        Check(again.Cells != r.Cells && again.Facts == facts && again.Value == value && again.Rest == rest &&
            again.Unit == unit && string.Join("|", again.Cells) == string.Join("|", cells), id + " repeat");
    }

    static void Context(string code, string kind, string change, int answer)
    {
        var p = new InquiryProfile { fieldCode = code, profileId = "inq." + code + ".v1", labKind = kind };
        Check(CaseStudy.Compare(p, RunPack5.Run(code, false), RunPack5.Run(code, true), out _) == change, code);
        for (int a = 0; a < 2; a++)
        for (int b = 0; b < 2; b++)
        {
            var duel = new InquiryDuel(p.profileId, "d5-" + code + "-" + a + b, a, b, new[] { answer });
            Check(!duel.Choose(0, 1 - a) && !duel.Choose(1, 1 - b) && !duel.SealA && !duel.SealB, code + " wrong cards");
            Check(!duel.Transfer(answer) && duel.Choose(0, a) && !duel.Transfer(answer), code + " early transfer");
            Check(!duel.Choose(1, 1 - b) && duel.SealA && !duel.SealB && duel.Choose(1, b), code + " retry");
            for (int i = 0; i < 3; i++)
                if (i != answer) Check(!duel.Transfer(i) && !duel.Complete, code + " wrong transfer");
            Check(duel.Transfer(answer) && duel.Complete && !duel.Transfer(answer) && duel.Turns == 0, code + " finish");
        }
    }
}
