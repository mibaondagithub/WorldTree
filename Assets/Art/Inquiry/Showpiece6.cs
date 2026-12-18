using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    internal partial class Carving
    {
        public bool Showpiece6(string code)
        {
            switch(code)
            {
                case "1.6": Atelier6Islands(); return true;
                case "2.6": Atelier6Tray(); return true;
                case "3.1": Atelier6Puppet(); return true;
                case "4.4": Atelier6Beans(); return true;
                case "5.6": Atelier6Ballots(); return true;
                case "6.4": Atelier6Lantern(); return true;
                default: return false;
            }
        }

        void Atelier6Islands()
        {
            Oval(new V(0,.81f,.29f),new V(1.34f,.81f,.37f),0x357CA8,32,14);
            for(int side=-1;side<=1;side+=2)
            {
                float x=.63f*side;
                Oval(new V(x,.85f,.08f),new V(.60f,.69f,.29f),0x85D7D5,24,12);
                Oval(new V(x,.85f,-.04f),new V(.56f,.65f,.25f),0xF4D693,24,12);
                Oval(new V(x,.86f,-.12f),new V(.52f,.60f,.23f),0x80BB63,24,12);
                for(int i=0;i<3;i++)
                {
                    float u=x+(i-1)*.29f, y=i==1?1.88f:1.34f;
                    float foot=i==1?1.17f:.69f;
                    Oval(new V(u,foot,-.29f),new V(.075f,.039f,.04f),0x396D56,10,4);
                    Rod(new V(u,foot,-.31f),new V(u,y,-.39f),.023f,0x473B43);
                    Atelier6Pin(u,y,i==2&&side<0?3:i);
                }
                for(int i=0;i<3;i++)
                    Oval(new V(x*.51f+.15f*(i-1),.18f+.034f*(i%2),.047f),
                        new V(.092f,.013f,.026f),0xBCEDE7,10,4);
            }
        }

        // Shared songbird and gull. The west has a crested bird, the east a long-necked wader.
        void Atelier6Pin(float x,float y,int species)
        {
            const int ink=0x191A28;
            Oval(new V(x,y,-.39f),new V(.257f,.257f,.076f),0x23516A,20,8);
            Oval(new V(x,y,-.43f),new V(.23f,.23f,.068f),0xFFFFF9,20,8);
            if(species==1)
            {
                for(int s=-1;s<=1;s+=2)
                    Stroke(t=>new V(x+s*.195f*t,y-.04f+.113f*Sin(2.65f*t),-.508f),
                        .039f,.003f,ink,10,6);
                Oval(new V(x,y-.035f,-.508f),new V(.036f,.061f,.016f),ink,8,6);
                return;
            }
            float h=species==2?.123f:.05f;
            Oval(new V(x-.023f,y-.028f,-.504f),new V(.112f,.067f,.022f),ink,12,6,16);
            Rod(new V(x-.064f,y-.04f,-.501f),new V(x-.179f,y+(species==3?.092f:-.088f),-.491f),.039f,ink,.012f);
            Rod(new V(x+.048f,y-.02f,-.505f),new V(x+.071f,y+h,-.505f),.036f,ink,.024f);
            Pearl(new V(x+.071f,y+h,-.506f),species==2?.034f:.055f,ink,10);
            Rod(new V(x+.105f,y+h,-.503f),new V(x+.179f,y+h-.017f,-.5f),.023f,ink,.002f);
            if(species==3)
                for(int i=0;i<3;i++)
                    Rod(new V(x+.068f,y+.08f,-.505f),new V(x-.042f+i*.051f,y+.16f,-.5f),.023f,ink,.005f);
            if(species==2)
                for(int i=0;i<2;i++)
                    Rod(new V(x-.05f+i*.052f,y-.067f,-.5f),new V(x-.062f+i*.052f,y-.174f,-.5f),.01f,ink);
        }

        void Atelier6Tray()
        {
            const int gold=0xF6BF4B;
            Block(new V(-.19f,.92f,.14f),new V(.92f,.92f,.14f),0xB97630);
            for(int i=0;i<4;i++)
            {
                float x=i%2==0?-.62f:.24f,y=i<2?1.35f:.49f;
                Block(new V(x,y,-.01f),new V(.41f,.41f,.02f),0xFFDE89);
                int count=i==0?3:i==1?4:i==2?2:1;
                for(int j=0;j<count;j++)
                {
                    float u=x+(count==1||count==3&&j==2?0:j%2==0?-.18f:.18f);
                    float v=y+(count<=2?0:j<2?.18f:-.18f);
                    Pearl(new V(u,v,-.18f),.155f,0x2363B2,16);
                    Oval(new V(u-.045f,v+.056f,-.32f),new V(.041f,.026f,.015f),0xC6F8FF,10,5,32);
                }
            }
            for(int i=-1;i<=1;i++)
            {
                Block(new V(-.19f,.92f+i*.86f,-.1f),new V(.92f,.06f,.12f),gold);
                Block(new V(-.19f+i*.86f,.92f,-.1f),new V(.06f,.86f,.11f),gold);
            }
            Block(new V(-.19f,2.045f,.035f),new V(.92f,.164f,.119f),0x664087);
            Block(new V(.935f,.92f,.035f),new V(.164f,.92f,.119f),0x664087);
            for(int i=0;i<2;i++)
            {
                float x=-.62f+i*.86f,y=.49f+i*.86f;
                Block(new V(x,1.86f,.05f),new V(.095f,.04f,.066f),gold);
                Block(new V(.75f,y,.05f),new V(.04f,.095f,.066f),gold);
                int sum=i==0?3:7;
                for(int j=0;j<5;j++)
                    Pearl(new V(x+.136f*(j-2),2.045f,-.09f),.052f,0xF6E1FF,8);
                for(int j=0;j<sum;j++)
                    Pearl(new V(.935f,y+.105f*(j-(sum-1)*.5f),-.09f),.042f,0xF6E1FF,8);
            }
        }

        void Atelier6Puppet()
        {
            const int wood=0xD99050, maple=0xFFCC89, brass=0xFFC64A, ink=0x503036;
            for(int s=-1;s<=1;s+=2)
            {
                float x=-.42f+s*.132f;
                Oval(new V(x,.087f,.21f),new V(.126f,.087f,.21f),ink,12,8);
                Rod(new V(x,.11f,.22f),new V(x,.84f,.22f),.084f,wood,.119f);
                Pearl(new V(x,.454f,.22f),.105f,maple);
                Pearl(new V(x,.454f,.12f),.04f,ink,8);
            }
            Oval(new V(-.42f,1.115f,.22f),new V(.283f,.455f,.19f),wood);
            Rod(new V(-.42f,1.48f,.22f),new V(-.42f,1.76f,.22f),.107f,maple);
            Oval(new V(-.42f,1.665f,.22f),new V(.242f,.067f,.204f),0x338B85);
            Oval(new V(-.42f,1.94f,.22f),new V(.307f,.321f,.275f),maple,20,14);
            Oval(new V(-.45f,2.156f,.247f),new V(.316f,.158f,.286f),ink,16,8,10);
            for(int s=-1;s<=1;s+=2)
            {
                Oval(new V(-.385f+s*.105f,1.96f,-.032f),new V(.025f,.045f,.029f),ink,10,6);
                Oval(new V(-.393f+s*.166f,1.88f,.001f),new V(.049f,.026f,.024f),0xE47B58,10,6);
                Pearl(new V(-.42f+s*.254f,1.463f,.206f),.123f,maple);
            }
            Rod(new V(-.68f,1.46f,.21f),new V(-1.09f,1.14f,.21f),.102f,wood,.081f);
            Pearl(new V(-1.09f,1.14f,.21f),.103f,maple);
            Rod(new V(-1.09f,1.14f,.21f),new V(-1.2f,.81f,.21f),.076f,wood);
            Oval(new V(-1.2f,.79f,.21f),new V(.091f,.132f,.09f),maple);
            Rod(new V(-.16f,1.46f,.2f),new V(.12f,1.12f,-.12f),.108f,wood,.088f);
            Rod(new V(.12f,1.12f,-.12f),new V(.89f,1.12f,-.12f),.105f,wood,.078f);
            Oval(new V(.93f,1.12f,-.12f),new V(.156f,.106f,.098f),maple);
            Block(new V(.065f,1.12f,-.243f),new V(1.16f,.071f,.058f),0xDC3830);
            for(int i=-3;i<=3;i++)
                Block(new V(.12f+.3f*i,1.15f,-.306f),new V(.012f,.04f,.01f),maple);
            Oval(new V(.12f,1.12f,-.314f),new V(.199f,.199f,.097f),0xA76127,24,10);
            Ring(new V(.12f,1.12f,-.396f),.149f,.034f,brass);
            Pearl(new V(.12f,1.12f,-.412f),.08f,brass);
            // Balanced distances 3:2 and loads 2:3.
            for(int s=-1;s<=1;s+=2)
            {
                float x=s<0?-.78f:.72f, h=s<0?.16f:.24f;
                Ring(new V(x,1.09f,-.335f),.068f,.017f,brass);
                Rod(new V(x,1.032f,-.335f),new V(x,.719f,-.335f),.017f,ink);
                Block(new V(x,.72f-h,-.335f),new V(.158f,h,.128f),0x255598);
                Block(new V(x,.71f-h,-.467f),new V(.127f,h-.036f,.009f),0x428AC7);
                Block(new V(x,.705f,-.335f),new V(.16f,.023f,.132f),brass);
            }
        }

        void Atelier6Beans()
        {
            Block(new V(0,.86f,.145f),new V(1.3f,.86f,.084f),0xC69963);
            Block(new V(0,.882f,.048f),new V(1.286f,.838f,.021f),0xFFF0CB);
            for(int s=-1;s<=1;s+=2)
            {
                Block(new V(s*.91f,1.67f,.016f),new V(.096f,.091f,.043f),0x458477);
                Pearl(new V(s*.91f,1.639f,-.028f),.036f,0xF7BC50,10);
            }
            // One tick spans .12. The contours reach their full width at the equator.
            for(int i=0;i<3;i++)
            {
                float x=i==0?-.9f:i==1?-.12f:.72f,r=.06f*(4+i);
                for(int s=-1;s<=1;s+=2)
                    Block(new V(x+s*r,.68f,.018f),new V(.008f,.18f,.012f),0xA27D5B);
                for(int j=0;j<=12;j++)
                {
                    float a=PI*(j/12f-.5f);
                    for(int k=0;k<32;k++)
                    {
                        float t=k*Tau/32,u=Cos(t)*Cos(a),v=-Sin(t)*Cos(a);
                        float dent=Max(0,v)*Pow(1-u*u,9)*.53f;
                        V normal=new V(u,v,Sin(a)*2);
                        Add(new V(x+r*u,.86f+r*(.84f*v-dent+.09f*u),.019f+.116f*Sin(a)),
                            normal,UnityEngine.Color.Lerp(Col(0x672D26),Col(0xC87846),.48f+.36f*v-.16f*u));
                    }
                }
                Connect(32,12);
                Stroke(t=>new V(x+r*(t-.5f)*.65f,.86f+r*(.16f+.5f*(t-.45f)*(t-.45f)),-.094f),
                    .012f,.026f,0xFFCC84);
                Oval(new V(x-.51f*r,.86f-.21f*r,-.08f),new V(.17f*r,.055f*r,.012f),0xE89D63,10,5,-27);
            }
            Block(new V(0,.335f,-.014f),new V(1.23f,.183f,.052f),0xCA8232);
            Block(new V(0,.35f,-.068f),new V(1.216f,.165f,.021f),0xFFDB50);
            for(int i=-10;i<=9;i++)
            {
                float h=i%5==0?.108f:.062f;
                Block(new V(.06f+i*.12f,.505f-h,-.094f),new V(.012f,h,.008f),0x271F2A);
            }
        }

        void Atelier6Ballots()
        {
            for(int i=0;i<3;i++)
            {
                float x=(i-1)*.9f;
                int paint=i==0?0xCB393D:i==1?0x2561B5:0xECAF24;
                int lid=i==0?0xFA6554:i==1?0x549EEC:0xFFDC55;
                // Tilt the entire cube toward the viewer to expose the slit.
                V Corner(float u,float v,float w)=>new V(x+u,.56f+.8f*v+.6f*w,.8f*w-.6f*v);
                void Panel(float l,float r,float b,float t,float z,int tone)
                {
                    Face(Corner(l,b,z),Corner(l,t,z),Corner(r,t,z),Corner(r,b,z),tone);
                }
                void Cover(float l,float r,float near,float far,float y,int tone)
                {
                    Face(Corner(l,y,near),Corner(l,y,far),Corner(r,y,far),Corner(r,y,near),tone);
                }
                Panel(-.4f,.4f,-.4f,.4f,-.4f,paint);
                Panel(.4f,-.4f,-.4f,.4f,.4f,paint);
                Cover(.4f,-.4f,-.4f,.4f,-.4f,paint);
                for(int s=-1;s<=1;s+=2)
                {
                    float a=s*.4f;
                    Face(Corner(a,-.4f,-a),Corner(a,.4f,-a),Corner(a,.4f,a),Corner(a,-.4f,a),paint);
                }
                Cover(-.4f,.4f,-.4f,-.065f,.4f,lid);
                Cover(-.4f,.4f,.065f,.4f,.4f,lid);
                Cover(-.4f,-.3f,-.065f,.065f,.4f,lid);
                Cover(.3f,.4f,-.065f,.065f,.4f,lid);
                Cover(-.33f,.33f,-.09f,.09f,.389f,0x241F38);
                Panel(-.4f,.4f,.314f,.4f,-.403f,lid);
                Panel(-.35f,.35f,-.33f,-.291f,-.404f,lid);
                int votes=i==0?5:i==1?4:2;
                for(int j=0;j<votes;j++)
                    Pearl(Corner((j-(votes-1)*.5f)*.128f,.015f,-.409f),.044f,0xFFFFE6,10);
                float lean=(i-1)*.09f;
                V left=Corner(-.164f,.39f,.022f),right=Corner(.164f,.39f,.022f);
                V fold=new V(x+lean,1.462f,-.028f),crease=Corner(0,.39f,.012f);
                Face(left,new V(x+lean-.164f,1.434f,0),fold,crease,0xFFFFFE);
                Face(crease,fold,new V(x+lean+.164f,1.49f,0),right,0xE2E8EF);
            }
        }

        void Atelier6Lantern()
        {
            const int lacquer=0x532F39, gold=0xE8AA4A;
            for(int s=-1;s<=1;s+=2)
            {
                float y=s<0?.112f:1.968f;
                Block(new V(0,y,.082f),new V(.361f,.112f,.266f),lacquer);
                Block(new V(0,y,.082f),new V(.369f,.021f,.27f),gold);
            }
            Ring(new V(0,1.934f,.08f),.36f,.032f,lacquer,false,.5f);
            Oval(new V(0,1.04f,.082f),new V(.983f,.946f,.644f),0xFFF2CC,40,28);
            for(int i=-6;i<=6;i++)
            {
                float y=i*.129f,r=Sqrt(1-y*y/(.946f*.946f));
                Stroke(t=>new V(.983f*r*Cos(Tau*t),1.04f+y,.082f+.644f*r*Sin(Tau*t)),
                    .014f,.014f,0xCD9560,44,6);
            }
            // A single flush seam, without outlines or a cast shadow between the papers.
            for(int i=0;i<2;i++)
            {
                float y=i==0?1.095f:.578f;
                Block(new V(0,y+.205f,-.526f),new V(.521f,.205f,.077f),0xF4DDA8);
                Face(new V(-.525f,y,-.605f),new V(-.525f,y+.41f,-.605f),
                    new V(0,y+.41f,-.605f),new V(0,y,-.605f),0xE86261);
                Face(new V(0,y,-.605f),new V(0,y+.41f,-.605f),
                    new V(.525f,y+.41f,-.605f),new V(.525f,y,-.605f),i==0?0x4286DF:0x98D4FF);
            }
        }
    }
}
