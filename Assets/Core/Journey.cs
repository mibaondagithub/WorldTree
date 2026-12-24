using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    [DisallowMultipleComponent]
    public sealed partial class Journey : MonoBehaviour
    {
        enum Page
        {
            Title, Field, Map, Pause, Confirm, Choice, Battle, Defeat, Victory, Tutor, Notes,
            Book, Lesson, Status, Quest, Trial, Results, Molt, Stone, Talk, Compare, Help, Gate, Postcard, Courses, Sky, Arrival, Inquiry
        }
        Page page=Page.Title;
        Silk ui;
        Valley valley;
        Fox fox;
        Atlas tree;
        Palette pal;
        Camera cam;
        Transform world, actor, avatar, atlas, spirit;
        float now,yaw,pitch=11,range=4.75f,speed,zone,stageZoom,zoomGoal;
        float mapYaw,mapPitch=10,mapRange=10.35f;
        float nextButton;
        bool visitedBridge;
        bool dirty=true,markedMath,markedPhysics,atRidge,atWheel,returned,unlocked;
        bool noHud,startCanal,initialized,quiet,quarter;
        int walked;
        int stage,focus=6,filter;
        // The valley and the mountain retain separate records. Carry the
        // older valley form uphill without altering its score or the proof.
        int BodyStage=>climbing?Max(stage,logbook.Shape):stage;
        int lessonsDone;
        Marks traits;
        Mood mood;
        float moodUntil;
        Vector3 safe;
        Waypoint previous;
        Vector2 stick,stickAt;
        RectTransform pad,thumb;
        string active="",near="",region=Beta.Math;
        string toast="";
        float toastUntil;
        bool millVista;
        float vista;
        int progressVersion;
        float effectVolume=.66f;
        string RegionJa => region==Beta.Math?"数学の草原":"物理の水路";
        static Transform Node(string name,Transform owner)
        {
            var t=new GameObject(name).transform;t.SetParent(owner,false);return t;
        }
        Vector3 Surface(Vector3 p)
        {
            p.y=valley.Height(p.x,p.z)+.034f;return p;
        }
        void Awake()
        {
            Application.targetFrameRate=60;
            QualitySettings.vSyncCount=0;
            cam=Camera.main;
            cam.nearClipPlane=.06f;cam.farClipPlane=365;
            cam.clearFlags=CameraClearFlags.Skybox;
            cam.allowMSAA=true;cam.allowHDR=false;
            ui=new Silk(transform);
            pal=new Palette();
            world=Node("風の谷",transform);
            valley=new Valley();valley.Build(world,pal.Paint);
            actor=Node("旅人",world);avatar=Node("鈴狐",actor);
            fox=new Fox();fox.Build(avatar,pal.Paint);
            atlas=Node("知の樹",transform);
            atlas.position=Vector3.up*500;
            Fields.Validate();
            BuildCanopy();
            PrepareInquiry();
            tree=new Atlas();tree.Build(atlas,pal.Paint);
            atlas.gameObject.SetActive(false);
            BuildLandscape();
            BuildAdventure();
            BuildPortrait();
            Physics.SyncTransforms();
            SetPlace(Beta.Start,0,false);
            BeginSound();
            Draw();
            initialized=true;
            Debug.Log("WT boot "+Application.version+" "+Screen.width+"x"+Screen.height+" input="+(Touchscreen.current!=null?"touch":"pointer"));
        }
        void Start()
        {
            StartProof();
        }
        void StartSession()
        {
            NewInquirySession();
            ResetContacts();
            visitedBridge=false;
            noHud=quarter=unlocked=markedMath=markedPhysics=atWheel=atRidge=returned=false;
            progressVersion=stage=lessonsDone=filter=0;
            traits=Marks.None; mood=Mood.Idle; moodUntil=0;
            stageZoom=zoomGoal=speed=0;mapYaw=0;mapPitch=10;mapRange=10.35f;
            pitch=10;range=4.75f;
            NewAdventure();ResetCrown();
            SetPlace(startCanal?Beta.Arrival:Beta.Start,0,true);
            SetPage(Page.Field);
            string first=Application.isMobilePlatform?"左で移動、右で見回す。橋の先へ歩いてみよう。":"W A S D で移動。右側をドラッグして見回そう。";
            Say(startCanal?"水車のそばから出発。橋を渡って草原へ。":first,5.6f);
            Debug.Log("WT session "+region);
        }
        void SetPlace(Vector3 pos,float look,bool visit=true)
        {
            if (!valley.Walkable(pos.x,pos.z)) throw new InvalidOperationException("Unsafe spawn "+pos);
            walked=0;millVista=false;vista=0;
            safe=actor.position=Surface(pos);yaw=look;avatar.rotation=Quaternion.Euler(0,look,0);
            if(visit) Visit();
        }
        void Visit()
        {
            var pos=actor.position;
            var r=Beta.Region(pos.z);
            bool w=(pos.z>=46 && pos.z<58 && Abs(pos.x)<9), hill=pos.z>=77;
            if (r!=region || r==Beta.Math&&!markedMath || r==Beta.Physics&&!markedPhysics)
            {
                region=r;
                if(r==Beta.Math)markedMath=true;else markedPhysics=true;
                dirty=true;progressVersion++;
                if(markedMath && markedPhysics) Say(RegionJa+"　へようこそ");
            }
            if(w&&!atWheel){atWheel=true;Say("水車を発見　　丘の上から谷を見渡そう");dirty=true;progressVersion++;}
            if(hill&&!atRidge){atRidge=true;Say("見晴らしの丘　　振り返ると草原が見えるよ");dirty=true;progressVersion++;}
            if(walked==0 && (startCanal?w:pos.z<0))walked=1;
        }
        // Only an uninterrupted walk from the chosen origin counts. SetPlace resets an unfinished leg.
        void TrackCrossing(Vector3 p)
        {
            if(returned)return;
            bool wheel=p.z>=46&&p.z<=58&&Abs(p.x)<9, meadow=p.z<0;
            bool home=startCanal?wheel:meadow, far=startCanal?meadow:wheel;
            bool deck=p.z>20&&p.z<40&&Abs(p.x)<=3.4f;
            if(deck&&!visitedBridge){visitedBridge=true;progressVersion++;}
            switch(walked)
            {
                case 1:if(deck)walked=2;break;
                case 2:if(far)walked=3;break;
                case 3:if(deck)walked=4;break;
                case 4:
                    if(!home)break;
                    returned=true;Say("橋の往復を達成！　次は魔物と腕試し。");
                    dirty=true;progressVersion++;
                    break;
            }
        }
        void Say(string line,float seconds=3.1f)
        {
            toast=line;toastUntil=now+seconds;dirty=true;
        }
        void SetPage(Page p)
        {
            if(page==Page.Tutor && p!=Page.Tutor) CloseTutor();
            page=p;revealTime=now;dirty=true;noHud=false;
            nextButton=Time.unscaledTime+.12f;
            ResetContacts();
            if(p!=Page.Field) speed=0;
        }
        void OpenMap()
        {
            if(page!=Page.Field || stageZoom>.001f) return;
            previous=new Waypoint{position=actor.position,regionId=region,yaw=yaw,pitch=pitch,conceptId=region==Beta.Math?"speed.average":"motion.distance",spawnId="view"};
            mapOriginal=progressVersion;
            ReadProgress();
            ChooseBranch(climbing?canopy.fields[standing/8].group:region==Beta.Math?6:7);
            if(climbing){filter=2;member=standing/8-Canopy.Bounds[Branch];leaf=member/PerLeaf;}
            mapYaw=0;mapPitch=10;mapRange=10.35f;
            zoomGoal=1;SetPage(Page.Map);
        }
        int mapOriginal;
        void CloseMap()
        {
            if(page!=Page.Map)return;
            ShutStars();
            zoomGoal=0;
            ResetContacts();
            dirty=true;
        }
        void Walk(float dt)
        {
            var move=stick;
            var keys=Keys;
            if(keys!=null)
            {
                if(keys.leftArrowKey.isPressed||keys.aKey.isPressed)move.x--;
                if(keys.rightArrowKey.isPressed||keys.dKey.isPressed)move.x++;
                if(keys.upArrowKey.isPressed||keys.wKey.isPressed)move.y++;
                if(keys.downArrowKey.isPressed||keys.sKey.isPressed)move.y--;
                yaw+=((keys.eKey.isPressed?1:0)-(keys.qKey.isPressed?1:0))*105*dt;
            }
            move=Vector2.ClampMagnitude(move,1);
            Vector3 direction=Quaternion.Euler(0,yaw,0)*new Vector3(move.x,0,move.y);
            speed=MoveTowards(speed,move.magnitude,dt*10);
            Vector3 pos=actor.position;
            if (move.sqrMagnitude>.006f)
            {
                millVista=false;
                avatar.rotation=Quaternion.Slerp(avatar.rotation,Quaternion.LookRotation(direction),1-Exp(-17*dt));
                Vector3 ds=direction*(dt*5.65f);
                if(climbing){BranchWalk(pos,ds);CheckTrail();return;}
                int n=Max(1,CeilToInt(ds.magnitude/.14f));ds/=n;
                for(int i=0;i<n;i++)
                {
                    if(Clear(pos.x+ds.x,pos.z))pos.x+=ds.x;
                    if(Clear(pos.x,pos.z+ds.z))pos.z+=ds.z;
                }
                pos=Surface(pos);
                actor.position=pos;
                if(IsSafe(pos))safe=pos;
                Visit();TrackCrossing(pos);
            }
            if(climbing){CheckTrail();return;}
            if(!IsSafe(actor.position))
            {
                walked=0;actor.position=safe; speed=0;Say("足元が危ないよ。安全な場所へ戻ったよ。");
            }
            FindNearby();
        }
        bool IsSafe(Vector3 p)=>p.y>-2 && Abs(p.y-valley.Height(p.x,p.z))<1.1f && valley.Walkable(p.x,p.z);
        bool Clear(float x,float z)
        {
            if(!valley.Walkable(x,z))return false;
            if(Abs(x)<1.1f && z>-20 && z<85)return true;
            bool okay=true;CheckProps(x,z,ref okay);return okay;
        }
        void CameraPose(float dt)
        {
            float last=stageZoom;
            stageZoom=MoveTowards(stageZoom,zoomGoal,dt*1.24f);
            if((last<.71f)!=(stageZoom<.71f))
            {
                world.gameObject.SetActive(stageZoom<.71f);
                atlas.gameObject.SetActive(stageZoom>=.71f);
                dirty=true;
            }
            if(last!=stageZoom)dirty=true;
            if(page==Page.Map&&stageZoom<=0 && zoomGoal==0)
            {
                float err=(actor.position-previous.position).magnitude;
                float ang=Max(Abs(DeltaAngle(yaw,previous.yaw)),Abs(DeltaAngle(pitch,previous.pitch)));
                bool ok=region==previous.regionId && progressVersion==mapOriginal && err<.1f && ang<2;
                Debug.Log($"WT restore pos={actor.position:F3} d={err:F4} yaw={yaw:F1} angle={ang:F3} progress={progressVersion} ok={ok}");
                if(!ok)Debug.LogError("Map modified session");
                SetPage(Page.Field);
            }
            if(stageZoom>=.71f)
            {
                float blend=SmoothStep(0,1,InverseLerp(.71f,1,stageZoom));
                cam.orthographic=true;
                if(stars){SkyCamera();return;}
                cam.orthographicSize=mapRange*Lerp(1.12f,1f,blend);
                Quaternion rot=Quaternion.Euler(mapPitch,mapYaw,0);
                var target=atlas.position + rot*Vector3.right*(cam.orthographicSize*3.6f/10);
                cam.transform.SetPositionAndRotation(target-rot*Vector3.forward*40,rot);
                tree.Show(focus,markedMath,markedPhysics,unlocked,now);
                return;
            }
            cam.orthographic=false;
            float z=SmoothStep(0,1,InverseLerp(0,.71f,stageZoom));
            float close=quarter?.48f:0;
            float high=Max(close,z);
            vista=MoveTowards(vista,millVista?1f:0f,dt*1.55f);
            float vistaBlend=SmoothStep(0,1,vista)*(1-high);
            float closeUp=(1-InverseLerp(2.4f,4.5f,range))*(1-high)*(1-vistaBlend);
            Vector3 point=actor.position + Vector3.up*(1.05f+.04f*BodyStage+2.09f*vistaBlend-.28f*closeUp);
            if(climbing)point+=Vector3.up*(.81f*(1-closeUp)*(1-high));
            float angle=Lerp(pitch,70,high)-14*vistaBlend;
            Quaternion view=Quaternion.Euler(angle,yaw,0);
            float framing=Max(0,BodyStage-1)*(.15f+closeUp*.41f);
            float distance=quarter?Lerp(climbing?18:12,79,z):Lerp(range+framing,79,z*z);
            distance=Lerp(distance,7.72f,vistaBlend);
            Vector3 back=view*Vector3.back;
            cam.fieldOfView=Lerp(climbing?61:53,42,high)+8*vistaBlend;
            if(high<.3f && Physics.SphereCast(point,.17f,back,out RaycastHit hit,distance,~0,QueryTriggerInteraction.Ignore)) distance=Max(.68f,hit.distance-.12f);
            var position=point+back*distance;
            if(climbing)position.y=Max(position.y,Terraces.Ground(position.x,position.z)+.38f);
            else if(high<.5f&&valley.Walkable(position.x,position.z))
                position.y=Max(position.y,valley.Height(position.x,position.z)+.37f);
            cam.transform.SetPositionAndRotation(position,view);
            SpecialCamera(dt);
        }
        void Update()
        {
            if(!initialized)return;
            float dt=Min(.06f,Time.unscaledDeltaTime);
            if(ui.Resize()){ResetContacts();dirty=true;}
            if(page!=Page.Arrival)ReadInput();
            TickInquiry();
            if(page==Page.Arrival&&!AdvanceArrival())
            {
                TickSound(dt);
                RecordFrame();
                return;
            }
            bool freeze=page==Page.Pause||page==Page.Confirm;
            if(!freeze)now+=dt;
            if(page==Page.Field && stageZoom==0) Walk(dt);
            if(page==Page.Title) {actor.position=safe;avatar.rotation=Quaternion.Euler(0,145,0);}
            if(now>toastUntil&&toast.Length!=0){toast="";dirty=true;}
            if(moodUntil<=now)mood=speed>.1f?Mood.Walk:Mood.Idle;
            TickAdventure(dt);TickWind(dt);
            zone=MoveTowards(zone,AirTone,dt*.8f);
            Palette.Set(zone,stageZoom>=.71f?1:0,now);HighSky();
            if(world.gameObject.activeSelf)
            {
                if(climbing)ridges.Tick(now,actor.position,standing);
                else {valley.ClearPassage(actor.position);valley.Tick(now);}
                fox.Pose(now,speed,mood,traits,BodyStage);
                avatar.localScale=Vector3.one*(1+Min(BodyStage,5)*.07f);
                TickLandscape(dt);
            }
            if(InSky)skyPath.View(cam);else CameraPose(dt);
            InquiryCamera();
            FramePortrait();TickSound(dt);
            if(dirty || page==Page.Map && (mapMoving || stageZoom<1))Draw();
            if(page==Page.Field&&!noHud && pad && thumb)
            {
                var c=moveId.HasValue?stickAt:new Vector2(125,ui.H-132);
                pad.anchoredPosition=new Vector2(c.x,-c.y);
                thumb.anchoredPosition=pad.anchoredPosition+stick*51;
            }
            AnimateUI(dt);
            RecordFrame();
        }
        void OnApplicationPause(bool paused){ if(initialized) {ResetContacts();dirty=true;if(paused&&!simulated){SuspendInquiry();if(page==Page.Field)SetPage(Page.Pause);else FreezeSky();}} }
        void OnApplicationFocus(bool focused){if(initialized&&!simulated){ResetContacts();dirty=true;if(!focused){SuspendInquiry();FreezeSky();}}}
        partial void StartProof();
        partial void RecordFrame();
        partial void BuildLandscape();
        partial void TickLandscape(float dt);
        partial void TickAdventure(float dt);
        partial void BuildAdventure();
        partial void NewAdventure();
        partial void CloseTutor();
        partial void SpecialCamera(float dt);
        partial void FindNearby();
        partial void CheckProps(float x,float z,ref bool ok);
        partial void ActAdventure(string id);
        partial void DrawAdventure();
        partial void BeginSound();
        partial void TickSound(float dt);
        partial void Cue(string name);
        partial void AnimateUI(float dt);
        partial void EditQuestion();
    }
}
