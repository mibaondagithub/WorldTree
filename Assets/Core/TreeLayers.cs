using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;
using static WorldTree.Filigree;

namespace WorldTree
{
    public sealed partial class Journey
    {
        // A map is a read-only projection of a journey. Build the lesson view once
        // per visit so orbit, zoom and annotation settings cannot change scores.
        readonly int[] chapterCount=new int[4];
        readonly bool[] needsReview=new bool[4];
        readonly HashSet<string> lastSeen=new HashSet<string>();
        static readonly string[] stops={"草原","木の橋","水車","見晴らしの丘"};
        static readonly float[] roadZ={-5,30,48,79};
        static readonly string[] shortNames={"時間","長さ","速さ","道のり"};
        bool smallLabels;
        int advice=-1,remedial=-1;
        void ReadProgress()
        {
            advice=remedial=-1;
            Array.Clear(needsReview,0,4);
            lastSeen.Clear();
            for(int i=0;i<4;i++)
            {
                chapterCount[i]=0;
                foreach(string id in units[i])if(trials.Explain(id)!=null)chapterCount[i]++;
            }
            // The most recent attempt per question decides whether it still needs work.
            for(int k=history.Count-1;k>=0;k--)
            {
                var attempt=history[k];
                int ch=Guide.Topic(attempt.questionId);
                if(ch<0)continue;
                if(!lastSeen.Add(attempt.questionId))continue;
                if(attempt.correct)continue;
                needsReview[ch]=true;
                if(remedial>=0)continue;
                remedial=ch;
                advice=Guide.Retrieve(attempt.questionId,LabelFor(attempt,trials.Get(attempt.questionId)));
            }
            if(advice<0)
                for(int i=0;i<4;i++)if(chapterCount[i]<units[i].Length){advice=i;break;}
        }

        string StudyPlan => advice<0 ? "全12問を解きました。\n試験や、谷の探索を楽しもう。"
            : remedial>=0 ? "もう一度考えたい問題は\nまちがいノートから開けます。"
            : "次の一歩　"+titles[advice]+"\n手帳の第 "+(advice+1)+" 章へ。";

