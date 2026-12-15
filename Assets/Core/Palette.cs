using System;
using UnityEngine;
using System.Collections.Generic;

namespace WorldTree
{
    // A tile of layered pigment, coarse granulation, scumble and fine paper fibres.
    public sealed class Palette
    {
        readonly Dictionary<Color32,Material> cache = new Dictionary<Color32,Material>();
        readonly Shader paint;
        public readonly Material Sky;
        public static Color Hex(string t) { ColorUtility.TryParseHtmlString("#"+t,out var c); return c; }
        public Palette()
        {
            paint=Resources.Load<Shader>("Ink/Pigment");
            Sky=new Material(Resources.Load<Shader>("Ink/Sky"));
            RenderSettings.skybox=Sky;
            Texture2D wash=Resources.Load<Texture2D>("Ink/Fibre");
            if(!paint || !wash) throw new InvalidOperationException("Missing pigment, sky or fibre");
            wash.wrapMode=TextureWrapMode.Repeat;
            Shader.SetGlobalTexture("_Wash",wash);
            Shader.SetGlobalTexture("_Cloudscape",Resources.Load<Texture2D>("Ink/Horizon"));
            Shader.SetGlobalTexture("_Firmament",Resources.Load<Texture2D>("Ink/Stars"));
            Set(0,0,0);
        }
        public static void Set(float canal,float map,float time)
        {
            Shader.SetGlobalFloat("_ClockWT",time);
            Shader.SetGlobalFloat("_PaperMap",map);
            Shader.SetGlobalFloat("_Canal",canal);
            Shader.SetGlobalVector("_Air", Color.Lerp(new Color(.94f,.942f,.84f),new Color(.81f,.876f,.932f),canal));
        }
        public Material Paint(Color c)
        {
            Color32 key=c;
            if(!cache.TryGetValue(key,out var mat))
            {
                mat=new Material(paint){name="水彩 "+ColorUtility.ToHtmlStringRGB(c)};
                mat.SetColor("_BaseColor",c);
                cache[key]=mat;
            }
            return mat;
        }
        public Material Glow(string t)
        {
            var mat=new Material(Paint(Hex(t)));
            mat.SetFloat("_Glow",1); return mat;
        }
    }
}
