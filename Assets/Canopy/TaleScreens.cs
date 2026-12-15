using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    public sealed partial class Journey
    {
        int story;
        Tale Scroll=>Tale.All[story];
        int Closures
        {
            get
            {
                int n=0;
                foreach(int choice in logbook.ends)if(choice!=0)n++;
                return n;
            }
        }
        void OpenStory()
        {
            ResetSheet();
            story=Tale.Index(Area);
            Sheet(Desk.Tales);
        }
        void StoryTitle(string title,string detail,float x,float y)
        {
            Banner(title,"",x,y);
            ui.Label(detail,x+49,y-355,369,59,18,Foam,false,TextAnchor.MiddleCenter,true);
            ui.Button("rdtales","七つの物語　"+Closures+"/7",x+333,y-354,189,53,18,4);
        }
        bool StoryAction(string id)
        {
            if(id=="rdtales"){OpenStory();return true;}
            if(desk!=Desk.Tales&&desk!=Desk.Closing&&desk!=Desk.Night)return false;
            if(id=="rdroutes")return false;
            if(id=="back")
            {
                if(desk==Desk.Tales)Sheet(Desk.Routes);
                else Sheet(Desk.Tales);
                return true;
            }
            if(id.StartsWith("taleList"))
            {
                story=int.Parse(id.Substring(8));
                chosen=Scroll.fields[0]*8+Elevation;
                Sheet(Desk.Tales);return true;
            }
            if(id.StartsWith("taleSite"))
            {
                chosen=Scroll.fields[int.Parse(id.Substring(8))]*8+Elevation;
                ReadTopic();return true;
            }
            if(id.StartsWith("taleStep"))
            {
                chosen=Area*8+int.Parse(id.Substring(8));return true;
            }
            if(id=="taleDawn"&&Closures==7){Sheet(Desk.Night);return true;}
            if(id=="taleNext")
            {
                foreach(int f in Scroll.fields)if(logbook.Total(f)==0)
                {
                    chosen=f*8+Elevation;
                    ReadTopic();return true;
                }
                Sheet(Desk.Closing);return true;
            }
            if(desk==Desk.Closing&&Scroll.Lights(logbook)==6&&(id=="taleA"||id=="taleB"))
            {
                logbook.ends[story]=id=="taleA"?1:2;
                Cue("win");return true;
            }
            if(id=="taleTurn")
            {
                for(int i=1;i<=7;i++)
                {
                    int s=(story+i)%7;
                    if(logbook.ends[s]==0)
                    {
                        story=s;chosen=Scroll.fields[0]*8+Elevation;Sheet(Desk.Tales);return true;
                    }
                }
                Sheet(Desk.Night);
            }
            return true;
        }
        void DrawTales(float x,float y)
        {
            Banner("七つの物語","各分野で一問正解すると灯がともる　・　結末 "+Closures+"/7",x,y);
            ui.Frame(x-384,y-6,316,605,true);
            ui.Frame(x+161,y-6,752,605);
            ui.Label("旅先からの便り",x-384,y-260,266,47,24,Gold,true);
            ui.Rule(x-384,y-228,249,Gold);
            for(int i=0;i<7;i++)
            {
                float a=x-384,b=y-184+i*65;
                var play=Tale.All[i];
                bool on=story==i;
                bool done=logbook.ends[i]>0;
                ui.Box(a,b,274,57,on?Gold:Slate,13);
                ui.Left(play.title,a-124,b-1,204,48,20,on?Night:Bright,true);
                ui.Label(done?"★":play.Lights(logbook)+"/6",a+100,b,55,43,18,on?Night:Jade);
                ui.Register("taleList"+i,a,b,274,59);
            }
            int lit=Scroll.Lights(logbook);
            ui.Vignette(story,x-25,y-155,301,223);
            ui.Box(x-25,y-155,301,223,Amber,0,1.4f);
            ui.Left(Scroll.title,x+151,y-237,351,57,29,Ink,true);
            ui.Left(Scroll.request,x+153,y-123,341,163,21,Ink);
            ui.Rule(x+161,y-25,675,Amber);
            for(int i=0;i<6;i++)
            {
                int f=Scroll.fields[i],n=f*8+Elevation,c=logbook.Total(f);
                float a=x-10+342*(i%2),b=y+23+67*(i/2);
                bool here=f==Area;
                ui.Box(a,b,332,62,here?Tea:C("FFFBEA"),10);
                ui.Box(a,b,332,62,here?Gold:Amber,10,1.1f);
                ui.Circle(a-135,b,37,here?Gold:c>0?Tea:Slate);
                ui.Label(c>0?"★":(i+1).ToString(),a-135,b,36,35,18,here?Night:Bright);
                ui.Left(canopy.fields[f].name,a-105,b-15,256,31,18,here?Gold:Tea);
                ui.Left(canopy.Lesson(n).title,a-105,b+12,256,35,19,here?Bright:Ink,true);
                ui.Register("taleSite"+i,a,b,332,62);
            }
            ui.Left("好きな高さで読もう。灯はどの高さでも共通です。",x-176,y+209,681,40,18,Tea);
            for(int i=0;i<8;i++)Chip("taleStep"+i,ShortSteps[i],x+161+(i-3.5f)*85,y+252,81,45,i==Elevation,17);
            ui.Button("rdroutes","全分野の手帳",x-383,y+345,284,58,21,4);
            if(Closures==7)ui.Button("taleDawn","星祭りの夜へ",x-42,y+345,286,58,22,1);
            else ui.Label("結末は七つそろうと星祭りへ",x-49,y+345,310,55,19,Foam);
            ui.Button("taleNext",lit<6?"次の石碑へ　"+lit+"/6":logbook.ends[story]>0?"結末を読む":"物語の結末を選ぶ",x+337,y+345,384,63,24,1);
        }
        void DrawClosing(float x,float y)
        {
            int last=logbook.ends[story];
            Banner(Scroll.title,"六つの灯　／　この選択に正誤はありません",x,y);
            ui.Frame(x,y-10,1068,600);
            ui.Vignette(story,x-256,y-95,453,338);
            ui.Box(x-256,y-95,453,338,Amber,0,2);
            ui.Left("六つの枝から",x+20,y-234,460,52,28,Tea,true);
            ui.Left(Scroll.finding,x+20,y-131,458,146,24,Ink);
            ui.Left(last==0?"どうする？　選び直すこともできます。":"君の選択　・　"+Scroll.choices[last-1],x+20,y+7,462,85,22,Tea);
            ui.Rule(x,y+96,925,Amber);
            ui.Label(last==0?"町からの返事がここに届きます。":Scroll.endings[last-1],x,y+168,906,119,25,Ink,true,TextAnchor.MiddleCenter,true);
            ui.Label("旅の記録を残すときは、手帳の「記録」でしおりを保存してください。",x,y+248,946,42,18,Tea);
            for(int j=0;j<2;j++)ui.Button(j==0?"taleA":"taleB",Scroll.choices[j],x-349+349*j,y+339,326,62,22,last==j+1?1:4);
            if(last!=0)ui.Button("taleTurn",Closures==7?"星祭りの夜へ":"次の物語",x+349,y+339,326,62,23,1);
            else ui.Label("一つ選んでください",x+349,y+339,325,52,21,Gold);
        }
        void DrawFestival(float x,float y)
        {
            Banner("星祭りの夜","七つの結末　・　四十二の分野に君の灯がともった",x,y);
            ui.Frame(x,y,1085,603,true);
            ui.Vignette(7,x-224,y-28,551,412);
            ui.Box(x-224,y-28,551,412,Gold,0,1.52f);
            for(int i=0;i<7;i++)
            {
                float v=y-223+i*66;
                ui.Star(x+104,v,23,Gold);
                ui.Left(Tale.All[i].title,x+132,v-14,339,38,20,Gold,true);
                ui.Left(Tale.All[i].choices[logbook.ends[i]-1],x+133,v+13,340,37,19,Foam);
                ui.Register("taleList"+i,x+284,v,406,61);
            }
            ui.Label("星は一つずつ、別の枝に手を伸ばした。",x-224,y+219,564,60,24,Bright,true);
            ui.Button("rdroutes","旅を続ける",x,y+353,314,60,22,1);
        }
    }
}
