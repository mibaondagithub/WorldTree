using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;
using static WorldTree.Filigree;

namespace WorldTree
{
    public sealed partial class Journey
    {
        static readonly string[] topics={"time.seconds","length.meters","speed.average","motion.distance"};
        RectTransform painting;
        RectTransform[] glints=new RectTransform[16];
        float revealTime;
        string TopicName(string id)
        {
            int i=Array.IndexOf(topics,id);
            return i<0?"学びの手帳":titles[i];
        }
        void Crest(string id,float x,float y,float d)
        {
            ui.Circle(x,y,d,A(Night,.81f));
            ui.Circle(x,y,d-11,Gold,1.3f);
            ui.Circle(x,y,d+12,A(Gold,.82f),.95f);
            for(int i=0;i<4;i++)ui.Star(x+d*.52f*Cos(i*PI/2),y+d*.52f*Sin(i*PI/2),11,Gold);
            painting=ui.Pic(id,x,y,d*1.16f,d*1.16f);
        }
        void Heading(string title,string category,float x,float y,float width)
        {
            ui.Label(category,x,y-50,width,40,20,Amber);
            ui.Label(title,x,y+2,width,62,36,Ink,true);
            ui.Rule(x,y+48,width-58,Amber);
        }
        void CloseSeal(string label="戻る")=>ui.Seal("back","x",label,ui.W-60,54);
        partial void DrawAdventure()
        {
            switch(page)
            {
                case Page.Battle: Duel();break;
                case Page.Defeat: Conclusion(false);break;
                case Page.Victory: Conclusion(true);break;
                case Page.Molt: Attune();break;
                case Page.Compare: Twins();break;
                case Page.Status: Stats();break;
                case Page.Gate: Gateway();break;
                case Page.Tutor: Adviser();break;
                case Page.Results: Results();break;
                case Page.Notes: Errors();break;
                case Page.Quest: RouteCard();break;
                case Page.Postcard: Postcard();break;
                case Page.Book: Contents();break;
                case Page.Stone:case Page.Lesson: Textbook();break;
                case Page.Help: Manual();break;
            }
        }
        partial void Adviser();
        partial void AnimateUI(float dt)
        {
            if(painting!=null)painting.localScale=Vector3.one*(1f+.018f*Sin(now*2.4f));
            if(page==Page.Postcard)
            {
                for(int i=0;i<glints.Length;i++)
                {
                    float n=i*.618034f;
                    float k=Repeat((now-revealTime)*.146f+n,1);
                    var g=glints[i];
                    g.localScale=Vector3.one*(Sin(PI*k)*(.82f+.18f*Cos(19*k)));
                    g.anchoredPosition=new Vector2(ui.W*(.04f+.92f*Repeat(n,1))+18*Sin(7*k+i),
                        -ui.H*(.68f+.21f*Sin(i*91)-.36f*k));
                }
                return;
            }
            if(page!=Page.Molt)return;
            for(int i=0;i<glints.Length;i++)
            {
                float r=(now-revealTime)*.43f+i*.394f;
                float k=Repeat(r,1);
                var g=glints[i];
                g.localScale=Vector3.one*Sin(PI*k);
                g.anchoredPosition=new Vector2(ui.X+(i%2==0?1:-1)*(88+111*Abs(Cos(i*373+k*2))),-ui.Y-173+330*k);
            }
        }
        void Duel()
        {
            ui.Shade(.52f);
            float x=ui.X+177,y=ui.Y, left=ui.X-348;
            bool math=lesson.region==Beta.Math;
            string src=inExam?"総合試験　　"+(exam.Count+1)+" / 5":!string.IsNullOrEmpty(retryFromReview)?"もう一度　・　基礎の復習":math?"数学の草原　・　知恵比べ":"物理の水路　・　知恵比べ";
            ui.Frame(x,y,681,648);
            Heading(TopicName(lesson.conceptId),src,x,y-216,585);
            ui.Label(lesson.promptJa.Replace("。平均の速さ", "。\n平均の速さ"),x,y-104,569,106,32,Ink,false,TextAnchor.MiddleCenter,true);
            int n=lesson.choices.Length;
            for(int i=0;i<n;i++)
            {
                float row=n==2?y+52:y+10+89*(i/2);
                float cx=x+(i%2==0?-1:1)*143;
                ui.Button("answer"+i,lesson.choices[i],cx,row,267,74,33,2);
            }
            if(hinted)
            {
                ui.Box(x,y+187,551,78,C("D9EBE3"),10);
                ui.Label(lesson.hintJa,x,y+186,519,73,22,Tea,false,TextAnchor.MiddleCenter,true);
            }
            else
            {
                ui.Label("答えをひとつ選びましょう。",x,y+187,550,50,22,Muted);
            }
            ui.Button("back",inExam?"試験を中断":"いったん戻る",x-(hinted?0:142),y+259,252,56,22);
            if(!hinted)ui.Button("hint","ヒントを見る",x+142,y+259,252,56,22,1);
            Crest(inExam?"Wisp":math?"Owl":"Carp",left,y-48,288);
            ui.Box(left,y+173,312,93,A(Night,.82f),20);
            ui.Label(inExam?"峠の番人":names[math?0:1],left,y+155,298,49,27,Gold,true);
            ui.Label(inExam?"５問中４問で合格":math?"「秒針の音、聞こえる？」":"「流れの速さを読める？」",left,y+193,300,34,18,Foam);
        }
        string NextText()
        {
            if(inExam)return exam.Count<5?"次の問題へ":"結果を見る";
            if(!string.IsNullOrEmpty(retryFromReview))return "元の問題へ";
            return "旅に戻る";
        }
        bool CanWarp()=>unlocked&&!inExam&&string.IsNullOrEmpty(retryFromReview)&&region==Beta.Math;
        void Conclusion(bool win)
        {
            ui.Shade(.29f);
            float x=ui.X+226,y=ui.Y;
            ui.Frame(x,y,605,648);
            var color=win?Tea:Vermilion;
            ui.Label(win?"勝利":"もうひと息",x,y-250,521,86,48,color,true);
            ui.Rule(x,y-195,483,Amber);
            ui.Label(lesson.promptJa,x,y-133,508,99,25,Ink,false,TextAnchor.MiddleCenter,true);
            string ans=LabelFor(resolved,lesson);
            ui.Box(x,y-45,467,54,win?C("D8EAE0"):C("F4DCCC"),27);
            ui.Label("あなたの答え　　"+ans,x,y-46,447,52,26,color);
            if(win)
            {
                ui.Label(trials.Explain(lesson.id),x,y+41,498,107,24,Ink,false,TextAnchor.MiddleCenter,true);
                string extra=gain?(lesson.region==Beta.Math?"数学":"物理")+" ＋1　　体格 ＋8192（加速中）":"復習完了　・　初回の報酬は受け取り済み";
                ui.Label(extra,x,y+122,519,43,22,Tea);
                ui.Label(newWin?"転移門が開いた！　橋も今まで通り渡れるよ。":molted?"脱皮の時だよ。姿の変化を見てみよう。":"新しい知識を次の一歩に。",x,y+174,529,52,21,Amber);
                bool warp=!molted&&CanWarp();
                ui.Button("next",molted?"脱皮する":NextText(),x-(warp?124:0),y+248,warp?222:328,67,25,warp?0:1);
                if(warp)ui.Button("warp","転移門を使う",x+124,y+248,235,67,23,1);
            }
            else
            {
                string review=trials.Review(lesson.id);
                bool option=!inExam&&review!=null&&string.IsNullOrEmpty(retryFromReview);
                ui.Label(inExam?"まちがいノートに残したよ。":"敗北　・　拠点へ戻ったよ。",x,y+11,504,52,24,Vermilion);
                ui.Label(option?TopicName(trials.Get(review).conceptId)+"を復習する？":inExam?"試験が終わったら、手帳で見直そう。":"まちがいノートに記録したよ。精霊に聞こう。",x,y+67,513,63,21,Ink);
                if(!inExam)
                {
                    ui.Button("teach","精霊に聞く",x-122,y+145,229,60,23,2);
                    ui.Button("notes","まちがいノート",x+122,y+145,229,60,22);
                    ui.Button("retry",option?"復習せず再挑戦":"再挑戦",x-(option?122:0),y+230,option?229:475,66,24,1);
                    if(option)ui.Button("review","復習する",x+122,y+230,229,66,24,2);
                }
                else ui.Button("next",NextText(),x,y+184,360,66,24,1);
            }
            if(!win)ui.Button("field",inExam?"試験を中断":"旅に戻る",ui.X-305,y+274,211,56,21,4);
            else
            {
                ui.Box(ui.X-305,y+257,286,61,A(Night,.78f),31);
                ui.Label(gain?"学びの枝が伸びた！":"知恵比べ　成功",ui.X-305,y+256,275,49,24,Gold,true);
            }
        }
        void Attune()
        {
            bool warp=CanWarp();
            ui.Box(ui.X,ui.H*.125f,ui.W+220,ui.H*.29f,A(Night,.84f),0,0,A(Night,0));
            ui.Label("脱  皮",ui.X,ui.Y-318,530,91,53,Gold,true);
            ui.Rule(ui.X,ui.Y-263,397,Gold);
            for(int i=0;i<glints.Length;i++)
                glints[i]=ui.Shape(Form.Star,ui.X,ui.Y,9+i%3*6,14+i%3*9,i%2==0?Foam:Gold);
            float foot=Max(1,ui.Safe.yMin/ui.Scale+2);
            ui.Box(ui.X,ui.H-175,ui.W+220,198,A(Night,0),0,0,A(Night,.91f));
            ui.Box(ui.X,ui.H-38+foot*.5f,ui.W+220,76+foot,A(Night,.91f),0,0,A(Night,.97f));
            // Keep the complete inherited mark list inside the rounded ends,
            // including both disciplines and the star ring on a 4:3 screen.
            string caption="第 "+stage+" 形態　・　"+Appearance;
            float width=Clamp(35f*caption.Length+64,644,ui.W-96);
            var ribbon=ui.Box(ui.X,ui.H-193,width,61,A(Night,.83f),31);
            ui.Rule(ui.X,ui.H-228,301,Gold);
            var title=ui.Label(caption,ui.X,ui.H-195,width-52,71,35,Gold,true);
            width=Clamp(Ceil(title.preferredWidth)+76,644,ui.W-96);
            ribbon.sizeDelta=new Vector2(width,61);
            title.rectTransform.sizeDelta=new Vector2(width-48,71);
#if UNITY_EDITOR || UNITY_STANDALONE_OSX
            if(simulated)Expect(title.preferredWidth<=width-44,"molt caption fits "+stage);
#endif
            ui.Label("これまでのしるしはそのままに。ベータ版は成長を加速中。",ui.X,ui.H-143,873,54,22,Foam);
            ui.Button("next",NextText(),ui.X-(warp?152:0),ui.H-68,265,66,25,warp?0:1);
            if(warp)ui.Button("warp","転移門を使う",ui.X+152,ui.H-68,265,66,25,1);
        }
        void Gateway()
        {
            float x=ui.X,y=ui.Y;
            ui.Shade();
            ui.Frame(x,y,674,427);
            Heading("水車への転移門",unlocked?"開通済み":"閉ざされた近道",x,y-102,528);
            ui.Label(unlocked?"水車の前へ瞬時に移動します。\n橋は両方向に歩いて渡れます。":"木の葉フクロウに勝つと門が開きます。\n今も橋を歩けば水車に着けます。",x,y+10,576,107,24,Ink);
            ui.Button("field","旅に戻る",x-(unlocked?132:0),y+128,231);
            if(unlocked)ui.Button("warp","転移門を使う",x+132,y+128,235,60,24,1);
        }
        void Postcard()
        {
            float x=ui.X,h=ui.H;
            var center=ui.ScreenPt(new Vector2(Screen.width*.5f,Screen.height*.5f));
            ui.Pic("Twilight",center.x,center.y,(Screen.width+2)/ui.Scale,(Screen.height+2)/ui.Scale,true);
            for(int i=0;i<glints.Length;i++)
                glints[i]=ui.Shape(Form.Star,x,ui.Y,5+i%3*3,8+i%3*5,i%3==0?Foam:Gold);
            float foot=Max(1,ui.Safe.yMin/ui.Scale+2);
            ui.Box(x,h-156,ui.W+220,222,A(Night,0),0,0,A(Night,.88f));
            ui.Box(x,h-22.5f+foot*.5f,ui.W+220,45+foot,A(Night,.88f),0,0,A(Night,.97f));
            ui.Rule(x,h-182,292,Gold);
            ui.Label("風と水のしらべ",x,h-142,510,75,40,Gold,true);
            ui.Label("あの橋を渡った足あとが、光の道になったね。　― ユラ",x,h-89,867,59,24,Bright,true);
            ui.Label("旅の記録　　数学 "+mathScore+" 問　・　物理 "+physicsScore+" 問　　／　　第 "+stage+" 形態",x,h-37,607,45,19,Foam);
            ui.Button("field","旅を続ける",ui.W-145,h-51,225,60,24,1);
            CloseSeal();
        }
        void Results()
        {
            float x=ui.X,y=ui.Y;
            ui.Shade();
            ui.Frame(x,y,713,548);
            Heading(exam.Mastered?"単元マスター":"もう一度、知恵を磨こう","峠の総合試験",x,y-169,595);
            ui.Label(exam.Score+" / 5",x,y-48,575,106,66,exam.Mastered?Tea:Vermilion,true);
            ui.Label(exam.Mastered?(JourneyComplete?"左上の旅の目標に、絵はがきが届いたよ。":"世界樹に習得の星が灯ったよ。"):"４問以上で習得。まちがいノートを見直そう。",x,y+43,600,70,24,Ink);
            ui.Button("notes","まちがいノート",x-132,y+124,241);
            ui.Button("exam","もう一度",x+132,y+124,241,56,23,2);
            ui.Button("field","旅を続ける",x,y+201,505,60,24,1);
        }
    }
}
