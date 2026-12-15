using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    internal sealed partial class Terraces
    {
        // Distant islands follow the ring horizontally. The tree is always on the
        // high side of the path and remains a compass even when all UI is hidden.
        System.Collections.Generic.IEnumerable<int> BuildHorizon()
        {
            orbit=Parent(root,"雲海");
            var dice=new System.Random(622);
            float R(float a,float b)=>Lerp(a,b,(float)dice.NextDouble());
            var m=new Carving();
            var g=new Carving();
            V heart=new V(-57,23,277);
            for(int i=0;i<13;i++)
            {
                yield return 0;
                float a=2*PI*i/13;
                m.Stroke(s=>heart+Y*109*(s-.34f)+new V(17*Cos(a+s*4),0,14*Sin(a+s*4))+X*22*s*s,
                    15,4,i%2==0?0xc396a1:0xa07789,18,8);
                V tip=heart+Y*R(42,74)+X*15+new V(Cos(a)*R(49,100),0,Sin(a)*55);
                m.Stroke(s=>V.Lerp(heart+Y*25,tip,s)-Y*17*Sin(s*PI),8,2,0xb18e88,12,8);
                g.Stroke(s=>V.Lerp(heart+Y*25-Z*6,tip,s)-Y*17*Sin(s*PI),.26f,.11f,Brass,14,4);
                m.Oval(tip,new V(29,13,22),i%3==0?0x7fc3ba:i%3==1?0x68a3a6:0x9cd5b3,15,9,0,6,.17f);
                for(int k=0;k<23;k++)
                {
                    float b=k*2.4f;
                    V tuft=tip+new V(Cos(b)*R(12,31),R(-8,12),Sin(b)*R(12,27));
                    m.Oval(tuft,new V(13,7,11),k%5==0?0xf8b681:k%2==0?0x94dbaf:0x5abdbe,9,4,0,0,.2f);
                    g.Pearl(tuft-Y*7,R(.35f,1.05f),Brass,5);
                }
                g.Stroke(s=>tip-Y*57*s+X*3*Sin(s*4),.54f,.13f,0xf4edc3,8,4);
            }
            // Keep the nearest tendrils well beyond all 42 summits. Reuse one
            // compact silhouette as a physical compass with painted vistas behind.
            foreach(var t in new[]{m.Finish(orbit,paint,"世界樹の遠景"),g.Finish(orbit,lamp,"世界樹の脈")})
            {
                t.localScale=V.one*.46f;t.localPosition=heart*(1-.46f);
            }
            for(int j=0;j<97;j++)
            {
                if(j%9==0)yield return 0;
                V at=new V(R(-190,190),R(-22,-11),R(-110,278));
                m.Oval(at,new V(R(16,37),R(4,9),R(12,35)),j%2==0?0xfff2ec:0xcad9ec,10,5,0,1,.17f);
            }
            for(int i=0;i<22;i++)
            {
                if(i%6==0)yield return 0;
                float a=i*PI*.61f;
                float r=R(88,159);
                V p=new V(Cos(a)*r,R(-1,55),Sin(a)*r+75);
                if(Abs(p.x)<104&&p.z> -18&&p.z<180)continue;
                m.Rock(p,new V(13,9,11),0x567290);
                m.Oval(p+Y*7,new V(11,2,8),0x87b797,11,5);
                m.Rod(p+Y*7,p+Y*24,.62f,0x805069,.26f);
                m.Oval(p+Y*23,new V(7,4,8),i%2==0?0xff9d98:0x6abfa3,9,4);
                g.Rod(p+Y*8-X*9,p-Y*27-X*9,1.22f,0x88dddd,.19f);
                g.Pearl(p+Y*29,.56f,Brass,6);
            }
            yield return 0;
            m.Finish(orbit,paint,"天蓋");
            g.Finish(orbit,lamp,"星の滝");
            for(int j=0;j<3;j++)m.Ring(V.zero,28+j*11,.147f,j%2==0?Brass:Ivory,true);
            for(int i=0;i<46;i++)
            {
                float a=2*PI*i/46;
                m.Pearl(new V(Cos(a)*39,0,Sin(a)*39),i%3==0?.74f:.32f,Ivory,6);
            }
            leafCrown=m.Finish(orbit,lamp,"天の目");
            leafCrown.localScale=V.one*.46f;leafCrown.localPosition=heart+Y*30;
            for(int i=0;i<83;i++)m.Pearl(new V(R(-11,11),R(-2,6),R(-8,18)),R(.012f,.038f),i%2==0?Brass:Ivory,4);
            dust=m.Finish(root,lamp,"星屑");
        }

        System.Collections.Generic.IEnumerator<int> Build(int f,Strip row)
        {
            var field=data.fields[f];int family=field.group;
            var ink=Dyes[family];
            var dice=new System.Random(671+f*193);
            float R(float a,float b)=>Lerp(a,b,(float)dice.NextDouble());
            var m=new Carving();var flowers=new Carving();var shine=new Carving();
            V Land(float x,float z)=>new V(x,Height(f,x,z),z);
            foreach(int step in m.Mountain(f,ink))yield return step;
            yield return 0;
            for(int j=0;j<8;j++)
            {
                float level=j*Pace;
                V p=Y*(j*Rise)+Z*level;
                m.Rock(p-Y*13.6f,new V(16,8.66f,15.5f),ink.Stone);
                for(int s=-1;s<=1;s+=2)
                {
                    for(int k=0;k<3;k++)
                    {
                        float x=s*R(12.5f,15.3f),z=level-7+k*6;
                        m.Rock(Land(x,z)-Y*4.28f,new V(3,R(3,5.2f),R(2,4)),ink.Stone);
                    }
                    if((j+s+f)%3==0)
                    {
                        V w=p+X*(16*s)+Z*5;
                        m.Rod(w+Y*1,w-Y*18,1.07f,0x7acede,.39f);
                        shine.Rod(w+Y*.4f+X*s,w-Y*13+X*(1.5f*s),.16f,0xd8f9ed,.07f);
                    }
                    // Every deck is half-owned by each neighbor. The join is level
                    // at both ends of the entire loop, including the 6.5/1.1 seam.
                    for(int deck=0;deck<10;deck++)
                    {
                        V pt=p+X*((14.875f+.75f*deck)*s);
                        m.Block(pt-Y*.063f,new V(.375f,.084f,1.98f),deck%3==0?0xb78458:0xac7555);
                        if(deck%3!=0)continue;
                        for(int side=-1;side<=1;side+=2)
                        {
                            var head=pt+Z*side*1.89f;
                            m.Rod(head-Y*.64f,head+Y*1.1f,.10f,ink.Wood);
                            shine.Pearl(head+Y*1.16f,.138f,ink.Lamp,5);
                            if(deck>0)m.Stroke(q=>head+Y*(.83f-.2f*Sin(q*PI))-X*(s*2.25f*q),.033f,.033f,Brass,5,4);
                        }
                    }
                    yield return 0;
                    // Two local landmarks and a line of trees tied to this field's identity.
                    V tree=Land(s*R(7.94f,10.82f),level+R(6.2f,8.7f));
                    V house=Land(-s*10.3f,level-7.43f);
                    if(j<7||s==-1)Bower(m,flowers,tree,ink,family,j,s,R(3.7f,6.6f)+j*.2f);
                    if(s==1||j==0||j==7)House(m,shine,house,ink,family,j,f);
                    else Bower(m,flowers,house,ink,family,j,-s,R(5.4f,8.5f));
                    yield return 0;
                    V flag=Land(5.85f*s,level-3.8f);
                    m.Rod(flag-Y*.51f,flag+Y*2.3f,.055f,ink.Wood);
                    m.Rod(flag+Y*2.27f-X*.04f,flag+Y*2.27f+X*.8f*s,.05f,Brass);
                    m.Face(flag+Y*2.25f,flag+Y*2.24f+X*s*.76f,flag+Y*.86f+X*s*.77f+Z*.18f,flag+Y*1.02f+Z*.11f,ink.Leaf);
                    shine.Charm(flag+X*s*.39f+Y*1.62f-Z*.031f,.17f,.34f,Brass);
                }
                // Short stepping stones appear intermittently in the winding path.
                for(int i=0;i<7;i++)
                {
                    float z=level-5.6f+1.88f*i;
                    float left=R(-1,1);
                    m.Oval(Land(left,z),new V(R(.29f,.57f),.046f,R(.18f,.37f)),i%3==0?0xffeabe:ink.Sand,7,3);
                }
                for(int i=0;i<306;i++)
                {
                    if(i%68==0)yield return 0;
                    float z=level+R(-9.42f,11.35f),x=R(1.82f,15.52f)*(i%2==0?1:-1);
                    if(Abs(z-level)<1.96f||Abs(x)>Edge(f,z)-.48f)continue;
                    V a=Land(x,z)-Y*.078f;
                    float d=R(.13f,.62f);
                    int tip=i%16==0?ink.Bloom:i%7==0?Ivory:ink.Wash;
                    for(int k=0;k<4;k++)flowers.Shoot(a+X*R(-.16f,.16f)+Z*R(-.19f,.19f),d*R(.59f,1.27f),i*1.14f+k*1.85f,ink.Grass,tip);
                    if(i%31==0)flowers.Oval(a+Y*d,new V(.139f,.111f,.122f),ink.Bloom,5,3);
                }
                yield return 0;
                Place(row,m,shine,p,f,j,ink);
                yield return 0;
                Garden(m,flowers,shine,p,f,j,ink);
                if(j==3||j==7)
                {
                    m.Finish(row.root,paint,"浮島");
                    yield return 0;
                    flowers.Finish(row.root,petal,"野の光");
                    yield return 0;
                    shine.Finish(row.root,lamp,"道の星");
                }
            }
            yield break;
        }

        static void Bower(Carving m,Carving leaves,V at,Inks ink,int family,int h,int side,float height)
        {
            V crown=at+Y*height+X*side;
            m.Stroke(t=>V.Lerp(at-Y,crown,t)+Z*Sin(PI*t)*.6f,.5f,.139f,ink.Wood,6,7);
            for(int i=0;i<5;i++)
            {
                float a=i*2.42f+side+h;
                var pos=crown+new V(Cos(a)*2.22f,(i-2)*.74f,Sin(a)*1.86f);
                m.Rod(at+Y*height*.52f,pos,.21f,ink.Wood,.08f);
                int tone=i==4||((h+i)%4==0)?ink.Bloom:i%2==1?ink.Leaf:ink.Wash;
                leaves.Oval(pos,new V(2.18f,1.24f,1.87f),tone,9,5,side*13,0,.126f);
                for(int k=0;k<6;k++)
                {
                    var angle=k*PI/3f+i*.674f;
                    var tuft=pos+X*(Cos(angle)*1.78f)+Z*(Sin(angle)*1.55f)+Y*(.31f*Cos(angle*3));
                    var c=k%2==0?tone:k==3?ink.Bloom:ink.Wash;
                    leaves.Oval(tuft,new V(.87f,.63f,.79f),c,7,3,0,0,.16f);
                    if((family==5||family==2||family==0)&&k%2==0)
                    {
                        for(int wisp=0;wisp<3;wisp++)
                        {
                            V w=tuft+X*(wisp-1)*.28f;
                            float len=.9f+.28f*wisp+i*.134f;
                            leaves.Frond(w,w-Y*len+X*.08f,X*.105f,Z*.18f,tone,ink.Bloom,1);
                        }
                    }
                }
            }
        }
    }
}
