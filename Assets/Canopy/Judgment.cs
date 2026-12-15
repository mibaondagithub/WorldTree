using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    public sealed partial class Journey
    {
        int selectedQuestion,picked,trialIndex,trialHits,reviewIndex,adorn=-1;
        bool newBell;
        bool aid,showWork,firstLight,finalReport,trialPass,showAll;
        int[] schedule;
        readonly int[] responses=new int[5];
        readonly List<int> reviews=new List<int>();
        Canopy.Problem Current=>canopy.Question(selectedQuestion);
        bool Paired=>schedule!=null;
        int CurrentField=>selectedQuestion/24;
        int CurrentLeaf=>selectedQuestion/3;
        int FirstUnsolved()
        {
            for(int i=0;i<3;i++)if(logbook.Error(chosen*3+i))return i;
            for(int i=0;i<3;i++)if(!logbook.Earned(chosen*3+i))return i;
            return 0;
        }
        void ResetSheet()
        {
            windExam=newBell=false;
            schedule=null;
            trialIndex=trialHits=0;
            aid=showWork=firstLight=finalReport=trialPass=false;
            picked=-1;adorn=-1;
            ResetExhibit();
        }
        void ReadTopic()
        {
            ResetSheet();logbook.Study(chosen);Sheet(Desk.Lesson);
        }
        void StartLeaf(int k,bool test)
        {
            if(!test){schedule=null;windExam=false;}
            selectedQuestion=test?schedule[trialIndex]:chosen*3+k;
            showWork=aid=firstLight=finalReport=false;picked=-1;adorn=-1;
            Sheet(Desk.Duel);
        }
        void BeginPaired()
        {
            ResetSheet();
            schedule=logbook.Trial(canopy,chosen);
            StartLeaf(0,true);
        }
        void SubmitLeaf(int selection)
        {
            if(desk!=Desk.Duel||picked!=-1||(uint)selection>3)return;
            picked=selection;
            bool hit=selection==Current.key;
            if(Paired)
            {
                responses[trialIndex]=selection;
                if(hit)trialHits++;
                if(++trialIndex<5)
                {
                    if(windExam&&trialIndex==2)EnterWind(1);
                    else StartLeaf(0,true);
                    return;
                }
                // Only a completed assessment affects the travel record.
                for(int k=0;k<5;k++)logbook.Answer(canopy,schedule[k],responses[k],false);
                trialPass=logbook.FinishExam(canopy,chosen,trialHits);
                hit=trialHits>=4;
                newBell=hit&&windExam&&logbook.RingBell(chosen);
                Sheet(Desk.Trial);
            }
            else
            {
                firstLight=logbook.Answer(canopy,selectedQuestion,picked,aid);
                Sheet(Desk.Feedback);
            }
            if(climbing)ridges.Refresh(logbook);
            mood=hit?Mood.Win:Mood.Lose;moodUntil=now+1.42f;
            Cue(hit?"win":"loss");
        }
        // A definition card belongs to the current problem, not the source
        // of an interdisciplinary exam. No worked example or answer appears here.
        void DrawPremise(float x,float y)
        {
            var unit=canopy.Lesson(CurrentLeaf);
            int area=CurrentField;
            Banner("問題の前提",canopy.fields[area].name+"　・　"+ShortSteps[CurrentLeaf%8],x,y);
            ui.Frame(x,y-44,1080,524);
            ui.Keeper(canopy.fields[area].group,x-406,y-180,163,163);
            ui.Box(x-406,y-180,163,163,Gold,0,1.4f);
            ui.Left(unit.title,x-286,y-253,752,56,26,Tea,true);
            ui.Left(unit.idea,x-287,y-141,764,165,22,Ink);
            ui.Rule(x,y-45,957,Amber);
            ui.Left(Paired?"いまの問い　・　試験 "+(trialIndex+1)+" / 5":"いまの問い",x-480,y-9,939,51,20,Tea);
            ui.Left(Current.prompt,x-480,y+94,955,157,24,Ink);
            ui.Button("rdreturn","同じ問題に戻る",x,y+290,490,71,25,1);
        }
        void DrawProblem(float x,float y)
        {
            int f=CurrentField;
            string title=windExam?"雲鯨の問い":Paired?"二つの枝の総合試験":"木霊との知恵くらべ";
            string caption=canopy.fields[f].name+"　・　"+ShortSteps[CurrentLeaf%8];
            Banner(title,caption,x,y);
            ui.Frame(x,y-74,1080,465);
            ui.Keeper(canopy.fields[f].group,x-426,y-202,138,138);
            ui.Box(x-426,y-202,138,138,Amber,0,1.5f);
            ui.Button("rdterms","前提を読む",x-426,y-98,162,49,19,2);
            ui.Left(Paired?"試験　"+(trialIndex+1)+" / 5　　全問を終えてから採点":"問 "+(selectedQuestion%3+1)+" / 3　　"+Topic.title,
                x-322,y-254,785,45,21,Tea);
            ui.Left(Current.prompt,x-321,y-158,788,150,26,Ink);
            ui.Rule(x,y-66,934,Amber);
            for(int i=0;i<4;i++)
            {
                float c=x+(i%2==0?-250:250),v=y-4+i/2*96;
                string key="rdpick"+i;
                bool hover=ui.Over==key||ui.Pressed==key;
                ui.Box(c,v,477,81,hover?C("D3E9DB"):C("FFFCF0"),15);
                ui.Box(c,v,477,81,hover?Tea:C("D5C5A6"),15,hover?2.34f:1.39f);
                ui.Circle(c-203,v,39,hover?Tea:Slate);
                ui.Label((i+1).ToString(),c-203,v,36,36,21,Gold);
                ui.Left(Current.choices[i],c-169,v-1,385,74,22,Ink);
                ui.Register(key,c,v,477,83);
            }
            if(Paired)
            {
                ui.Frame(x,y+266,1070,159,true);
                ui.Left("この章の 3 問と、つながる枝の 2 問。4 問以上の正解でこの章の習得の星が灯ります。",x-479,y+237,960,66,21,Foam);
                ui.Left("途中で戻ると、この試験の解答は記録されません。",x-479,y+297,912,47,19,Gold);
            }
            else
            {
                ui.Frame(x,y+266,1070,173,true);
                if(aid)
                {
                    ui.Left("精霊の手紙　・　保存済みヒント",x-487,y+221,955,43,19,Jade);
                    ui.Left(Current.hint,x-487,y+281,963,82,22,Foam);
                }
                else
                {
                    ui.Left("正解すると、 "+Neighbor.name+" への転移門が開きます。",x-489,y+237,666,68,22,Gold);
                    ui.Left("分からないときは、精霊の手紙を読もう。",x-489,y+293,568,47,19,Foam);
                    ui.Button("rdaid","保存ヒントを読む",x+348,y+265,290,67,22,1);
                }
            }
        }
        void DrawJudgment(float x,float y)
        {
            bool ok=picked==Current.key;
            string label=canopy.fields[CurrentField].name+"　／　"+canopy.Lesson(CurrentLeaf).title;
            if(ok&&!finalReport)StoryTitle("勝利　・　枝が灯る",label,x,y);
            else if(finalReport)Banner("試験のふり返り",label,x,y);
            else
            {
                Banner("敗北　・　もう一度","",x,y);
                ui.Label(Course.name,x,y-355,290,48,20,Foam);
                ui.Button("rdspirit","精霊に質問する",x+308,y-354,239,54,20,1);
            }
            ui.Frame(x,y-17,1086,585);
            ui.Keeper(canopy.fields[CurrentField].group,x-435,y-207,137,137);
            ui.Box(x-435,y-207,137,137,Amber,1,1.6f);
            ui.Left(ok?(firstLight?"初正解　・　転移門が使えます":"正解　・　ふり返り"):"まちがいノートに記録しました",x-339,y-259,820,48,25,ok?Tea:Vermilion,true);
            ui.Left(Current.prompt,x-339,y-183,804,106,21,Ink);
            ui.Rule(x,y-112,939,Amber);
            ui.Left("選んだ答え",x-478,y-73,142,45,19,Muted);
            ui.Left(Current.choices[picked],x-322,y-73,794,66,22,ok?Tea:Vermilion);
            bool explain=ok||showWork||finalReport;
            ui.Left(explain?"正解":"保存ヒント",x-478,y+5,148,50,20,Tea);
            ui.Left(explain?Current.choices[Current.key]:Current.hint,x-322,y+5,804,72,21,Ink);
            ui.Box(x,y+152,985,170,C("E4EBDE"),14);
            ui.Left(explain?"解き方":logbook.Trips(selectedQuestion)>1?"精霊から　もう一度、考え方をたどろう":"精霊からの提案",x-464,y+97,901,42,19,Tea);
            ui.Left(explain?Current.answer:canopy.Lesson(CurrentLeaf).idea,x-464,y+172,931,109,22,Ink);
            if(finalReport)
            {
                ui.Button("rdreport","結果に戻る",x-172,y+334,304,64,23,4);
                ui.Button("rdredo","復習する",x+172,y+334,304,64,23,1);
                return;
            }
            if(ok)
            {
                ui.Button("rdread","教科書",x-443,y+334,190,62,21,4);
                ui.Button("rdnext","次の問い",x-224,y+334,218,62,21,0);
                ui.Button("rdaward",CanShed?"脱皮する":"成長の記録",x+16,y+334,223,62,21,CanShed?1:4);
                ui.Button("rdcross",Neighbor.name+" へ転移",x+346,y+334,386,67,22,1);
            }
            else
            {
                ui.Button("rdnotes","ノート",x-458,y+334,154,59,21,4);
                ui.Button("rdwork",showWork?"ヒントに戻る":"解き方を見る",x-266,y+334,210,59,20,0);
                bool earlier=logbook.Trips(selectedQuestion)>1&&Elevation>0;
                ui.Button(earlier?"rdeasier":"rdread",earlier?"一つ下の章へ":"この章を読む",x-29,y+334,231,59,21,0);
                ui.Button("rdredo","再挑戦",x+198,y+334,189,62,22,1);
                ui.Button("rdexit","拠点へ",x+425,y+334,205,62,21,4);
            }
        }
        void DrawExamReport(float x,float y)
        {
            Banner(windExam?"雲鯨の試練　・　結果":"総合試験　・　結果",Course.name+" と "+Neighbor.name,x,y);
            ui.Frame(x,y-16,1064,579);
            ui.Label(trialHits+" / 5　　"+(trialHits>=4?newBell?"雲鯨の鈴を手に入れた":trialPass?"習得の星が灯った":"合格":"もう一歩"),x,y-229,870,79,39,trialHits>=4?Tea:Vermilion,true);
            ui.Label("4 問以上で習得。各行を押すと、選んだ答えと解き方が見られます。",x,y-161,912,42,20,Muted);
            ui.Rule(x,y-123,920,Amber);
            for(int i=0;i<5;i++)
            {
                int q=schedule[i];bool ok=responses[i]==canopy.Question(q).key;
                float v=y-74+i*70;
                string key="rdshow"+i;
                ui.Box(x,v,965,61,ui.Over==key?C("DBECDD"):Bright,10);
                ui.Label(ok?"○":"×",x-443,v,53,53,28,ok?Tea:Vermilion);
                ui.Left(canopy.fields[q/24].name,x-400,v,284,52,19,Muted);
                ui.Left(canopy.Lesson(q/3).title+"　問 "+(q%3+1),x-100,v,501,48,22,Ink);
                ui.Icon("arrow",x+440,v,13,Amber);
                ui.Register(key,x,v,965,63);
            }
            ui.Button("rdread","教科書",x-330,y+332,282,60,21,4);
            ui.Button("rdnotes","復習へ",x-20,y+332,286,60,21,0);
            if(windExam)ui.Button("windRetry","雲鯨ともう一度",x+314,y+332,322,62,22,1);
            else ui.Button("rdexam","もう一度受ける",x+314,y+332,322,62,22,1);
        }
    }
}
