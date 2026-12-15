using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    public sealed partial class Valley
    {
        // Continue each half-metre seam past the walking area. Shingle shelves,
        // rushes and receding terraces break up the hard edge across the river.
        void Banks(Transform parent, Material wash)
        {
            var water=new Batch();
            var rocks=new Carving();
            var random=new System.Random(5746);
            float R(float a,float b)=>Lerp(a,b,(float)random.NextDouble());
            for(int s=-1;s<=1;s+=2)
            {
                V a=new V(47*s,Water,20), b=new V(123*s,Water,17);
                water.Quad(a,a+20*Z,b+26*Z,b,Ink(0x529db4));
                for(int i=0;i<23;i++)
                {
                    float x=R(47.1f,90)*s,z=R(21,39),r=R(.6f,2);
                    rocks.Oval(new V(x,Water-.16f,z),new V(1.45f*r,r*.52f,r),i%2==0?0x607c91:0x67858c,8,4,7,6,.18f);
                }
                foreach(bool north in new[]{false,true})
                {
                    float start=north?40:-30,end=north?96:20,limit=north?96:-30;
                    void Edge(V p,V q,V outwards,float depth)
                    {
                        V Drop(V v,float band)
                        {
                            float t=Sin(.31f*v.z+.54f*v.x)+.58f*Sin(.83f*v.z-.81f*v.x);
                            return v+outwards*band*(depth+.75f*t)-Y*(band*band*13.2f+band*(1.3f+.8f*t));
                        }
                        V c=Drop(p,.2f),d=Drop(q,.2f);
                        water.Quad(p,q,d,c,Ink(north?0x6f9b91:0x98b86c));
                        water.Quad(c,d,Drop(q,1),Drop(p,1),Ink(north?0x61799a:0x6b9183));
                    }
                    for(float z=start;z<end;z+=.5f)
                        Edge(new V(42*s,Land(42*s,z),z),new V(42*s,Land(42*s,z+.5f),z+.5f),s*X,7);
                    for(int i=0;i<84;i++)
                        Edge(new V(.5f*i*s,Land(.5f*i*s,limit),limit),
                             new V(.5f*(i+1)*s,Land(.5f*(i+1)*s,limit),limit),Z*(north?1:-1),6);
                    for(int i=0;i<=35;i++)
                    {
                        float z=Lerp(start,end,i/35f),xx=R(44.1f,47)*s,h=Land(s*42,z)+R(-.7f,2.1f);
                        var v=new V(xx,h-5,z);
                        rocks.Rock(v,new V(R(2.6f,4),5.32f,R(2.1f,3.8f)),i%3==0?0x6e7fa3:0x5f8292,.75f);
                        rocks.Oval(v+Y*5.05f,new V(R(1.8f,3),R(.46f,.93f),2.14f),
                            north?0x81b6a4:0xa2c67d,9,5,11,0,.1f);
                    }
                    for(int i=0;i<32;i++)
                    {
                        float x=(48+2*i)*s,z=(north?40:20)+(north?1:-1)*R(1,6);
                        float dx=1+Sin(i*.56f-s)*.67f;
                        V v=new V(x,-6.5f+R(-.94f,1.7f)+dx*2,z);
                        rocks.Rock(v,new V(4,6.34f,4.52f),north?0x536d91:0x619291,.94f);
                        rocks.Oval(v+6.06f*Y,new V(3.67f,1,3.61f),north?0x7eafac:0x95ba75,8,4,0,3,.13f);
                    }
                }
                for(int k=0;k<155;k++)
                {
                    float x=R(-44,44);
                    if(Abs(x)<4.17f || (s>0&&x>5&&x<15.5f))continue;
                    float z=30+s*(10-R(.17f,1.26f));
                    float r=R(.26f,.92f);
                    V p=new V(x,Water,z);
                    rocks.Oval(p,new V(r*1.34f,R(.35f,1.17f),r),s<0?0x687e80:0x637698,7,5,R(-13,13),0,.11f);
                    if(k%3!=0)continue;
                    for(int j=0;j<5;j++)
                    {
                        V reed=p+X*R(-.37f,.37f)+Z*R(-.1f,.16f);
                        V tip=reed+new V(R(-.31f,.31f),R(.8f,1.89f),R(-.25f,.25f));
                        rocks.Rod(reed,tip,.026f,0x709f75,.009f);
                        rocks.Oval(tip,new V(.046f,.143f,.046f),j%2==0?0xe4c176:0xf4f0cd,5,3,4);
                    }
                }
            }
            water.Finish(parent,wash,"水辺の裾");
            rocks.Finish(parent,wash,"葦と飛び石");
        }
    }
}
