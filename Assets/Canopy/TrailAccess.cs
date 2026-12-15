using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    public sealed partial class Journey
    {
        Canopy canopy;
        BranchBook logbook;
        Terraces ridges;
        int standing, chosen;
        bool climbing, selectingStart;
        Vector3 parkedPos,parkedSafe;
        float parkedYaw,parkedPitch,parkedRange;
        Quaternion parkedLook;
        bool parkedQuarter;
        int backtrack=-1,guideBridge;
        Vector3 backPos;
        float backYaw;
        // Crossing the canyon and reading the field guide are independent of the original bridge.
        static string Shelf
        {
            get
            {
#if WT_SIMULATOR && UNITY_IOS && !UNITY_EDITOR
                // UI tests restart a real app process. Never show a synthetic
                // bookmark to someone opening the same simulator afterwards.
                if(Environment.GetEnvironmentVariable("WT_UI_TRACE")=="1")
                {
                    string run=Environment.GetEnvironmentVariable("WT_UI_BOOK");
                    if(!Guid.TryParseExact(run,"N",out var qa))throw new InvalidOperationException("Invalid simulator shelf");
                    return "WT_UI_02_"+qa.ToString("N");
                }
#endif
                return "WT_Crown_Book_02";
            }
        }
        BranchBook stored;
        string snapshot="";
        enum Desk { Routes, Index, Lesson, Source, Duel, Premise, Feedback, Trial, Notes, History, Save, Award, Guide, Project, Travel, Tales, Closing, Night, Departure }
        Desk desk,afterSheet=Desk.Routes;
        int Area=>chosen/8;
        int Elevation=>chosen%8;
        int Clan=>canopy.fields[Area].group;
        Canopy.Trail Course=>canopy.fields[Area];
        Canopy.Leaf Topic=>canopy.Lesson(chosen);
        Canopy.Trail Neighbor=>canopy.fields[Topic.destination];
        static readonly string[] Patrons={"白鹿の澪","工匠の朱里","月兎の凪","稲守の稔","宵猫の千代","紫燕の詩"};
        static readonly string[] Abbrev={"自然","工学","医・保健","農・獣医","社会","人文・芸術"};
        static readonly string[] MarksShort={"緑の角","銅の歯車","月の雫","金の穂","紅い灯","藤の羽"};
        static readonly float[] Dusk={.12f,.18f,.51f,0,.85f,1};
        static readonly string[] ShortSteps={"小学校","中学校","高校","学部基礎","学部応用","修士","博士","研究"};
        bool DryRun=>simulated||!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WT_PROOF"));
        void BuildCanopy()
        {
            Tale.Validate();canopy=Canopy.Open();
            logbook=new BranchBook();
            if(!DryRun)ReadBook();
            Debug.Log("WT crown ready fields=42 leaves=336 questions=1008");
        }
        void ReadBook()
        {
            stored=null;
            try
            {
                var raw=DryRun?snapshot:PlayerPrefs.GetString(Shelf,"");
                if(!string.IsNullOrEmpty(raw))
                {
                    var b=JsonUtility.FromJson<BranchBook>(raw);
                    if(b!=null&&b.Valid())stored=b;
                }
            }
            catch(Exception){Debug.LogWarning("WT could not open bookmark");}
        }
        void SaveBranch()
        {
            if(!logbook.Valid())throw new InvalidOperationException("Invalid bookmark");
            logbook.bookmark=chosen;
            try
            {
                string data=JsonUtility.ToJson(logbook);
                if(DryRun)snapshot=data;
                else
                {
                    PlayerPrefs.SetString(Shelf,data);
                    PlayerPrefs.Save();
                }
                ReadBook();
                if(stored==null||JsonUtility.ToJson(stored)!=data)throw new InvalidOperationException();
                Sheet(Desk.History);Say("枝のしおりを、この端末に保存しました。");
            }
            catch(Exception)
            {
                Sheet(Desk.History);Say("保存できません。空き容量を確認してください。");
            }
        }
        void ResetCrown()
        {
            if(climbing)LeaveHighland(false);
            logbook=new BranchBook();
            selectingStart=false;
            ClearIndex();
            standing=chosen=0;backtrack=-1;
            ResetSheet();
            UpdateCrests();
        }
        void OpenFromTitle(bool resume)
        {
            StartSession();
            toast="";
            if(resume&&stored!=null)
            {
                logbook=JsonUtility.FromJson<BranchBook>(JsonUtility.ToJson(stored));
                UpdateCrests();
                chosen=logbook.bookmark;
                Land(chosen,false);
            }
            else
            {
                selectingStart=true;
                chosen=0;
                Sheet(Desk.Routes);
            }
        }
        void Sheet(Desk next)
        {
            if(next==Desk.Routes)returnToIndex=false;
            desk=next;
            SetPage(Page.Courses);
            toast="";
        }
        void StopMap()
        {
            ShutStars();
            stageZoom=zoomGoal=0;
            world.gameObject.SetActive(true);
            atlas.gameObject.SetActive(false);
        }
        void OpenCourses(int where,Desk view=Desk.Routes)
        {
            if(page==Page.Map)StopMap();
            chosen=where;
            selectingStart=false;
            ResetSheet();Sheet(view);
        }
        void ShelfClose()
        {
            ResetSheet();
            if(selectingStart)
            {
                if(logbook.read+logbook.fallen+logbook.correct+logbook.AwardCount()>0&&
                    (stored==null||JsonUtility.ToJson(logbook)!=JsonUtility.ToJson(stored)))
                {
                    Sheet(Desk.Departure);return;
                }
                selectingStart=false;
                SetPage(Page.Title);return;
            }
            if(climbing)CheckTrail();
            SetPage(Page.Field);
        }
        void Land(int target,bool cross,bool remember=false)
        {
            if((uint)target>=Canopy.Leaves)throw new ArgumentOutOfRangeException(nameof(target));
            if(page==Page.Map)StopMap();
            backtrack=-1;guideBridge=0;
            if(!climbing)
            {
                parkedPos=actor.position;parkedSafe=safe;
                parkedYaw=yaw;parkedPitch=pitch;parkedRange=range;
                parkedLook=avatar.rotation;parkedQuarter=quarter;
                walked=0;
            }
            else if(remember)
            {
                backtrack=standing;backPos=actor.position;backYaw=yaw;
            }
            climbing=true;selectingStart=false;
            speed=0;quarter=false;millVista=false;vista=0;
            actor.position=safe=Terraces.Start(target);
            avatar.rotation=Quaternion.identity;
            yaw=0;pitch=4;range=6.35f;
            standing=chosen=target;logbook.Visit(target,false);
            UpdateCrests();ResetSheet();
            if(ridges!=null&&ridges.InPlace(actor.position))
            {
                EndArrival(cross);
                return;
            }
            // Stop field input until the entire destination is ready. This screen
            // runs on the real game clock. Audio continues, quest time does not.
            SetPage(Page.Arrival);
            world.gameObject.SetActive(false);
            arrivalFrame=arrivalLamps=0;
            arrivalWarp=cross;
            arrivalStarted=Time.realtimeSinceStartupAsDouble;
            arrival=PrepareDestination().GetEnumerator();
        }

        System.Collections.Generic.IEnumerator<int> arrival;
        int arrivalFrame,arrivalLamps;
        bool arrivalWarp;
        double arrivalStarted;
        System.Collections.Generic.IEnumerable<int> PrepareDestination()
        {
            if(ridges==null)ridges=new Terraces(canopy,world,pal);
            foreach(int n in ridges.Assemble(actor.position,logbook))yield return n;
        }
        bool AdvanceArrival()
        {
            // Paint the destination before starting any expensive work.
            if(arrivalFrame++>0)
            {
                double until=Time.realtimeSinceStartupAsDouble+.017;
                do
                {
                    if(!arrival.MoveNext())
                    {
                        arrival.Dispose();
                        arrival=null;
                        if(simulated)Debug.Log(FormattableString.Invariant(
                            $"WT arrival {standing} lamps={arrivalLamps} frames={arrivalFrame} seconds={Time.realtimeSinceStartupAsDouble-arrivalStarted:F3}"));
                        EndArrival(arrivalWarp);
                        return true;
                    }
                    arrivalLamps=Max(arrivalLamps,arrival.Current);
                    if(arrivalLamps==5)break;
                }while(Time.realtimeSinceStartupAsDouble<until);
            }
            DrawArrival();
            return false;
        }
        void EndArrival(bool cross)
        {
            ridges.Refresh(logbook);
            ridges.root.gameObject.SetActive(true);
            world.gameObject.SetActive(true);
            SetPage(Page.Field);
            CheckTrail();
            if(cross)Cue("warp");
            Say(Course.place+"　／　"+canopy.heights[Elevation],3.4f);
        }
        void LeaveHighland(bool tell=true)
        {
            if(!climbing)return;
            climbing=false;
            ridges.root.gameObject.SetActive(false);
            actor.position=parkedPos;avatar.rotation=parkedLook;safe=parkedSafe;
            yaw=parkedYaw;pitch=parkedPitch;range=parkedRange;quarter=parkedQuarter;
            millVista=false;vista=0;speed=0;
            SetPage(Page.Field);Visit();FindNearby();UpdateCrests();
            if(tell)Say("風の谷へ戻ったよ。枝の学びは手帳に残るよ。");
        }
        void CheckTrail()
        {
            var p=actor.position;
            int n=Terraces.Leaf(p);
            if(standing!=n)
            {
                standing=n;dirty=true;
                var field=canopy.fields[n/8];
                Say(field.place+"　／　"+canopy.heights[n%8]);
                ridges.Show(p,logbook);
            }
            bool site=Terraces.Dist(p,n)<5.24f;
            string target=site?p.x-(n/8)*Terraces.Span< -1?"rdduel":"rdstone":"";
            if(site&&speed>.02f&&!logbook.Walked(n)){logbook.Visit(n,true);dirty=true;}
            if(near!=target){near=target;dirty=true;}
        }
        void BranchWalk(Vector3 pos,Vector3 delta)
        {
            delta*=1.39f;
            // A straight push after pressing a bridge arrow steers toward the deck.
            // Any deliberate side input or camera turn restores free steering.
            if(guideBridge!=0)
            {
                float z=Terraces.Base+Terraces.Pace*(standing%8),dz=z-pos.z;
                float d=delta.magnitude;
                if(Abs(DeltaAngle(yaw,guideBridge*90))>2||delta.x*guideBridge<.96f*d||Abs(dz)>.35f*Terraces.Pace)guideBridge=0;
                else if(Abs(dz)>.045f)
                {
                    float side=Min(Abs(dz),d*.71f);
                    delta.x=guideBridge*Sqrt(Max(0,d*d-side*side));
                    delta.z=Sign(dz)*side;
                }
            }
            if(Terraces.Allows(pos.x+delta.x,pos.z))pos.x+=delta.x;
            if(Terraces.Allows(pos.x,pos.z+delta.z))pos.z+=delta.z;
            pos=Terraces.Rebase(pos);
            pos.y=Terraces.Ground(pos.x,pos.z)+.034f;
            actor.position=safe=pos;
        }
        float AirTone=>climbing?Dusk[canopy.fields[standing/8].group]:region==Beta.Physics?1:0;
        int cloudFrom,cloudTo=-1;
        float cloudWeight;
        void HighSky()
        {
            if(climbing&&stageZoom<.71f)
            {
                int next=canopy.fields[standing/8].group;
                if(cloudTo!=next)
                {
                    cloudFrom=cloudTo<0?next:cloudTo;cloudTo=next;cloudWeight=0;
                }
                cloudWeight=MoveTowards(cloudWeight,1f,Time.unscaledDeltaTime*1.6f);
                Shader.SetGlobalVector("_Sea",new Vector4(cloudFrom,cloudTo,SmoothStep(0,1,cloudWeight),1));
            }
            else {Shader.SetGlobalVector("_Sea",Vector4.zero);cloudTo=-1;}
            float glow=climbing&&stageZoom<.71f?Clamp01((actor.position.z-Terraces.Base)/154f):0;
            Shader.SetGlobalFloat("_CrownDusk",climbing&&stageZoom<.71f?Clamp01(.62f*zone+.29f*glow):0);
        }
        bool RidgeAction(string id)
        {
            if((page==Page.Pause||page==Page.Confirm)&&id=="rdquicksave")
            {
                OpenCourses(climbing?standing:chosen,Desk.Save);return true;
            }
            if(id=="rdstart"){OpenFromTitle(false);return true;}
            if(id=="rdresume"&&page==Page.Title){OpenFromTitle(true);return true;}
            if(id=="rdatlas"&&page==Page.Map)
            {
                int n=Canopy.At(Canopy.Bounds[Branch]+Max(0,member),climbing?standing%8:0);
                OpenCourses(n);return true;
            }
            if(page==Page.Courses){DeskAction(id);return true;}
            if(page==Page.Field&&id=="rdlibrary")
            {
                OpenCourses(climbing?standing:logbook.correct>0||logbook.visits>0?logbook.bookmark:region==Beta.Physics?16:0);
                return true;
            }
            if(!climbing)return false;
            if(page==Page.Pause&&id=="home"){Land(standing,false);return true;}
            if(page==Page.Confirm&&id=="reset"){LeaveHighland(false);SetPage(Page.Title);return true;}
            if(page!=Page.Field)return false;
            switch(id)
            {
                case "rdstone": OpenCourses(standing,Desk.Lesson);logbook.Study(chosen);return true;
                case "rdduel": OpenCourses(standing);StartLeaf(FirstUnsolved(),false);return true;
                case "rdhistory": OpenCourses(standing,Desk.History);return true;
                case "rdnotes": OpenCourses(standing);ShowErrors();return true;
                case "rdlow": LeaveHighland();return true;
                case "rdbacklink":
                    if(backtrack>=0)
                    {
                        int n=backtrack;Land(n,true);safe=actor.position=backPos;
                        yaw=backYaw;avatar.rotation=Quaternion.Euler(0,yaw,0);CheckTrail();
                    }
                    return true;
                case "rdhike":
                    quarter=false;yaw=standing%8==7?180:0;pitch=4;return true;
                case "rdleft":case "rdright":
                    quarter=false;guideBridge=id=="rdleft"?-1:1;yaw=90*guideBridge;pitch=11;return true;
            }
            return false;
        }
    }
}
