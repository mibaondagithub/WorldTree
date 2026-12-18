using System;
using WorldTree;

internal static class CheckPack6
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception("Pack6 " + message);
    }

    internal static void Run()
    {
        foreach (bool b in new[] { false, true })
            Check(RunPack6.Run(null, b) == null && RunPack6.Run("1.5", b) == null, "unsupported");

        Read("1.6", false, 0.5, "", 0, "全4種のうち共通は2種。ジャカード指数は2/4", "東島ABC|西島ABD|共通2種|全4種|2/4");
        Read("1.6", true, 1, "", 0, "全3種のうち共通は3種。ジャカード指数は3/3", "東島ABC|西島ABC|共通3種|全3種|3/3");
        Read("2.6", false, 10, "個", 0, "上段3・4、下段2・1。行の和は7・3、列の和は5・5", "左上3個|右上4個|左下2個|右下1個|行和7・3|列和5・5");
        Read("2.6", true, 10, "個", 0, "上段4・3、下段1・2。行の和は7・3、列の和は5・5", "左上4個|右上3個|左下1個|右下2個|行和7・3|列和5・5");
        Read("3.1", false, 4, "N・cm", 6, "左は4N・cm、右は6N・cmで右が下がる", "左2N|2cm|左4N・cm|右3N|2cm|右6N・cm");
        Read("3.1", true, 6, "N・cm", 6, "左は6N・cm、右は6N・cmでつり合う", "左2N|3cm|左6N・cm|右3N|2cm|右6N・cm");
        Read("4.4", false, 2, "個", 0, "幅5mm以上の大粒は3個のうち2個", "5mm以上|4mm×|5mm○|6mm○|大粒2個");
        Read("4.4", true, 1, "個", 0, "幅6mm以上の大粒は3個のうち1個", "6mm以上|4mm×|5mm×|6mm○|大粒1個");
        Read("5.6", false, 5, "票", 0, "首位の赤は11票中5票。過半数は6票以上で、決選投票へ", "赤5票|青4票|黄2票|全11票|過半数6票|決選投票へ");
        Read("5.6", true, 6, "票", 0, "首位の赤は11票中6票。過半数は6票以上で、赤が当選", "赤6票|青4票|黄1票|全11票|過半数6票|赤が当選");
        Read("6.4", false, 0, "", 0, "赤50と青50の明度差は0。白黒では境目が消える", "赤の明度50|青の明度50|明度差0|境目が消える");
        Read("6.4", true, 30, "", 0, "赤50と青80の明度差は30。白黒では境目が残る", "赤の明度50|青の明度80|明度差30|境目が残る");

        Context("1.6", "DATA", "double", 1);
        Context("2.6", "DATA", "same", 2);
        Context("3.1", "QUANT", "other", 0);
        Context("4.4", "RULE", "elements", 1);
        Context("5.6", "RULE", "elements", 2);
        Context("6.4", "FORM", "elements", 0);
    }

    static void Read(string code, bool b, double value, string unit, double rest, string facts, string cells)
    {
        string id = code + (b ? " B" : " A");
        var r = RunPack6.Run(code, b);
        Check(r != null && r.Value == value && r.Unit == unit && r.Rest == rest && r.Verdict == "", id + " metric");
        Check(r.Facts == facts && r.Facts.Length <= 35, id + " facts");
        Check(r.Cells.Length >= 2 && r.Cells.Length <= 6 && string.Join("|", r.Cells) == cells, id + " playback");
        foreach (string cell in r.Cells) Check(cell.Length <= 7, id + " length");
        var repeat = RunPack6.Run(code, b);
        Check(repeat.Cells != r.Cells && string.Join("|", repeat.Cells) == cells && repeat.Facts == facts &&
            repeat.Value == value && repeat.Rest == rest && repeat.Unit == unit, id + " repeat");
    }

    static void Context(string code, string kind, string change, int answer)
    {
        var p = new InquiryProfile { fieldCode = code, profileId = "inq." + code + ".v1", labKind = kind };
        Check(CaseStudy.Compare(p, RunPack6.Run(code, false), RunPack6.Run(code, true), out var text) == change, code + " compare");
        if(code=="2.6")Check(text.Contains("A 行和7・3 / 列和5・5")&&text.Contains("B 行和7・3 / 列和5・5"),"both projections");
        if(code=="3.1")Check(text.Contains("左 4N・cm → 6N・cm")&&text.Contains("右 6N・cm → 6N・cm"),"two moments");
        if(code=="6.4")Check(RunPack6.BlueLight(false)==RunPack6.RedLight&&RunPack6.BlueLight(true)-RunPack6.RedLight==30,"grey boundary");
        for (int a = 0; a < 2; a++)
        for (int b = 0; b < 2; b++)
        {
            var duel = new InquiryDuel(p.profileId, "d6-" + code + "-" + a + b, a, b, new[] { answer });
            Check(!duel.Choose(0, 1 - a) && !duel.Choose(1, 1 - b) && !duel.SealA && !duel.SealB, code + " wrong cards");
            Check(!duel.Transfer(answer) && duel.Choose(0, a) && !duel.Transfer(answer), code + " early transfer");
            Check(!duel.Choose(1, 1 - b) && duel.SealA && !duel.SealB && duel.Choose(1, b), code + " retry");
            for (int i = 0; i < 3; i++)
                if (i != answer) Check(!duel.Transfer(i) && !duel.Complete, code + " wrong transfer");
            Check(duel.Transfer(answer) && duel.Complete && !duel.Transfer(answer) && duel.Turns == 0, code + " finish");
        }
    }
}
