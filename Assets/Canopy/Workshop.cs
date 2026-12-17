using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    public sealed partial class Journey
    {
        int dialA,dialB;
        bool checkedDials;
        void ResetExhibit(){dialA=dialB=0;checkedDials=false;}
        void ExhibitAction(string id)
        {
            if(id=="labcheck")
            {
                var test=Exhibit.Play(Area,dialA,dialB);
                checkedDials=true;
                if(test.Solved)
                {
                    if(logbook.badges[Area]==0)Cue("win");
                    logbook.badges[Area]=1;
                }
                else Cue("loss");
                return;
            }
            if(id=="labreset")ResetExhibit();
            if(id=="labprev"||id=="labnext")
            {
                chosen=Canopy.At(Canopy.Wrap(Area+(id=="labnext"?1:-1)),Elevation);
                ResetExhibit();
            }
            if(id.StartsWith("labA"))dialA=int.Parse(id.Substring(4));
            if(id.StartsWith("labB"))dialB=int.Parse(id.Substring(4));
            checkedDials=false;
        }
        void DrawExhibit(float x,float y)
        {
            Exhibit model=Exhibit.Play(Area,dialA,dialB);
            Banner("木霊の体験工房",Course.name+"　　印 "+logbook.AwardCount()+" / 42",x,y);
            ui.Frame(x,y-10,1080,591);
            ui.Left(model.Name,x-498,y-244,iqFlags==0?724:571,62,30,Ink,true);
            string status=logbook.badges[Area]>0?"★ 体験の印":"条件を変えてみよう";
            ui.Label(status,x+(iqFlags==0?360:205),y-244,iqFlags==0?264:211,52,20,logbook.badges[Area]>0?Tea:Muted);
            if(iqFlags!=0)ui.Button("inq.open","探究する",x+419,y-245,175,54,20,1);
            ui.Rule(x,y-204,970,Amber);
            Body(model.Brief,x-264,y-107,466,156,21);
            for(int k=0;k<2;k++)
            {
                var values=k==0?model.First:model.Second;
                ui.Left(values[0],x-493,y-16+109*k,452,36,19,Muted);
                for(int i=0;i<3;i++)Chip((k==0?"labA":"labB")+i,values[i+1],x-425+i*157,y+33+109*k,142,58,(k==0?dialA:dialB)==i,20);
            }
            ui.Box(x+240,y,510,357,Night,15,0,Slate);
            DrawPlot(x+238,y-57,model);
            ui.Label(model.Note,x+240,y+118,454,92,18,Foam,false,TextAnchor.MiddleCenter,true);
            ui.Box(x,y+226,997,78,checkedDials&&model.Solved?C("D1E8D9"):C("F0E2C1"),14);
            ui.Left(checkedDials?(model.Solved?"発見":"再考"):"お題",x-469,y+226,83,58,21,checkedDials&&!model.Solved?Vermilion:Tea,true);
            ui.Left(checkedDials&&model.Solved?model.Reason:model.Task,x-373,y+226,847,71,20,Ink);
            ui.Button("labprev","前の工房",x-439,y+342,189,58,20,4);
            ui.Button("labnext","次の工房",x-227,y+342,189,58,20,4);
            ui.Button("labreset","最初に戻す",x-4,y+342,208,58,20,4);
            ui.Button("rdread","章を読む",x+211,y+342,186,58,20,0);
            ui.Button("labcheck","判定",x+425,y+342,203,63,23,1);
        }
        void DrawPlot(float x,float y,Exhibit m)
        {
            int peak=Max(1,Max(m.Amount[0],Max(m.Amount[1],m.Amount[2])));
            void Dot(float u,float v,Color col){ui.Circle(u,v,14,col);ui.Circle(u,v,22,A(col,.38f),1.6f);}
            if(Area==0||Area==31||Area==39)
            {
                int l=dialA+1,r=dialB+1;
                if(Area==0)
                {
                    for(int i=0;i<l;i++)
                        for(int j=0;j<r;j++)ui.Line(x-104,y-17+(i-(l-1)*.5f)*60,x+104,y-17+(j-(r-1)*.5f)*60,2.2f,A(Foam,.77f));
                    for(int i=0;i<l;i++)Dot(x-104,y-17+(i-(l-1)*.5f)*60,Gold);
                    for(int j=0;j<r;j++)Dot(x+104,y-17+(j-(r-1)*.5f)*60,Jade);
                }
                if(Area==31)
                {
                    ui.Line(x-104,y-89,x+104,y-89,2.4f,Foam);
                    for(int t=-1;t<=1;t+=2)
                    {
                        int n=t<0?l+1:r+1;
                        Vector2 Pt(int k)=>new Vector2(x+t*104+59*Sin(k*2*PI/n),y-30-59*Cos(k*2*PI/n));
                        for(int k=0;k<n;k++)
                            for(int j=0;j<k;j++)ui.Line(Pt(k).x,Pt(k).y,Pt(j).x,Pt(j).y,2.1f,Jade);
                        for(int k=0;k<n;k++)Dot(Pt(k).x,Pt(k).y,t<0?Gold:Jade);
                    }
                }
                if(Area==39)
                {
                    for(int i=0;i<3;i++)
                    {
                        float px=x+(i-1)*112;
                        ui.Circle(px,y-62,56,i<l?Jade:Slate);ui.Circle(px,y+3,56,2-i<r?Gold:Slate);
                        ui.Label(i<l?"○":"×",px,y-63,40,42,25,i<l?Night:Foam);
                        ui.Label(2-i<r?"○":"×",px,y+2,40,42,25,2-i<r?Night:Foam);
                        if(i<l&&2-i<r)ui.Star(px,y+54,22,Gold);
                    }
                }
                for(int i=0;i<3;i++)
                    ui.Label(m.Bars[i]+" "+m.Amount[i],x+(i-1)*151,y+98,143,52,18,Foam);
                return;
            }
            if(Area==6)
            {
                ui.Circle(x,y-14,158,Gold);
                ui.Circle(x-12,y-24,158f*(dialB+1)/(4+2*dialA),Night);
                for(int i=0;i<3;i++)
                    ui.Label(m.Bars[i]+" "+m.Amount[i],x+(i-1)*151,y+98,143,52,18,Foam);
                return;
            }
            if(Area==40)
            {
                for(int i=0;i<2;i++)
                {
                    int span=m.Amount[2],cycle=m.Amount[i];
                    float v=y-64+i*74;
                    ui.Line(x-197,v,x+197,v,2,A(Foam,.58f));
                    for(int k=0;k<=span;k+=cycle)Dot(x-197+k*394f/span,v,i==0?Gold:Jade);
                }
                ui.Label("次に重なるのは "+m.Amount[2]+" 拍後",x,y+88,418,45,22,Foam);
                return;
            }
            for(int k=0;k<3;k++)
            {
                float v=y-66+k*77;
                var color=k==0?Gold:k==1?Jade:C("A0D1FF");
                ui.Left(m.Bars[k],x-214,v,141,51,17,Foam);
                ui.Box(x+38,v,206,17,A(Bright,.14f),8);
                float bar=206f*m.Amount[k]/peak;
                if(bar>0)ui.Box(x-65+bar*.5f,v,bar,17,color,Min(bar*.5f,8));
                ui.Label(m.Amount[k].ToString(),x+184,v,78,43,22,color,true);
            }
        }
    }
}
