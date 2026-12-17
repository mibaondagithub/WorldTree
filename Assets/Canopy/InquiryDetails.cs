using UnityEngine;
using static WorldTree.Silk;
using static WorldTree.Filigree;

namespace WorldTree
{
    public sealed partial class Journey
    {
        void StudyMaterial(float x,float y)
        {
            string method=iqProfile.labKind switch{
                "GRAPH"=>"順にたどろう。近くても道があるとは限らない。",
                "DATA"=>"誰を数えた？　記録のないところも確かめよう。",
                "RULE"=>"どの条件が当てはまるか、一つずつ確かめよう。",
                "QUANT"=>"単位と、変えずにおいた量にも目を向けよう。",
                "FORM"=>iqProfile.fieldCode=="2.2"?"同じ時刻の測定点を上下に並べて、高さを比べよう。":"変えた箇所を探そう。見え方や感じ方は人それぞれだよ。",
                "SOURCE"=>"資料にある事実と、そこからの読みを分けよう。",
                _=>""};
            ui.Left(iqProfile.objectJa,x-470,y-245,633,66,30,Ink,true);
            ui.Label(MethodName()+"　・　"+ShortSteps[IqLevel],x+302,y-245,365,62,21,Tea);
            ui.Rule(x,y-202,935,Amber);
            ui.Left(IqLevel<2?iqProfile.detailJa:iqProfile.questionJa,x-461,y-158,924,76,23,Ink,true);
            for(int i=0;i<2;i++)
            {
                float u=x+(i==0?-240:240);
                ui.Box(u,y-66,469,97,i==0?Sand:Mist,12);
                ui.Circle(u-195,y-66,48,i==0?Slate:Tea);
                ui.Label(i==0?"A":"B",u-195,y-66,50,46,23,Foam,true);
                ui.Left(iqProfile.variants[i],u-153,y-66,366,85,21,Ink);
            }
            ui.Left("記録　・　"+iqProfile.fieldCode+"　"+iqProfile.readoutJa,x-463,y+13,937,44,20,Tea,true);
            ui.Left(iqProfile.sourceJa,x-462,y+89,931,109,23,Ink);
            ui.Rule(x,y+156,924,Amber);
            string detail=IqLevel<2?method:IqLevel<5?"比べるもの　"+iqProfile.readoutJa+"　　"+method:
                "前提を変えたら？　"+iqProfile.assumptionJa;
            ui.Left(detail,x-462,y+214,928,95,21,Violet);
            ui.Button("inq.resume",iqReturn==InquiryPage.Observe?"展示に戻る":"実験に戻る",x,y+348,375,62,23,1);
        }
    }
}
