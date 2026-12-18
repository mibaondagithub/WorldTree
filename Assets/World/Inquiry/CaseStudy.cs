using System;
using System.Globalization;

namespace WorldTree
{
    // Frozen evidence, not a score. Only the domain runners construct these.
    internal sealed class Reading
    {
        internal readonly string Facts,Unit,Verdict;
        internal readonly double Value,Rest;
        internal readonly string[] Cells,Trace;
        internal Reading(string facts,double value,string unit,string[] cells,string verdict="",double rest=0,string[] trace=null)
        {
            if(string.IsNullOrWhiteSpace(facts)||facts.Length>119||unit==null||cells==null||cells.Length==0||cells.Length>8||
                double.IsNaN(value)||double.IsInfinity(value)||double.IsNaN(rest)||double.IsInfinity(rest)||
                Array.Exists(cells,c=>string.IsNullOrEmpty(c)||c.Length>12))throw new ArgumentException("Inquiry domain");
            Trace=trace??cells;
            if(Trace.Length<1||Trace.Length>8||Array.Exists(Trace,string.IsNullOrEmpty))throw new ArgumentException("Trace");
            Facts=facts;Value=value;Unit=unit;Cells=cells;Verdict=verdict;Rest=rest;
        }
        internal static string Number(double d)=>d.ToString("0.###",CultureInfo.InvariantCulture);
        internal string Amount=>Number(Value)+Unit;
    }
    internal static class CaseStudy
    {
        internal const string Codes="ABDEFGHI";
        internal static readonly string[] Changes={"half","same","double","other","supported","contradicted","undecided","elements"};
        internal static readonly string[] Meaning={"半分","同じ","2倍","それ以外の変化","資料が支持","資料が反証","資料だけでは決まらない","形や要素の差"};
        internal static Reading Wheel(double flow,double head,double eff)
        {
            if(!WheelModel.Try(flow,head,eff,out double all,out double axis,out double rest))return null;
            var a=Reading.Number(all);var s=Reading.Number(axis);var t=Reading.Number(rest);
            return new Reading("入力 "+a+" W　軸 "+s+" W　残り "+t+" W",axis," W",new[]{a,s,t},"",rest);
        }
        internal static Reading Run(string code,string variantId)
        {
            if(string.IsNullOrEmpty(variantId)||variantId.Length!=1)return null;
            int k=Codes.IndexOf(variantId,StringComparison.Ordinal);
            if(k<0)return null;
            if(code=="1.3")
                return Wheel(k==3?2:k==4?6:4,k==1?1.5:k==2?4.5:3,k==5?0:k==6?50:k==7?100:75);
            if(k>1)return null;
            if(code=="2.1")
            {
                int x=k==0?2:4;
                double right=12*x/6.0,left=12-right;
                string l=Reading.Number(left),r=Reading.Number(right);
                return new Reading("左 "+l+" N　右 "+r+" N　合計 "+Reading.Number(left+right)+" N",right," N",
                    new[]{"左 "+l,"距離 "+x+" m","右 "+r});
            }
            return RunPack1.Run(code,k==1)??RunPack2.Run(code,k==1)??RunPack3.Run(code,k==1)??RunPack4.Run(code,k==1)??RunPack5.Run(code,k==1)??RunPack6.Run(code,k==1)??RunPack7.Run(code,k==1);
        }
        internal static string Compare(InquiryProfile p,Reading a,Reading b,out string comparison)
        {
            string tag;
            if(p.labKind=="QUANT"||p.labKind=="DATA")
            {
                double? ratio=a.Value==0?(double?)null:b.Value/a.Value;
                tag=a.Value==b.Value?"same":ratio==.5?"half":ratio==2?"double":"other";
                string differenceUnit=b.Unit=="％"||b.Unit=="%"?"ポイント":b.Unit;
                comparison=p.readoutJa+"　"+a.Amount+" → "+b.Amount+"　増減 "+(b.Value>a.Value?"+":"")+Reading.Number(b.Value-a.Value)+differenceUnit+
                    (ratio.HasValue?"　Aの"+Reading.Number(ratio.Value)+"倍":"　倍率なし");
                if(p.fieldCode=="2.5")
                    comparison="戻り "+a.Amount+" → "+b.Amount+"　残り "+Reading.Number(a.Rest)+"cm → "+Reading.Number(b.Rest)+"cm";
                if(p.fieldCode=="2.6")
                    comparison="A "+a.Cells[4]+" / "+a.Cells[5]+"　→　B "+b.Cells[4]+" / "+b.Cells[5];
                if(p.fieldCode=="3.1")
                    comparison="左 "+a.Amount+" → "+b.Amount+"　右 "+Reading.Number(a.Rest)+a.Unit+" → "+Reading.Number(b.Rest)+b.Unit;
                if(p.fieldCode=="2.7")
                    comparison="前半 "+a.Amount+" → "+b.Amount+"　後半 "+Reading.Number(a.Rest)+a.Unit+" → "+Reading.Number(b.Rest)+b.Unit+
                        "　合計 "+Reading.Number(a.Value+a.Rest)+a.Unit+" → "+Reading.Number(b.Value+b.Rest)+b.Unit;
            }
            else
            {
                tag=p.labKind=="SOURCE"?b.Verdict:a.Facts==b.Facts?"same":"elements";
                comparison=p.readoutJa+"　"+a.Facts+" → "+b.Facts;
            }
            int i=Array.IndexOf(Changes,tag);
            if(i<0)throw new InvalidOperationException("Bad comparison");
            string word=tag=="elements"?p.labKind switch{
                "GRAPH"=>"道筋や状態が変化","RULE"=>"規則の適用結果が変化",_=>"形や要素の差"}:Meaning[i];
            comparison+="　（"+word+"）";
            return tag;
        }
    }
}