        void Direction(float a,float y,float b,Color color)
        {
            ui.Line(a,y,b-4,y,2.6f,color);
            ui.Icon("arrow",b-9,y,11,color);
        }
        void SpaceMark(float x,float y,bool on,bool focusHere)
        {
            if(focusHere)ui.Circle(x,y,30,Gold,1.8f);
            ui.Shape(Form.Diamond,x,y,19,19,Night);
            ui.Shape(Form.Diamond,x,y,18,18,on?Jade:Foam,0,on?0:1.8f);
        }
        void LessonMark(int n,float x,float y,float width)
        {
            bool done=chapterCount[n]==units[n].Length;
            bool red=needsReview[n],next=advice==n;
            var line=red?C("FFB394"):next?Gold:done?Jade:C("8EA7BD");
            ui.Box(x,y,width,40,red?C("663D40"):done?Tea:Slate,14);
            ui.Box(x,y,width,40,line,14,(red||next)?2.2f:1.3f);
            string badge=red?"!  ":next?"◆ ":done?"★ ":"";
            ui.Label(badge+titles[n]+"   "+chapterCount[n]+"/"+units[n].Length,x,y-1,width-8,39,18,red||next?line:Foam);
        }
        void HintStrip(float x,float y,float width)
        {
            var here=actor.position.z;
            float size=width*.47f;
            ui.Box(x,y,width,108,A(Night,.92f),20);
            ui.Box(x,y,width,108,A(Gold,.66f),20,1.4f);
            if(climbing&&filter!=2){CrownStrip(x,y,width);return;}
            switch(filter)
            {
                case 1: // The actual centreline elevation, including both ramps of the bridge.
                    float RoadX(float z)=>x-size*.82f+size*1.64f*InverseLerp(-5,79,z);
                    float RoadY(float z)=>y-4-valley.Height(0,z)*3.4f;
                    float prev=-5;
                    for(int k=1;k<=42;k++)
                    {
                        float z=-5+2*k;
                        ui.Line(RoadX(prev),RoadY(prev),RoadX(z),RoadY(z),3,z>40?Jade:Gold);
                        prev=z;
                    }
                    for(int i=0;i<4;i++)
                    {
                        float s=roadZ[i],px=RoadX(s);
                        ui.Circle(px,RoadY(s),8,Foam);
                        ui.Label(stops[i],px,y+26,152,42,18,Foam);
                    }
                    ui.Circle(RoadX(here),RoadY(Clamp(here,-5,79)),24,Gold,2);
                    ui.Star(RoadX(here),RoadY(Clamp(here,-5,79)),16,Gold);
                    break;
                case 2:
                    for(int i=0;i<6;i++)
                    {
                        float px=x+size*(i-2.5f)/3f;
                        bool selected=focus==i || focus>=6 && i==0;
                        Color hue=selected?Gold:i==0?Jade:Foam;
                        ui.Circle(px,y-15,41,i==0?Tea:Slate);
                        ui.Circle(px,y-15,41,hue,selected?2.2f:1);
                        ui.Label((i+1).ToString(),px,y-16,45,42,21,hue);
                        ui.Label(Fields.Index[i].Length+" 分野",px,y+24,104,39,17,hue);
                        ui.Register("fieldPin"+i,px,y,size/3-4,94);
                    }
                    break;
                case 3:
                    float a=x-size*.69f,b=x,c=x+size*.69f;
                    float d=size*.544f;
                    ui.Line(a+d/2,y-24,b-d/2,y,2.3f,Gold);
                    ui.Line(a+d/2,y+24,b-d/2,y,2.3f,Gold);
                    ui.Icon("arrow",b-d/2-7,y,10,Gold);
                    Direction(b+d/2,y,c-d/2,Gold);
                    LessonMark(0,a,y-24,d);LessonMark(1,a,y+24,d);
                    LessonMark(2,b,y,d);LessonMark(3,c,y,d);
                    break;
                case 4:
                    for(int i=0;i<4;i++)
                    {
                        float px=x+(i-1.5f)*size*.5f;
                        if(i<3)ui.Line(px+14,y-16,px+size*.5f-14,y-16,2,A(Foam,.67f));
                        bool seen=i==0?markedMath:i==1?visitedBridge:i==2?atWheel:atRidge;
                        bool current=i==0?here<20:i==1?here>=20&&here<=40:i==2?here>40&&here<77:here>=77;
                        SpaceMark(px,y-16,seen,current);
                        ui.Label(stops[i]+"  "+(seen?"到達":"未踏"),px,y+23,size*.5f-3,45,18,seen?Jade:Foam);
                    }
                    break;
                case 5:
                    string next=advice<0?"全問達成":"手帳　第 "+(advice+1)+" 章";
                    ui.Label(remedial>=0?"見直したいこと":"旅の目標",x-size*.53f,y-22,size*.83f,38,18,remedial>=0?C("FFB396"):Gold);
                    ui.Label(remedial>=0?titles[remedial]:objective,x-size*.53f,y+16,size*.86f,51,24,Bright,true);
                    Direction(x-32,y,x+32,Gold);
                    ui.Label(next,x+size*.53f,y-22,size*.86f,38,18,Jade);
                    ui.Label(advice<0?"自由に旅を続けよう":remedial==advice?"例題で確かめよう":titles[advice],x+size*.53f,y+16,size*.86f,51,24,Bright,true);
                    break;
                case 6:
                    float start=x-size*.70f,end=x+size*.70f;
                    for(int i=0;i<=1;i++)
                    {
                        float px=i==0?start:end;
                        ui.Circle(px,y-12,47,unlocked?Gold:Foam,2.6f);
                        ui.Circle(px,y-12,36,unlocked?Gold:Foam,1.2f);
                        if(unlocked)ui.Star(px,y-12,20,Jade);
                        ui.Label(i==0?"草原の門":"水車の前",px,y+27,153,35,18,Foam);
                    }
                    if(unlocked)Direction(start+37,y-12,end-37,Gold);
                    else for(int k=0;k<13;k++)ui.Circle(Lerp(start+44,end-44,k/12f),y-12,5,A(Foam,.74f));
                    ui.Label(unlocked?"開通　・　草原からの片道":"未開通　・　徒歩で行ける",x,y+20,size,42,19,unlocked?Gold:Foam);
                    break;
                default:
                    for(int i=0;i<4;i++)
                    {
                        float px=x+(i-1.5f)*size*.5f;
                        int n=units[i].Length;
                        var color=needsReview[i]?C("FFB394"):chapterCount[i]==n?Jade:Gold;
                        ui.Label((needsReview[i]?"!  ":"")+shortNames[i]+"  "+chapterCount[i]+"/"+n,px,y-17,size*.5f-10,39,20,color);
                        for(int j=0;j<n;j++)SpaceMark(px+(j-(n-1)*.5f)*26,y+17,j<chapterCount[i],false);
                    }
                    break;
            }
        }
    }
}
