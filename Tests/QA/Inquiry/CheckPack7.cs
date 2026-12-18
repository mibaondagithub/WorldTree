using System;
using WorldTree;

internal static class CheckPack7
{
    static void Require(bool ok, string context)
    {
        if (!ok) throw new Exception("Pack7 " + context);
    }

    internal static void Run()
    {
        foreach (bool b in new[] { false, true })
            Require(RunPack7.Run(null, b) == null && RunPack7.Run("1.6", b) == null, "unsupported");

        Read("1.7", false, 0, "°", "星図の辺は3・5・4目盛り。稜線から時計回りに0°",
            "AB3目盛|BC5目盛|CA4目盛|稜線固定|辺AB0°");
        Read("1.7", true, 30, "°", "星図の辺は3・5・4目盛り。稜線から時計回りに30°",
            "AB3目盛|BC5目盛|CA4目盛|稜線固定|辺AB30°");
        Read("2.7", false, 8, "杯", "流出は前半8杯、後半2杯。最大8杯、合計10杯",
            "貯留0杯|前半8杯|後半2杯|最大8杯|合計10杯", rest: 2);
        Read("2.7", true, 5, "杯", "流出は前半5杯、後半5杯。最大5杯、合計10杯",
            "貯留3杯|前半5杯|後半5杯|最大5杯|合計10杯", rest: 5);
        Read("3.3", false, 40, "％", "延べ4回。住民10人のうち4人が利用し、利用率は40％",
            "各1回|延べ4回|実人数4人|住民10人|40％");
        Read("3.3", true, 40, "％", "延べ8回。住民10人のうち4人が利用し、利用率は40％",
            "各2回|延べ8回|実人数4人|住民10人|40％");
        Read("4.5", false, 40, "トンキロ", "前半20トンキロ、後半20トンキロで計40トンキロ",
            "2t×10km|20トンキロ|2t×10km|20トンキロ|計40トンキロ");
        Read("4.5", true, 30, "トンキロ", "前半20トンキロ、後半10トンキロで計30トンキロ",
            "2t×10km|20トンキロ|1t×10km|10トンキロ|計30トンキロ");
        Read("5.7", false, 16, "分", "市まで徒歩17分、船経由で16分。船が1分早い",
            "徒歩17分|桟橋まで6分|待ち6分|乗船4分|船経由16分|船が1分早い", trace: "出発0分|桟橋着6分|出航12分|市に到着16分");
        Read("5.7", true, 19, "分", "市まで徒歩17分、船経由で19分。船が2分遅い",
            "徒歩17分|桟橋まで6分|待ち9分|乗船4分|船経由19分|船が2分遅い", trace: "出発0分|桟橋着6分|出航15分|市に到着19分");
        Read("6.5", false, 2, "種", "西1と東1で共通の2種はAB。西から東へ伝わったかは記録がなく不明",
            "西1ABCD|東1ABE|共通AB|語り手不明|場所の詳細なし|伝播記録なし", verdict: "undecided");
        Read("6.5", true, 3, "種", "西1と東2で共通の3種はABC。西から東へ伝わったかは記録がなく不明",
            "西1ABCD|東2ABCE|共通ABC|語り手不明|場所の詳細なし|伝播記録なし", verdict: "undecided");

        Context("1.7", "FORM", "elements", 1);
        Context("2.7", "QUANT", "other", 2);
        Context("3.3", "DATA", "same", 0);
        Context("4.5", "QUANT", "other", 2);
        Context("5.7", "GRAPH", "elements", 0);
        Context("6.5", "SOURCE", "undecided", 1);
    }

    static void Read(string code, bool b, double value, string unit, string facts, string cells,
        double rest = 0, string trace = null, string verdict = "")
    {
        string id = code + (b ? " B" : " A");
        var r = RunPack7.Run(code, b);
        Require(r != null && r.Value == value && r.Unit == unit && r.Rest == rest && r.Verdict == verdict, id + " metric");
        Require(r.Facts == facts && facts.Length <= 35, id + " facts");
        Require(r.Cells.Length >= 2 && r.Cells.Length <= 6 && string.Join("|", r.Cells) == cells, id + " cells");
        foreach (string cell in r.Cells) Require(cell.Length <= 7, id + " cell width");
        Require(string.Join("|", r.Trace) == (trace ?? cells), id + " trace");
        var repeat = RunPack7.Run(code, b);
        Require(repeat.Cells != r.Cells && repeat.Trace != r.Trace && repeat.Facts == facts &&
            string.Join("|", repeat.Cells) == cells && string.Join("|", repeat.Trace) == (trace ?? cells) &&
            repeat.Value == value && repeat.Rest == rest && repeat.Unit == unit && repeat.Verdict == verdict, id + " repeat");
    }

    static void Context(string code, string kind, string change, int answer)
    {
        var profile = new InquiryProfile { fieldCode = code, profileId = "inq." + code + ".v1", labKind = kind };
        Require(CaseStudy.Compare(profile, RunPack7.Run(code, false), RunPack7.Run(code, true), out var text) == change, code + " compare");
        if(code=="2.7")Require(text.Contains("前半 8杯 → 5杯")&&text.Contains("後半 2杯 → 5杯")&&text.Contains("合計 10杯 → 10杯"),"runoff balance");
        for (int a = 0; a < 2; a++)
        for (int b = 0; b < 2; b++)
        {
            string id = "d7-" + code + "-" + a + b;
            var duel = new InquiryDuel(profile.profileId, id, a, b, new[] { answer });
            Require(!duel.Choose(0, 1 - a) && !duel.Choose(1, 1 - b) && !duel.SealA && !duel.SealB, id + " wrong cards");
            Require(!duel.Transfer(answer) && duel.Choose(0, a) && !duel.Transfer(answer), id + " premature transfer");
            Require(!duel.Choose(1, 1 - b) && duel.SealA && !duel.SealB && duel.Choose(1, b), id + " retry");
            for (int i = 0; i < 3; i++)
                if (i != answer) Require(!duel.Transfer(i) && !duel.Complete, id + " wrong transfer");
            Require(duel.Transfer(answer) && duel.Complete && !duel.Transfer(answer) && duel.Turns == 0, id + " completion");
        }
    }
}
