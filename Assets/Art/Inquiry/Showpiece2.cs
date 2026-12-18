using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    internal partial class Carving
    {
        public bool Showpiece2(string code)
        {
            switch(code)
            {
                case "1.1": Atelier2Mosaic(); return true;
                case "2.8": Atelier2Pail(); return true;
                case "3.4": Atelier2Seal(); return true;
                case "5.1": Atelier2Bell(); return true;
                case "5.8": Atelier2Film(); return true;
                default: return false;
            }
        }

        void Atelier2Mosaic()
        {
            Block(new V(0,1.12f,.08f),new V(1.12f,1.12f,.14f),0x864632);
            Block(new V(0,1.12f,-.07f),new V(1.09f,1.09f,.035f),0xF4C572);
            for(int i=0;i<4;i++)
            {
                float x=i%2==0?-.52f:.52f;
                float y=i<2?.60f:1.64f;
                Block(new V(x,y,-.11f),new V(.512f,.512f,.035f),i%3==0?0xD99545:0xE4A653);
                // The centre is bare ochre grout. Only five polished stones per bloom.
                for(int k=0;k<5;k++)
                {
                    float a=Tau*k/5+.13f*(i-1);
                    float u=x+.275f*Sin(a);
                    float v=y+.275f*Cos(a);
                    int glaze=k==1||k==4?0xFFFEF1:k==0?0x265BCA:0x2451AE;
                    Oval(new V(u,v,-.155f),new V(.158f,.165f,.116f),glaze,14,8,-a*57.296f,0,.027f);
                    Oval(new V(u-.046f,v+.063f,-.254f),new V(.046f,.018f,.011f),
                        glaze==0xFFFEF1?0xFFFFFF:0x8DDCFB,8,4,32);
                }
            }
        }

        void Atelier2Pail()
        {
            const int rim=0x128B90;
            // Open above the waterline. Only the glass edges carry opaque paint.
            Ring(new V(0,1.43f,0),.86f,.034f,0x417C76,false,.5f);
            Stroke(t=>new V(.86f*Cos(1.25f+.64f*t),1.43f+.86f*Sin(1.25f+.64f*t),0),
                .056f,.056f,0xC78240,12,8);
            for(int s=-1;s<=1;s+=2)
            {
                Rod(new V(.69f*s,.07f,0),new V(.69f*s,1.74f,0),.03f,0x91DBDA);
                Rod(new V(.69f*s,1.43f,0),new V(.86f*s,1.43f,0),.047f,rim);
                Pearl(new V(.84f*s,1.43f,0),.075f,0xEAA955,10);
            }
            Stroke(t=>new V(0,.06f+1.26f*t,0),.684f,.684f,0xB1E6F2,5,40);
            Oval(new V(0,1.32f,0),new V(.684f,.026f,.684f),0xDAFFFF,32,4);
            Ring(new V(0,.055f,0),.69f,.055f,rim,true);
            Ring(new V(0,1.32f,0),.684f,.017f,0x58BACC,true);
            Ring(new V(0,1.74f,0),.69f,.058f,rim,true);
            Ring(new V(0,1.785f,0),.69f,.015f,0x96FFF1,true);
            for(int i=1;i<=11;i++)
            {
                float w=i%3==0?.124f:.073f;
                Block(new V(-.37f,.06f+.14f*i,-.594f),new V(w,.018f,.018f),0x164264,32);
            }
            for(int i=0;i<6;i++)
            {
                float x=i%2==0?-.122f+.041f*i:.443f-.037f*i;
                float z=-Sqrt(.684f*.684f-x*x);
                Pearl(new V(x,.21f+.176f*i,z),.055f,0x934322,12);
            }
            Rod(new V(.55f,.32f,-.42f),new V(.55f,1.19f,-.42f),.019f,0xF6FFFF);
        }

        void Atelier2Seal()
        {
            Block(new V(0,1.04f,.08f),new V(.606f,1.04f,.16f),0xA65729);
            Block(new V(0,1.04f,-.09f),new V(.571f,1.04f,.05f),0xEEA03C);
            Ring(new V(0,2.16f,0),.127f,.046f,0xBC672D);
            for(int s=-1;s<=1;s+=2)
            {
                float y=1.04f+s*.49f;
                Block(new V(0,y,-.15f),new V(.476f,.476f,.03f),0x80401F);
                Block(new V(0,y,-.183f),new V(.41f,.41f,.012f),0x303958);
                for(int j=-1;j<=1;j+=2)
                {
                    Block(new V(.448f*j,y,-.205f),new V(.026f,.474f,.065f),0xFFD77D);
                    Block(new V(0,y+.448f*j,-.205f),new V(.422f,.026f,.065f),0xFFC45B);
                    Pearl(new V(.521f*j,y,-.15f),.037f,0xFFDE90,8);
                }
            }
            // Taper from the silver spine to both horns.
            for(int s=-1;s<=1;s+=2)
                Stroke(t=>new V(.269f*Cos(PI+2.33f*t),1.53f+s*.29f*Sin(2.33f*t),-.271f),
                    .104f,.005f,s==1?0xF4FFFF:0xC1D6EA,20,12);
            Charm(new V(0,.55f,-.242f),.33f,.355f,0x68E9D1);
            V top=new V(0,.84f,-.226f);
            V right=new V(.263f,.55f,-.226f);
            V bottom=new V(0,.26f,-.226f);
            V left=new V(-.263f,.55f,-.226f);
            V heart=new V(0,.55f,-.4f);
            V ne=(top+right)*.5f;
            V se=(bottom+right)*.5f;
            V sw=(bottom+left)*.5f;
            V nw=(top+left)*.5f;
            Face(top,ne,heart,nw,0x68EADB);
            Face(right,se,heart,ne,0x16B0AC);
            Face(bottom,sw,heart,se,0x078580);
            Face(left,nw,heart,sw,0xA1FADE);
        }

        // Clockwise from the upper left as seen from negative Z.
        void Atelier2Cut(float x,float y,float z,float upper,float lower,float h,int ink)
        {
            Face(new V(x-upper,y+h,z),new V(x+upper,y+h,z),
                new V(x+lower,y-h,z),new V(x-lower,y-h,z),ink);
        }

        void Atelier2Bell()
        {
            Block(new V(0,.444f,.05f),new V(1.246f,.444f,.127f),0x9D542C);
            Block(new V(0,.444f,-.083f),new V(1.208f,.408f,.03f),0xE0AA5F);
            Block(new V(0,.444f,-.119f),new V(1.164f,.364f,.022f),0x183358);
            Block(new V(0,.444f,-.145f),new V(1.12f,.01f,.009f),0x527189);
            // The second record, with eight hits and three false alarms.
            for(int row=0;row<2;row++)
            for(int i=0;i<10;i++)
            {
                float x=(i-4.5f)*.227f;
                float y=row==0?.62f:.26f;
                if(i<(row==0?8:3))
                    Oval(new V(x,y,-.153f),new V(.09f,.09f,.038f),0xFF7869,12,6);
                else
                    Atelier2Cut(x,y,-.17f,.003f,.098f,.094f,0x93FFCD);
            }

            Block(new V(0,1.505f,.49f),new V(.072f,.67f,.076f),0x763E30);
            Block(new V(0,2.18f,.24f),new V(.106f,.06f,.35f),0xB46F40);
            Ring(new V(0,2.098f,0),.144f,.043f,0xAB6227);
            Oval(new V(0,1.695f,0),new V(.399f,.361f,.399f),0xF7B746,32,10);
            Stroke(t=>new V(0,1.2f+.18f*t,0),.64f,.455f,0xEDA233,3,32);
            Stroke(t=>new V(0,1.38f+.32f*t,0),.455f,.395f,0xE6932C,3,32);
            Oval(new V(0,1.2f,0),new V(.64f,.06f,.64f),0x814027,32,6);
            Ring(new V(0,1.2f,0),.636f,.052f,0xFFCF63,true);
            Ring(new V(0,1.405f,0),.45f,.022f,0xFFDD7C,true);
            Ring(new V(0,1.7f,0),.401f,.021f,0xFFDA71,true);
            Pearl(new V(0,1.1f,0),.127f,0xC8772B,16);
            Oval(new V(-.21f,1.827f,-.302f),new V(.04f,.09f,.023f),0xFFF2A1,10,5,-34);
        }

        void Atelier2Film()
        {
            const int black=0x191A2B;
            for(int row=0;row<2;row++)
            {
                float y=.56f+1.12f*row;
                Block(new V(0,y,.06f),new V(1.2965f,.395f,.092f),black);
                // Open square perforations between the bridges on each edge.
                for(int s=-1;s<=1;s+=2)
                {
                    Block(new V(0,y+s*.531f,.06f),new V(1.2965f,.029f,.092f),black);
                    for(int k=-7;k<=7;k++)
                        Block(new V(.18f*k,y+s*.4485f,.06f),new V(.0365f,.0535f,.092f),black);
                }
                Block(new V(-.624f,y,-.04f),new V(.57f,.357f,.02f),0x75B7B4);
                Block(new V(.624f,y,-.04f),new V(.57f,.357f,.02f),row==0?0xFFCB86:0x9DDCE6);
                Block(new V(.624f,y-.256f,-.066f),new V(.57f,.101f,.012f),0x368EAB);

                // Reuse precisely the same portrait in both cuts.
                Oval(new V(-.759f,y+.043f,-.092f),new V(.277f,.299f,.085f),0x49314A,18,10);
                Block(new V(-.693f,y-.219f,-.118f),new V(.122f,.116f,.044f),0xE9946D);
                Oval(new V(-.609f,y+.015f,-.146f),new V(.201f,.252f,.074f),0xFFC597,18,10);
                Face(new V(-.452f,y+.108f,-.197f),new V(-.331f,y-.053f,-.197f),
                    new V(-.45f,y-.065f,-.197f),new V(-.48f,y,-.197f),0xFFC597);
                Oval(new V(-.776f,y+.195f,-.191f),new V(.241f,.118f,.052f),0x54314A,16,7,17);
                Oval(new V(-.792f,y+.06f,-.189f),new V(.08f,.203f,.052f),0x54314A,12,7,-23);
                Pearl(new V(-.716f,y-.03f,-.21f),.061f,0xF3A780,10);
                Pearl(new V(-.49f,y+.052f,-.21f),.027f,black,10);
                Rod(new V(-.486f,y-.126f,-.205f),new V(-.425f,y-.117f,-.205f),.01f,0xAA4B47);
                Atelier2Cut(-.742f,y-.295f,-.219f,.162f,.35f,.06f,0xA14359);

                if(row==1)
                {
                    Rock(new V(.625f,y-.228f,-.12f),new V(.4f,.114f,.16f),0x444567);
                    Atelier2Cut(.625f,y+.002f,-.204f,.092f,.156f,.18f,0xE63D36);
                    Atelier2Cut(.625f,y+.018f,-.212f,.108f,.124f,.046f,0xFFF3D9);
                    Block(new V(.625f,y+.195f,-.16f),new V(.09f,.061f,.064f),0xFFF991);
                    Block(new V(.625f,y+.139f,-.181f),new V(.155f,.019f,.058f),black);
                    Atelier2Cut(.625f,y+.289f,-.23f,.008f,.151f,.06f,0xC93834);
                }
                else
                {
                    Atelier2Cut(.63f,y-.19f,-.161f,.398f,.257f,.084f,0x184CA8);
                    Rod(new V(.58f,y-.13f,-.15f),new V(.58f,y+.315f,-.15f),.015f,black);
                    Face(new V(.61f,y+.307f,-.169f),new V(.955f,y-.058f,-.169f),
                        new V(.609f,y-.083f,-.169f),new V(.593f,y+.1f,-.2f),0xFFF8D7);
                    Face(new V(.544f,y+.203f,-.17f),new V(.55f,y-.079f,-.17f),
                        new V(.306f,y-.063f,-.17f),new V(.43f,y+.11f,-.21f),0xFF7552);
                }
                for(int k=0;k<3;k++)
                    Oval(new V(.262f+.348f*k,y-.304f+.013f*k,-.257f),
                        new V(.13f,.012f,.009f),0xA0ECE4,10,4);
            }
        }
    }
}
