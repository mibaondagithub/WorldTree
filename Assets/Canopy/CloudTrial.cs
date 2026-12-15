using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    // Five gates for each half. Timing is bounded by the physics step, so
    // resuming a suspended app never skips a gate. No learning credit here.
    internal sealed class CloudPath
    {
        public const int Count=5,Need=3;
        public int leaf,part,passed,stars,requested;
        public float lane,lap,travel,flare;
        public bool ended=>passed==Count;
        public bool enough=>stars>=Need;
        public int target=>Lane(leaf,part,passed);
        public float ahead=>(1-lap)*SkyPass.GateLength;
        public float period=>part==0?2.36f:2.04f;
        public static int Lane(int leaf,int part,int n)
        {
            // Rotate a balanced five-note phrase. Every stage must use all
            // three lanes. Standing still can never reach the pass threshold.
            int direction=((leaf/3+part)&1)==0?1:-1;
            int offset=n==0||n==3?0:n==1?1:n==2?2:(leaf/6%2==part?1:2);
            return (leaf+2*part+6+direction*offset)%3-1;
        }
        public void Start(int chapter,int phase)
        {
            leaf=chapter;part=phase;
            stars=passed=requested=0;
            lap=travel=lane=flare=0;
        }
        public void Position(int slot){requested=Clamp(slot,-1,1);}
        public int Tick(float elapsed)
        {
            if(ended)return 0;
            float dt=Clamp(elapsed,0,.06f);
            flare=Max(0,flare-dt*1.76f);
            lane=MoveTowards(lane,requested,3.8f*dt);
            travel+=SkyPass.GateLength*dt/period;
            lap+=dt/period;
            if(lap<1)return 0;
            bool hit=Abs(target-lane)<.42f;
            if(hit){stars++;flare=1;}
            lap-=1;passed++;
            return hit?1:-1;
        }
    }

    public sealed partial class Journey
    {
        enum Flight { Welcome, Running, Waiting, Lost, Clear }
        Flight flying;
        SkyPass skyPath;
        readonly CloudPath wind=new CloudPath();
        bool windExam;
        int skyMessage;
        float airTime;
        Quaternion beforeSky;
        bool InSky=>page==Page.Sky;
        bool OnWind=>InSky&&flying==Flight.Running;
        static string LaneName(int slot)=>slot==-1?"左":slot==0?"中央":"右";
        void EnterWind(int phase)
        {
            if(!climbing)return;
            if(phase==0)
            {
                chosen=standing;
                ResetSheet();windExam=true;
                schedule=logbook.Trial(canopy,chosen);
                skyPath??=new SkyPass(world,pal);
                beforeSky=avatar.localRotation;
            }
            wind.Start(chosen,phase);
            skyMessage=0;airTime=0;
            flying=Flight.Welcome;
            skyPath.root.gameObject.SetActive(true);
            avatar.SetParent(skyPath.rider,false);
            avatar.localPosition=Vector3.zero;
            avatar.localRotation=Quaternion.identity;
            SetPage(Page.Sky);
        }
        void PackSky()
        {
            skyPath.root.gameObject.SetActive(false);
            avatar.SetParent(actor,false);avatar.localPosition=Vector3.zero;
            avatar.localRotation=beforeSky;speed=0;
            mood=Mood.Idle;moodUntil=0;
        }
        void FreezeSky()
        {
            if(!OnWind)return;
            flying=Flight.Waiting;ResetContacts();speed=0;dirty=true;
        }
        bool WindAction(string key)
        {
            if(page==Page.Field&&climbing&&key=="windRace"&&near!=""){EnterWind(0);return true;}
            if(!InSky)return false;
            switch(key)
            {
                case "windGo":
                    if(flying==Flight.Welcome||flying==Flight.Waiting)
                    {flying=Flight.Running;skyMessage=0;Cue("warp");}
                    break;
                case "windStop":FreezeSky();break;
                case "windL":if(OnWind)wind.Position(-1);break;
                case "windC":if(OnWind)wind.Position(0);break;
                case "windR":if(OnWind)wind.Position(1);break;
                case "windAgain":
                    if(flying==Flight.Lost)
                    {
                        wind.Start(chosen,wind.part);skyMessage=0;flying=Flight.Running;
                    }
                    break;
                case "windQuiz":
                    if(flying==Flight.Clear){PackSky();StartLeaf(0,true);}
                    break;
                case "back":
                    if(OnWind){FreezeSky();break;}
                    PackSky();ResetSheet();SetPage(Page.Field);
                    Say("石碑に戻ったよ。途中の解答は記録しません。");break;
            }
            return true;
        }
        void TickWind(float dt)
        {
            if(!InSky)return;
            if(flying!=Flight.Waiting)airTime+=dt;
            if(OnWind)
            {
                speed=.94f;
                int update=wind.Tick(dt);
                if(update!=0)
                {
                    skyMessage=update;
                    Cue(update==1?"molt":"click");
                    if(wind.ended)
                    {
                        flying=wind.enough?Flight.Clear:Flight.Lost;
                        SetPage(Page.Sky);Cue(wind.enough?"win":"loss");
                    }
                    dirty=true;
                }
            }
            else speed=0;
            avatar.localRotation=Quaternion.Euler(0,(wind.requested-wind.lane)*19,0);
            skyPath.Animate(airTime,SkyPass.Step*wind.lane,wind.ended?-1:wind.ahead,wind.target,
                wind.travel,wind.ended?0:wind.flare);
        }
        void DrawWind()
        {
            float x=ui.X,h=ui.H,w=ui.W;
            bool play=OnWind;
            ui.Box(221,64,389,84,A(Night,.87f),25);
            ui.Icon("diamond",63,63,20,Gold);
            ui.Left("雲鯨の試練　／　"+(wind.part==0?"朝の渡り":"宵の渡り"),97,47,300,35,21,Gold,true);
            ui.Left(Course.name+"　・　"+ShortSteps[Elevation],97,81,305,35,18,Bright);
            ui.Box(w-267,65,255,83,A(Night,.84f),20);
            for(int i=0;i<5;i++)
            {
                float l=w-355+i*44;
                ui.Circle(l,53,34,A(Tea,.74f),1);
                ui.Star(l,53,24,i<wind.stars?Gold:A(Foam,.36f));
            }
            ui.Label("集めた星 "+wind.stars+"　／　目標 3",w-267,88,233,32,17,Bright);
            if(play)
            {
                ui.Seal("windStop","pause","休憩",w-69,61,62);
                ui.Box(x,h-145,436,58,A(Night,.89f),24);
                string eventText=skyMessage==0?"":skyMessage>0?"星を集めた　　":"雨雲だ！　　";
                ui.Label(eventText+"次の星　"+LaneName(wind.target)+"　"+(wind.passed+1)+" / 5",x,h-145,409,53,23,Gold,true);
                for(int i=-1;i<=1;i++)
                {
                    float l=x+i*221;
                    string id=i<0?"windL":i==0?"windC":"windR";
                    bool lit=wind.requested==i;
                    ui.Button(id,LaneName(i)+"へ",l,h-66,205,74,26,lit?1:4);
                    if(i==wind.target)
                    {
                        ui.Circle(l-65,h-66,36,Night);
                        ui.Star(l-65,h-66,29,Gold);
                    }
                }
                return;
            }
            ui.Seal("back","x","帰る",w-66,57,59);
            ui.Frame(x,h-176,1024,304,true);
            bool lost=flying==Flight.Lost,clear=flying==Flight.Clear,pause=flying==Flight.Waiting;
            string title=pause?"風を止めています":lost?"もう一度、風に乗ろう":clear?"星の道がつながった":wind.part==0?"空を泳ぐ雲鯨を追って":"もう一つの枝まで";
            string text=pause?"今の速さと位置から再開します。":lost?"星を三つ集めると次へ進めます。この区間からやり直せます。":
                clear?(wind.part==0?"最初の二問を解くと、次の渡りへ進みます。":"残り三問へ。合計四問正解で習得の星と雲鯨の鈴が残ります。"):
                "行きたい列を押して、×の雨雲をよけ、金の星門をくぐろう。五つのうち三つで成功！";
            ui.Label(title,x,h-273,926,61,33,Gold,true);
            ui.Label(text,x,h-213,940,63,21,Bright,false,TextAnchor.MiddleCenter,true);
            string note=clear?"全問を終えると手帳に記録されます。":"二つの渡りと総合試験。帰ると途中の解答は残りません。";
            ui.Label(note,x,h-160,943,42,18,Jade);
            ui.Button("back","石碑へ帰る",x-207,h-93,304,63,23,4);
            ui.Button(lost?"windAgain":clear?"windQuiz":"windGo",pause?"再開":lost?"同じ区間に挑む":clear?"問いに進む":"走り出す",x+169,h-93,387,65,25,1);
        }
    }
}
