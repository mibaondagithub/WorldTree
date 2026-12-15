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
        Trials trials;
        Evolution growth;
        Exam exam;
        Lesson lesson;
        Attempt resolved, mistake;
        int serial, wrongPage, chapter;
        string token, retryFromReview;
        bool lifetime;
        bool hinted, molted, newWin, gain, inExam;
        readonly List<Attempt> history=new List<Attempt>();
        readonly Dictionary<string,Waypoint> origins=new Dictionary<string,Waypoint>();
        Page notesReturn;
        readonly HashSet<string> usedHints=new HashSet<string>();
        Page helpReturn=Page.Title, bookReturn=Page.Book;
        readonly string[] titles={"時間の単位","長さの単位","平均の速さ","道のりと時間"};
        readonly string[][] units={
            new[]{"u01","u02","u03"},new[]{"l01","l02","l03"},new[]{"v01","v02","v03","v04"},new[]{"d01","d02"} };
        readonly string[] chapters={
            "時計の秒針がひと回りすると、長い針はひと目盛り進みます。分を秒に直すときは、分の数に60を掛けます。",
            "道のりを足す前に単位をそろえます。キロは千を、センチは百分の一を表します。長い単位から短い単位に変えると数は大きくなります。",
            "同じ道のりでも、かかる時間が短いほど速く進んだことになります。平均の速さは道のりを経過時間で割った値です。",
            "速さが一定なら、同じ時間に進む道のりはいつも同じです。時間が何倍かになると道のりも同じだけ増えます。"};
        readonly string[] equations={"1 分 ＝ 60 秒","1 km ＝ 1000 m　　1 m ＝ 100 cm","平均の速さ ＝ 道のり ÷ 時間","道のり ＝ 速さ × 時間"};
        readonly string[] examples={"例　3分15秒なら、60 × 3 ＋ 15 ＝ 195 秒。","例　0.8 km と 90 m を足すと、800 ＋ 90 ＝ 890 m。","例　道のりが 42 m、時間が 7 秒なら、毎秒 6 m。","例　毎秒 5 m の舟は、9 秒で 45 m 進む。"};
        static readonly string[] names={"木の葉フクロウ","雨つぶコイ"};
        readonly Vignette[] demos=new Vignette[2];
        Transform showcase;
        class Vignette { public Fox fox; public Evolution growth; public Transform root; }
        static string LabelFor(Attempt a,Lesson l)
        {
            int k=Array.IndexOf(l.choiceIds,a.choiceId);
            return k<0?"？":l.choices[k];
        }
        static string MarksJa(Marks m)=>m==Marks.None?"鈴と紅のしるし":m==(Marks.Math|Marks.Physics)?"翠の角 と 水のひれ":m==Marks.Math?"翠の角":"水のひれ";
        string Appearance=>stage==4?"星環と三尾　／　"+MarksJa(traits):stage==3?"三尾　／　"+MarksJa(traits):stage==2?"二尾　／　"+MarksJa(traits):MarksJa(traits);
        partial void BuildAdventure()
        {
            showcase=Node("同じ体格、別の旅",transform);
            showcase.position=Y*830;
            var material=pal.Paint(Color.white);
            for(int i=0;i<2;i++)
            {
                var demo=demos[i]=new Vignette {fox=new Fox(),growth=Evolution.Example(i==0?Beta.Math:Beta.Physics),root=Node("脱皮",showcase)};
                demo.root.localPosition=new Vector3((i==0?-1:1)*1.12f,-.65f,0);
                var mesh=new Carving();
                mesh.Oval(Vector3.zero,new Vector3(1,.085f,.65f),i==0?0x347b74:0x385982,32,8);
                mesh.Ring(Vector3.up*.008f,.85f,.017f,0xffdd87,true);
                mesh.Finish(demo.root,material,"台座").localPosition=Y*-.091f;
                var model=Node("しるし",demo.root);
                model.localRotation=Quaternion.Euler(0,i==0?138:222,0);
                demo.fox.Build(model,pal.Paint);
            }
            showcase.gameObject.SetActive(false);
        }
        partial void NewAdventure()
        {
            lifetime=false;
            trials=new Trials();growth=new Evolution();exam=null;
            lesson=null;resolved=mistake=null;
            serial=wrongPage=chapter=mathScore=physicsScore=0;
            history.Clear();usedHints.Clear();origins.Clear();
            unlocked=mastered=molted=inExam=hinted=false;
            retryFromReview="";near="";active="";pressLabel="";
            NewTutorSession();
        }
        partial void NewTutorSession();
        partial void FindNearby()
        {
            int r=region==Beta.Math?0:1;
            string before=near;
            var p=actor.position;
            float D(Vector3 q)=>new Vector2(p.x-q.x,p.z-q.z).magnitude;
            float encounter=D(Beta.Battles[r]), stone=D(Beta.Stones[r]);
            if(r==0&&D(Beta.Gate)<2.64f){near="gate";pressLabel="転移門を調べる";}
            else if(Min(encounter,stone)<4.9f)
            {
                near=encounter<=stone+.016f?"fight":"read";
                pressLabel=near=="fight"?names[r]+"に挑む":"石碑を読む";
            }
            else if(D(Beta.Ridge)<3.35f){near="exam";pressLabel="峠の総合試験";}
            else if(r==1&&p.z>49 && p.z<59 && p.x>=2){near="read";pressLabel="水車を調べる";}
            else near="";
            if(near!=before)dirty=true;
        }
        partial void CheckProps(float x,float z,ref bool ok)
        {
            for(int i=0;i<2;i++)
            {
                if((x-Beta.Stones[i].x)*(x-Beta.Stones[i].x)+(z-Beta.Stones[i].z)*(z-Beta.Stones[i].z)<1.1f)ok=false;
                if((x-Beta.Battles[i].x)*(x-Beta.Battles[i].x)+(z-Beta.Battles[i].z)*(z-Beta.Battles[i].z)<.75f)ok=false;
            }
        }
        partial void TickAdventure(float dt)
        {
            if(page==Page.Field)growth.Tick(dt,region,0,speed>.1f?1:0);
            if(page==Page.Tutor)TickTutor();
            bool demo=page==Page.Compare;
            if(demo!=showcase.gameObject.activeSelf)showcase.gameObject.SetActive(demo);
            if(demo)foreach(var d in demos)d.fox.Pose(now,0,Mood.Idle,d.growth.Traits,d.growth.Stage);
        }
        partial void TickTutor();
        partial void SpecialCamera(float dt)
        {
            if(page==Page.Compare)
            {
                cam.orthographic=true;cam.orthographicSize=1.58f;
                cam.transform.SetPositionAndRotation(showcase.position+new Vector3(0,1.59f,-8.95f),Quaternion.Euler(11,0,0));
                Shader.SetGlobalFloat("_PaperMap",1);
                return;
            }
            if(page==Page.Molt||page==Page.Status||page==Page.Defeat||page==Page.Victory)
            {
                bool status=page!=Page.Molt;
                var to=actor.position+Y*(stage>=4?(status?.89f:1.02f):.71f);
                var view=Quaternion.Euler(9,avatar.eulerAngles.y+146+(status?4*Sin(now):10*Sin(now*1.2f)),0);
                float narrow=1-InverseLerp(1.32f,1.78f,cam.aspect);
                float dist=(status?3.04f+.69f*narrow:3.32f)+Max(0,stage-1)*(status?.34f:.143f);
                if(!status&&stage>=4)dist+=1.04f;
                cam.fieldOfView=46;
                // The character sits in the left opening of the character sheet.
                if(status)
                {
                    // Account for the safe-area width and for the fan behind the hips.
                    float left=ui.Pixel(new Vector2((ui.X-76)*.5f,ui.Y)).x/Max(1,Screen.width);
                    float span=dist*2*Tan(cam.fieldOfView*Deg2Rad*.5f)*cam.aspect;
                    to+=view*Vector3.right*((.5f-left)*span+.13f-.055f*narrow);
                }
                cam.transform.SetPositionAndRotation(to+view*Vector3.back*dist,view);
                spirit.position=actor.position+view*new Vector3(status?(stage>1?.69f:-.52f):stage>=4?-1.27f:-1.03f,(stage>1?1.66f:1.42f)+.075f*Sin(now*2),.37f);
                spirit.rotation=Quaternion.Euler(0,view.eulerAngles.y,7*Sin(now));
            }
        }
        void Challenge(string id,bool examMode=false,bool review=false)
        {
            lesson=trials.Get(id);
            if(lesson==null)return;
            inExam=examMode;
            if(!examMode)exam=null;
            if(!review)retryFromReview="";
            token="act"+(++serial);resolved=null;hinted=usedHints.Contains(id);
            molted=newWin=gain=false;
            SetPage(Page.Battle);
        }
        void Answer(int i)
        {
            if(page!=Page.Battle||resolved!=null||lesson==null||i<0||i>=lesson.choices.Length)return;
            var a=trials.Submit(token,lesson.id,lesson.choiceIds[i],hinted);
            if(a==null)return;
            origins[a.attemptId]=new Waypoint{position=actor.position,regionId=region,conceptId=lesson.conceptId,yaw=yaw,pitch=pitch};
            resolved=a;history.Add(a);progressVersion++;
            if(inExam && !exam.Add(a))throw new InvalidOperationException("Exam ordering");
            int before=growth.Stage;
            gain=growth.Apply(a,lesson.region)&&a.correct;
            mathScore=growth.Level(Beta.Math);physicsScore=growth.Level(Beta.Physics);
            lessonsDone=mathScore+physicsScore;
            traits=growth.Traits;stage=growth.Stage;molted=stage>before;
            newWin=!unlocked&&trials.Unlocked;
            unlocked=trials.Unlocked;
            mood=a.correct?Mood.Win:Mood.Lose;moodUntil=now+1.45f;
            Cue(a.correct?"win":"loss");
            if(a.correct)
            {
                usedHints.Remove(lesson.id);
                SetPage(Page.Victory);
            }
            else
            {
                mistake=a;wrongPage=0;
                if(!inExam)
                {
                    SetPlace(region==Beta.Math?Beta.Start:Beta.Arrival,0);
                    pitch=10;quarter=false;
                }
                SetPage(Page.Defeat);
            }
            if(inExam&&exam.Count==5&&exam.Mastered)mastered=true;
            TraceAnswer(a);
        }
        partial void TraceAnswer(Attempt a);
        void ContinueAfterAnswer()
        {
            if(molted&&page==Page.Victory)
            {
                SetPage(Page.Molt);Cue("molt");mood=Mood.Molt;moodUntil=now+3.4f;return;
            }
            if(inExam)
            {
                if(exam.Count<5) Challenge(exam.Ids[exam.Count],true); else {inExam=false;SetPage(Page.Results);}
                return;
            }
            if(!string.IsNullOrEmpty(retryFromReview)){Challenge(retryFromReview);return;}
            SetPage(Page.Field);
        }
        void Warp()
        {
            if(!unlocked||!trials.Unlocked||inExam)return;
            SetPlace(Beta.Arrival,Beta.WarpYaw);pitch=6;quarter=false;millVista=true;vista=1;
            SetPage(Page.Field);Cue("warp");Say("物理の水路　　雨つぶコイにも挑戦しよう。");
            Debug.Log("WT warp destination="+Beta.Wheel+" region="+region+" pos="+actor.position.ToString("F3"));
        }
        void OpenNotes(){notesReturn=page;wrongPage=0;SetPage(Page.Notes);}
        partial void ActAdventure(string id)
        {
            switch(id)
            {
                case "help":helpReturn=page;SetPage(Page.Help);break;
                case "status":SetPage(Page.Status);break;
                case "compare":SetPage(Page.Compare);break;
                case "timespan":lifetime=!lifetime;break;
                case "journal":bookReturn=Page.Field;SetPage(Page.Book);break;
                case "notes":OpenNotes();break;
                case "quest":SetPage(Page.Quest);break;
                case "postcard":
                    if(page==Page.Quest&&JourneyComplete){SetPage(Page.Postcard);Cue("molt");}
                    break;
                case "gate":SetPage(Page.Gate);break;
                case "read":chapter=region==Beta.Math?0:2;SetPage(Page.Stone);break;
                case "fight":Challenge(region==Beta.Math?"v01":"v03");break;
                case "retry":Challenge(lesson.id,false,!string.IsNullOrEmpty(retryFromReview));break;
                case "review":retryFromReview=lesson.id;Challenge(trials.Review(lesson.id)??"u01",false,true);break;
                case "exam":exam=new Exam();Challenge(exam.Ids[0],true);break;
                case "hint":hinted=true;usedHints.Add(lesson.id);break;
                case "next":ContinueAfterAnswer();break;
                case "warp":Warp();break;
                case "ask":OpenTutor(mistake);break;
                case "teach":OpenTutor(resolved);break;
                case "field":inExam=false;SetPage(Page.Field);break;
                case "nextNotes":wrongPage++;break;
                case "prevNotes":wrongPage=Max(0,wrongPage-1);break;
                case "back":
                    switch(page)
                    {
                        case Page.Help:SetPage(helpReturn);break;
                        case Page.Postcard:SetPage(Page.Quest);break;
                        case Page.Lesson:SetPage(bookReturn);break;
                        case Page.Notes:SetPage(notesReturn);break;
                        case Page.Tutor:ReturnTutor();break;
                        case Page.Compare:SetPage(Page.Status);break;
                        case Page.Molt:case Page.Victory:ContinueAfterAnswer();break;
                        default:inExam=false;SetPage(Page.Field);break;
                    }
                    break;
                default:
                    if(id.StartsWith("answer")) Answer(int.Parse(id.Substring(6)));
                    else if(id.StartsWith("unit"))
                    {bookReturn=page;chapter=int.Parse(id.Substring(4));SetPage(Page.Lesson);}
                    else if(id.StartsWith("learn"))Challenge(id.Substring(5));
                    else if(id.StartsWith("noted"))
                    {
                        int ix=int.Parse(id.Substring(5));
                        var e=trials.Errors[ix];
                        OpenTutor(e);
                    }
                    else TutorAction(id);
                    break;
            }
        }
        partial void OpenTutor(Attempt a);
        partial void ReturnTutor();
        partial void TutorAction(string id);
    }
}
