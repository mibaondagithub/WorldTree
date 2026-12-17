using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;
using static WorldTree.Filigree;

namespace WorldTree
{
    public sealed partial class Journey
    {
        Color FieldLight(int group)=>Carving.Col(Terraces.Dyes[group].Lamp);
        string MarkFor(int n)=>logbook.NeedsReview(n)?"!":logbook.Mastered(n)?"★":logbook.Score(n)>0?"◆":logbook.Read(n)?"◇":logbook.Seen(n)?"●":"○";
        void DrawCourses()
        {
            Backdrop(desk==Desk.Award?.23f:.565f);
            float x=ui.X,y=ui.Y;
            switch(desk)
            {
                case Desk.Departure:
                    ui.Frame(x,y,835,428);
                    ui.Label("旅を終えますか？",x,y-134,750,68,35,Ink,true);
                    ui.Rule(x,y-85,637,Amber);
                    ui.Label("出発前に読んだ章や解いた問題も、しおりに残せます。\n保存せずに戻ると、今回の進み具合は失われます。",x,y-20,762,110,23,Ink);
                    ui.Button("back","続ける",x-253,y+124,181,63,23,0);
                    ui.Button("rdsave","しおりを保存",x-29,y+124,246,63,22,1);
                    ui.Button("rddrop","タイトルへ",x+228,y+124,230,63,22,3);
                    break;
                case Desk.Tales:DrawTales(x,y);break;
                case Desk.Closing:DrawClosing(x,y);break;
                case Desk.Night:DrawFestival(x,y);break;
                case Desk.Index:DrawIndex(x,y);break;
                case Desk.Routes:DrawRoutes(x,y);break;
                case Desk.Lesson:DrawTextbook(x,y);break;
                case Desk.Source:DrawReference(x,y);break;
                case Desk.Premise:DrawPremise(x,y);break;
                case Desk.Duel:DrawProblem(x,y);break;
                case Desk.Feedback:DrawJudgment(x,y);break;
                case Desk.Trial:DrawExamReport(x,y);break;
                case Desk.Notes:DrawReview(x,y);break;
                case Desk.History:DrawLedger(x,y);break;
                case Desk.Save:DrawBookmark(x,y);break;
                case Desk.Award:DrawAwakening(x,y);break;
                case Desk.Guide:DrawDirections(x,y);break;
                case Desk.Project: DrawExhibit(x,y);break;
                case Desk.Travel: DrawTransit(x,y);break;
            }
        }
        void Chip(string id,string label,float x,float y,float w,float h,bool on,int size=20)
        {
            bool hot=ui.Pressed==id||ui.Over==id;
            ui.Box(x,y,w,h,on?Gold:A(hot?Tea:Night,.87f),9);
            ui.Box(x,y,w,h,A(on||hot?Gold:Foam,on||hot?.96f:.39f),9,on?1.83f:1.1f);
            ui.Label(label,x,y-1,w-10,h-6,size,on?Night:Bright);
            ui.Register(id,x,y,w,h);
        }
        void Banner(string title,string detail,float x,float y)
        {
            ui.Icon("tree",x-514,y-355,25,Gold);
            ui.Left(title,x-474,y-355,380,55,30,Bright,true);
            ui.Label(detail,x+134,y-354,565,49,20,Foam,false,TextAnchor.MiddleRight,true);
            ui.Seal("back","x","戻る",x+515,y-359,53);
        }
        void DrawRoutes(float x,float y)
        {
            Banner(selectingStart?"出発の枝を選ぶ":"全分野の手帳","",x,y);
            ui.Label("全 42 分野　・　8 段階",x-10,y-355,192,52,18,Foam);
            ui.Button("idx","さがす",x+161,y-354,124,53,20,2);
            ui.Button("rdtales","七つの物語　"+Closures+"/7",x+333,y-354,189,53,18,4);
            float start=x-542;
            for(int i=0;i<6;i++)
            {
                float point=start+89+i*181;
                Chip("rdGroup"+i,Beta.Fields[i],point,y-278,173,54,Clan==i,20);
                ui.Box(point,y-251,92,3,FieldLight(i),1);
            }
            int head=Canopy.Bounds[Clan],count=Canopy.Bounds[Clan+1]-head;
            ui.Frame(x-383,y+28,325,505,true);
            float gap=Min(57,467f/count);
            for(int i=0;i<count;i++)
            {
                int f=head+i;
                var field=canopy.fields[f];
                float v=y-203+gap*.5f+i*gap;
                bool on=Area==f;
                string key="rdField"+f;
                if(on||ui.Over==key||ui.Pressed==key)ui.Box(x-383,v,293,gap-2,on?Tea:Slate,8);
                if(i>0&&!on&&f-1!=Area)ui.Line(x-513,v-gap*.5f,x-250,v-gap*.5f,1,A(Gold,.22f));
                ui.Left(field.code,x-517,v,48,37,16,Gold);
                ui.Left(field.name,x-469,v,205,gap-3,19,on?Bright:Foam);
                if(logbook.Total(f)>0)ui.Star(x-251,v,12,Gold);
                else if(on)ui.Icon("arrow",x-251,v,10,Foam);
                ui.Register(key,x-383,v,294,gap-1);
            }
            if(count<8)
            {
                float top=y-203+gap*count;
                ui.Rule(x-383,top+7,219,Gold);
                ui.Label(Patrons[Clan]+"の枝",x-383,top+36,269,37,19,Gold,true);
                if(count<=5)
                {
                    ui.Label("この枝の初正解",x-383,top+89,248,41,17,Foam);
                    ui.Label(logbook.Total(head,count)+" / "+count*24,x-383,top+124,228,51,26,Jade,true);
                }
            }
            ui.Frame(x+172,y+28,747,505);
            ui.Left(Course.place,x-167,y-173,430,59,33,Ink,true);
            ui.Label("初正解 "+logbook.Total(Area)+" / 24",x+307,y-175,178,39,18,Tea);
            ui.Left(Course.mystery,x-165,y-118,563,69,19,Muted);
            ui.Keeper(Clan,x+457,y-148,115,115);
            ui.Box(x+457,y-148,115,115,Amber,2,1.6f);
            ui.Rule(x+169,y-79,667,Amber);
            for(int i=0;i<8;i++)
            {
                int n=Canopy.At(Area,i);
                string key="rdHeight"+i;
                float v=y-52+41.5f*i;
                bool selected=Elevation==i;
                if(selected)ui.Box(x+171,v,690,39,Tea,9);
                else if(ui.Pressed==key||ui.Over==key)ui.Box(x+171,v,690,39,C("DFE6D8"),9);
                string badge=MarkFor(n);
                Color hue=selected?Bright:logbook.NeedsReview(n)?Vermilion:logbook.Mastered(n)?Amber:Tea;
                ui.Label(badge,x-148,v,37,36,19,hue);
                ui.Left(ShortSteps[i],x-115,v,110,38,18,selected?Jade:Muted);
                ui.Left(Course.lessons[i].title,x+5,v,388,39,20,selected?Bright:Ink);
                ui.Label(logbook.Score(n)+" / 3",x+435,v,83,34,17,selected?Gold:Tea);
                ui.Icon("arrow",x+491,v,9,selected?Gold:Amber);
                ui.Register(key,x+171,v,691,41);
            }
            ui.Button("rdguide","案内",x-487,y+337,112,58,20,4);
            ui.Button("rdhistory","記録",x-360,y+337,119,58,20,4);
            ui.Button("rdnotes","復習 "+logbook.pending,x-222,y+337,139,58,20,4);
            ui.Button("rdexhibit","体験",x-81,y+337,114,58,20,4);
            ui.Button("rdread","この章を読む",x+113,y+337,234,61,23,0);
            ui.Button("rdtravel",selectingStart?"ここから出発":"この地を歩く",x+391,y+337,280,65,25,1);
        }
        void Body(string text,float x,float y,float w,float h,int size=23,Color? tint=null)
        {
            ui.Label(text,x,y,w,h,size,tint??Ink,false,TextAnchor.UpperLeft,true);
        }
        void DrawTextbook(float x,float y)
        {
            StoryTitle(Course.name,Course.place+"　　"+canopy.heights[Elevation],x,y);
            ui.Frame(x,y-12,1086,594);
            ui.Keeper(Clan,x-449,y-220,119,119);
            ui.Box(x-449,y-220,119,119,Amber,0,1.7f);
            ui.Left(Patrons[Clan]+" の講義　／　第 "+(Elevation+1)+" 章",x-354,y-252,602,41,19,Tea);
            ui.Left(Topic.title,x-354,y-196,650,78,36,Ink,true);
            bool inq=iqFlags!=0&&!selectingStart;
            ui.Button("rdsource","研究の窓",x+407,y-(inq?254:219),184,54,21,2);
            if(inq)ui.Button("inq.open","探究する",x+407,y-187,184,54,21,1);
            ui.Rule(x,y-139,963,Amber);
            for(int i=0;i<2;i++)
            {
                float c=x+(i==0?-252:252);
                ui.Left(i==0?"考え方":"例をたどる",c-225,y-101,382,48,24,Tea,true);
                Body(i==0?Topic.idea:Topic.example,c,y+26,453,205,23);
            }
            ui.Line(x,y-98,x,y+121,1.4f,A(Amber,.36f));
            ui.Box(x,y+197,999,116,C("DFEAE0"),14);
            ui.Left("つながる枝　・　"+Neighbor.name,x-477,y+164,730,38,18,Tea);
            ui.Left(Topic.link,x-477,y+211,733,70,19,Ink);
            ui.Button("rdneighbor","次の枝を読む",x+375,y+199,209,54,19,1);
            ui.Button("rdroutes","一覧へ",x-471,y+342,145,57,20,4);
            for(int k=0;k<3;k++)
            {
                int q=chosen*3+k;
                string mark=logbook.Error(q)?"! ":logbook.Earned(q)?"◆ ":"";
                ui.Button("rdask"+k,mark+"問 "+(k+1),x-316+k*144,y+342,129,57,19,k==FirstUnsolved()?1:0);
            }
            ui.Button("rdexam","総合試験 5 問",x+168,y+342,217,60,21,4);
            ui.Button("rdtravel",selectingStart?"ここから出発":"この地を歩く",x+418,y+342,238,62,22,1);
        }
        void DrawReference(float x,float y)
        {
            Banner("研究の窓",Course.name+"　／　発展資料",x,y);
            ui.Frame(x,y+20,1010,616);
            ui.Left(Course.lessons[7].title,x-453,y-209,886,74,32,Ink,true);
            ui.Rule(x,y-160,881,Amber);
            ui.Left("読み進める手がかり",x-448,y-113,784,48,23,Tea);
            Body(Course.reading.why,x,y-28,884,104);
            ui.Left("関連文献",x-448,y+59,413,42,19,Tea);
            ui.Left(Course.reading.credit,x-448,y+112,886,71,20,Ink);
            string url=Course.reading.url;
            int cut=url.IndexOf('/',8);
            string where=cut>0?url.Substring(8,cut-8):url;
            ui.Left(where,x-448,y+180,559,51,19,Muted);
            ui.Button("rdcopy",toast=="URLをコピーしました"?"コピーしました":"URLをコピー",x+301,y+172,269,47,18,4);
            ui.Label("ゲームの事例は創作です。文献は別途読むための案内です。",x,y+220,877,44,18,Muted);
            ui.Button("rdfrontier","研究の章を読む",x-162,y+269,300,54,21,1);
            ui.Button("back","教科書に戻る",x+162,y+269,300,54,21,2);
        }
        void DrawTransit(float x,float y)
        {
            Banner("枝の道しるべ",Course.name+"　／　"+canopy.heights[Elevation],x,y);
            ui.Frame(x,y+15,926,556);
            ui.Keeper(Clan,x-287,y+4,272,339);
            ui.Left(Course.place,x-109,y-171,513,68,36,Ink,true);
            ui.Left(Topic.title,x-109,y-98,519,65,25,Tea);
            ui.Left("ふもとから全ての石碑まで歩けます。この章の問いに正解するか、歩いて訪ねると、石碑への近道も使えます。",x-109,y+5,510,135,22,Ink);
            ui.Button("rdground","ふもとから歩く",x+141,y+125,473,60,23,1);
            if(logbook.Score(chosen)>0||logbook.Walked(chosen))
                ui.Button("rdgate","この石碑へ",x+141,y+207,473,61,22,2);
            else ui.Button("rdread","この章を読む",x+141,y+207,473,58,22);
        }
    }
}
