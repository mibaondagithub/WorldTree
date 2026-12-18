using System;
using UnityEngine;
using static WorldTree.Silk;

namespace WorldTree
{
    // A second, touch-driven look at the two immutable measurements. No
    // inference, progress changes or scene simulation occur on this page.
    public sealed partial class Journey
    {
        string LensTitle=>iqProfile.labKind switch{
            "GRAPH"=>iqProfile.fieldCode=="5.4"?"数え方をたどる":"道筋を再生","DATA"=>"集計表を開く","SOURCE"=>"証拠を並べる",
            "RULE"=>"条件をたどる","FORM"=>"重ねて見る",_=>"目盛りを比べる"};
        static string VerdictText(string value)=>value switch{
            "supported"=>"支持","contradicted"=>"反証","undecided"=>"保留",_=>""};
        string CellAt(Reading row)=>iqStep<row.Trace.Length?row.Trace[iqStep]:"—";
        void DrawLens(float x,float y)
        {
            string type=iqProfile.labKind;
            ui.Left(MethodName()+"　・　"+iqProfile.readoutJa,x-473,y-245,681,61,28,Ink,true);
            ui.Button("inq.fold","比較に戻る",x+371,y-245,227,56,21,2);
            ui.Rule(x,y-204,945,Amber);
            double max=Math.Max(Math.Abs(iqLabA.Value)+iqLabA.Rest,Math.Abs(iqLabB.Value)+iqLabB.Rest);
            if(iqProfile.fieldCode=="3.1")max=Math.Max(Math.Max(iqLabA.Value,iqLabA.Rest),Math.Max(iqLabB.Value,iqLabB.Rest));
            LensRow(x,y-100,false,type,iqLabA,iqProfile.variants[0],max);
            LensRow(x,y+94,true,type,iqLabB,iqStyle,max);
            ui.Rule(x,y+194,945,Amber);
            string which=CellAt(iqLabA)==CellAt(iqLabB)?"同じ記録":"異なる記録";
            if(iqProfile.fieldCode=="6.2")which="拍を数えよう";
            else if(iqProfile.fieldCode=="2.11")which="一枠ずつ比較";
            else if(type=="SOURCE")which="資料を確かめる";
            else if(type=="FORM")which=CellAt(iqLabA)==CellAt(iqLabB)?"一致する部分":"違う部分";
            ui.Left((iqStep+1)+" / "+StepCount+"　"+which,x-471,y+235,304,64,20,Violet,true);
            ui.Label("A　"+CellAt(iqLabA),x+3,y+235,321,70,24,Slate,true,TextAnchor.MiddleCenter,true);
            ui.Label("B　"+CellAt(iqLabB),x+319,y+235,307,70,24,Tea,true,TextAnchor.MiddleCenter,true);
            ui.Button("inq.before","〈　前へ",x-361,y+349,257,61,23,4);
            ui.Button(iqReplay?"inq.hold":"inq.replay",iqReplay?"ここで止める":"初めから再生",x,y+349,324,65,23,1);
            ui.Button("inq.after","次へ　〉",x+361,y+349,257,61,23,4);
        }
        void LensRow(float x,float y,bool second,string type,Reading row,string label,double max)
        {
            var ink=second?Tea:Slate;
            ui.Box(x,y,963,180,second?Mist:Sand,16);
            ui.Circle(x-433,y-42,54,ink);
            ui.Label(second?"B":"A",x-433,y-42,51,52,26,Foam,true);
            bool chart=iqProfile.fieldCode=="1.7",runoff=iqProfile.fieldCode=="2.7";
            ui.Left(label,x-385,y-59,chart?258:408,52,20,Ink,true);
            if(chart)
            {
                // Positive clockwise angle in the y-down screen coordinates.
                float a=(float)row.Value*Mathf.Deg2Rad;
                var start=new Vector2(x-90,y-30);
                var b=start+33*new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                var c=start+44*new Vector2(Mathf.Sin(a),-Mathf.Cos(a));
                ui.Line(x-112,start.y,x-14,start.y,2,Muted);
                ui.Line(start.x,start.y,b.x,b.y,3,ink);
                ui.Line(start.x,start.y,c.x,c.y,3,ink);
                ui.Line(b.x,b.y,c.x,c.y,3,ink);
                ui.Star(start.x,start.y,15,Amber);ui.Star(b.x,b.y,15,Amber);ui.Star(c.x,c.y,15,Amber);
            }
            ui.Left(row.Facts,x+29,y-52,426,66,20,ink);
            bool tones=iqProfile.fieldCode=="6.4",twoArms=iqProfile.fieldCode=="3.1";
            bool bars=type=="QUANT"||type=="DATA"||tones;
            if(bars)
            {
                float width=(float)(Math.Abs(row.Value)/Math.Max(.00001,max))*517;
                bool cord=iqProfile.fieldCode=="2.5";
                if(tones)
                {
                    // Paint the two grey areas edge-to-edge; no outlines or gap.
                    float r=RunPack6.RedLight*.01f,b=RunPack6.BlueLight(second)*.01f;
                    ui.Box(x-125,y-7,514,32,new Color(r,r,r));
                    ui.Box(x+3.5f,y-7,257,32,new Color(b,b,b));
                }
                else if(twoArms)
                {
                    float left=250f*(float)(row.Value/max),right=250f*(float)(row.Rest/max);
                    ui.Box(x-125,y-7,508,22,A(ink,.14f),5);
                    ui.Box(x-125-left/2,y-7,left,20,ink);
                    ui.Box(x-125+right/2,y-7,right,20,Amber);
                    ui.Box(x-125,y-7,3,32,Ink);
                }
                else if(WheelStudy||cord||runoff)
                    InquiryArt.Power(ui,new Rect(x-382,y-18,517,22),row.Value,row.Rest,max);
                else
                {
                    ui.Box(x-123.5f,y-7,517,19,A(ink,.13f),5);
                    bool signed=iqLabA.Value<0||iqLabB.Value<0;
                    if(signed)width*=.5f;
                    float zero=signed?x-123.5f:x-382;
                    if(width>.5f)ui.Box(zero+Mathf.Sign((float)row.Value)*width/2,y-7,width,19,row.Value<0?Violet:ink,5);
                    for(int j=1;j<10;j++)ui.Box(x-382+51.7f*j,y-7,2,16,A(Foam,.66f));
                    if(signed)ui.Box(zero,y-7,3,29,Ink);
                }
                ui.Label(runoff?"前半 "+row.Amount+"　後半 "+Reading.Number(row.Rest)+row.Unit:
                    tones?"白黒　・　明度差 "+row.Amount:twoArms?"左 "+row.Amount+"　右 "+Reading.Number(row.Rest)+row.Unit:
                    iqProfile.fieldCode=="2.6"?"総数 "+row.Amount:cord?"戻り "+row.Amount+"　残り "+Reading.Number(row.Rest)+"cm":
                    WheelStudy?row.Amount+"　残り "+Reading.Number(row.Rest)+" W":row.Amount,
                    x+299,y-6,301,40,21,ink,true);
            }
            if(type=="SOURCE")
            {
                string state=VerdictText(row.Verdict);
                ui.Box(x-433,y+33,78,44,ink,8);
                ui.Label(state,x-433,y+33,75,43,20,Foam,true);
            }
            float step=840f/StepCount;
            float cy=y+(bars?47:31);
            bool nodes=type=="GRAPH",form=type=="FORM";
            if(nodes)ui.Line(x-381+step*.5f,cy,x-381+step*(row.Trace.Length-.5f),cy,4,A(ink,.62f));
            for(int j=0;j<StepCount;j++)
            {
                float cx=x-381+step*(j+.5f);
                bool active=j==iqStep,empty=j>=row.Trace.Length;
                string value=empty?"—":row.Trace[j];
                bool same=j<iqLabA.Trace.Length&&j<iqLabB.Trace.Length&&iqLabA.Trace[j]==iqLabB.Trace[j];
                var face=active?ink:empty?A(ink,.08f):Foam;
                var fg=active?Foam:empty?Muted:Ink;
                float w=step-(nodes?23:8),h=bars?58:73;
                if(nodes&&j>0&&!empty)ui.Label("›",cx-step/2,cy,20,36,22,ink,true);
                if(form&&same&&!active)face=A(Tea,.11f);
                ui.Box(cx,cy,w,h,face,nodes?24:9);
                if(active)ui.Star(cx,cy-h/2,14,Amber);
                if(type=="RULE"&&!empty)
                {
                    ui.Label((j+1).ToString(),cx,cy-19,w-7,25,15,active?Gold:Tea,true);
                    ui.Label(value,cx,cy+10,w-6,47,20,fg,true,TextAnchor.MiddleCenter,true);
                }
                else ui.Label(value,cx,cy,w-7,h-7,21,fg,true,TextAnchor.MiddleCenter,true);
                if(form&&!same&&!empty)ui.Box(cx,cy+h/2-4,w-16,4,Amber,2);
            }
        }
    }
}
