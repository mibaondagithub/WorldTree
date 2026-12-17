using UnityEngine;
using static UnityEngine.Mathf;
using System.Collections.Generic;

namespace WorldTree
{
    public sealed partial class Journey
    {
        readonly Dictionary<string,AudioClip> sounds=new Dictionary<string,AudioClip>();
        readonly AudioSource[] orchestra=new AudioSource[10];
        readonly string[] arrangements={"Meadow","Canal","Duel","Canopy",
            "CanopyRain","Clockwork","GlassSky","GoldField","NightFair","MoonPoem"};
        AudioSource fx;
        int scoreId=-1;
        float stride;
        double resyncAt;
        int lastSample;
        bool reschedule;
        void ChangedAudio(bool changed)
        {
            reschedule=true;
            resyncAt=Time.realtimeSinceStartupAsDouble+.42;
        }
        void KeepTime()
        {
            if(Time.realtimeSinceStartupAsDouble<resyncAt||AudioListener.pause)return;
            int unavailable=0;
            foreach(var t in orchestra)
            {
                if(!t.isPlaying)unavailable++;
                else lastSample=t.timeSamples;
            }
            if(!reschedule&&unavailable==0)return;
            if(unavailable>0)
            {
                var when=AudioSettings.dspTime+.18;
                foreach(var t in orchestra)
                {
                    t.Stop();
                    t.clip.LoadAudioData();
                    t.timeSamples=lastSample%Max(1,t.clip.samples);
                    t.PlayScheduled(when);
                }
                Debug.Log("WT music resumed after audio change from sample "+lastSample);
            }
            reschedule=false;
            resyncAt=Time.realtimeSinceStartupAsDouble+2;
        }
        partial void BeginSound()
        {
            foreach(var cue in new[]{"Win","Loss","Warp","Molt","Click","Step"})
                sounds[cue.ToLowerInvariant()]=Resources.Load<AudioClip>("Music/"+cue);
            fx=gameObject.AddComponent<AudioSource>();fx.playOnAwake=false;
            for(int i=0;i<orchestra.Length;i++)
            {
                var a=orchestra[i]=gameObject.AddComponent<AudioSource>();
                a.playOnAwake=false;a.loop=true;a.spatialBlend=0;
                a.clip=Resources.Load<AudioClip>("Music/"+arrangements[i]);a.volume=0;
                if(!a.clip||i>0&&a.clip.samples!=orchestra[0].clip.samples)throw new System.InvalidOperationException(arrangements[i]);
                a.clip.LoadAudioData();
            }
            double start=AudioSettings.dspTime+.22;
            foreach(var track in orchestra)track.PlayScheduled(start);
            resyncAt=Time.realtimeSinceStartupAsDouble+.8;
            AudioSettings.OnAudioConfigurationChanged+=ChangedAudio;
        }
        partial void Cue(string name)
        {
            if(!fx||!sounds.TryGetValue(name,out var clip)||!clip)return;
            fx.PlayOneShot(clip,musicVolume*(name=="click"?.175f:name=="step"?.061f:.54f));
        }
        partial void TickSound(float dt)
        {
            KeepTime();
            bool course=page==Page.Courses||page==Page.Inquiry&&iqOrigin==Page.Courses;
            int state=page==Page.Title||page==Page.Map||page==Page.Molt||page==Page.Compare||page==Page.Postcard?3:
                OnWind||page==Page.Battle||course&&desk==Desk.Duel?2:
                course?4+Clan:climbing?4+canopy.fields[standing/8].group:region==Beta.Math?0:1;
            if(state!=scoreId)
            {
                scoreId=state;
                Debug.Log("WT music "+arrangements[state]+" playing="+orchestra[state].isPlaying+" samples="+orchestra[state].timeSamples);
            }
            float duck=course&&desk!=Desk.Duel?.47f:page==Page.Tutor||page==Page.Lesson||page==Page.Stone?.26f:page==Page.Pause||page==Page.Confirm?.38f:1f;
            for(int i=0;i<orchestra.Length;i++)
            {
                float target=i==state?musicVolume*duck*.82f:0;
                var a=orchestra[i];
                a.volume=musicVolume<.001f?0:Lerp(a.volume,target,1-Exp(-dt*(state==2?5.3f:2.8f)));
            }
            if(speed>.08f)
            {
                stride+=dt*speed;
                if(stride>.244f){stride=0;Cue("step");}
            }
        }
    }
}
