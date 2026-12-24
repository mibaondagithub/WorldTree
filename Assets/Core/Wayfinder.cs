using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;
using static WorldTree.Filigree;

namespace WorldTree
{
    public sealed partial class Journey
    {
        static readonly string[] layers={"習得状況","地形","学問領域","知識網","探索状況","推奨経路","転移門"};
        readonly Rect[] pins=new Rect[8];
        string objective="橋の向こうの水車を探す";
        string detail="草原の道をまっすぐ進もう";
        bool mastered;
        int mathScore,physicsScore;
        string pressLabel;
        void Draw()
        {
            dirty=false;ui.Begin();pad=thumb=painting=null;
            switch(page)
            {
                case Page.Title: Cover();break;
                case Page.Field: if(climbing)RidgeHud();else Hud();break;
                case Page.Courses: DrawCourses();break;
                case Page.Inquiry: DrawInquiry();break;
                case Page.Sky: DrawWind();break;
                case Page.Map: DrawMap();break;
                case Page.Pause: PauseSheet();break;
                case Page.Confirm:
                    ui.Shade();ui.Frame(ui.X,ui.Y,620,280);
                    ui.Label("新しい旅をはじめますか？",ui.X,ui.Y-76,555,60,33,Ink,true);
                    ui.Label("保存していない進み具合は残りません。",ui.X,ui.Y-10,550,55,23,Muted);
                    ui.Button("back","戻る",ui.X-135,ui.Y+66,225);
                    ui.Button("reset","タイトルへ",ui.X+135,ui.Y+66,225,56,22,3);break;
                default: DrawAdventure();break;
            }
            ui.End();
        }
        void Cover()
        {
            float x=ui.W*.264f,y=ui.H*.30f;
            Backdrop(.06f);
            var split=Beta.Title.IndexOf("・ト",StringComparison.Ordinal);
            ui.Icon("tree",x,y-151,32,Gold);
            ui.Rule(x,y-106,260,Gold);
            string top=Beta.Title.Substring(0,split+1),bottom=Beta.Title.Substring(split+1);
            for(int k=0;k<2;k++)
            {
                var hue=k==0?A(Night,.88f):Bright;
                float v=k==0?y+3:y;
                ui.Label(top,x+10,v-52,ui.W*.50f,89,58,hue,true);
                ui.Label(bottom,x,v+19,ui.W*.49f,94,62,hue,true);
            }
            ui.Rule(x,y+81,353,Gold);
            ui.Label("六 枝 八 景　・　知 の 樹 を め ぐ る 旅",x,y+114,494,53,22,Foam,true);
            float first=ui.H*.578f;
            ui.Button("rdstart","学びの枝を選ぶ",x,first,355,70,29,0);
            ui.Button("start","風の谷ではじめる",x,first+82,341,66,26,1);
            ui.Button("origin",startCanal?"出発地　物理の水路　〉":"出発地　数学の草原　〉",x,first+152,302,53,20,4);
            if(stored!=null)ui.Button("rdresume","しおりから再開　　"+stored.correct+" 問",x,first+216,310,54,20,4);
            ui.Seal("help","book","遊び方",ui.W-63,57);
            ui.Box(ui.W-126,ui.H-37,204,39,A(Night,.68f),19);
            ui.Label("全 42 分野　　β "+Beta.Version,ui.W-126,ui.H-38,195,34,18,Foam);
        }
        void Hud()
        {
            float w=ui.W,h=ui.H;
            if(noHud) { ui.Register("reveal",w-52,48,104,96);ui.Register("reveal",w-62,231,91,91);return; }
            ui.Box(163,63,258,54,A(Night,.76f),27);
            ui.Left(RegionJa,104,62,163,44,25,Foam,true);
            ui.Icon("arrow",265,62,13,Gold);
            ui.Seal("map","tree","世界樹",61,59,78);
            ui.Register("map",193,63,190,54);
            ui.Seal("journal","book","手帳",w-305,52,58);
            InquiryDoor(w);
            ui.Seal("status","fox","姿",w-225,52,58);
            ui.Seal("ask","orb","精霊",w-145,52,58);
            ui.Seal("pause","pause","休憩",w-65,52,58);
            ui.Button("rdlibrary","全分野の手帳",151,239,225,53,20,4);
            bool cross=region==Beta.Physics;
            if(!atWheel && !startCanal){objective="橋の向こうの水車へ";detail="問題を解かずに歩いて行けるよ";}
            else if(!atRidge && !unlocked){objective="見晴らしの丘に登る";detail="水車の先、坂を上がろう";}
            else if(!returned && !unlocked){objective="橋を歩いて往復する";detail=walked>=3?"橋を渡って元の場所へ":startCanal?"橋を渡って草原の奥へ":"水路の水車まで歩こう";}
            else if(!unlocked){objective="草原の魔物と腕試し";detail="黄金の印を目印に近づこう";}
            else {objective=cross?"水路の魔物に挑む":"転移門の光をたどる";detail=cross?"速さが変わっても解けるかな？":"水車への近道が開いたよ";}
            if(unlocked&&trials.Explain("v03")!=null){objective="知の枝を育てる";detail="手帳から総合試験に挑めるよ";}
            if(mastered){objective=JourneyComplete?"風と水の枝をつないだ":"旅の目標を振り返る";detail=JourneyComplete?"ここを押して絵はがきを開こう":"ここをタップして行き先を確認";}
            ui.Box(182,157,322,77,A(Night,.6f),11,0,A(Night,.43f));
            ui.Shape(Form.Diamond,46,144,22,26,Gold,0,1.7f);ui.Star(46,144,10,Gold);
            ui.Left(objective,66,140,263,37,21,Gold);
            ui.Left(detail,45,173,296,32,17,Bright);
            ui.Register("quest",182,157,322,77);
            ui.Seal("quarter","diamond",quarter?"近景":"俯瞰",w-62,156,53);
            ui.Seal("hide","eye","",w-62,231,47);
            WalkingPad();
            if(near!="" || unlocked&&region==Beta.Math)ui.Seal("compass","diamond","道を向く",w-62,307,53);
            if(!string.IsNullOrEmpty(near))
                ui.Button(near,pressLabel,w-175,h-118,276,70,25,1);
            else if(unlocked && region==Beta.Math) ui.Button("gate","転移門を使う",w-165,h-110,228,64,23,1);
            else ui.Seal("compass","diamond","道を向く",w-80,h-114,76);
            if(!string.IsNullOrEmpty(toast))
            {
                float msgW=Min(657,w-675);
                ui.Box(ui.X,h-75,msgW,56,A(Ink,.78f),28);
                ui.Label(toast,ui.X,h-76,msgW-30,45,21,Bright);
            }
            if(unlocked)
            {
                ui.Box(ui.X,h-25,270,26,A(Night,.69f),13);
                ui.Label("転移門 開通　・　初正解　"+lessonsDone+" / 12",ui.X,h-26,262,26,16,Gold);
            }
            FieldOverlay();
        }
        partial void FieldOverlay();
        void PauseSheet()
        {
            ui.Shade();
            float x=ui.X,y=ui.Y;
            ui.Frame(x,y,632,626);
            ui.Label("旅のひと休み",x,y-245,520,70,39,Ink,true);
            ui.Rule(x,y-197,467,Amber);
            if(climbing||logbook.visits+logbook.read+logbook.fallen+logbook.correct+logbook.AwardCount()>0)
                ui.Button("rdquicksave","枝のしおりを保存　・　風の谷は対象外",x,y-155,471,52,20,4);
            else ui.Label("風の谷の記録は、今回の旅の間だけです。",x,y-155,550,48,21,Vermilion);
            ui.Label("効果音　"+RoundToInt(effectVolume*100)+"％",x,y-86,250,50,24,Ink);
            ui.Button("vol-","−",x-181,y-86,78,54,30);
            ui.Button("vol+","＋",x+181,y-86,78,54,30);
            ui.Button("resume","旅に戻る",x,y-4,467,65,26,1);
            ui.Button("home","安全な場所へ",x-122,y+78,223);
            ui.Button("help","遊び方",x+122,y+78,223);
            ui.Button("offline",quiet?"保存ヒントのみ":"端末内の AI を使う",x,y+151,467,55,22,2);
            ui.Button("confirm","旅を終える",x,y+229,467,55,22,3);
        }
        string PinLabel(int i)
        {
            if(i<6) return Beta.Fields[i];
            bool math=i==6;
            bool visit=math?markedMath:markedPhysics;int score=math?mathScore:physicsScore;
            string mark=mastered?"★":score>0?"◆":visit?"●":"○";
            return mark+" "+(math?"数学の草原":"物理の水路");
        }
        void DrawMap()
        {
            if(stageZoom<.999f)
            {
                float v=SmoothStep(0,1,1-Abs(stageZoom-.71f)/.23f);
                ui.Shade(v*.32f);
                ui.Box(ui.X,ui.Y,ui.W+200,ui.H+200,A(Foam,v));
                return;
            }
            if(stars){DrawStars();return;}
            float w=ui.W,h=ui.H;
            ui.Box(158,55,258,60,A(Night,.82f),30);
            ui.Icon("tree",69,55,22,Gold);ui.Left("世界樹",105,54,152,53,31,Gold,true);
            ui.Seal("back","x","戻る",w-54,49,59);
            float right=w-198,l=w-352;
            ui.Frame(right,ui.Y-6,354,586,true);
            if(filter==2) Catalog(right,ui.Y);
            else
            {
                ui.Label("第 "+(focus<6?(focus+1).ToString():"1")+" 枝　／　"+(focus<6?"学問領域":focus==6?"1.1":"1.3"),right,ui.Y-249,300,46,18,Gold);
                ui.Label(focus<6?Beta.Fields[focus]:focus==6?"数学の草原":"物理の水路",right,ui.Y-197,322,65,31,Bright,true);
                ui.Rule(right,ui.Y-153,279,Gold);
                string status=focus<6?Fields.Index[focus].Length+" 分野　／　各 8 段階":"地図登録　・　探索可　・　学習可";
                ui.Label(status,right,ui.Y-112,311,48,19,Jade);
                var caption=new[]{"数学と物理は同じ枝から育つ。","設計とものづくりの枝。","体と健康を守る枝。","生き物を育み、共に暮らす枝。","人と社会の関係を探る枝。","言葉・歴史・表現の枝。","時間と長さをそろえ、速さを知る。","水車と舟で、速さと道のりを結ぶ。"};
                string msg=focus<6?BranchSummary(focus):filter switch
                {
                    0 => "数学　"+mathScore+" 問　　物理　"+physicsScore+" 問\n"+(mastered?"速さの単元をマスター！":"総合試験 4 / 5 でマスター"),
                    1 => "道の断面　・　星が現在地\n木の橋から水車を目指そう。",
                    2 => "数学と物理は自然科学の枝。\n下の番号でも枝を選べます。",
                    3 => "時間と長さから速さへ。\n◆ おすすめ　　! 要復習",
                    4 => "金の輪が現在の区間です。\n橋の往復　"+(returned?"達成":"未達成"),
                    5 => StudyPlan,
                    _ => unlocked?"草原から水車へ。\n帰りは木の橋を歩こう。":"草原のフクロウに勝つと\n近道が開通します。"
                };
                ui.Label(caption[focus],right,ui.Y-60,301,69,20,Foam,false,TextAnchor.MiddleCenter,true);
                ui.Label(msg,right,ui.Y+23,303,93,19,Bright,false,TextAnchor.MiddleCenter,true);
                if(focus<6)ui.Button("rdatlas","枝の手帳を開く",right,ui.Y+98,279,49,20,1);
                else ui.Label(unlocked?"黄金の近道　開通":"徒歩の橋　通行可",right,ui.Y+101,302,47,22,Gold,true);
                ui.Button("prevPin","前の枝",right-74,ui.Y+162,132,53,19,4);
                ui.Button("nextPin","次の枝",right+74,ui.Y+162,132,53,19,4);
                ui.Label("OECD  FORD  2015　　登録 6 / 6\n全 42 分野　・　336 の石碑",right,ui.Y+234,306,70,16,Foam);
            }
            ui.Button("density",smallLabels?"全ての枝を表示":"選んだ枝だけ",410,53,172,51,18,4);
            float textWidth=w-893;
            ui.Button("stars","知の星図　・　336 の灯",506+Min(269,textWidth)*.5f,52,Min(269,textWidth),51,19,1);
            if(textWidth>=542)ui.Label("ドラッグで回転　・　２本指で拡縮",646+textWidth/2,51,textWidth-286,44,17,Foam);
            float mid=(w-372)*.5f;
            float width=Min(858,w-412);
            for(int i=0;i<8;i++)pins[i]=default;
            for(int k=0;k<8;k++)
            {
                int i=(focus+k)%8;
                Vector2 p=ui.ScreenPt(cam.WorldToScreenPoint(tree.Anchor(i)));
                p.x=Clamp(p.x,12,l-32);p.y=Clamp(p.y,86,h-219);
                if(smallLabels && i!=focus)
                {
                    ui.Circle(p.x,p.y,12,A(Night,.9f));
                    ui.Star(p.x,p.y,15,Foam);
                    continue;
                }
                float a=i==2||i==3?155:147;
                float x=Clamp(p.x,12+a/2,l-48-a/2);
                float y=Clamp(p.y+42,112,h-(filter==0?271:235));
                // Search in both directions even when a projected island is offscreen.
                for(int pass=0;pass<25;pass++)
                {
                    var r=new Rect(x-a/2,y-22,a,44);
                    bool clash=false;
                    for(int t=0;t<8;t++) if(pins[t].width>0 && pins[t].Overlaps(r)){clash=true;break;}
                    if(!clash){pins[i]=r;break;}
                    y=Clamp(p.y+(pass%2==0?-1:1)*(1+pass/2)*47,112,h-(filter==0?271:235));
                }
                if(pins[i].width==0)continue;
                ui.Line(x,y,p.x,p.y,1.35f,A(Gold,.86f));
                ui.Circle(p.x,p.y,10,i==focus?Gold:Foam);
            }
            for(int i=0;i<8;i++)
            {
                if(pins[i].width==0)continue;
                var pos=pins[i].center;
                float x=pos.x,y=pos.y,a=pins[i].width;
                ui.Box(x,y,a,40,i==focus?Gold:A(Night,.89f),20);
                ui.Box(x,y,a,40,A(Gold,.82f),20,1.1f);
                ui.Label(PinLabel(i),x,y-1,a-8,36,18,i==focus?Night:Foam);
                ui.Register("pin"+i,x,y,a,44);
            }
            if(filter==0)
            {
                ui.Box(mid,h-227,Min(551,width),35,A(Night,.83f),18);
                ui.Label("○ 未踏　● 訪問　◆ 学習中　★ 習得　! 要復習",mid,h-227,Min(540,width-10),35,17,Foam);
            }
            HintStrip(mid,h-149,width);
            float gap=(w-52)/7;
            for(int i=0;i<7;i++)ui.Button("layer"+i,layers[i],26+gap*(i+.5f),h-54,gap-7,53,19,i==filter?1:4);
            ui.Button("smaller","−",w-324,54,63,51,26,4);
            ui.Button("larger","＋",w-250,54,63,51,26,4);
            ui.Button("north","正面",w-158,54,96,51,19,4);
        }
        void ActionFor(string id)
        {
            Cue("click");
            dirty=true;
            if(InquiryAction(id)||WindAction(id)||ChartAction(id)||RidgeAction(id))return;
            switch(id)
            {
                case "start":StartSession(); break;
                case "origin":startCanal=!startCanal;break;
                case "map":OpenMap();break;
                case "quarter":millVista=false;quarter=!quarter;break;
                case "hide":noHud=!noHud;break;
                case "reveal":noHud=false;break;
                case "compass":millVista=false;yaw=region==Beta.Physics&&atRidge?180:0;pitch=10;quarter=false;break;
                case "pause":SetPage(Page.Pause);break;
                case "confirm":SetPage(Page.Confirm);break;
                case "reset":SetPage(Page.Title);break;
                case "resume":SetPage(Page.Field);break;
                case "home":SetPlace(region==Beta.Math?Beta.Start:Beta.Arrival,0);pitch=10;quarter=false;SetPage(Page.Field);Say("近くの拠点へ戻ったよ。");break;
                case "vol-":effectVolume=Max(0,effectVolume-.1f);break;
                case "vol+":effectVolume=Min(1,effectVolume+.1f);break;
                case "offline":quiet=!quiet;break;
                case "larger":Zoom(1);break;
                case "smaller":Zoom(-1);break;
                case "north":mapYaw=0;mapPitch=10;mapRange=10.35f;break;
                case "density":smallLabels=!smallLabels;break;
                case "prevPin":ChooseBranch((focus+7)%8);break;
                case "turnLeaf":leaf=1-leaf;member=-1;break;
                case "itemPrev":IndexStep(-1);break;
                case "itemNext":IndexStep(1);break;
                case "itemClose":member=-1;break;
                case "showRegion":ChooseBranch(Fields.Index[Branch][member].Region);SelectLayer(3);break;
                case "nextPin":ChooseBranch((focus+1)%8);break;
                case "back":
                    if(page==Page.Map)CloseMap();
                    else if(page==Page.Field&&noHud)noHud=false;
                    else if(page==Page.Field||page==Page.Confirm)SetPage(Page.Pause);
                    else if(page==Page.Pause)SetPage(Page.Field);
                    else if(page!=Page.Title)ActAdventure(id);
                    break;
                default:
                    if(id.StartsWith("catalogRow"))member=leaf*PerLeaf+int.Parse(id.Substring(10));
                    else if(id.StartsWith("fieldPin"))ChooseBranch(int.Parse(id.Substring(8)));
                    else if(id.StartsWith("pin"))ChooseBranch(int.Parse(id.Substring(3)));
                    else if(id.StartsWith("layer"))SelectLayer(int.Parse(id.Substring(5)));
                    else ActAdventure(id);
                    break;
            }
        }
    }
}
