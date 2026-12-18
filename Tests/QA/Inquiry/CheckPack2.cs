using System;
using WorldTree;

internal static class CheckPack2
{
    static void Check(bool condition, string context)
    {
        if (!condition) throw new Exception("Pack2 " + context);
    }

    internal static void Run()
    {
        Check(RunPack2.Run(null, false) == null && RunPack2.Run("1.2", true) == null, "unsupported");
        foreach (bool b in new[] { false, true })
        {
            Read("1.1", b, b ? 4 : 1, "個", b ? "白と青は8対12（約分すると2対3）、差は4個" : "白と青は2対3、差は1個",
                b ? "白8個" : "白2個", b ? "青12個" : "青3個");
            Read("2.8", b, b ? 2 : 3, " g/L", b ? "全体が3 Lで泥の濃度は2 g/L、総量は6 g" : "全体が2 Lで泥の濃度は3 g/L、総量は6 g",
                "泥6 g", b ? "全体3 L" : "全体2 L");
            Read("3.4", b, b ? 0 : 1, "", b ? "B班の夢の研究は保留。利用許可は未定" : "A班の夢の研究は次の審査へ。利用許可は未定",
                "目的一致", b ? "利用者不一致" : "利用者一致");
            Read("5.1", b, b ? 15 : 17, "回", b ? "的中8回、誤警報3回。正解は20回中15回" : "的中8回、誤警報1回。正解は20回中17回",
                "鐘あり10回", "鐘なし10回", b ? "正しく棄却7回" : "正しく棄却9回");
            Read("5.8", b, b ? 3 : 2, "", b ? "横顔の次に帆船が映る。視線の先は推測にすぎない" : "横顔の次に灯台が映る。視線の先は推測にすぎない",
                "1枚目は横顔", b ? "2枚目は帆船" : "2枚目は灯台");
        }

        Context("1.1", "QUANT", "other", 1);
        Context("2.8", "QUANT", "other", 2);
        Context("3.4", "RULE", "elements", 0);
        Context("5.1", "DATA", "other", 2);
        Context("5.8", "FORM", "elements", 1);
    }

    static void Read(string code, bool b, double value, string unit, string facts, params string[] tokens)
    {
        string id = code + (b ? " B" : " A");
        var r = RunPack2.Run(code, b);
        Check(r != null && r.Value == value && r.Unit == unit && r.Verdict == "", id + " metric");
        Check(r.Facts == facts && r.Facts.Length <= 35, id + " facts");
        Check(r.Cells.Length >= 2 && r.Cells.Length <= 6 && !Array.Exists(r.Cells, c => c.Length > 7), id + " cells");
        foreach (string token in tokens) Check(Array.IndexOf(r.Cells, token) >= 0, id + " " + token);
        var repeat = RunPack2.Run(code, b);
        Check(repeat.Facts == facts && repeat.Amount == r.Amount && repeat.Cells != r.Cells &&
            string.Join("|", repeat.Cells) == string.Join("|", r.Cells), id + " repeat");
    }

    static void Context(string code, string kind, string expected, int answer)
    {
        var profile = new InquiryProfile { fieldCode = code, profileId = "inq." + code + ".v1", labKind = kind };
        Check(CaseStudy.Compare(profile, RunPack2.Run(code, false), RunPack2.Run(code, true), out _) == expected, code);
        for (int a = 0; a < 2; a++)
        for (int b = 0; b < 2; b++)
        {
            var duel = new InquiryDuel(profile.profileId, "trial" + a + b, a, b, new[] { answer });
            Check(!duel.Choose(0, 1 - a) && !duel.Choose(1, 1 - b) && !duel.SealA && !duel.SealB, code + " wrong");
            Check(!duel.Transfer(answer) && duel.Choose(1, b) && !duel.Transfer(answer), code + " early");
            Check(!duel.Choose(0, 1 - a) && duel.SealB && !duel.SealA && duel.Choose(0, a), code + " retry");
            for (int i = 0; i < 3; i++)
                if (i != answer) Check(!duel.Transfer(i) && !duel.Complete, code + " distractor");
            Check(duel.Transfer(answer) && duel.Complete && !duel.Transfer(answer) && duel.Turns == 0, code + " finish");
        }
    }
}
