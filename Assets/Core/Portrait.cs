using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    public sealed partial class Journey
    {
        // A character sheet must work wherever the traveller opens it. A separate
        // camera mask keeps the animated traveller, familiar and effects in place
        // without drawing through the carp, a stone, a bridge or a cliff.
        int fieldMask, portraitMask;
        Transform moonBase, inlay, astrolabe;

        // Only the four small objects with mixed open shapes need the stipple.
        // Their collision and interaction areas never move when the camera travels.
        sealed class Sightline
        {
            readonly Transform root;
            readonly Material[] washes;
            readonly float radius, height;
            float opacity=1;
            public Sightline(Transform owner,float size,float lift=0)
            {
                root=owner;radius=size;height=lift;
                var local=new System.Collections.Generic.Dictionary<Material,Material>();
                foreach(var renderer in owner.GetComponentsInChildren<MeshRenderer>(true))
                {
                    var original=renderer.sharedMaterial;
                    if(!local.TryGetValue(original,out Material copy))
                    {
                        copy=new Material(original);
                        copy.EnableKeyword("WT_SIGHT");
                        local.Add(original,copy);
                    }
                    renderer.sharedMaterial=copy;
                }
                washes=new System.Collections.Generic.List<Material>(local.Values).ToArray();
            }

            public bool Clear=>opacity<.04f;
            public void Check(V focus,V lens)
            {
                V ray=lens-focus, offset=root.position+Y*height-focus;
                float along=V.Dot(offset,ray.normalized);
                float gap=(offset-ray.normalized*Clamp(along,0,ray.magnitude)).magnitude;
                float block=SmoothStep(0,1,InverseLerp(radius+.35f,radius-.02f,gap))*
                            SmoothStep(0,1,InverseLerp(.08f,.52f,along));
                float alpha=1-block;
                if(Abs(alpha-opacity)<.003f)return;
                opacity=alpha;
                foreach(var mat in washes)mat.SetFloat("_ViewOpacity",alpha);
            }
        }

        Sightline[] obstacles;
        void FrameField()
        {
            V focus=actor.position+Y*(.85f+stage*.035f);
            foreach(var part in obstacles)part.Check(focus,cam.transform.position);
        }

        bool OnStage=>page==Page.Status||page==Page.Victory||page==Page.Defeat||page==Page.Molt;

        void BuildPortrait()
        {
            int layer=LayerMask.NameToLayer("Portrait");
            if(layer<0)throw new System.InvalidOperationException("Portrait layer is missing");
            portraitMask=1<<layer;
            fieldMask=cam.cullingMask|portraitMask;

            obstacles=new[]{
                new Sightline(guardians[0],.85f),new Sightline(guardians[1],1.02f),
                new Sightline(tablets[0],.93f,.95f),new Sightline(tablets[1],.93f,.95f)};
            moonBase=Node("月読の舞台",world);
            var m=new Carving();
            var mat=pal.Paint(Color.white);
            var gilt=pal.Glow("FFFAE5");
            m.Oval(-Y*.135f,new V(1.04f,.12f,.97f),0x154068,64,14);
            m.Oval(-Y*.077f,new V(1.01f,.076f,.95f),0x387579,64,12);
            m.Ring(-Y*.082f,1.006f,.014f,0xe7b766,true);
            m.Ring(-Y*.139f,.978f,.007f,0xe0aa55,true);
            m.Finish(moonBase,mat,"瑠璃の水鏡");

            m.Ring(-Y*.041f,.906f,.008f,0xf5cb77,true);
            m.Ring(-Y*.034f,.847f,.004f,0x97e2dc,true);
            for(int i=0;i<12;i++)
            {
                float a=2*PI*i/12;
                V d=X*Cos(a)+Z*Sin(a), v=-X*Sin(a)+Z*Cos(a);
                var p=d*.89f-Y*.027f;
                m.Pearl(p,i%3==0?.026f:.013f,i%3==0?0xffdf9e:0x85daca,8);
                for(int j=-1;j<=1;j+=2)
                {
                    m.Rod(p-d*.09f,p+v*j*.051f,.005f,0xffd38b);
                    m.Rod(p+d*.09f,p+v*j*.051f,.005f,0xffd38b);
                }
                m.Ring(-Y*.027f,.74f,.004f,0x72c1bf,true,.046f,i/12f+.018f);
            }
            inlay=m.Finish(moonBase,gilt,"月の目盛");

            // Interrupted arcs stay behind the ears. Their centres sit on the
            // sight line through the traveller, even in the left-hand portrait.
            m.Ring(V.zero,1.36f,.004f,0x7fadc0,false,.827f,.337f);
            for(int i=0;i<12;i++)
            {
                if(i==3)continue;
                float a=2*PI*i/12;
                V d=X*Cos(a)+Y*Sin(a),v=-X*Sin(a)+Y*Cos(a);
                m.Ring(V.zero,1.42f,.007f,0xd9aa5c,false,.063f,i/12f+.01f);
                m.Pearl(d*1.42f,i%3==0?.028f:.017f,0xffd38b,9);
                if(i%3==0)
                {
                    for(int j=-1;j<=1;j+=2)
                    {
                        m.Rod(d*1.29f,d*1.42f+v*(j*.055f),.006f,0xffe3af);
                        m.Rod(d*1.57f,d*1.42f+v*(j*.055f),.006f,0xffe3af);
                    }
                }
                m.Oval(d*(1.64f+.16f*Sin(i*11.19f)),new V(.009f,.034f,.012f),0xffdd9a,5,2);
            }
            astrolabe=m.Finish(moonBase,gilt,"黄道の星");
            foreach(var root in new[]{actor,spirit,sparks,laurels,moonBase})
                foreach(var part in root.GetComponentsInChildren<Transform>(true))part.gameObject.layer=layer;
            moonBase.gameObject.SetActive(false);
        }
        void FramePortrait()
        {
            bool show=OnStage;
            cam.cullingMask=show?portraitMask:fieldMask;
            if(moonBase.gameObject.activeSelf!=show)moonBase.gameObject.SetActive(show);
            if(!show)
            {
                if(stageZoom<.71f&&page!=Page.Compare)FrameField();
                return;
            }
            Shader.SetGlobalFloat("_PaperMap",1);
            float scale=1+stage*.067f;
            moonBase.position=actor.position;
            moonBase.localScale=V.one*scale;
            inlay.localRotation=Quaternion.Euler(0,now*6.5f,0);
            V center=actor.position+Y*(.74f*scale);
            astrolabe.position=V.LerpUnclamped(cam.transform.position,center,1.36f);
            astrolabe.rotation=cam.transform.rotation*Quaternion.Euler(0,0,5*Sin(now*.44f));
            if(sparks.gameObject.activeSelf)sparks.position+=cam.transform.forward*1.62f;
            astrolabe.localScale=V.one*(page==Page.Molt?.98f:.94f);
        }
    }
}
