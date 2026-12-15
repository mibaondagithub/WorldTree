using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    // A private stage in the sky. It never moves the traveler's world anchor.
    // One fixed pool of geometry is shared across all 336 combinations.
    internal sealed class SkyPass
    {
        internal const float Step=2.82f, GateLength=18.25f;
        const int Night=0x283659, Blue=0x255879, Lake=0x27adbb, Snow=0xfff4d9,
            Mint=0x83f7eb, Sun=0xffc548, Saffron=0xe48129, Red=0xfa5d49, Violet=0x553663;
        static readonly V X=V.right,Y=V.up,Z=V.forward;
        internal readonly Transform root,rider;
        readonly Transform whale,fluke,halo,crown,gate,wisps,streaks,spangle;
        readonly Transform[] wings=new Transform[2],road=new Transform[6],clouds=new Transform[3];
        readonly Transform[] charms=new Transform[2];
        readonly Material ink,light;
        readonly Carving m=new Carving();
        static Transform Empty(string title,Transform parent)
        {
            var node=new GameObject(title).transform;
            node.SetParent(parent,false);return node;
        }
        public SkyPass(Transform world,Palette pigment)
        {
            root=Empty("雲鯨の通い路",world);
            root.localPosition=new V(0,730,-1150);
            rider=Empty("渡る鈴狐",root);
            ink=pigment.Paint(Color.white);light=pigment.Glow("FFFFFF");
            whale=Empty("綿雲を織るクジラ",root);
            ShapeWhale();
            fluke=Tail();halo=Halo();crown=Forehead();
            gate=BellGate();
            for(int i=0;i<3;i++)clouds[i]=Rain(i);
            Scatter();
            wisps=Haze();streaks=Sparks(false);spangle=Sparks(true);
            Track();
            root.gameObject.SetActive(false);
        }

        // Indigo calf with comb fins, a ventral fan of ivory grooves, long
        // gilt feelers, and a hand-built crescent crown. It faces the camera.
        void ShapeWhale()
        {
            m.Oval(V.zero,new V(2.42f,1.56f,2.84f),Blue,36,22);
            m.Oval(new V(0,.16f,1.57f),new V(1.95f,1.18f,2.61f),Blue,27,17);
            m.Oval(new V(0,-.56f,-.22f),new V(2.25f,1.16f,2.72f),Snow,32,18);
            m.Oval(new V(0,.42f,-.22f),new V(2.36f,1.27f,2.78f),0x196588,35,19);
            m.Stroke(t=>new V(4*t-2,-.15f+.44f*Pow(2*t-1,2),-2.81f+1.24f*Pow(2*t-1,2)),.083f,.083f,Night,32);
            for(int i=-4;i<=4;i++)
            {
                float x=i*.376f;
                m.Stroke(t=>{
                    float u=x*(1-.26f*t),v=-.24f-1.23f*t+.35f*x*x/4;
                    return new V(u,v,-.233f-2.72f*Sqrt(Max(.001f,1-u*u/5.0625f-Pow((v+.56f)/1.16f,2))));
                },.036f,.009f,0xedb578,14);
            }
            for(int s=-1;s<=1;s+=2)
            {
                V p=new V(s*1.43f,.29f,-2.39f);
                m.Oval(p,new V(.288f,.358f,.22f),Night,20,14);
                m.Oval(p+.041f*Y-.047f*Z,new V(.216f,.256f,.217f),0x18213c,18,10);
                m.Pearl(p+.104f*Y-.225f*Z-X*.053f,.081f,0xfffced);
                m.Pearl(p-.08f*Y-.214f*Z+X*.065f,.041f,Mint);
                m.Oval(new V(s*1.68f,.012f,-2.09f),new V(.26f,.084f,.112f),Red,16,9,13*s);
                m.Stroke(t=>new V(s*(1.32f+t*.59f),.76f+.18f*Sin(t*PI),-2.32f+.85f*t),
                    .089f,.022f,Sun,12);
                for(int i=0;i<5;i++)
                    m.Pearl(new V(s*(1.96f+.082f*i),.62f-.07f*i,-1.57f+.34f*i),.058f,0xb3f6fa);
                m.Stroke(t=>new V(s*(1.81f+t*2.49f),-.36f-.57f*Sin(PI*1.65f*t),-1.64f+.36f*t+t*t),
                    .058f,.018f,Sun,25);
                m.Pearl(new V(s*4.3f,.14f,-.28f),.105f,Sun,12);
                m.Stroke(t=>new V(s*(.61f+.92f*t),1.38f+.96f*t+.12f*Sin(PI*t),-.88f+1.26f*t),
                    .141f,.023f,Sun,16);
            }
            m.Finish(whale,ink,"藍と象牙のうろこ");
            for(int s=-1;s<=1;s+=2)
            {
                int j=(s+1)/2;
                for(int i=0;i<5;i++)
                {
                    var tip=new V(s*(3.9f-i*.44f),1.22f-i*.63f,.46f+i*.73f);
                    m.Leaf(Z*.28f*i,tip,Y*(-.63f+.07f*i),new V(-s*.13f,.46f,.54f),Z*.152f,
                        i==0?Sun:Blue,i==0?Snow:i==4?Lake:Mint,16);
                    m.Stroke(t=>V.Lerp(Z*.28f*i,tip,t)+Y*(-.63f+.07f*i)*Sin(t*PI)-Z*.13f,
                        .059f,.008f,i==0?Saffron:Snow,12);
                }
                wings[j]=m.Finish(whale,ink,"青磁のひれ");
                wings[j].localPosition=new V(1.7f*s,-.32f,-.51f);
                m.Rod(V.zero,-Y*.87f,.022f,Sun);
                m.Pearl(-Y*.94f,.16f,Sun,13);
                m.Leaf(-Y,-Y*1.63f,.11f*X*s,.10f*X,.053f*Z,Red,Saffron);
                charms[j]=m.Finish(whale,ink,"旅のお守り");
                charms[j].localPosition=new V(2.07f*s,-.28f,-1.21f);
            }
        }
        Transform Forehead()
        {
            m.Charm(new V(0,.76f,-2.96f),.36f,.54f,Sun);
            m.Pearl(new V(0,.76f,-2.97f),.184f,Mint);
            for(int s=-1;s<=1;s+=2)
                for(int i=0;i<3;i++)m.Pearl(new V((.49f+.19f*i)*s,.92f+.13f*i,-2.79f+.18f*i),.066f,Sun);
            return m.Finish(whale,light,"額の星");
        }
        Transform Tail()
        {
            for(int s=-1;s<=1;s+=2)
                m.Leaf(V.zero,new V(s*2.7f,1.6f,2.44f),-Y*.5f,Z*.73f,Y*.25f,Blue,Mint,18);
            var t=m.Finish(whale,ink,"双葉の尾");
            t.localPosition=new V(0,.15f,3.41f);return t;
        }
        Transform Halo()
        {
            m.Ring(V.zero,3.32f,.041f,Sun);
            m.Ring(V.zero,3.12f,.019f,Snow);
            for(int i=0;i<24;i++)
            {
                var a=i*PI/12;V p=X*Cos(a)+Y*Sin(a);
                m.Rod(p*3.11f,p*(i%3==0?3.86f:3.46f),i%3==0?.047f:.024f,Sun,.006f);
                if(i%3==0)m.Pearl(p*3.95f,.073f,Mint,10);
            }
            var t=m.Finish(whale,light,"潮の後光");t.localPosition=.35f*Y+Z*2.19f;return t;
        }
        Transform BellGate()
        {
            V p=Y*1.37f;
            m.Ring(p,1.28f,.092f,Saffron);
            m.Ring(p,1.23f,.056f,Sun);
            m.Ring(p,1.1f,.021f,Snow);
            m.Ring(.026f*Y,.9f,.045f,Sun,true);
            for(int j=-1;j<=1;j+=2)
                m.Leaf(p+X*j*.75f,p+Y*.66f+X*j*.95f,-Y*.18f,X*.127f,Z*.047f,Sun,Snow);
            m.Charm(p,.434f,.636f,Sun);
            m.Charm(p,.323f,.493f,Snow);
            m.Pearl(p,.25f,Sun);
            m.Pearl(p-Z*.179f+Y*.044f,.117f,Snow);
            for(int i=0;i<12;i++)
            {
                float a=i*PI/6;
                m.Pearl(p+(X*Cos(a)+Y*Sin(a))*1.295f,.067f,Snow,8);
            }
            return m.Finish(root,light,"金の星門");
        }
        Transform Rain(int index)
        {
            for(int i=-2;i<=2;i++)
            {
                var p=new V(i*.412f,.54f+.55f*Cos(i*.75f),.25f*Sin(2*i));
                m.Oval(p,new V(.54f,.68f,.67f),i%2==0?0x575279:Violet,11,8,0,0,.045f);
            }
            V mid=Y*.98f-.95f*Z;
            m.Ring(mid,.6f,.045f,Night);
            for(int i=-1;i<=1;i+=2)
            {
                V v=(X*i+Y)*.345f;
                m.Rod(mid-v,mid+v,.074f,0xff99ab);
            }
            m.Ring(.023f*Y,.74f,.061f,Red,true);
            return m.Finish(root,ink,"雨雲 "+index);
        }

        void Scatter()
        {
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<9;i++)
                {
                    V p=new V(s*(12+7*(i%3)+3*Sin(i)),-4.52f+3.7f*Sin(i*7+s),11+i*7);
                    m.Rock(p,new V(3.43f,4.7f,3.29f),Blue);
                    var top=p+Y*4.6f;
                    m.Oval(top,new V(2.87f,.65f,2.56f),0x78daba,15,7);
                    float h=1.1f+i%4;
                    m.Rod(top,top+Y*h,.27f,Night,.15f);
                    m.Oval(top+Y*h,new V(2.21f,1.53f,2.04f),i%2==0?0xf79686:0xbd8fec,12,8,0,0,.083f);
                    for(int j=0;j<4;j++)
                    {
                        V q=top+X*(1.18f*Sin(j*PI/2))+Z*(1.13f*Cos(j*PI/2))+Y*(h+.57f*Sin(i+j));
                        m.Oval(q,new V(1.41f,1.13f,1.3f),j%2==0?0xffbea3:0xffeda4,10,6);
                    }
                }
                for(int i=0;i<8;i++)
                {
                    V p=new V((8+1.64f*i)*s,2.5f+i%4,6+i*5.2f);
                    m.Oval(p,new V(.44f,.7f,.44f),i%2==0?Red:Sun,12,8);
                    m.Rod(p-Y*.67f,p-Y*.86f,.16f,Night);
                    m.Rod(p-Y*.86f,p-Y*1.64f,.032f,Sun);
                }
            }
            m.Finish(root,ink,"小さな浮島と天灯");
        }
        Transform Haze()
        {
            for(int i=0;i<106;i++)
            {
                var p=new V(30*Sin(i*11.214f),-8.5f+3*Sin(i*28),21+27*Cos(i*2.741f));
                m.Oval(p,new V(5.58f,2.2f,5.6f),i%3==0?0xfcf2dc:i%3==1?0xc6ceee:0xc5edf1,10,7);
            }
            return m.Finish(root,ink,"綿の海");
        }
        Transform Sparks(bool hit)
        {
            int count=hit?21:129;
            for(int i=0;i<count;i++)
            {
                float a=2*PI*i/count;
                V p=hit?new V(Cos(a),Sin(a),.4f*Cos(4*a)):
                    new V(9*Sin(i*184.323f),2.34f+3.8f*Cos(i*12.31f),i*.32f);
                m.Pearl(p,hit?.035f:.022f+.01f*(i%3),i%4==0?Mint:Sun,5);
            }
            return m.Finish(root,light,hit?"星の破片":"風の粒");
        }
        void Track()
        {
            for(int k=0;k<road.Length;k++)
            {
                for(int i=0;i<10;i++)
                {
                    var z=.4f+.8f*i;
                    var center=new V(0,-.108f,z);
                    for(int lane=-1;lane<=1;lane++)
                    {
                        int color=(i/3+lane+3)%2==0?0x357786:0x386a85;
                        m.Block(center+X*(lane*Step),new V(1.394f,.1f,.395f),color);
                        if(i%5==2)
                        {
                            m.Ring(new V(lane*Step,.004f,z),.23f,.016f,0x67bacc,true);
                            m.Pearl(new V(lane*Step,.013f,z),.056f,Sun,6);
                        }
                    }
                }
                for(int s=-1;s<=1;s+=2)
                {
                    m.Block(X*(1.5f*Step*s)+Z*4-Y*.04f,new V(.056f,.11f,4),Sun);
                    m.Block(X*(.5f*Step*s)+Z*4-Y*.016f,new V(.038f,.032f,4),0x86d9d3);
                    V pole=X*(1.5f*Step+.21f)*s+Z*4;
                    m.Rod(pole-Y,pole+Y*.7f,.066f,Night);
                    m.Oval(pole+Y*.8f,new V(.163f,.251f,.156f),Sun,9,6);
                    m.Pearl(pole+Y*1.06f,.073f,Red,8);
                    m.Stroke(t=>pole+Z*(8*t)+Y*(.55f-.49f*Sin(t*PI)),.024f,.024f,0xffc88a,12,5);
                }
                road[k]=m.Finish(root,ink,"星の参道 "+k);
            }
        }
        float sway;
        public void Animate(float time,float dx,float z,int where,float run,float flash)
        {
            float co=Cos(time*1.36f);
            whale.localPosition=new V(1.24f*Sin(time*.67f),5.59f+.31f*co,14.7f+.6f*Cos(time*.63f));
            whale.localRotation=Quaternion.Euler(6*co,-14*Sin(time*.67f)-4,5*Sin(time*1.36f));
            fluke.localRotation=Quaternion.Euler(19*Sin(time*2.09f),3*co,0);
            halo.localRotation=Quaternion.Euler(0,0,time*9);
            crown.localScale=V.one*(1+.014f*co);
            for(int j=0;j<2;j++)
            {
                int sign=j*2-1;
                wings[j].localRotation=Quaternion.Euler(-8*co,5*sign*co,sign*(19*Sin(time*2.09f+.46f)-2));
                charms[j].localRotation=Quaternion.Euler(16*Sin(time*2.45f),0,-9*co);
            }
            wisps.localPosition=Y*.53f*co+X*1.08f*Sin(time*.58f);
            streaks.localPosition=Y*Cos(time*.49f)-Z*Repeat(run,8);
            for(int j=0;j<road.Length;j++)road[j].localPosition=Z*(j*8-8-Repeat(run,8));
            bool visible=z>-.25f;
            if(gate.gameObject.activeSelf!=visible)gate.gameObject.SetActive(visible);
            gate.localPosition=X*where*Step+Z*z;
            for(int i=0;i<3;i++)
            {
                bool show=visible&&where!=i-1;
                if(clouds[i].gameObject.activeSelf!=show)clouds[i].gameObject.SetActive(show);
                clouds[i].localPosition=X*(i-1)*Step+Z*z+Y*(.036f+.098f*Sin(time*3+i));
            }
            if(spangle.gameObject.activeSelf!=(flash>0))spangle.gameObject.SetActive(flash>0);
            spangle.localScale=V.one*(1.96f-flash*1.79f);
            spangle.localPosition=X*dx+Y*1.34f;
            spangle.localRotation=Quaternion.Euler(0,0,100*flash);
            rider.localPosition=X*dx+Y*(.026f+Max(0,Sin(PI*flash))*.33f);
            sway=dx;
        }
        public void View(Camera cam)
        {
            cam.orthographic=false;
            cam.fieldOfView=53;
            cam.transform.SetPositionAndRotation(root.position+new V(sway*.105f,3.26f,-6.83f),Quaternion.Euler(10,0,0));
        }
    }
}
