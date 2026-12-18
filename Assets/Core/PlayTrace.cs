#if UNITY_EDITOR || UNITY_STANDALONE_OSX
using System;
using System.IO;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Layouts;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace WorldTree
{
    // Only these two test devices continue to receive synthetic events while unfocused.
    [InputControlLayout(canRunInBackground=true)]
    internal sealed class TraceTouch : Touchscreen {}
    [InputControlLayout(canRunInBackground=true)]
    internal sealed class TraceKeys : Keyboard {}

    public sealed partial class Journey
    {
        TraceTouch automation;
        TraceKeys proofKeys;
#if UNITY_EDITOR
        InputSettings original,isolated;
#endif
        string proof,scenario;
        float proofStart;
        bool problem;
        int finger=40;
        partial void BeginRecord();
        partial void FinishRecord();
        partial void StartProof()
        {
            proof=Environment.GetEnvironmentVariable("WT_PROOF");
            scenario=Environment.GetEnvironmentVariable("WT_CASE");
            if(string.IsNullOrEmpty(proof)||string.IsNullOrEmpty(scenario))return;
            if(!Path.IsPathRooted(proof)||File.Exists(Path.Combine(proof,"play.log")))return;
            Directory.CreateDirectory(proof);
            Application.logMessageReceived+=OnLog;
            proofStart=Time.realtimeSinceStartup;
#if UNITY_EDITOR
            original=InputSystem.settings;
            // InputManager destroys the current temporary settings synchronously
            // when replaced. Restore a second untouched copy of that default.
            if(original.hideFlags==HideFlags.HideAndDontSave)
            {
                original=Instantiate(original);
                original.hideFlags=HideFlags.HideAndDontSave;
            }
            isolated=Instantiate(original);
            isolated.hideFlags=HideFlags.HideAndDontSave;
            isolated.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            isolated.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings=isolated;
#endif
            InputSystem.RegisterLayout<TraceTouch>();
            InputSystem.RegisterLayout<TraceKeys>();
            automation=InputSystem.AddDevice<TraceTouch>();
            proofKeys=InputSystem.AddDevice<TraceKeys>();
            proofKeys.MakeCurrent();
            simulated=true;
            automation.MakeCurrent();
            BeginRecord();StartCoroutine(Probe());
        }
        void OnLog(string line,string stack,LogType type)
        {
            if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert) problem=true;
            if(line.StartsWith("WT ")||type==LogType.Error||type==LogType.Exception||type==LogType.Assert)
                File.AppendAllText(Path.Combine(proof,"play.log"),(Time.realtimeSinceStartup-proofStart).ToString("F3")+" "+line+"\n");
        }
        void EndProbe(bool success)
        {
            FinishRecord();
            try
            {
                simulated=false;InputSystem.RemoveDevice(automation);InputSystem.RemoveDevice(proofKeys);
#if UNITY_EDITOR
                InputSystem.settings=original;
                Expect(InputSystem.settings==original && !isolated,"restored editor input");
#endif
            }
            catch(Exception error){problem=true;Debug.LogException(error);}
            Debug.Log("WT finish "+(success&&!problem?"PASS":"FAIL"));
            Application.logMessageReceived-=OnLog;
            if(success&&!problem)File.WriteAllText(Path.Combine(proof,"pass.txt"),Application.unityVersion+" "+Application.version+" "+scenario);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(success&&!problem?0:7);
#else
            Application.Quit(success&&!problem?0:7);
#endif
        }
        void Expect(bool ok,string what)
        {
            if(!ok)throw new InvalidOperationException(what+" / "+page+" / "+actor.position);
            Debug.Log("WT checked "+what);
        }
        IEnumerator Probe()
        {
            Debug.Log("WT proof "+scenario+" "+Screen.width+"x"+Screen.height+" "+Application.unityVersion);
            yield return new WaitForSecondsRealtime(1.1f);
#if UNITY_EDITOR
            while (UnityEditor.ShaderUtil.anythingCompiling) yield return null;
            yield return new WaitForSecondsRealtime(.28f);
#endif
            var stack=new System.Collections.Generic.Stack<IEnumerator>();stack.Push(Route());
            while(stack.Count!=0)
            {
                object current=null;var top=stack.Peek();
                try
                {
                    if(!top.MoveNext()){stack.Pop();continue;}
                    current=top.Current;
                    if(current is IEnumerator nested && !(current is CustomYieldInstruction)){stack.Push(nested);continue;}
                }
                catch(Exception e){Debug.LogError("WT test failure "+e);EndProbe(false);yield break;}
                yield return current;
            }
            EndProbe(true);
        }
        void SendPoint(int id,Vector2 p,Phase phase)
        {
            InputSystem.QueueStateEvent(automation,new TouchState { touchId=id,position=ui.Pixel(p),phase=phase,pressure=phase==Phase.Ended?0:1 });
        }
        int capturedArrivals;
        IEnumerator Tap(string id)
        {
            yield return new WaitForSecondsRealtime(.165f);
            var pt=ui.Center(id);
            if(ui.Hit(pt)!=id) throw new Exception("Covered button "+id+" by "+ui.Hit(pt));
            int f=++finger;
            SendPoint(f,pt,Phase.Began);yield return null;yield return null;
            if(active!=id) throw new Exception($"touch expected {id} got {active} phase={automation.primaryTouch.phase.ReadValue()} focused={Application.isFocused}");
            SendPoint(f,pt,Phase.Ended);yield return null;yield return null;
            if(page==Page.Arrival)
            {
                double start=Time.realtimeSinceStartupAsDouble;
                if(scenario=="bridges"&&id=="rdtravel")yield return Snap("02-arrival");
                if(scenario=="landmarks"&&(capturedArrivals&(1<<Clan))==0)
                {
                    capturedArrivals|=1<<Clan;
                    yield return Snap("arrival-"+Clan);
                }
                while(page==Page.Arrival)
                {
                    if(Time.realtimeSinceStartupAsDouble-start>60)throw new Exception("Landing timed out");
                    yield return null;
                }
                Expect(page==Page.Field&&ridges.Covers(actor.position,logbook),"visible landing after "+id);
            }
            Debug.Log("WT tap "+id+" -> "+page);
        }
        IEnumerator Drag(Vector2 at,Vector2 delta,int frames=11)
        {
            int f=++finger;
            Debug.Log($"WT drag {at} hit={ui.Hit(at)} from yaw={yaw} distance={range} lookId={lookId}");
            SendPoint(f,at,Phase.Began);yield return null;yield return null;
            for(int i=1;i<=frames;i++){ SendPoint(f,at+delta*(i/(float)frames),Phase.Moved);yield return null; }
            Debug.Log($"WT drag {f} state look={lookId} pinch={pinchId} end yaw={yaw} range={range} map={mapYaw}");
            SendPoint(f,at+delta,Phase.Ended);yield return null;yield return null;
        }
        static bool FrameReady(string path)
        {
            if(!File.Exists(path))return false;
            try
            {
                using(var f=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite))
                {
                    if(f.Length<80)return false;
                    f.Seek(-8,SeekOrigin.End);
                    return f.ReadByte()=='I'&&f.ReadByte()=='E'&&f.ReadByte()=='N'&&f.ReadByte()=='D'
                        &&f.ReadByte()==174&&f.ReadByte()==66&&f.ReadByte()==96&&f.ReadByte()==130;
                }
            }
            catch(IOException){return false;}
        }
        IEnumerator Snap(string name)
        {
            yield return new WaitForSecondsRealtime(.21f);
            var path=Path.Combine(proof,name+".png");
            ScreenCapture.CaptureScreenshot(path);
            float start=Time.realtimeSinceStartup;
            // CaptureScreenshot writes asynchronously. A busy machine may open the file
            // several frames late; require the final PNG chunk, not an empty file.
            while(!FrameReady(path)&&Time.realtimeSinceStartup-start<24f)yield return null;
            if(!FrameReady(path))throw new IOException("Missing or incomplete frame "+name);
            if(film!=null)yield return new WaitForSecondsRealtime(name=="19-advice"||name=="36-postcard"?4f:
                name=="15-battle"||name=="00-title"||name=="30-twins"||name=="08-atlas"||name=="36-quests"?2.3f:1.08f);
            Debug.Log("WT snapshot "+name+" "+File.Exists(path)+" "+actor.position.ToString("F3")+" yaw="+yaw+" region="+region+" field="+page);
            yield return null;
        }
        IEnumerator To(float target,string record="")
        {
            Vector2 from=new Vector2(143,ui.H-130);
            var lead=target>=actor.position.z?1:-1;
            int f=++finger;
            var end=from+new Vector2(0,-lead*77);
            SendPoint(f,from,Phase.Began);yield return null;yield return null;
            SendPoint(f,end,Phase.Moved);yield return null;
            float begin=Time.realtimeSinceStartup;
            while((target-actor.position.z)*lead>.01f)
            {
                if(Time.realtimeSinceStartup-begin>32)throw new Exception("Travel timeout "+target+" stick="+stick+" move="+moveId);
                yield return null;
            }
            SendPoint(f,end,Phase.Ended);yield return null;yield return null;
            Expect(Mathf.Abs(actor.position.z-target)<.98f,"walk to "+target+" without warp");
            if(record!="")yield return Snap(record);
        }
        IEnumerator Route()
        {
            Debug.Log("WT playlist six private="+PrivateMusic);
            if(scenario=="inqMusic"||scenario=="inqMusicFull"){yield return MusicProof(scenario=="inqMusicFull");yield break;}
            if(scenario.StartsWith("inq")){yield return InquiryProof();yield break;}
            yield return Snap("00-title");
            if(scenario=="philosophy"||scenario=="economics"){yield return BranchDemo(scenario=="economics");yield break;}
            if(scenario=="wind"){yield return SkyChallenge();yield break;}
            if(scenario=="index"){yield return IndexWalk();yield break;}
            if(scenario=="bridges"){yield return CrossBack();yield break;}
            if(scenario=="trek"){yield return Trek();yield break;}
            if(scenario=="spirit"){yield return ConsultBranches();yield break;}
            if(scenario=="stories"){yield return SevenStories();yield break;}
            if(scenario=="matrix"){yield return InspectBook();yield break;}
            if(scenario=="landmarks"){yield return PanoramaTour();yield break;}
            yield return Tap("start");
            Expect(page==Page.Field,"touch start");
            yield return Snap("01-meadow");
            if(scenario=="catalog"){yield return ExploreAll();yield break;}
            if(scenario=="portrait"){yield return PortraitCheck();yield break;}
            if(scenario=="regression"){yield return Regression();yield break;}
            if(scenario=="interrupt"){yield return TutorInterruptions();yield break;}
            if(scenario=="short"||scenario=="live"||scenario=="review"){yield return Learning(scenario=="live",scenario=="review");yield break;}
            yield return Tap("hide");yield return Snap("02-plain");yield return Tap("reveal");
            yield return To(28,"03-bridge");
            yield return To(48,"04-mill");
            yield return Drag(new Vector2(ui.X,ui.Y),new Vector2(205,-34));
            yield return Tap("hide");yield return Snap("05-canal");yield return Tap("reveal");
            yield return Tap("compass");
            yield return To(79,"06-ridge");
            yield return Drag(new Vector2(ui.X,ui.Y),new Vector2(170,10));
            var p=actor.position;var f=yaw;int v=progressVersion;
            yield return Tap("quarter");yield return Snap("07-quarter");yield return Tap("quarter");
            yield return Tap("map");yield return new WaitForSecondsRealtime(1.25f);
            Expect(page==Page.Map && stageZoom>.999f,"atlas open");
            yield return Snap("08-atlas");
            for(int i=0;i<6;i++){ yield return Tap("pin"+i);Expect(focus==i,"FORD "+(i+1));}
            yield return Drag(new Vector2(ui.X-90,ui.Y+164),new Vector2(204,30));
            Expect(Mathf.Abs(mapYaw)>5,"map orbit");
            yield return Snap("09-orbit");yield return Tap("back");
            yield return new WaitForSecondsRealtime(1.25f);
            Expect(page==Page.Field&&Vector3.Distance(p,actor.position)<.1f&&Mathf.Abs(Mathf.DeltaAngle(f,yaw))<2&&v==progressVersion,"restore pose and progress");
            yield return Snap("10-return");
            yield return Drag(new Vector2(ui.X,ui.Y),new Vector2(-170,-10));
            Expect(Mathf.Abs(yaw)<.1f,"manual view return");
            yield return To(-5,"11-home");
            Expect(!unlocked&&atWheel&&atRidge&&returned,"round trip before lessons");
            IEnumerator extra=null;ExtendedRoute(ref extra);
            if(extra!=null)yield return extra;
            if(scenario=="endurance")yield return Endurance();
        }
        partial void ExtendedRoute(ref IEnumerator extra);
    }
}
#endif
