using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    internal partial class Carving
    {
        public bool Showpiece1(string code)
        {
            switch(code)
            {
                case "1.2": Atelier1Rooms(); return true;
                case "2.2": Atelier1Samples(); return true;
                case "3.2": Atelier1Mail(); return true;
                case "4.1": Atelier1Sluice(); return true;
                case "5.2": Atelier1Shop(); return true;
                case "6.1": Atelier1Floor(); return true;
                default: return false;
            }
        }

        // y is the lip. A dark underside separates the clapper from the flared skirt.
        void Atelier1Bell(float x,float y,float r,int metal,int rim)
        {
            Rod(new V(x,2.25f,-.19f),new V(x,y+r,-.19f),.023f,0x804335);
            Ring(new V(x,y+1.26f*r,-.19f),.055f,.019f,metal);
            Oval(new V(x,y+.68f*r,-.19f),new V(.73f*r,.54f*r,.73f*r),metal,16,7);
            Stroke(t=>new V(x,y+r*.75f*t,-.19f),r,.69f*r,metal,4,16);
            Oval(new V(x,y,-.19f),new V(r,.036f,r),0x693738,16,4);
            Ring(new V(x,y,-.19f),r,.028f,rim,true);
            Pearl(new V(x,y-.063f,-.19f),.076f,rim,10);
            Oval(new V(x-.34f*r,y+.72f*r,-.19f-.65f*r),new V(.023f,.058f,.016f),0xFFE9A6,8,4,-18);
        }

        void Atelier1Rooms()
        {
            const int deep=0x184453, tile=0x248783, trim=0xABE4C9;
            Block(new V(0,2.25f,-.16f),new V(1.24f,.048f,.09f),deep);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*.635f;
                Block(new V(s*1.16f,1.78f,-.13f),new V(.043f,.47f,.066f),tile);
                Block(new V(x,.685f,.14f),new V(.626f,.685f,.43f),s<0?tile:0x307774);
                Block(new V(x,1.36f,.12f),new V(.651f,.055f,.49f),deep);
                Block(new V(x,1.418f,.12f),new V(.646f,.018f,.48f),trim);
                Block(new V(x,.075f,.045f),new V(.63f,.075f,.54f),deep);

                // Extend each lintel in a semicircle above the straight jambs.
                Block(new V(x,.455f,-.309f),new V(.395f,.315f,.03f),deep);
                Oval(new V(x,.77f,-.31f),new V(.395f,.395f,.036f),deep,24,12);
                Ring(new V(x,.77f,-.36f),.414f,.055f,trim,false,.5f);
                for(int j=-1;j<=1;j+=2)
                {
                    Block(new V(x+j*.414f,.46f,-.36f),new V(.054f,.32f,.051f),trim);
                    Block(new V(x+j*.414f,.765f,-.36f),new V(.075f,.043f,.064f),0xFFD273);
                }
                for(int i=-3;i<=3;i++)
                {
                    float h=.305f+.5f*Sqrt(.36f*.36f-i*i*.01f);
                    Block(new V(x+i*.1f,.15f+h,-.351f),new V(.047f,h,.015f),i%2==0?0x296069:0x32727A);
                }
                Pearl(new V(x+.245f,.57f,-.39f),.044f,0xFFCD62,8);
                Atelier1Bell(x,s<0?1.912f:1.61f,s<0?.185f:.27f,0xE39928,0xFFDC6C);
            }
            Oval(new V(-.635f,.105f,-.485f),new V(.239f,.105f,.215f),0x912B38,16,6);
            Rod(new V(-.635f,.15f,-.485f),new V(-.635f,.49f,-.485f),.19f,0xD63636,.077f);
            Ring(new V(-.635f,.44f,-.485f),.117f,.023f,0xFF8252,true);
            Pearl(new V(-.635f,.575f,-.485f),.157f,0xFF4436,14);
        }

        void Atelier1Samples()
        {
            Block(new V(0,.71f,.09f),new V(1.31f,.71f,.145f),0x182D50);
            Block(new V(0,2.25f,-.12f),new V(1.29f,.046f,.116f),0x965331);
            for(int s=-1;s<=1;s+=2)
            {
                Block(new V(s*1.225f,1.805f,-.04f),new V(.054f,.445f,.075f),0x784237);
                Pearl(new V(s*1.225f,2.25f,-.235f),.046f,0xFFD883,8);
                Atelier1Bell(s*.593f,1.633f,.399f,0xAC603D,0xF7AD65);
            }
            for(int row=0;row<2;row++)
            {
                float y=1.05f-row*.677f;
                int hz=row==0?2:8;
                Block(new V(0,y,-.067f),new V(1.244f,.009f,.012f),0x476083);
                // A ribbon keeps the steep parts of the fast trace free of tube folds.
                for(int i=0;i<160;i++)
                {
                    float a=i/160f,b=(i+1)/160f;
                    float x0=2.36f*a-1.18f,x1=2.36f*b-1.18f;
                    float y0=y+.222f*Cos(Tau*hz*a),y1=y+.222f*Cos(Tau*hz*b);
                    float w0=.026f+.004f*hz*Abs(Sin(Tau*hz*a));
                    float w1=.026f+.004f*hz*Abs(Sin(Tau*hz*b));
                    Face(new V(x0,y0-w0,-.104f),new V(x0,y0+w0,-.104f),
                        new V(x1,y1+w1,-.104f),new V(x1,y1-w1,-.104f),row==0?0x49E9ED:0xC397FF);
                }
                // Ten samples on [0,1). Both rows have identical offsets from their axes.
                for(int i=0;i<10;i++)
                {
                    float x=-1.18f+.236f*i,h=y+.222f*Cos(Tau*hz*i/10f);
                    Rod(new V(x,h,-.053f),new V(x,h,-.152f),.032f,0x976234);
                    Pearl(new V(x,h,-.152f),.07f,0xFFAC24,10);
                    Pearl(new V(x-.014f,h+.019f,-.214f),.023f,0xFFF6BA,6);
                }
            }
        }

        void Atelier1Mail()
        {
            const int pine=0x285849, sage=0x599568;
            Block(new V(0,.96f,.275f),new V(1.29f,.54f,.062f),0x183D38);
            for(int s=-1;s<=1;s+=2)
            {
                Block(new V(s*1.14f,.215f,.03f),new V(.091f,.215f,.197f),pine);
                Block(new V(s*1.14f,.086f,.03f),new V(.125f,.039f,.21f),sage);
            }
            // Curved carrying handle and brass sockets.
            Ring(new V(0,1.51f,.02f),.506f,.067f,pine,false,.5f);
            for(int s=-1;s<=1;s+=2)
                Block(new V(s*.506f,1.577f,.02f),new V(.107f,.079f,.107f),0xE9AE52);
            for(int i=0;i<=5;i++)
                Block(new V(-1.25f+.5f*i,.96f,0),new V(.033f,.515f,.256f),sage);
            for(int i=0;i<=2;i++)
            {
                float y=.46f+.5f*i;
                Block(new V(0,y,0),new V(1.322f,.033f,.28f),pine);
                Block(new V(0,y+.017f,-.285f),new V(1.317f,.015f,.009f),0x92C378);
            }
            for(int i=0;i<8;i++)
            {
                float x=(i%5-2)*.5f,y=i<5?1.149f:.649f;
                Block(new V(x,y,-.195f),new V(.197f,.156f,.047f),0xF5D59C);
                // Raised paper folds taper to the seal.
                for(int s=-1;s<=1;s+=2)
                    Rod(new V(x+s*.19f,y-.15f,-.246f),new V(x,y+.031f,-.249f),.009f,0xC18964);
                Face(new V(x-.195f,y+.154f,-.248f),new V(x+.195f,y+.154f,-.248f),
                    new V(x+.006f,y-.05f,-.28f),new V(x-.006f,y-.05f,-.28f),0xFFF6D9);
                for(int s=-1;s<=1;s+=2)
                    Rod(new V(x+s*.193f,y+.149f,-.254f),new V(x,y-.05f,-.285f),.011f,0x9B5135);
                Block(new V(x,y-.054f,-.286f),new V(.029f,.032f,.01f),0xC84436);
            }
        }

        void Atelier1Sluice()
        {
            const int cedar=0x88452E, foam=0xBAF6EE;
            Block(new V(0,1.772f,.31f),new V(.415f,.228f,.145f),cedar);
            for(int i=0;i<3;i++)
                Block(new V(0,1.739f+.091f*i,.144f),new V(.4f,.042f,.044f),0xDB924A);
            Block(new V(0,2.008f,.252f),new V(.581f,.049f,.229f),0x6B4031);
            Rod(new V(0,1.927f,.215f),new V(0,2.235f,.215f),.044f,0x424E58);
            Ring(new V(0,2.185f,.165f),.132f,.026f,0xC54929);
            for(int s=-1;s<=1;s+=2)
            {
                Block(new V(s*.431f,1.778f,.24f),new V(.062f,.331f,.17f),cedar);
                Pearl(new V(s*.431f,2.005f,.012f),.042f,0xFFCC65,8);
            }
            // A stepped bank behind three descending, outward-curving spillways.
            for(int i=0;i<5;i++)
            {
                float h=.794f-.104f*i;
                Block(new V(0,h,.424f),new V(.421f+i*.178f,h,.22f),i%2==0?0x56825B:0x73995D);
            }
            for(int s=-1;s<=1;s++)
            {
                for(int j=-1;j<=1;j++)
                {
                    float offset=.133f*j;
                    Stroke(t=>new V(s*(.247f+.641f*t*t)+offset,1.621f-.954f*t,.155f-.372f*t),
                        j==0?.128f:.038f,j==0?.133f:.049f,j==0?0x298DD3:0xD8B06A,16,10);
                }
                Stroke(t=>new V(s*(.247f+.641f*t*t)-.037f,1.621f-.954f*t,.024f-.372f*t),
                    .027f,.012f,foam,16,6);
            }

            Block(new V(-.89f,.39f,-.09f),new V(.39f,.39f,.295f),0x92713D);
            Block(new V(-.89f,.39f,-.39f),new V(.349f,.349f,.021f),0x87C94F);
            for(int i=-1;i<=1;i++)
            for(int j=-1;j<=1;j++)
            {
                float x=-.89f+.21f*i,y=.348f+.205f*j;
                for(int k=-1;k<=1;k++)
                    Leaf(new V(x,y,-.417f),new V(x+.069f*k,y+.135f-.037f*k*k,-.449f),
                        new V(0,.024f,0),new V(.019f,0,0),new V(0,0,.009f),0x19704C,0xF4EE77,4);
            }
            Rock(new V(0,.117f,-.074f),new V(.49f,.117f,.414f),0x758653);
            for(int i=-1;i<=1;i++)
            {
                float x=.276f*i,h=.96f-.199f*i*i;
                Rod(new V(x,.144f,-.292f),new V(x,h,-.292f),.036f,cedar);
                for(int j=0;j<3;j++)
                {
                    float y=.305f+j*(h-.305f)/3;
                    Rod(new V(x,y,-.292f),new V(x,y+.36f,-.292f),.184f-.03f*j,
                        j==0?0x125846:j==1?0x208361:0x51A465,.006f);
                }
            }
            Rock(new V(.861f,.369f,.024f),new V(.483f,.369f,.315f),0x819B62);
            Stroke(t=>new V(.87f+.143f*Sin(Tau*t),.733f-.578f*t,-.305f-.147f*t),
                .13f,.155f,0x278ECA,24,12);
            Stroke(t=>new V(.87f+.143f*Sin(Tau*t),.733f-.578f*t,-.441f-.166f*t),
                .023f,.012f,foam,24,6);
            for(int i=0;i<5;i++)
                Rock(new V(.601f+i*.148f,.069f,-.32f),new V(.082f,.069f,.105f),i%2==0?0x788379:0xA5A690);
        }

        void Atelier1Shop()
        {
            const int wood=0x7F422D, gold=0xFFD277;
            for(int s=-1;s<=1;s+=2)
            {
                Block(new V(s*1.221f,1.04f,.156f),new V(.061f,1.04f,.078f),wood);
                Block(new V(s*1.221f,.078f,.125f),new V(.105f,.078f,.283f),0x533535);
            }
            Block(new V(0,1.588f,.11f),new V(1.23f,.429f,.139f),0xDA923D);
            for(int i=-3;i<=3;i++)
                Block(new V(i*.36f,1.591f,-.05f),new V(.019f,.338f,.023f),wood);
            for(int i=-1;i<=1;i++)
                Block(new V(0,1.591f+i*.32f,-.05f),new V(1.112f,.019f,.025f),wood);
            for(int i=-5;i<=5;i++)
            {
                float x=i*.239f;
                int dye=i%2==0?0xBC4631:0xFFDF9D;
                Block(new V(x,2.104f,.013f),new V(.1195f,.098f,.293f),dye);
                Oval(new V(x,2.046f,-.279f),new V(.119f,.106f,.056f),dye,12,6);
            }
            for(int i=-1;i<=1;i++)
            {
                float x=i*.746f;
                int dye=i<0?0xDD4035:i==0?0x7EE0B9:0x347FD1;
                int shadow=i<0?0xAE2D31:i==0?0x45BBA1:0x275FA9;
                Ring(new V(x,1.111f,-.139f),.113f,.023f,wood);
                Rod(new V(x,1.207f,0),new V(x,1.207f,-.14f),.029f,wood);
                Pearl(new V(x,1.207f,-.14f),.045f,gold,8);
                // Two cloth panels share a ridge and split into pointed tails.
                Face(new V(x-.294f,.128f,-.112f),new V(x-.294f,1.013f,-.112f),
                    new V(x,1.013f,-.19f),new V(x,.391f,-.19f),shadow);
                Face(new V(x,.391f,-.19f),new V(x,1.013f,-.19f),
                    new V(x+.294f,1.013f,-.112f),new V(x+.294f,.128f,-.112f),dye);
                Block(new V(x,1.012f,-.162f),new V(.311f,.033f,.051f),gold);
            }
            // Storefront, crescent and two boot prints.
            Block(new V(-.746f,.646f,-.211f),new V(.148f,.114f,.02f),0xFFEDAC);
            Block(new V(-.746f,.611f,-.235f),new V(.046f,.079f,.012f),wood);
            for(int j=-2;j<=2;j++)
                Block(new V(-.746f+j*.071f,.769f,-.243f),new V(.035f,.043f,.024f),j%2==0?gold:wood);
            Oval(new V(0,.669f,-.214f),new V(.169f,.169f,.019f),0x225064,16,8);
            Oval(new V(.057f,.717f,-.239f),new V(.132f,.132f,.017f),0x7EE0B9,16,8);
            for(int s=-1;s<=1;s+=2)
            {
                Oval(new V(.746f+s*.083f,.69f+s*.054f,-.212f),new V(.058f,.097f,.026f),0xFFF0BE,10,6,-12*s);
                Pearl(new V(.746f+s*.068f,.547f+s*.054f,-.215f),.04f,0xFFF0BE,8);
            }
        }

        void Atelier1Floor()
        {
            const int clay=0x674033, bronze=0xBA7C42, light=0xF6BF6C;
            Block(new V(0,.594f,.09f),new V(1.245f,.594f,.389f),0x462D30);
            for(int i=0;i<3;i++)
            {
                float y=1.278f+.211f*i;
                Block(new V(0,y,.068f),new V(1.299f,.106f,.462f),i==1?0xA85D39:0xC88449);
                Block(new V(0,y-.091f,-.402f),new V(1.292f,.016f,.016f),clay);
                for(int j=0;j<3;j++)
                    Stroke(t=>new V(-1.202f+1.492f*t,y+.046f*(j-1)+.013f*Sin(11*t+i+j),-.399f),
                        .012f,.004f,j==1?0xF1B36A:0x915135,14,5);
                Pearl(new V(-1.212f,y,-.398f),.034f,0x564142,7);
            }
            for(int i=0;i<18;i++)
            {
                float x=-1.144f+.13f*i;
                Rock(new V(x,.092f+.025f*Sin(i),-.319f),new V(.098f,.063f,.072f),i%2==0?clay:0x976149);
                Rock(new V(x,1.088f,-.319f),new V(.104f,.066f,.081f),i%3==0?0x876042:clay);
            }
            V disc=new V(-.525f,.589f,-.303f);
            Oval(disc,new V(.463f,.463f,.121f),bronze,28,14);
            Ring(new V(-.525f,.589f,-.358f),.408f,.034f,light);
            Ring(new V(-.525f,.589f,-.409f),.256f,.027f,0x447966);
            Ring(new V(-.525f,.589f,-.425f),.201f,.013f,light);
            Pearl(new V(-.525f,.589f,-.427f),.118f,0x71896B,14);
            for(int i=0;i<14;i++)
                Pearl(new V(-.525f+.33f*Cos(Tau*i/14),.589f+.33f*Sin(Tau*i/14),-.391f),
                    .033f,i%3==0?0x588A76:light,8);

            // Ivory print, broad lower margin, and a sepia view of the finished boards.
            Block(new V(.723f,1.387f,-.452f),new V(.488f,.699f,.049f),0xFFFAE8);
            Block(new V(.723f,1.431f,-.509f),new V(.413f,.574f,.011f),0xDDB77F);
            Oval(new V(.91f,1.802f,-.529f),new V(.104f,.104f,.01f),0xFFEAAD,14,8);
            for(int s=-1;s<=1;s+=2)
                Block(new V(.723f+s*.311f,1.619f,-.531f),new V(.034f,.368f,.011f),clay);
            Block(new V(.723f,1.926f,-.55f),new V(.4f,.041f,.011f),clay);
            for(int i=0;i<5;i++)
                Block(new V(.723f,.912f+.112f*i,-.556f),new V(.411f,.049f,.012f),i%2==0?0x835336:0xA66C3D);
            Block(new V(.723f,2.047f,-.477f),new V(.112f,.078f,.064f),0x526064);
            Rod(new V(.723f,2.054f,-.461f),new V(.723f,1.744f,-.326f),.038f,0x526064);
        }
    }
}
