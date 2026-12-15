using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    public sealed partial class Journey
    {
        const int PerLeaf=6;
        int leaf,member=-1;
        int Branch => focus<6 ? focus : 0;
        void ChooseBranch(int id)
        {
            focus=id;
            leaf=0;member=-1;
        }
        void SelectLayer(int id)
        {
            filter=id;
            leaf=0;member=-1;
        }
        void IndexStep(int step)
        {
            int n=Fields.Index[Branch].Length;
            member=(member+step+n)%n;
            leaf=member/PerLeaf;
        }
        void Catalog(float x,float y)
        {
            var list=Fields.Index[Branch];
            ui.Label("OECD  FORD  2015　／　第 "+(Branch+1)+" 枝",x,y-249,301,42,18,Gold);
            ui.Label(Beta.Fields[Branch],x,y-204,308,56,29,Bright,true);
            ui.Rule(x,y-168,268,Gold);
            if(member>=0)
            {
                var e=list[member];
                ui.Label(e.Code+"　"+e.Name,x,y-115,307,83,24,Jade,true,TextAnchor.MiddleCenter,true);
                ui.Star(x,y-53,15,Gold);
                ui.Label(Readable(e.Example),x,y+13,278,119,22,Bright,false,TextAnchor.MiddleCenter,true);
                if(e.Region<0)
                {
                    ui.Button("rdatlas","八つの高さを選ぶ",x,y+117,280,55,20,1);
                }
                else
                {
                    ui.Button("rdatlas","八つの高さを選ぶ",x,y+81,280,46,19,1);
                    ui.Button("showRegion",e.Region==6?"数学の草原の枝を見る":"物理の水路の枝を見る",x,y+138,280,50,18,1);
                }
                ui.Button("itemPrev","前の問い",x-74,y+193,130,48,18,4);
                ui.Button("itemNext","次の問い",x+74,y+193,130,48,18,4);
                ui.Button("itemClose","一覧に戻る",x,y+246,277,45,18,2);
                return;
            }
            ui.Label("大分類  6 / 6　・　小分類  42 / 42",x,y-138,310,40,17,Jade);
            int start=leaf*PerLeaf, count=Min(PerLeaf,list.Length-start);
            for(int i=0;i<count;i++)
            {
                var e=list[start+i];
                float ry=y-89+i*49;
                bool active=logbook.Total(Canopy.Bounds[Branch]+start+i)>0;
                string key="catalogRow"+i;
                ui.Box(x,ry,294,43,active?Tea:Slate,14);
                if(ui.Pressed==key || ui.Over==key)ui.Box(x,ry,294,43,Gold,14,1.8f);
                ui.Left(e.Code,x-133,ry,52,38,17,active?Bright:Gold);
                ui.Left(e.Name,x-79,ry-1,194,41,19,Bright);
                ui.Icon("arrow",x+126,ry,11,Gold);
                ui.Register(key,x,ry,294,46);
            }
            if(list.Length>PerLeaf)
            {
                ui.Button("turnLeaf",leaf==0?"次の頁　　1 / 2":"前の頁　　2 / 2",x,y+204,279,43,18,4);
            }
            else ui.Label("項目を押すと、問いが開きます。",x,y+201,304,43,17,Foam);
            ui.Label("探索と学習　42 分野 × 8 段階",x,y+249,310,36,18,Jade);
        }
    }
}
