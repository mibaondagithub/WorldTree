using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    internal sealed partial class Terraces
    {
        // Each field carries a different three-dimensional crest. These are also
        // used at the junctions high in the crown, where silhouettes matter most.
        Transform Emblem(Transform parent,int f,int h,Inks ink)
        {
            var m=new Carving();
            const float tau=2*PI;
            V O=V.zero;
            int tint=ink.Lamp;
            V P(float x,float y,float z=0)=>new V(x,y,z);
            V A(float a)=>X*Cos(tau*a)+Y*Sin(tau*a);
            void L(V u,V v)=>m.Rod(u,v,.051f,Brass);
            void B(V u,float r=.15f)=>m.Pearl(u,r,tint,8);
            void R(V u,float r)=>m.Ring(u,r,.037f,Ivory);
            void Poly(int k,int step,float r=1)
            {
                for(int j=0;j<k;j++)
                {
                    V p=r*A((float)j/k+.25f);
                    L(p,r*A((float)(j+step)/k+.25f));B(p,.102f);
                }
            }
            void Arc(V u,float radius,float turn,float part)=>m.Ring(u,radius,.067f,tint,false,part,turn);
            void Stroke(System.Func<float,V> p)=>m.Stroke(p,.052f,.052f,tint,23,5);
            switch(f)
            {
                case 0: Poly(7,2);Poly(7,1,.63f);break;
                case 1:
                    for(int j=0;j<3;j++)
                    {
                        V p=A(j/3f+.25f)*.75f,q=A((j+1)/3f+.25f)*.75f;
                        R(p,.29f);L(p,q);B(V.Lerp(p,q,.64f),.092f);
                    }
                    R(.75f*Y,.195f);break;
                case 2:
                    for(int k=-1;k<=1;k+=2)
                        Stroke(t=>P(t*2.3f-1.15f,.67f*Sin(t*tau*1.57f),.55f*Cos(t*tau*1.57f)*k));
                    break;
                case 3:
                    for(int i=0;i<4;i++){V v=i==3?Y:P(Cos(i*tau/3),-.47f,Sin(i*tau/3));L(O,v);B(v,.26f);}
                    B(O,.39f);break;
                case 4:
                    R(O,1);Stroke(t=>P(.6f*Sin(t*tau),Cos(t*tau)));m.Ring(O,1,.068f,tint,true);break;
                case 5:
                    Stroke(t=>P(.59f*Sin(t*tau*1.87f),2.25f*t-1.12f,.25f*Cos(t*tau*1.87f)));
                    Stroke(t=>P(-.59f*Sin(t*tau*1.87f),2.25f*t-1.12f,-.25f*Cos(t*tau*1.87f)));
                    for(int i=-3;i<=3;i++)L(P(-.47f,i*.28f),P(.47f,i*.28f));break;
                case 6:
                    B(O,.37f);for(int k=-1;k<=1;k+=2)
                        Stroke(t=>P(Cos(t*tau)*1.18f,Sin(t*tau)*.4f,Sin(t*tau)*k*.78f));
                    B(X*1.18f);break;
                case 7:
                    Arc(-Y*.54f,1,0,.5f);L(P(-1.3f,.51f),P(1.3f,.51f));
                    for(int j=-1;j<=1;j+=2)L(P(j,.51f),P(j,-.54f));break;
                case 8:
                    for(int k=-1;k<=1;k+=2)
                    {
                        L(P(-1,k*.5f),P(-.32f,k*.5f));L(P(-.32f,k*.5f),P(.33f,-k*.5f));
                        L(P(.33f,-k*.5f),P(1,-k*.5f));B(P(1,k*.5f));B(P(-1,k*.5f));
                    }break;
                case 9:
                    R(O,.39f);R(O,.84f);
                    for(int i=0;i<11;i++)m.Rod(.79f*A(i/11f),1.06f*A(i/11f),.12f,Brass);
                    break;
                case 10:
                    for(int i=0;i<3;i++)
                    {
                        V d=A(i/3f+.25f)*.74f;B(d,.266f);L(d,O);
                    }
                    R(O,.34f);Arc(O,1.15f,.05f,.72f);break;
                case 11:
                    for(int i=-1;i<=1;i++)for(int k=-1;k<=1;k++)B(P(i*.68f,k*.68f,(i+k)*.17f));
                    for(int i=-1;i<=1;i++){L(P(i*.68f,-.68f),P(i*.68f,.68f));L(P(-.68f,i*.68f),P(.68f,i*.68f));}break;
                case 12:
                    L(-X,P(-.5f,0));L(P(-.5f,0),P(-.21f,.91f));L(P(-.21f,.91f),P(.17f,-.78f));
                    L(P(.17f,-.78f),P(.56f,0));L(P(.56f,0),X);Arc(O,1.13f,.17f,.62f);break;
                case 13:
                    for(int i=-1;i<=1;i++)Stroke(t=>P(2*t-1,.18f*Sin(t*tau)+i*.45f));
                    B(Y);break;
                case 14:
                    Arc(-Y*.25f,.66f,.42f,.66f);L(Y*1.04f,P(-.58f,.08f));L(Y*1.04f,P(.58f,.08f));
                    B(-Y*.33f);break;
                case 15:
                    Poly(6,1);L(-Y*.95f,O);L(O,P(.75f,.48f));L(O,P(-.75f,.48f));B(O,.23f);break;
                case 16:
                    for(int k=0;k<8;k++)
                    {
                        V u=P((k%2-.5f)*1.31f,((k/2)%2-.5f)*1.31f,(k/4-.5f)*1.31f);
                        B(u);if(k%2==0)L(u,u+X*1.31f);if((k/2)%2==0)L(u,u+Y*1.31f);if(k<4)L(u,u+Z*1.31f);
                    }break;
                case 17:Poly(3,1);R(O,.48f);B(O,.19f);break;
                case 18:
                    B(Y*.82f,.23f);L(Y*.46f,-Y*.24f);for(int s=-1;s<=1;s+=2)
                    {L(Y*.42f,X*s*.82f);L(-Y*.24f,P(.52f*s,-.98f));}break;
                case 19:
                    for(int s=-1;s<=1;s+=2){Arc(X*s*.45f+Y*.26f,.45f,0,.5f);L(P(.9f*s,.26f),-Y);}
                    break;
                case 20:
                    for(int i=-1;i<=1;i++){B(P(i*.68f,.39f-Abs(i)*.19f),.213f);Arc(X*i*.67f-Y*.54f,.32f,0,.5f);}
                    break;
                case 21:
                    Poly(5,2,.53f);R(O,.84f);for(int i=0;i<5;i++)B(A(i/5f)*1.04f,.128f);break;
                case 22:Arc(O,.74f,.41f,.68f);L(-Y*.74f,-Y*1.07f);L(-X*.41f-Y*1.07f,X*.41f-Y*1.07f);B(Y*.3f,.32f);break;
                case 23:
                    L(-Y,Y);for(int i=0;i<3;i++)for(int s=-1;s<=1;s+=2)
                        m.Oval(P(.33f*s,i*.46f-.47f),P(.155f,.36f,.13f),tint,8,4,-41*s);break;
                case 24:
                    for(int k=-1;k<=1;k+=2){Arc(P(k*.54f,.72f),.48f,.49f,.49f);L(P(k*.47f,.35f),P(k*.32f,-.78f));}
                    m.Oval(-Y*.63f,P(.54f,.33f,.24f),tint,12,5);break;
                case 25:
                    for(int j=0;j<4;j++)B(A(.045f+j*.134f)*.82f,.205f);m.Oval(-Y*.35f,P(.67f,.56f,.31f),tint,12,5);break;
                case 26:
                    for(int j=0;j<6;j++)m.Oval(A(j/6f)*.6f,P(.39f,.17f,.18f),tint,9,4,60*j);
                    B(O,.3f);R(O,1.17f);break;
                case 27:
                    R(O,.9f);R(O,.62f);B(O,.22f);L(-X*1.11f+Y*.83f,-X*1.11f-Y*.91f);break;
                case 28:
                    Stroke(t=>A(t*2.6f)*t*1.08f+Z*t*.21f);B(O);break;
                case 29:
                    L(P(-1,-.62f),P(1,.74f));L(P(-1,.87f),P(1,-.75f));B(O,.16f);L(P(-1,-1),P(-1,1));L(P(-1,-1),P(1,-1));break;
                case 30:
                    for(int s=-1;s<=1;s+=2){L(Y*.36f,P(s,.71f));L(P(s,.71f),P(s,-.55f));L(P(s,-.55f),-Y*.89f);}
                    L(Y*.36f,-Y*.89f);B(Y*.93f);break;
                case 31:
                    for(int i=0;i<6;i++){var u=A(i/6f);B(u);L(u,A((i+1)/6f));if(i<3)L(u,O);}
                    B(O,.26f);break;
                case 32:
                    L(-Y,Y);L(-X+Y*.64f,X+Y*.64f);
                    for(int s=-1;s<=1;s+=2){var c=X*s*.76f;Arc(c-Y*.17f,.36f,.5f,.5f);L(c+Y*.64f,c+X*.35f-Y*.17f);L(c+Y*.64f,c-X*.35f-Y*.17f);}break;
                case 33:
                    Arc(-Y*.63f,1.13f,0,.5f);for(int j=0;j<=7;j++)B(A(j/14f)*.86f-Y*.63f);B(-Y*.51f,.18f);break;
                case 34:Poly(4,1);L(-Y,Y);L(-X,X);m.Charm(O,.28f,.68f,Brass);B(Y*1.17f);break;
                case 35:
                    B(-X*.61f,.19f);
                    for(int i=1;i<=3;i++)Arc(-X*.61f,i*.44f,-.144f,.288f);break;
                case 36:
                    R(-X*.38f,.64f);R(X*.38f,.64f);B(O);break;
                case 37:
                    for(int i=-1;i<=1;i++)L(P(-1,.34f*i),P(1,.34f*i));
                    for(int i=-1;i<=1;i++)L(P(-.61f*i,.34f),P(-.61f*i,-.34f));B(Y*.93f);break;
                case 38:
                    Arc(-X*.23f+Y*.2f,.77f,.65f,.82f);L(P(-.61f,-.45f),P(-.74f,-.93f));B(-X*.4f+Y*.15f);B(X*.03f+Y*.15f);break;
                case 39:
                    Arc(Y*.44f,.55f,-.25f,.69f);L(-Y*.11f,-Y*.37f);B(-Y*.86f,.159f);break;
                case 40:
                    for(int s=-1;s<=1;s+=2){L(X*s*.51f-Y*.52f,X*s*.51f+Y*(.81f+.19f*s));B(X*s*.51f-Y*.52f-X*.2f,.247f);}
                    L(P(-.51f,.62f),P(.51f,1));break;
                default:
                    Stroke(t=>P(Sin(t*tau),.54f*Sin(t*tau*2),.32f*Cos(t*tau)));B(O);break;
            }
            return m.Finish(parent,lamp,data.fields[f].name);
        }
    }
}
