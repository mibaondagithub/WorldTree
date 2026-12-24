using UnityEngine;
using System.Collections.Generic;

namespace WorldTree
{
    public sealed partial class Journey
    {
        readonly Dictionary<string,AudioClip> sounds = new Dictionary<string,AudioClip>();
        AudioSource fx;
        float stride;
        bool EffectsReady => fx != null && !fx.loop && fx.clip == null && sounds.Count == 2 &&
            sounds["click"] != null && sounds["step"] != null;

        partial void BeginSound()
        {
            foreach (var cue in new[] { "Click", "Step" })
                sounds[cue.ToLowerInvariant()] = Resources.Load<AudioClip>("Effects/" + cue);
            fx = gameObject.AddComponent<AudioSource>();
            fx.playOnAwake = false;
            fx.loop = false;
            if (!EffectsReady) Debug.LogWarning("Missing interface or footstep sound");
        }

        partial void Cue(string name)
        {
            if (!fx || !sounds.TryGetValue(name, out var clip) || !clip) return;
            fx.PlayOneShot(clip, effectVolume * (name == "step" ? .061f : .175f));
        }

        partial void TickSound(float dt)
        {
            if (speed <= .08f) return;
            stride += dt * speed;
            if (stride > .244f) { stride = 0; Cue("step"); }
        }
    }
}
