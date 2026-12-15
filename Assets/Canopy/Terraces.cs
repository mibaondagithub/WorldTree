using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    // A ring of 42 ridges. Local +Z winds up the tree, +/-X crosses the same
    // elevation in the next discipline. Movement and geometry share the surface.
    internal sealed partial class Terraces
    {
        internal const float Pace=22, Span=44, Base=1024, Rise=6.6f;
        static readonly V X=V.right,Y=V.up,Z=V.forward;
        const int Brass=0xffcf70, Ivory=0xfff2d1, Oil=0x3c3141;
        internal readonly struct Inks
        {
            public readonly int Grass,Wash,Sand,Stone,Cloud,Wood,Leaf,Bloom,Lamp;
            public Inks(int grass,int wash,int sand,int stone,int cloud,int wood,int leaf,int bloom,int lamp)
            {
                Grass=grass;Wash=wash;Sand=sand;Stone=stone;Cloud=cloud;
                Wood=wood;Leaf=leaf;Bloom=bloom;Lamp=lamp;
            }
        }
        internal static readonly Inks[] Dyes={
            new Inks(0x499e83,0xbdd77d,0xe7d596,0x60617b,0xa0eee5,0x704339,0x167f72,0xffb586,0x68f7de),
            new Inks(0x668789,0xd99664,0xe3c793,0x4d4356,0xffcf91,0x663c37,0xb7542e,0xf8ac4e,0xffae43),
            new Inks(0x579cae,0xa0e4d9,0xeee6c9,0x455d89,0xc7d6ff,0x4d5a81,0x3b94ba,0xe5b1ff,0x61f2ff),
            new Inks(0x73a752,0xf6ca59,0xfbdda6,0x6a584d,0xffefa3,0x814f35,0x538248,0xff8946,0xffeb64),
            new Inks(0x5c678e,0xb38793,0xf5c290,0x453d65,0xff998b,0x632d38,0xb83547,0xff7563,0xffad55),
            new Inks(0x675c92,0xd2a1e9,0xf3d2c4,0x4e4167,0xecc2ff,0x542d49,0x8a52ac,0xffb4dd,0xffb9ff)
        };
        readonly Canopy data;
        readonly Material paint,lamp,petal;
        readonly Dictionary<int,Strip> active=new Dictionary<int,Strip>();
        readonly List<int> stale=new List<int>();
        public readonly Transform root;
        Transform orbit,dust,leafCrown;
        int center=-100;
        sealed class Strip
        {
            public Transform root;
            public Transform[] seals=new Transform[8];
            public Transform[] wheels=new Transform[8];
            public Transform[] spirits=new Transform[8];
        }
        public Terraces(Canopy doc,Transform owner,Palette pal)
        {
            data=doc;paint=pal.Paint(Color.white);
            lamp=pal.Glow("FFFFFF");
            petal=new Material(paint);petal.SetFloat("_Drift",.64f);
            root=Parent(owner,"天の枝道");
            var low=Resources.Load<Texture2D>("Ink/Realm0");
            var high=Resources.Load<Texture2D>("Ink/Realm1");
            if(!low||!high)throw new InvalidOperationException("Missing sky paintings");
            Shader.SetGlobalTexture("_LowSea",low);Shader.SetGlobalTexture("_HighSea",high);
        }
        static Transform Parent(Transform owner,string title)
        {
            var t=new GameObject(title).transform;t.SetParent(owner,false);return t;
        }
        public static int Column(float x)=>FloorToInt((x+Span*.5f)/Span);
        public static int Highest(float z)=>Clamp(FloorToInt((z+Pace*.5f)/Pace),0,7);
        public static int Leaf(V p)=>Canopy.At(Canopy.Wrap(Column(p.x)),Highest(p.z-Base));
        public static float Edge(int f,float z)=>16.2f+.72f*Sin(z*.31f+f)+.44f*Cos(z*.84f-f*.82f);
        public static float Height(int f,float x,float z)
        {
            float at=Clamp01((z-4)/(Pace-8));
            int start=FloorToInt(z/Pace);
            if(start<0)at=0;
            else if(start>=7)at=7;
            else at=start+SmoothStep(0,1,Clamp01((z-start*Pace-4)/(Pace-8)));
            float side=SmoothStep(0,1,InverseLerp(2.4f,10,Abs(x)));
            float across=SmoothStep(0,1,InverseLerp(2.4f,6,Abs(z-Highest(z)*Pace)));
            float hill=1.1f+.72f*Sin(z*.44f+f*.6f)*Cos(x*.55f)+.48f*Cos(z*.87f+x*.51f-f);
            float line=Clamp01((Abs(x)-2.3f)/5)*Clamp01((Abs(z-Highest(z)*Pace)-1.8f)/2);
            return at*Rise+hill*side*across+.115f*Sin(x*1.29f+f)*Cos(z*.96f)*line;
        }
        public static float Ground(float x,float z)
        {
            int t=Column(x);
            return Height(Canopy.Wrap(t),x-t*Span,z-Base);
        }
        public static V Start(int n)
        {
            float x=n/8*Span,z=n%8*Pace+Base-3.35f;
            return new V(x,Ground(x,z)+.034f,z);
        }
        public static float Dist(V p,int n)
        {
            float x=Abs(p.x-n/8*Span);
            return new Vector2(Min(x,Abs(x-Canopy.Count*Span)),p.z-Base-(n%8)*Pace).magnitude;
        }
        public static bool Allows(float x,float z)
        {
            int col=Column(x),f=Canopy.Wrap(col);
            x-=Span*col;z-=Base;
            if(z< -8.5f||z>7*Pace+9.8f)return false;
            float dx=Abs(x),dz=z-Highest(z)*Pace;
            if(dx<1.42f||Abs(dz)<1.30f)return true;
            if(dx>Edge(f,z)-.86f)return Abs(dz)<1.71f;
            if((dx-3.09f)*(dx-3.09f)+(dz-2.84f)*(dz-2.84f)<1.24f)return false;
            if((dx-4.76f)*(dx-4.76f)+(dz-2.84f)*(dz-2.84f)<.39f)return false;
            if(dx>6.3f&&dx<14.1f&&Abs(dz)>4.8f)return false;
            if(dx>5&&dx<6.8f&&Abs(dz+3.8f)<.84f)return false;
            return true;
        }
        // The five visible ridges are always complete. Only one extra root may be
        // staged. The previous edge stays ready if the traveller immediately turns
        // back. As they head out the opposite side we reuse that space to prepare
        // the next far ridge. All mesh and object work stays on Unity's main thread.
        int spareKey=-1;
        Strip spare;
        IEnumerator<int> carving;
        internal int Prepared { get; private set; }
        internal int Late { get; private set; }
        internal int Resumed { get; private set; }
        internal float PeakSliceMs { get; private set; }
        bool parked;

        static void Retire(Strip row)
        {
            row.root.gameObject.SetActive(false);
            var retired=new HashSet<Mesh>();
            foreach(var filter in row.root.GetComponentsInChildren<MeshFilter>(true))
                if(retired.Add(filter.sharedMesh))UnityEngine.Object.Destroy(filter.sharedMesh);
            UnityEngine.Object.Destroy(row.root.gameObject);
        }
        void ClearSpare()
        {
            carving?.Dispose();carving=null;
            if(spare!=null)Retire(spare);
            spare=null;spareKey=-1;parked=false;
        }
        Strip Begin(int f)
        {
            var row=new Strip{root=Parent(root,data.fields[f].place)};
            row.root.gameObject.SetActive(false);
            return row;
        }
        void PrepareEdge(V pos)
        {
            float offset=pos.x-center*Span;
            if(Abs(offset)<2.35f)return;
            int f=Canopy.Wrap(center+(offset<0?-3:3));
            if(f==spareKey&&carving==null)return;
            double start=Time.realtimeSinceStartupAsDouble;
            if(f!=spareKey)
            {
                ClearSpare();
                spareKey=f;spare=Begin(f);carving=Build(f,spare);
            }
            // Leave room for input and rendering. More time is available in a
            // 30 Hz frame, which also gives us fewer frames to reach the bridge.
            double seconds=Time.smoothDeltaTime>.023f ? .0050 : .0032;
            do
            {
                if(!carving.MoveNext())
                {
                    carving.Dispose();carving=null;
                    break;
                }
            }while(Time.realtimeSinceStartupAsDouble-start<seconds);
            PeakSliceMs=Max(PeakSliceMs,(float)((Time.realtimeSinceStartupAsDouble-start)*1000));
        }
        public bool InPlace(V p)=>center==Column(p.x);
        public void Show(V p,BranchBook book)
        {
            if(InPlace(p))return;
            // Walking into an adjacent field normally consumes a prepared edge.
            // Even an unusually fast crossing can never see incomplete ground.
            foreach(int _ in Assemble(p,book)){}
        }
        public IEnumerable<int> Assemble(V p,BranchBook book)
        {
            int col=Column(p.x);
            if(center==col)yield break;
            if(!orbit)foreach(int step in BuildHorizon())yield return step;
            center=col;
            stale.Clear();
            foreach(var item in active)
            {
                int d=Abs(item.Key-Canopy.Wrap(col));
                if(Min(d,Canopy.Count-d)>2)stale.Add(item.Key);
            }
            bool crossing=stale.Count==1;
            Strip outgoing=null;
            foreach(int f in stale)
            {
                var old=active[f];
                if(crossing){outgoing=old;old.root.gameObject.SetActive(false);}
                else Retire(old);
                active.Remove(f);
            }
            for(int k=-2;k<=2;k++)
            {
                int f=Canopy.Wrap(col+k);
                bool added=!active.TryGetValue(f,out var row);
                if(added)
                {
                    if(spareKey==f)
                    {
                        row=spare;
                        if(carving!=null)
                        {
                            if(crossing)Late++;
                            while(carving.MoveNext())yield return 0;
                        }
                        else if(crossing)
                        {
                            Prepared++;
                            if(parked)Resumed++;
                        }
                        spare=null;
                        ClearSpare();
                    }
                    else
                    {
                        if(crossing)Late++;
                        row=Begin(f);
                        using(var parts=Build(f,row))
                            while(parts.MoveNext())yield return 0;
                    }
                    active[f]=row;
                    for(int h=0;h<8;h++)row.seals[h].gameObject.SetActive(book.Score(f*8+h)>0);
                }
                row.root.localPosition=new V((col+k)*Span,0,Base);
                if(added)row.root.gameObject.SetActive(true);
                yield return k+3;
            }
            ClearSpare();
            if(crossing){spare=outgoing;spareKey=stale[0];parked=true;}
        }
        internal bool Covers(V pos,BranchBook book)
        {
            if(active.Count!=5||center!=Column(pos.x))return false;
            if(spare!=null&&(spare.root.gameObject.activeSelf||active.ContainsKey(spareKey)))return false;
            for(int k=-2;k<=2;k++)
            {
                int f=Canopy.Wrap(center+k);
                if(!active.TryGetValue(f,out var row)||!row.root.gameObject.activeInHierarchy||
                    row.root.localPosition!=new V((center+k)*Span,0,Base))return false;
                for(int h=0;h<8;h++)
                    if(!row.spirits[h]||!row.wheels[h]||!row.seals[h]||
                       row.seals[h].gameObject.activeSelf!=(book.Score(f*8+h)>0))return false;
            }
            return true;
        }
        public void Refresh(BranchBook book)
        {
            foreach(var pair in active)
                for(int h=0;h<8;h++)
                    pair.Value.seals[h].gameObject.SetActive(book.Score(pair.Key*8+h)>0);
        }
        public void Tick(float t,V pos,int marked)
        {
            PrepareEdge(pos);
            orbit.localPosition=new V(pos.x,0,Base);
            dust.localPosition=pos+Y*1.6f;
            dust.localRotation=Quaternion.Euler(0,t*3,0);
            leafCrown.localRotation=Quaternion.Euler(0,t*.75f,0);
            foreach(var item in active)
            {
                for(int h=0;h<8;h++)
                {
                    var strip=item.Value;
                    var lantern=strip.spirits[h];
                    float wobble=t*2.65f+item.Key+h;
                    lantern.localPosition=new V(-3.09f,1.08f+Rise*h+.16f*Sin(wobble),h*Pace+2.84f);
                    var delta=V.ProjectOnPlane(pos-lantern.position,Y);
                    if(delta.sqrMagnitude>.02f)
                        lantern.rotation=Quaternion.LookRotation(-delta)*Quaternion.Euler(0,0,8*Sin(wobble*.79f));
                    strip.seals[h].localRotation=Quaternion.Euler(0,0,t*32);
                    var rot=strip.wheels[h];
                    if(rot)rot.localRotation=Quaternion.Euler(0,(h%2==0?1:-1)*t*12,8*Sin(wobble*.47f));
                }
            }
        }
        public static V Rebase(V p)
        {
            if(Column(p.x)<0)p.x+=Canopy.Count*Span;
            else if(Column(p.x)>=Canopy.Count)p.x-=Canopy.Count*Span;
            return p;
        }
    }
}
