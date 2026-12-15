using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;
using static WorldTree.Filigree;

namespace WorldTree
{
    public sealed partial class Journey
    {
        bool JourneyComplete=>atWheel&&returned&&atRidge&&unlocked&&trials.Explain("v03")!=null&&mastered;
        void Manual()
        {
            float x=ui.X,y=ui.Y;
            ui.Shade(.6f);ui.Frame(x,y,1018,688);
            Heading("はじめの一歩","遊び方",x,y-245,736);
            string[] a={"歩く","見回す","大樹の地図","知恵比べ","成長","ひと休み"};
            string[] b={
                "左下を押したまま進みたい方向へ。遠くの水車を探そう。\n橋はいつでも歩いて渡れるよ。",
                "右側をなぞると向きを変えられるよ。２本指の間を広げると近くに。\n「俯瞰」で上から。表示を消したら右上をタップで復帰。",
                "左上の「世界樹」で地図を回し、枝を選んでみよう。\n右上の「戻る」で同じ場所へ。",
                "魔物や石碑に近づいて右下をタップ。困ったら精霊に相談。\n木の葉フクロウに勝つと水車への転移門が開くよ。",
                "新しい問題を解いて脱皮しよう。学んだ分野で姿が変わるよ。\n「手帳」に復習と試験、「姿」に成長の記録があるよ。",
                "「休憩」で音量を調整。道に迷ったら「安全な場所へ」。\n記録はこの旅の間だけ。アプリを閉じると消えるよ。"};
            if(!Application.isMobilePlatform)
            {
                b[0]="W A S D または矢印キーで移動。近くでスペースを押すと調べるよ。\n左下の円をドラッグしても歩けるよ。橋を渡って水車を探そう。";
                b[1]="画面をドラッグするか Q と E を押して向きを変えよう。\nホイールでズーム。「俯瞰」で上から。H で表示を切り替えるよ。";
                b[2]="左上の「世界樹」か M で地図を開き、枝を選んでみよう。\n右上の「戻る」か M で同じ場所へ。";
            }
            for(int i=0;i<a.Length;i++)
            {
                float ry=y-152+i*70;
                ui.Star(x-437,ry,13,Amber);
                ui.Left(a[i],x-412,ry,163,50,23,Tea,true);
                ui.Left(b[i],x-242,ry,694,64,20,Ink);
                if(i<5)ui.Line(x-417,ry+35,x+422,ry+35,1,A(Amber,.3f));
            }
            ui.Button("back",helpReturn==Page.Title?"タイトルへ":"休憩に戻る",x,y+282,289,60,23,1);
        }
        void RouteCard()
        {
            float x=ui.X,y=ui.Y;
            ui.Shade(.51f);
            ui.Frame(x,y,893,691);
            Heading(JourneyComplete?"風と水の枝をつないだ":"風と水のしらべ","旅の目標",x,y-240,680);
            var done=new[]{atWheel,atRidge,returned,unlocked,trials.Explain("v03")!=null,mastered};
            string[] lines={"水車を見つける","見晴らしの丘に登る","橋を歩いて往復する","木の葉フクロウに勝つ","雨つぶコイに勝つ","総合試験で４問正解"};
            string[] where={"木の橋の向こう、青い草の水辺","水車の横の坂を上がった先","草原の出発地と水車の間を往復","草原の出発地のそば、道の左手","水車の前の道に浮かんでいるよ","峠の石柱か手帳から、いつでも"};
            for(int i=0;i<lines.Length;i++)
            {
                float t=y-149+55*i;
                if(i>0)ui.Line(x-361,t-44,x-361,t-11,1.4f,A(Amber,.55f));
                ui.Shape(Form.Diamond,x-361,t,24,24,done[i]?Tea:Amber,0,done[i]?0:1.85f);
                if(done[i])ui.Star(x-361,t,12,Gold);
                ui.Left(lines[i],x-330,t,294,49,23,done[i]?Tea:Ink);
                ui.Left(where[i],x-28,t,415,50,20,Muted);
            }
            ui.Rule(x,y+167,615,Amber);
            ui.Label(JourneyComplete?"ユラから絵はがきが届いたよ。何度でも読み返せるよ。":"順番は自由だよ。知恵比べをせずに、山道を歩くのもいいね。",x,y+207,771,53,20,Ink);
            float offset=JourneyComplete?266:149;
            ui.Button("journal","学びの手帳",x-offset,y+278,242);
            if(JourneyComplete)ui.Button("postcard","絵はがきを開く",x,y+278,250,58,23,1);
            ui.Button("field","旅に戻る",x+offset,y+278,242,58,24,JourneyComplete?0:1);
        }
        void Contents()
        {
            float x=ui.X,y=ui.Y;
            ui.Shade();
            ui.Frame(x,y,1054,660);
            ui.Box(x-147,y,2,557,A(Amber,.27f));
            ui.Icon("book",x-337,y-233,32,Tea);
            ui.Label("学びの手帳",x-337,y-158,344,76,38,Ink,true);
            ui.Rule(x-337,y-103,248,Amber);
            ui.Label("初めて解けた問題",x-337,y-47,278,52,21,Muted);
            ui.Label(lessonsDone+" / 12",x-337,y+10,284,79,47,Tea,true);
            ui.Label(mastered?"総合試験　習得済み":"総合試験　４問以上で習得",x-337,y+78,317,56,20,Amber);
            ui.Button("notes","まちがいノート　"+trials.Errors.Count,x-337,y+161,307,64,22,2);
            ui.Button("exam","総合試験　５問",x-337,y+242,307,64,23,1);
            ui.Label("速さの小さな教科書",x+173,y-248,543,60,30,Ink,true);
            ui.Rule(x+173,y-204,480,Amber);
            for(int i=0;i<4;i++)
            {
                float t=y-145+i*91;
                int n=0;
                foreach(var id in units[i])if(trials.Explain(id)!=null)n++;
                ui.Button("unit"+i,"",x+173,t,535,74,20);
                ui.Circle(x-47,t,42,Tea);
                ui.Label((i+1).ToString(),x-47,t-1,41,39,22,Foam);
                ui.Left(titles[i],x-5,t,279,54,24,Ink);
                ui.Label(n+" / "+units[i].Length,x+337,t,108,50,22,n==units[i].Length?Tea:Muted);
                ui.Icon("arrow",x+400,t,15,Amber);
            }
            ui.Button("field","旅に戻る",x+173,y+242,275,59,22,1);
        }
        void Textbook()
        {
            float x=ui.X,y=ui.Y;
            bool stone=page==Page.Stone;
            ui.Shade();ui.Frame(x,y,895,672);
            Heading(titles[chapter],stone?RegionJa+"　・　石碑の教え":"学びの手帳　・　第 "+(chapter+1)+" 章",x,y-237,680);
            ui.Left(chapters[chapter],x-356,y-118,714,119,25,Ink);
            ui.Box(x,y-11,737,78,C("D7EBE4"),12);
            ui.Label(equations[chapter],x,y-12,707,75,29,Tea,true);
            ui.Label(examples[chapter],x,y+68,752,74,22,Ink);
            if(stone)
            {
                ui.Button("unit"+chapter,"練習問題を見る",x-156,y+167,281,64,23,2);
                ui.Button("fight",region==Beta.Math?"フクロウに挑む":"コイに挑む",x+156,y+167,281,64,23,1);
            }
            else
            {
                int n=units[chapter].Length;
                for(int i=0;i<n;i++)
                {
                    string id=units[chapter][i];
                    bool ok=trials.Explain(id)!=null;
                    float bx=x+(i-(n-1)*.5f)*181;
                    ui.Button("learn"+id,(ok?"復習 ":"練習 ")+(i+1),bx,y+166,163,60,22,ok?2:1);
                }
            }
            ui.Button("back",stone?"旅に戻る":"前のページへ",x,y+262,271);
        }
        bool CorrectAfter(Attempt a)
        {
            int ix=history.FindIndex(t=>t.attemptId==a.attemptId);
            return ix>=0&&history.FindIndex(ix+1,t=>t.correct&&t.questionId==a.questionId)>=0;
        }
        void Errors()
        {
            float x=ui.X,y=ui.Y;
            ui.Shade();ui.Frame(x,y,1033,703);
            var list=trials.Errors;
            int count=list.Count, total=Max(1,(count+2)/3);
            wrongPage=Clamp(wrongPage,0,total-1);
            Heading("まちがいノート","この旅での記録　　"+count+" 件",x,y-252,778);
            if(count==0)
            {
                ui.Pic("Wisp",x,y-38,205,204);
                ui.Label("まだ記録はないよ。次に迷ったら、ここで一緒に考えよう。",x,y+120,866,69,24,Tea);
            }
            for(int j=0;j<3;j++)
            {
                int i=count-1-j-wrongPage*3;
                if(i<0)break;
                var a=list[i];var item=trials.Get(a.questionId);
                var origin=origins[a.attemptId];
                float t=y-119+j*143;
                ui.Box(x,t,895,130,C("F2E7D0"),11);
                string where=origin.regionId==Beta.Math?"草原":"水路";
                ui.Left((i+1)+"　"+where+" で挑戦　／　"+TopicName(item.conceptId)+"　・　"+(a.hintUsed?"ヒントあり":"ヒントなし"),x-422,t-38,677,38,18,Amber);
                ui.Left(item.promptJa,x-422,t,654,51,22,Ink);
                bool later=CorrectAfter(a);
                ui.Left("選んだ答え　"+LabelFor(a,item)+(later?"　　その後に正解":""),x-422,t+39,635,38,20,Vermilion);
                ui.Button("noted"+i,"精霊に聞く",x+332,t,184,58,21,1);
            }
            if(wrongPage>0)ui.Button("prevNotes","新しい記録",x-319,y+283,200);
            if(wrongPage<total-1)ui.Button("nextNotes","前の記録",x+319,y+283,200);
            ui.Button("back","戻る　"+(wrongPage+1)+" / "+total,x,y+283,257,58,22,2);
        }
        void Stats()
        {
            float x=ui.X+233,y=ui.Y;
            ui.Shade(.16f);ui.Frame(x,y,588,681);
            Heading(stage==0?"鈴狐　・　旅立ち":"鈴狐　・　第 "+stage+" 形態","妖の姿",x,y-246,490);
            ui.Label(Appearance,x,y-154,501,59,28,Tea,true);
            ui.Label("体格　"+FloorToInt((float)growth.BodyXp)+"　／　学んだ問題　"+lessonsDone,x,y-98,509,50,20,Ink);
            double sum=lifetime?growth.Genome(Beta.Math)+growth.Genome(Beta.Physics):
                growth.Expression(Beta.Math)+growth.Expression(Beta.Physics);
            ui.Left((lifetime?"旅の累積":"最近の学び")+(sum>0?"　・　親和度":"　・　未形成"),x-224,y-40,277,46,21,Amber);
            ui.Button("timespan",lifetime?"最近を見る":"累積を見る",x+147,y-39,181,46,19,2);
            for(int i=0;i<2;i++)
            {
                float t=y+11+i*61;
                string key=i==0?Beta.Math:Beta.Physics;
                float ratio=sum>0?(float)(lifetime?growth.Genome(key)/sum:growth.Share(key)):0;
                ui.Left(i==0?"数学":"物理",x-224,t,72,46,22,Ink);
                ui.Box(x-38,t,192,14,C("E0D7BF"),7);
                if(ratio>.01f)ui.Box(x-134+96*ratio,t,192*ratio,14,i==0?Tea:C("4D79AB"),7);
                ui.Label(sum>0?RoundToInt(ratio*100)+" ％":"―",x+109,t,90,47,20,Ink);
                ui.Label(growth.Level(key)+" 問",x+194,t,79,49,20,Muted);
            }
            ui.Label("親和度は取り組みの割合。正答率とは別です。\n"+(stage<3?"初正解で成長し、脱皮。ベータ版は成長を加速中。":stage==3?"両分野で合計８問に初正解すると星環が灯ります。":"二つの学びが結びつき、星環が灯りました。"),x,y+146,510,82,20,Muted);
            ui.Button("compare","２つの姿を比べる",x,y+224,368,54,22,2);
            ui.Button("field","旅に戻る",x,y+289,275,53,22,1);
        }
        void Twins()
        {
            float x=ui.X,y=ui.Y;
            ui.Label("同じ体格、違うしるし",x,ui.H*.086f,823,68,41,Gold,true);
            ui.Rule(x,ui.H*.149f,675,Gold);
            ui.Label("比較用の例　　体格 7936 から同じ数学の活動で ＋64",x,ui.H*.201f,918,56,23,Foam);
            for(int i=0;i<2;i++)
            {
                var e=demos[i].growth;
                float px=x+(i==0?-1:1)*ui.H*.354f;
                ui.Box(px,ui.H*.793f,381,115,A(Night,.86f),15);
                ui.Label((i==0?"数学":"物理")+"中心　・　"+MarksJa(e.Traits),px,ui.H*.793f-23,357,49,25,Gold,true);
                ui.Label("第 "+e.Stage+" 形態　／　体格 "+e.BodyXp.ToString("F0"),px,ui.H*.793f+22,326,46,21,Foam);
            }
            ui.Button("back","姿に戻る",x,ui.H-54,235,58,23,1);
        }
    }
}
