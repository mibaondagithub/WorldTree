using UnityEngine;
using static WorldTree.Silk;
using static WorldTree.Filigree;

namespace WorldTree
{
    public sealed partial class Journey
    {
        InquiryProfile StudyProfile=>iqPage==InquiryPage.Detail&&iqReturn==InquiryPage.Observe?ObservedProfile:iqProfile;
        void StudyMaterial(float x,float y)
        {
            var profile=StudyProfile;
            int level=profile==iqProfile?IqLevel:InquiryRegistry.Leaf(canopy,profile.anchorLeaf)%8;
            string method=profile.labKind switch{
                "GRAPH"=>"順にたどろう。近くても道があるとは限らない。",
                "DATA"=>"何を数えた？　記録のないところも確かめよう。",
                "RULE"=>"どの条件が当てはまるか、一つずつ確かめよう。",
                "QUANT"=>"単位と、変えずにおいた量にも目を向けよう。",
                "FORM"=>profile.fieldCode=="2.2"?"同じ時刻の測定点を上下に並べて、高さを比べよう。":"変えた箇所を探そう。見え方や感じ方は人それぞれだよ。",
                "SOURCE"=>"資料にある事実と、そこからの読みを分けよう。",
                _=>""};
            ui.Left(profile.objectJa,x-470,y-245,633,66,30,Ink,true);
            ui.Label(MethodName()+"　・　"+ShortSteps[level],x+302,y-245,365,62,21,Tea);
            ui.Rule(x,y-202,935,Amber);
            ui.Left(level<2?profile.detailJa:profile.questionJa,x-461,y-158,924,76,23,Ink,true);
            for(int i=0;i<2;i++)
            {
                float u=x+(i==0?-240:240);
                ui.Box(u,y-66,469,97,i==0?Sand:Mist,12);
                ui.Circle(u-195,y-66,48,i==0?Slate:Tea);
                ui.Label(i==0?"A":"B",u-195,y-66,50,46,23,Foam,true);
                ui.Left(profile.variants[i],u-153,y-66,366,85,21,Ink);
            }
            ui.Left("記録　・　"+profile.fieldCode+"　"+profile.readoutJa,x-463,y+13,937,44,20,Tea,true);
            ui.Left(profile.sourceJa,x-462,y+89,931,109,23,Ink);
            ui.Rule(x,y+156,924,Amber);
            string detail=level<2?method:level<5?"比べるもの　"+profile.readoutJa+"　　"+method:
                "前提を変えたら？　"+profile.assumptionJa;
            ui.Left(detail,x-462,y+214,928,95,21,Violet);
            ui.Button("inq.resume",iqReturn==InquiryPage.Observe?"展示に戻る":"実験に戻る",x,y+348,375,62,23,1);
        }
    }
}
