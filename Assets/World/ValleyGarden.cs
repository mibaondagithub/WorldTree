using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace WorldTree
{
    public sealed partial class Valley
    {
        // Offset rings make wind-swept crowns and angular, flared rock strata.
        void Mass(Batch m, V p, float rx, float h, float rz, Color c, bool cliff)
        {
            float phase = Rand(0,1);
            V top = p+Y*h+X*(rx*.18f), bottom = p-Y*h;
            V last = V.zero, shoulder = V.zero, first = V.zero, cap = V.zero;
            for (int i=0;i<=8;i++)
            {
                float a = phase + i*PI/4;
                V r = X*(rx*Cos(a))+Z*(rz*Sin(a));
                V lo = p + r*Rand(.78f,1.1f)-Y*(h*.21f);
                V hi = p + r*Rand(.58f,.92f)+Y*(h*(cliff?.86f:.53f))+X*(rx*.13f);
                if (i==0) { first=lo; cap=hi; }
                else
                {
                    if (i==8) { lo=first; hi=cap; }
                    Color face = c*Rand(.83f,1.05f);
                    m.Tri(last,lo,bottom,face*.76f,face*.48f);
                    m.Quad(last,shoulder,hi,lo,face);
                    m.Tri(hi,shoulder,top,cliff?Ink(0x80a691):face,cliff?Ink(0xaebd88):c*1.17f);
                }
                last=lo;
                shoulder=hi;
            }
        }

        void Groves(Batch solid, Batch leaves)
        {
            for (int side=-1;side<=1;side+=2)
            for (int j=-30;j<=96;j+=4)
            {
                float x = side*Rand(39.7f,42), h = Rand(4,11);
                Mass(solid,new V(x,-1,j),4.2f,h,5.6f,
                    Color.Lerp(Ink(0x506584),Ink(0x91aaa6),Rand(0,.88f)),true);
            }

            foreach (V site in new V[]{
                new V(-11,6,-6),new V(12,5,-1),new V(-17,7,12),new V(18,6,11),
                new V(26,8,-14),new V(-26,8,-13),new V(-25,7,46),new V(-12,5,55),
                new V(23,6,46),new V(-19,8,67),new V(17,6,66),new V(-11,5,81),new V(14,6,83)
            })
            for (int tree=0;tree<4;tree++)
            {
                float x = site.x+Rand(-3,3), z = site.z+Rand(-3,3);
                if (!Walkable(x,z)) continue;
                Reserve(x,z,.83f,.83f);
                V foot = new V(x,Height(x,z),z);
                float h = site.y*Rand(.63f,1.27f);
                V fork = foot+Y*(h*.48f)+X*Rand(-.34f,.34f);
                solid.Beam(foot-Y*.47f,fork,.51f,.49f,Timber);
                Color crown = Color.Lerp(Ink(z<20?0x358675:0x316777),
                    Ink(z<20?0xb5ce5e:0x70bdb4),Rand(.06f,.76f));
                if (tree==1) crown = Ink(z<20?0xf3b66f:0xde9461);
                for (int i=0;i<5;i++)
                {
                    V arm = (X*Cos(i*2.4f)+Z*Sin(i*2.4f))*(h*.24f);
                    V bough = fork+arm+Y*(h*(.11f+.057f*i));
                    solid.Beam(fork-Y*.28f,bough,.21f,.22f,Timber);
                    Mass(leaves,bough,h*.33f,h*.24f,h*.31f,crown*(.8f+.07f*i),false);
                    Mass(leaves,bough+arm*.82f,h*.19f,h*.15f,h*.19f,crown*1.08f,false);
                }
                Mass(leaves,fork+Y*(h*.48f),h*.34f,h*.25f,h*.34f,crown*1.14f,false);
            }
        }

        void Meadow(Transform parent, Material wash)
        {
            for (int row=0;row<10;row++)
            {
                var m = new Batch();
                bool north = row>=5;
                for (int i=0;i<1450;i++)
                {
                    // Concentrate fine strokes along the walk and at the two shores.
                    float x = i%2==0 ? Rand(-34,34) : Rand(-11,11);
                    float z = north ? 40+9.6f*(row-5+Rand(.02f,.98f)) : -22+8.4f*(row+Rand(.02f,.98f));
                    if (!Walkable(x,z) || Abs(x-Road(z))<Rand(1.54f,2.52f)) continue;
                    if((new Vector2(x,z-Beta.Ridge.z)).sqrMagnitude<8.62f)continue;
                    if (Abs(x)<5.7f && (Abs(z-3)<1.2f || Abs(z-51)<1.2f || Abs(z+2)<1.1f)) continue;
                    V root = new V(x,Height(x,z)-.027f,z);
                    float patch = .5f+.26f*Cos(x*1.3f+z)+.24f*Sin(x-2*z);
                    float h = Rand(.15f,.39f)*(.55f+patch);
                    Color low = Ink(north?0x38757b:0x50965e);
                    low.a = 0f; // Fix the roots while the tips move in the wind.
                    Color high = Color.Lerp(Ink(north?0x7dc7ae:0x9ccc68),Ink(0xffdf85),patch);
                    for (int j=0;j<4;j++)
                    {
                        float a = j*2.4f+x;
                        V dir = X*Cos(a)+Z*Sin(a);
                        V basePoint = root+dir*.067f;
                        V width = (Z*Cos(a)-X*Sin(a))*.043f;
                        V tip = basePoint + (Y*Rand(.6f,1.3f)+dir*.47f+X*.32f)*h;
                        m.Tri(basePoint-width,basePoint+width,tip,low,high,true);
                    }
                    if (Rand(0,1)>.1f+.27f*patch) continue;
                    V bloom = root+Y*(h*1.34f)+X*.096f;
                    m.Tri(root-X*.018f,root+X*.018f,bloom,low,high,true);
                    Color petal = patch>.61f ? Bone : (north? Ink(0xb3a6ff):Ink(0xff956f));
                    for (int j=0;j<5;j++)
                    {
                        float a = j*2*PI/5;
                        V dir = X*Cos(a)+Z*Sin(a);
                        V edge = bloom+dir*.104f+Y*.05f;
                        V w = (X*Sin(a)-Z*Cos(a))*.054f;
                        m.Tri(edge-w,edge+w,bloom,petal,Gold,true);
                    }
                }
                m.Finish(parent,wash,"野花 "+row);
            }
        }
    }
}
