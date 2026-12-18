#if UNITY_STANDALONE_OSX || UNITY_EDITOR
using System;
using System.IO;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.Profiling;
using static UnityEngine.Mathf;

namespace WorldTree
{
    // Opt-in, Mac-only test capture. The rendered framebuffer and this game's
    // AudioListener are the only sources. No desktop or microphone access.
    [RequireComponent(typeof(AudioListener))]
    internal sealed class PlayCapture : MonoBehaviour
    {
        readonly object mixLock=new object();
        string folder;
        Texture2D scratch;
        RenderTexture screenTexture;
        StreamWriter frameList;
        int channels,rate,samples;
        float[] mix;
        double origin,firstAudio;
        long epoch;
        bool recording;
        static double Seconds(long t)=>t/(double)System.Diagnostics.Stopwatch.Frequency;
        static long Clock()=>System.Diagnostics.Stopwatch.GetTimestamp();
        public bool AudioOnly { get; private set; }
        public double AudioTime
        {
            get { lock(mixLock)return channels==0?0:samples/(double)(rate*channels); }
        }
        public void Begin(string path,bool audioOnly=false)
        {
            AudioOnly=audioOnly;
            folder=Path.Combine(path,"Frames");
            if(Directory.Exists(folder))throw new IOException("Use a fresh film location");
            rate=AudioSettings.outputSampleRate;
            mix=new float[rate*2*(audioOnly?130:240)];
            if(!audioOnly)
            {
                Directory.CreateDirectory(folder);
                frameList=new StreamWriter(Path.Combine(folder,"times.csv"),false);
                frameList.WriteLine("frame,seconds");
                screenTexture=new RenderTexture(Screen.width,Screen.height,0,RenderTextureFormat.ARGB32);
                scratch=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            }
            epoch=Clock();
            origin=Time.realtimeSinceStartupAsDouble;
            recording=true;
            if(!audioOnly)StartCoroutine(Collect());
        }
        void OnAudioFilterRead(float[] data,int lanes)
        {
            lock(mixLock)
            {
                if(!recording||lanes<1||samples+data.Length>mix.Length)return;
                if(samples==0)
                {
                    channels=lanes;
                    firstAudio=Seconds(Clock()-epoch);
                }
                if(channels!=lanes)return;
                Buffer.BlockCopy(data,0,mix,samples*4,data.Length*4);
                samples+=data.Length;
            }
        }
        IEnumerator Collect()
        {
            double next=0;
            int k=0;
            var end=new WaitForEndOfFrame();
            while(recording)
            {
                yield return end;
                if(!recording)yield break;
                double t=Seconds(Clock()-epoch);
                if(t<next)continue;
                next=Max((float)(next+1.0/19),(float)(t+.013));
                if(Screen.width!=scratch.width||Screen.height!=scratch.height)
                {
                    Debug.LogError("Capture resized. Use a stable window.");yield break;
                }
                var previous=RenderTexture.active;
                ScreenCapture.CaptureScreenshotIntoRenderTexture(screenTexture);
                RenderTexture.active=screenTexture;
                scratch.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0,false);
                RenderTexture.active=previous;
                string name=(k++).ToString("D6")+".jpg";
                File.WriteAllBytes(Path.Combine(folder,name),scratch.EncodeToJPG(92));
                frameList.WriteLine(name+","+t.ToString("F6",CultureInfo.InvariantCulture));
            }
        }
        public bool Finish()
        {
            lock(mixLock){recording=false;}
            if(!AudioOnly&&frameList==null)return false;
            frameList?.Flush();frameList?.Dispose();
            var parent=Directory.GetParent(folder).FullName;
            var bytes=new byte[65536];
            using(var audio=new FileStream(Path.Combine(parent,"mix.f32le"),FileMode.CreateNew))
            {
                for(int i=0;i<samples*4;i+=bytes.Length)
                {
                    int count=Min(bytes.Length,samples*4-i);
                    Buffer.BlockCopy(mix,i,bytes,0,count);
                    audio.Write(bytes,0,count);
                }
            }
            double rms=0;float peak=0;
            for(int i=0;i<samples;i++){rms+=mix[i]*mix[i];peak=Max(peak,Abs(mix[i]));}
            rms=Math.Sqrt(rms/Max(1,samples));
            File.WriteAllText(Path.Combine(parent,"capture.csv"),"rate,channels,samples,firstAudio,duration,rms,peak\n"+
                FormattableString.Invariant($"{rate},{channels},{samples},{firstAudio:F5},{Time.realtimeSinceStartupAsDouble-origin:F5},{rms:F6},{peak:F5}\n"));
            Debug.Log($"WT game mix channels={channels} rate={rate} samples={samples} rms={rms:F4} peak={peak:F4}");
            mix=null;
            if(!AudioOnly)
            {
                screenTexture.Release();
                Destroy(screenTexture);Destroy(scratch);
            }
            return samples>rate&&channels>0&&rms>.0001;
        }
    }

    public sealed partial class Journey
    {
        PlayCapture film;
        double perfOrigin,perfNow;
        StreamWriter stats;
        int perfFrames;
        partial void BeginRecord()
        {
            bool take=scenario=="inqMusic"&&Environment.GetEnvironmentVariable("WT_MUSIC_TAKE")=="1";
            if(take||Environment.GetEnvironmentVariable("WT_FILM")=="1")
            {
                film=cam.gameObject.AddComponent<PlayCapture>();
                film.Begin(proof,take);
            }
            if(scenario=="endurance"||scenario=="trek"||scenario=="bridges"||scenario=="landmarks"||scenario=="inqCycle"||scenario=="inqMusicFull")
            {
                perfOrigin=perfNow=Time.realtimeSinceStartupAsDouble;
                stats=new StreamWriter(Path.Combine(proof,"frames.csv"),false);
                stats.WriteLine("seconds,ms,page,region,score,playing,unityBytes,managedBytes");
            }
        }
        partial void RecordFrame()
        {
            if(stats==null)return;
            var t=Time.realtimeSinceStartupAsDouble;
            bool tick=++perfFrames%60==0;
            long bytes=tick?Profiler.GetTotalAllocatedMemoryLong():0;
            long managed=tick?GC.GetTotalMemory(false):0;
            int playing=scoreId>=0&&ScorePlaying?1:0;
            stats.WriteLine(FormattableString.Invariant($"{t-perfOrigin:F5},{1000*(t-perfNow):F4},{page},{(climbing?canopy.fields[standing/8].code:region)},{scoreId},{playing},{bytes},{managed}"));
            perfNow=t;
        }
        partial void FinishRecord()
        {
            if(film!=null&&!film.Finish())Debug.LogError("No game audio in capture");
            if(stats!=null){stats.Flush();stats.Dispose();stats=null;}
        }
        IEnumerator Endurance()
        {
            Expect(page==Page.Field&&region==Beta.Physics,"endurance start");
            int round=0;
            while(Time.realtimeSinceStartupAsDouble-perfOrigin<606)
            {
                yield return To(-5);
                Expect(region==Beta.Math,"reverse bridge");
                yield return To(3);
                yield return Tap("fight");yield return new WaitForSecondsRealtime(3.5f);
                if(round%2==0)
                {
                    yield return Tap("answer2");yield return Tap("teach");yield return Tap("saved");
                    yield return Tap("retryNote");
                }
                yield return Correct(0,"");
                yield return To(48);
                yield return Tap("map");yield return new WaitForSecondsRealtime(1f);
                yield return Drag(new Vector2(ui.X-100,ui.Y+205),new Vector2(234,-142),45);
                yield return Tap("layer"+(round%7));yield return Tap("back");
                yield return new WaitForSecondsRealtime(1.1f);
                yield return To(79);
                yield return Tap("pause");yield return new WaitForSecondsRealtime(1.1f);yield return Tap("resume");
                yield return To(48);yield return Tap("fight");yield return new WaitForSecondsRealtime(2.5f);
                yield return Correct(1,"");
                Debug.Log("WT endurance cycle "+(++round));
            }
            Expect(lessonsDone==2&&atRidge&&returned&&stage==2&&unlocked,"ten minutes invariants");
            yield return Snap("40-endurance");
        }
    }
}
#endif
