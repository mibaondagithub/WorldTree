using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    public sealed partial class Journey
    {
        readonly Transform[] guardians=new Transform[2], tablets=new Transform[2];
        Transform wheelGate, halo, guideRibbon, pollen, sparks, laurels;
        Vector3 glowPosition;
        const int Pearl=0xfffcde, Honey=0xffbe54, Turquoise=0x309d96, Blood=0xd14b34, Marine=0x203952;
        static readonly V X=V.right,Y=V.up,Z=V.forward;
        partial void BuildLandscape()
        {
            var m=new Carving();
            var random=new System.Random(83543);
            float R(float a,float b)=>Lerp(a,b,(float)random.NextDouble());
            var mat=pal.Paint(Color.white);
            var grass=new Material(mat);
            grass.SetFloat("_Drift",.58f);
            foreach(var r in world.GetComponentsInChildren<MeshRenderer>())
                if(r.name.StartsWith("野花"))r.sharedMaterial=grass;
            var light=pal.Glow("FFFCE7");
            // Packed ranges of wash-painted cliffs, beyond the traversable slopes.
            for(int layer=0;layer<2;layer++)
            for(int i=0;i<87;i++)
            {
                float a=i*6.28318f/87+layer*.04f;
                V v=Z*32+new V(Cos(a)*R(107,128),-15,Sin(a)*R(133,157))*(1+layer*.46f);
                float height=(.91f+.21f*Sin(a*5)+.09f*Sin(a*14))*R(13,25)+layer*21;
                int color=layer==0?(i%3==0?0x608b96:0x698aaf):0x6583c1;
                m.Oval(v,new V(R(15,27),height,R(14,29)),color,12,8,0,7,.135f);
                m.Oval(v+Y*height*.76f,new V(11,height*.22f,10),layer==0?0x7ab29a:0xc0d3dc,10,5,0,6,.21f);
            }
            m.Finish(world,mat,"薄藍の連峰");
            // White tree and wind-borne islands, seen between the real arches.
            V hub=new V(-34,2,157);
            for(int i=0;i<6;i++)
            {
                float a=i*1.047f;
                m.Stroke(t=>hub+Y*(t*42)+new V(Cos(a+t*5)*(4+4*t)+5*t,0,Sin(a+t*5)*(5+3*t)),4.6f,.85f,i%3==0?0xffdc91:0xfff1cd,22,9);
                m.Stroke(t=>hub+new V(Cos(a)*38*t,4-19*t+4*Sin(t*6),Sin(a)*27*t),5,.04f,0xffedc6,11,9);
            }
            for(int branch=0;branch<23;branch++)
            {
                float a=branch*2.4f, h=R(31,59);
                V start=hub+Y*R(16,24),end=hub+new V(Cos(a)*R(15,45),h,Sin(a)*R(12,38));
                V bend=X*Sin(a)*9+Z*Cos(a)*7-Y*5;
                m.Stroke(t=>V.Lerp(start,end,t)+Sin(t*PI)*bend,2.67f,.47f,branch%5==0?Honey:0xffebbb,12,8);
                for(int b=0;b<8;b++)
                {
                    V sprig=end+new V(R(-9,9),R(-3,4),R(-9,9));
                    m.Rod(end-Y*4,sprig,.67f,0xffedbd,.1f);
                    m.Oval(sprig,new V(R(4,12),R(2,5),R(4,9)),b%4==0?0xdae8a8:b%3==0?0x92d8ab:0x44aa9c,9,5,0,2,.14f);
                }
            }
            for(int island=0;island<16;island++)
            {
                float a=2.4f*island+.7f,h=R(18,37);
                V pos=new V(Cos(a)*76,h,Sin(a)*84+27);
                float r=R(3,10);
                if(pos.z>0&&Abs(pos.x)<24)continue;
                m.Rock(pos,new V(r,r*.83f,r),0x647387,.4f);
                m.Oval(pos+Y*r*.79f,new V(r,.87f,r),0xb7d57c,11,4,0,.5f,.08f);
                for(int k=-2;k<=2;k++)
                {
                    V treePos=pos+Y*r*.83f+X*(k*r*.29f)+Z*R(-2,2);
                    float ht=R(1,5);
                    m.Rod(treePos,treePos+Y*ht,.25f,0x866650);
                    m.Oval(treePos+Y*ht,new V(2.5f,1.6f,2.1f),k==1?0xffba86:0x69a886,9,4,0,.33f,.12f);
                }
                m.Stroke(t=>pos+Y*(r*.8f-t*14)+X*(r*.92f+2*t),.31f,.02f,0xbaf6ed);
            }
            m.Finish(world,mat,"天樹と浮島");
            for(int i=0;i<2;i++)
            {
                bool meadow=i==0;
                int dark=meadow?0x247971:0x2e57a1, soft=meadow?0x98bc69:0x6dceeb;
                // A leaf-eared owl and a little rain carp.
                m.Oval(V.zero,new V(.63f,.57f,.56f),dark,19,14);
                m.Oval(-Z*.27f-Y*.04f,new V(.53f,.5f,.38f),soft,18,10);
                for(int s=-1;s<=1;s+=2)
                {
                    V eye=X*.225f*s+Y*.094f-Z*.552f;
                    m.Oval(eye,new V(.235f,.227f,.125f),Pearl);
                    m.Oval(eye-Z*.099f,new V(.125f,.137f,.061f),Marine);
                    m.Pearl(eye-Z*.155f+Y*.048f-X*.025f,.037f,0xfffbcd);
                    m.Oval(X*s*.344f-Y*.081f-Z*.6f,new V(.081f,.033f,.04f),0xff9477);
                    for(int k=0;k<3;k++)
                        m.Oval(X*s*(.53f+.065f*k)+Y*(.14f-.13f*k)+Z*.075f,new V(.138f,.43f,.14f),k==2?Honey:soft,9,7,s*(meadow?26:-53),.065f*s);
                    if(meadow)
                        m.Oval(X*s*.293f+Y*.51f,new V(.115f,.279f,.16f),0xadd453,10,6,-s*21,.025f*s);
                    else m.Stroke(t=>X*s*(.43f+.56f*t)+Y*(-.1f+t*t*.23f)-Z*(.49f+.135f*Sin(t*PI)),.021f,.002f,Honey);
                    m.Pearl(X*.19f*s-Y*.52f,.11f,0xffac54);
                }
                m.Rock(-Z*.65f-Y*.044f,new V(.094f,.099f,.093f),Honey);
                m.Charm(Y*.404f-Z*.51f,.075f,.096f,Honey);
                if(!meadow)
                {
                    m.Oval(Y*.562f,new V(.18f,.34f,.22f),0xffa467,10,9,-9);
                    m.Ring(Y*.92f,.27f,.032f,Honey,true);
                }
                guardians[i]=m.Finish(world,mat,meadow?"木の葉フクロウ":"雨つぶコイ");
                m.Rock(Y*.12f,new V(.88f,.2f,.64f),0x596576);
                m.Rock(Y*1.04f,new V(.65f,1.15f,.28f),0x546c76,1);
                m.Rock(Y*2.13f,new V(.76f,.14f,.34f),Honey);
                m.Ring(Y*1.65f-Z*.277f,.259f,.022f,Pearl);
                m.Charm(Y*1.65f-Z*.281f,.102f,.17f,Honey);
                for(int line=0;line<4;line++)
                    m.Rod(X*-.34f+Y*(1.19f-line*.196f)-Z*.264f,X*(line==3?.065f:.34f)+Y*(1.19f-line*.196f)-Z*.264f,.019f,Pearl);
                tablets[i]=m.Finish(world,mat,"知の石碑");
                tablets[i].position=Surface(Beta.Stones[i]);tablets[i].rotation=Quaternion.Euler(0,25,0);
            }
            V gate=Surface(Beta.Gate)+Y*1.57f;
            m.Ring(V.zero,1.48f,.122f,0x327e82);
            m.Ring(V.zero,1.36f,.032f,Honey);
            for(int k=0;k<12;k++)
            {
                V p=1.48f*(X*Cos(k*PI/6)+Y*Sin(k*PI/6));
                m.Pearl(p,.119f,k%3==0?Pearl:Honey);
            }
            var fixedGate=m.Finish(world,mat,"転移門");fixedGate.position=gate;
            fixedGate.rotation=Quaternion.Euler(0,-55,0);
            m.Ring(V.zero,1.21f,.046f,0x9dffe1);
            for(int k=0;k<8;k++)m.Charm(X*Cos(k*PI/4)+Y*Sin(k*PI/4),.09f,.15f,0xffec80);
            wheelGate=m.Finish(fixedGate,light,"光の道");
            m.Pearl(V.zero,.19f,Pearl,24);
            for(int side=-1;side<=1;side+=2)
            {
                m.Oval(X*.063f*side+Y*.023f-Z*.18f,new V(.017f,.032f,.018f),Marine);
                for(int k=0;k<3;k++)
                    m.Oval(X*(.211f+.017f*k)*side+Y*(.11f-.057f*k),new V(.04f,.104f,.032f),k==0?Honey:0xfffbe7,12,7,side*-48);
            }
            m.Pearl(-Y*.186f,.046f,Blood);m.Pearl(-Y*.245f,.03f,Honey);
            spirit=m.Finish(world,mat,"珠の精");
            m.Ring(Y*.183f,.27f,.014f,0xffcf69,true);
            m.Charm(Y*.30f,.039f,.061f,Honey);
            halo=m.Finish(spirit,light,"光環");
            for(int k=0;k<2;k++)m.Stroke(t=>new V(.068f*Sin(t*6+k*PI),-.17f-.37f*t,Sin(t*4)*.048f),.029f,.003f,k==0?0x72dbd5:0xffcc69,12,6);
            guideRibbon=m.Finish(spirit,light,"吹流し");
            for(int i=0;i<780;i++)
            {
                V pos=new V(R(-25,25),R(.05f,5),R(-24,88));
                if(pos.z>55)pos.y+=valley.Height(pos.x,pos.z);
                m.Oval(pos,new V(.02f,.051f,.013f)*R(.46f,1.15f),i%2==0?0xffe49a:0xe0fff9,4,2,R(-60,60));
            }
            pollen=m.Finish(world,light,"風に舞う光");
            for(int i=0;i<84;i++)
            {
                V p=new V(R(-.85f,.85f),R(-.84f,.95f),R(-.89f,.89f));
                m.Oval(p,new V(.024f,.078f,.024f),i%3==0?0xffffd3:0x92ffdd,5,2);
            }
            sparks=m.Finish(world,light,"脱皮の光");
            m.Ring(Y*.13f,1.27f,.026f,Honey,true);
            m.Ring(Y*.14f,1.18f,.011f,Pearl,true);
            for(int j=0;j<18;j++)m.Oval(1.22f*(X*Sin(j*PI/9)+Z*Cos(j*PI/9))+Y*.18f,new V(.041f,.11f,.042f),Pearl,5,2);
            laurels=m.Finish(world,light,"星の環");
            glowPosition=Beta.Start+Y*1.28f;
        }
        partial void TickLandscape(float dt)
        {
            var p=actor.position;
            Shader.SetGlobalVector("_Feet",new Vector4(p.x,p.y,p.z,1));
            for(int i=0;i<2;i++)
            {
                Vector3 q=Surface(Beta.Battles[i]);
                guardians[i].position=q+Y*(.92f+.104f*Sin(now*2.7f+i));
                var face=Vector3.ProjectOnPlane(p-q,Y);
                if(face.sqrMagnitude>.01f)guardians[i].rotation=Quaternion.LookRotation(-face)*Quaternion.Euler(0,0,6*Sin(now*2));
            }
            bool magic=(mood==Mood.Molt||mood==Mood.Win) && page!=Page.Status&&page!=Page.Battle;
            wheelGate.gameObject.SetActive(unlocked);
            wheelGate.localRotation=Quaternion.Euler(0,0,now*21);
            var desired=p+Quaternion.Euler(0,yaw,0)*new V(.87f,1.16f+.11f*Sin(now*2),.27f);
            glowPosition=Vector3.Distance(desired,glowPosition)>4?desired:V.Lerp(glowPosition,desired,1-Exp(-7*dt));
            spirit.position=glowPosition;
            spirit.rotation=Quaternion.Euler(0,yaw,7*Sin(now*1.7f));
            spirit.localScale=V.one*(.78f+.05f*Sin(now*3.5f));
            halo.localRotation=Quaternion.Euler(12,now*36,0);
            guideRibbon.localRotation=Quaternion.Euler(0,0,19*Sin(now*4));
            pollen.localPosition=new V(2*Sin(now*.69f),.41f*Cos(now),Sin(now*.52f));
            sparks.gameObject.SetActive(magic||page==Page.Molt);
            laurels.gameObject.SetActive(magic||page==Page.Molt);
            if(sparks.gameObject.activeSelf)
            {
                sparks.position=p+Y*(1.02f+.23f*Cos(now*4));
                sparks.rotation=Quaternion.Euler(0,now*78,0);
                laurels.position=p;laurels.rotation=Quaternion.Euler(0,-now*54,0);
            }
        }
    }
}
