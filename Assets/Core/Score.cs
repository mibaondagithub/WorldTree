using UnityEngine;
using static UnityEngine.Mathf;
using System.Collections.Generic;

namespace WorldTree
{
    public sealed partial class Journey
    {
        readonly Dictionary<string,AudioClip> sounds=new Dictionary<string,AudioClip>();
        readonly AudioClip[] songs=new AudioClip[ScoreBag.Count+1];
        readonly AudioSource[] players=new AudioSource[2];
        readonly ScoreBag playlist=new ScoreBag(System.Guid.NewGuid().GetHashCode());
        AudioSource fx;
        int scoreId=-1,deck,lastSample;
        float stride,scoreLevel,releaseLevel;
        double transition,began,restore;
        bool reschedule;
        bool InTitle=>page==Page.Title||page==Page.Help&&helpReturn==Page.Title;
        bool ScorePlaying=>players[deck].isPlaying||players[1-deck].isPlaying;
        bool PrivateMusic=true;
        void ChangedAudio(bool changed)
        {
            reschedule=true;
            restore=Time.realtimeSinceStartupAsDouble+.42;
        }
        void BeginSong(int song,float fade,int resume=0)
        {
            var old=players[deck];
            releaseLevel=old.volume;
            deck=1-deck;
            var source=players[deck];
            source.Stop();
            source.volume=0;
            source.clip=songs[song];
            source.timeSamples=Clamp(resume,0,source.clip.samples-1);
            source.Play();
            lastSample=source.timeSamples;
            scoreId=song;
            transition=fade;
            began=AudioSettings.dspTime;
            Debug.Log("WT music "+source.clip.name+" playing="+source.isPlaying+" samples="+lastSample);
        }
        partial void BeginSound()
        {
            foreach(var cue in new[]{"Win","Loss","Warp","Molt","Click","Step"})
                sounds[cue.ToLowerInvariant()]=Resources.Load<AudioClip>("Music/"+cue);
            fx=gameObject.AddComponent<AudioSource>();fx.playOnAwake=false;
            for(int i=0;i<players.Length;i++)
            {
                var a=players[i]=gameObject.AddComponent<AudioSource>();
                a.playOnAwake=false;a.loop=false;a.spatialBlend=0;a.volume=0;
            }
            for(int i=0;i<songs.Length;i++)
            {
                songs[i]=Resources.Load<AudioClip>("PrivateScore/"+(i==0?"Title":"Trip"+i));
                if(!songs[i])PrivateMusic=false;
            }
            if(!PrivateMusic)
            {
                // A clean source-only checkout may have no private media.
                string[] local={"Canopy","CanopyRain","Clockwork","GlassSky","GoldField","NightFair","MoonPoem"};
                for(int i=0;i<songs.Length;i++)songs[i]=Resources.Load<AudioClip>("Music/"+local[i]);
                Debug.LogWarning("Local soundtrack unavailable. Using the original score.");
            }
            foreach(var t in songs)if(!t||!t.LoadAudioData())throw new System.InvalidOperationException("Music import");
            Debug.Log("WT playlist six private="+PrivateMusic);
            scoreLevel=musicVolume*.82f;
            BeginSong(0,.32f);
            AudioSettings.OnAudioConfigurationChanged+=ChangedAudio;
        }
        partial void Cue(string name)
        {
            if(!fx||!sounds.TryGetValue(name,out var clip)||!clip)return;
            fx.PlayOneShot(clip,musicVolume*(name=="click"?.175f:name=="step"?.061f:.54f));
        }
        void Music(float dt)
        {
            if(AudioListener.pause)return;
            bool course=page==Page.Courses||page==Page.Inquiry&&iqOrigin==Page.Courses;
            float duck=course&&desk!=Desk.Duel?.47f:page==Page.Tutor||page==Page.Lesson||page==Page.Stone?.26f:
                page==Page.Pause||page==Page.Confirm?.38f:1f;
            scoreLevel=musicVolume<.001f?0:Lerp(scoreLevel,musicVolume*duck*.82f,1-Exp(-dt*4.2f));
            var current=players[deck];
            bool title=InTitle;
            if(reschedule)
            {
                if(Time.realtimeSinceStartupAsDouble<restore)return;
                reschedule=false;
                if(!current.isPlaying&&current.clip.samples-lastSample>current.clip.frequency)
                {
                    current.clip.LoadAudioData();
                    BeginSong(scoreId,.24f,lastSample);
                    return;
                }
            }
            if(title!=(scoreId==0))BeginSong(title?0:playlist.Draw(),.78f);
            else
            {
                if(current.isPlaying)lastSample=current.timeSamples;
                double remaining=(current.clip.samples-lastSample)/(double)current.clip.frequency;
                double elapsed=AudioSettings.dspTime-began;
                if(elapsed>=transition&&(remaining<=2.25||!current.isPlaying))
                    BeginSong(title?0:playlist.Draw(),current.isPlaying?1.96f:.22f);
            }
            double phase=(AudioSettings.dspTime-began)/transition;
            float mix=Clamp01((float)phase);
            players[deck].volume=scoreLevel*Sin(mix*PI*.5f);
            var previous=players[1-deck];
            if(previous.clip!=null)
            {
                previous.volume=Min(releaseLevel,scoreLevel)*Cos(mix*PI*.5f);
                if(mix>=1)
                {
                    previous.Stop();previous.clip=null;previous.volume=0;
                }
            }
        }
        partial void TickSound(float dt)
        {
            Music(dt);
            if(speed>.08f)
            {
                stride+=dt*speed;
                if(stride>.244f){stride=0;Cue("step");}
            }
        }
    }
}
