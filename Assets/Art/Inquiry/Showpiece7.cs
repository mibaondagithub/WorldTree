using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    internal partial class Carving
    {
        public bool Showpiece7(string code)
        {
            switch(code)
            {
                case "1.7": Atelier7Sky(); return true;
                case "2.7": Atelier7Creek(); return true;
                case "3.3": Atelier7Visits(); return true;
                case "4.5": Atelier7Harvest(); return true;
                case "5.7": Atelier7Ferry(); return true;
                case "6.5": Atelier7Tales(); return true;
                default: return false;
            }
        }

        void Atelier7Sky()
        {
            // Indigo backing behind an open brass bezel. The ridge crosses the lower rim.
            V hub=new V(0,1.33f,.18f);
            Oval(hub,new V(.94f,.94f,.13f),0x393A79,40,20);
            Ring(hub,.94f,.053f,0xD29250);
            Ring(hub-Z*.065f,.89f,.016f,0xFFE59A);
            for(int i=0;i<24;i++)
            {
                float a=Tau*i/24;
                V u=new V(Cos(a),Sin(a),0);
                Rod(hub+u*.88f-Z*.09f,hub+u*.81f-Z*.09f,.012f,0xA1CEE7);
            }
            Ring(hub-Z*.12f,.77f,.014f,0x9DDCE5,false,.18f,.24f);
            // AB is the horizontal reference for the fixed ridge. One chart
            // unit is .21 scene units. The arms are exactly 3 and 4 units.
            V a0=new V(-.315f,1.19f,-.02f);
            V[] stars={a0,a0+new V(.63f,0,0),a0+new V(0,.84f,0)};
            Rod(a0-X*.34f,a0+X*.984f,.012f,0x9DDCE5);
            for(int i=0;i<3;i++)
            {
                V s=stars[i];
                Rod(s,stars[(i+1)%3],.023f,0xFFDA72);
                Pearl(s,.113f,0xFFBA30);
                Pearl(s+new V(-.023f,.027f,-.073f),.053f,0xFFFAC2,9);
            }
            float[] heights={.18f,.87f,.52f,1.08f,.61f,.86f,.48f,1.16f,.27f};
            for(int i=0;i<8;i++)
            {
                float x=-1.28f+.32f*i;
                V a=new V(x,heights[i],-.19f);
                V b=new V(x+.32f,heights[i+1],-.19f);
                V foot=new V(x,0,-.47f);
                Face(foot,a,b,foot+X*.32f,i%2==0?0x62AE78:0x246959);
                Face(a,a+Z*.37f,b+Z*.37f,b,0xA5CF83);
                Rod(a,b,.026f,0xDBE997);
                Rock(foot+new V(.16f,.13f,-.055f),new V(.21f,.13f,.16f),0x37786A);
            }
        }

        void Atelier7Creek()
        {
            // Tilt the terrain up toward the lens. Each ledge has a tread and a recessed riser.
            Oval(new V(0,1,.36f),new V(1.33f,1,.32f),0x659959,32,16);
            for(int i=0;i<32;i++)
            {
                float a=i/32f;
                float b=(i+1)/32f;
                V u=new V(-.49f+.29f*Sin(9*a),.03f+1.94f*a,-.49f+.55f*a);
                V v=new V(-.49f+.29f*Sin(9*b),.03f+1.94f*b,-.49f+.55f*b);
                V left=new V(-.85f-.38f*Sin(PI*a),u.y,u.z+.09f);
                V right=new V(.65f+.61f*Sin(PI*a),u.y,u.z+.09f);
                V leftNext=new V(-.85f-.38f*Sin(PI*b),v.y,v.z+.09f);
                V rightNext=new V(.65f+.61f*Sin(PI*b),v.y,v.z+.09f);
                Face(left,leftNext,v-X*.19f,u-X*.19f,0x94BE63);
                Face(u+X*.19f,v+X*.19f,rightNext,right,0x72A956);
                Face(left+Z*.45f,leftNext+Z*.45f,leftNext,left,0x567F4B);
                Face(right,rightNext,rightNext+Z*.45f,right+Z*.45f,0x426F45);
                Face(u-X*.19f,v-X*.19f,v+X*.19f,u+X*.19f,0x318AC6);
                Rod(u-X*.18f,v-X*.18f,.026f,0x94E6E3);
                Rod(u+X*.18f,v+X*.18f,.024f,0x226589);
                if(i%4==1)
                    Rod(u-X*.065f-Z*.014f,v+Y*.04f-Z*.014f,.016f,0xDEFFFF);
            }
            // A shallow spillway joins the upstream bend to the top step.
            Rod(new V(-.21f,1.65f,-.08f),new V(.59f,1.65f,-.53f),.063f,0x418CB3);
            Rod(new V(.58f,1.65f,-.53f),new V(.58f,1.49f,-.56f),.061f,0x68CDD1);
            V basin=new V(.58f,1,-.49f);
            Block(basin+Z*.18f,new V(.48f,.48f,.08f),0x98603D);
            for(int i=0;i<3;i++)
            {
                float r=.52f-.087f*i;
                V at=basin+Z*(i*.035f);
                for(int side=-1;side<=1;side+=2)
                {
                    Block(at+Y*(side*(r-.045f)),new V(r,.045f,.079f),0xE9AB50);
                    Block(at+X*(side*(r-.045f)),new V(.045f,r-.09f,.079f),0xCE8540);
                    Rod(at+Y*(side*r)-X*r-Z*.081f,at+Y*(side*r)+X*r-Z*.081f,.011f,0xFFE299);
                }
            }
            Block(basin+Z*.04f,new V(.26f,.26f,.025f),0x59C9CA);
            for(int side=-1;side<=1;side+=2)
            {
                Rod(basin+Y*(side*.08f)-X*.14f,basin+Y*(side*.08f)+X*.12f,.019f,0xC4F5DB);
                for(int j=0;j<4;j++)
                {
                    V bank=new V(side*(.88f+.09f*j),.66f+.21f*j,-.17f);
                    Rock(bank,new V(.14f,.16f,.14f),0x94BC63);
                }
            }
        }

        void Atelier7Visits()
        {
            for(int side=-1;side<=1;side+=2)
            {
                float x=.94f*side;
                Block(new V(x,1.09f,.09f),new V(.085f,1.09f,.14f),0x71402C);
                Block(new V(x,1.24f,-.11f),new V(.079f,.98f,.093f),0x216495);
                Block(new V(0,1.24f+side*.95f,-.12f),new V(1.07f,.074f,.1f),0x347FB9);
                for(int j=-1;j<=1;j+=2)
                    Pearl(new V(x,1.24f+j*.95f,-.22f),.043f,0xFFCD72,8);
            }
            Block(new V(0,1.24f,.06f),new V(.91f,.91f,.11f),0x875134);
            for(int i=0;i<10;i++)
            {
                float y=2.025f-.174f*i;
                Block(new V(0,y,-.08f),new V(.87f,.082f,.043f),i%2==0?0xF4CC91:0xE9B879);
                Rod(new V(-.78f,y-.054f,-.13f),new V(.79f,y-.05f,-.13f),.006f,0xCE9059);
                // One blue resident token per row. Four residents each visited twice.
                Pearl(new V(-.67f,y+.032f,-.14f),.039f,0x27547C,8);
                Oval(new V(-.67f,y-.041f,-.14f),new V(.075f,.031f,.03f),0x27547C,10,4);
                if(i<4)
                {
                    for(int j=0;j<2;j++)
                    {
                        V mark=new V(-.25f+.38f*j,y,-.144f);
                        Oval(mark,new V(.081f,.081f,.021f),0xD82721,16,8);
                        Ring(mark-Z*.022f,.054f,.008f,0xFF9F69);
                    }
                }
            }
            // Lacquer stamp resting on its ink pad.
            Block(new V(.65f,.054f,-.43f),new V(.24f,.054f,.19f),0x6B3C32);
            Block(new V(.65f,.113f,-.43f),new V(.21f,.015f,.16f),0xBF3027);
            Rod(new V(.65f,.12f,-.43f),new V(.65f,.39f,-.43f),.14f,0x734030,.06f);
            Pearl(new V(.65f,.41f,-.43f),.117f,0xBD6D3A);
        }

        void Atelier7Harvest()
        {
            Block(new V(0,.045f,0),new V(1.31f,.045f,.63f),0xDBB579);
            for(int i=0;i<2;i++)
            {
                float z=-.4f+.76f*i;
                V axle=new V(-.48f,.54f,z);
                Ring(axle,.4f,.05f,0x573534);
                Ring(axle,.355f,.029f,0xD98F43);
                for(int j=0;j<10;j++)
                {
                    float a=Tau*j/10;
                    Rod(axle,axle+new V(.36f*Cos(a),.36f*Sin(a),0),.029f,0xA05B2D);
                }
                Pearl(axle,.103f,0xAD5931);
                Pearl(axle-Z*.082f,.054f,0xFFCC6F,9);
                Rod(new V(.08f,.76f,z),new V(.69f,1.02f,z),.049f,0x87452B);
            }
            Block(new V(-.48f,.72f,0),new V(.75f,.089f,.34f),0x6D3427);
            for(int j=0;j<2;j++)
            {
                Block(new V(-.48f,.866f+.13f*j,0),new V(.76f,.06f,.34f),0xB86936);
                Block(new V(-1.12f+1.28f*j,.91f,-.35f),new V(.047f,.22f,.029f),0x793C2C);
            }
            for(int row=0;row<4;row++)
            {
                for(int j=0;j<4-row;j++)
                {
                    V fruit=new V(-1.02f+.36f*j+.18f*row,1.19f+.306f*row,-.04f);
                    Pearl(fruit,.188f,(row+j)%2==0?0xFF8A22:0xFFAB28,16);
                    Oval(fruit+new V(-.063f,.088f,-.142f),new V(.043f,.026f,.023f),0xFFE38C,9,4,28);
                    Leaf(fruit+Y*.15f,fruit+new V(.158f,.193f,-.08f),Y*.018f,Y*.038f,Z*.019f,0x256246,0x9DC34A,6);
                }
            }
            for(int i=0;i<2;i++)
                Block(new V(.54f+.62f*i,.28f,-.04f),new V(.071f,.19f,.38f),0x73432D);
            Block(new V(.85f,.48f,-.04f),new V(.446f,.079f,.46f),0x9A5028);
            for(int j=0;j<5;j++)
                Block(new V(.49f+.18f*j,.589f,-.04f),new V(.086f,.038f,.47f),0xE19D51);
        }

        void Atelier7Ferry()
        {
            Oval(new V(-.52f,.72f,.2f),new V(.8f,.72f,.34f),0x72AC69,24,12);
            Oval(new V(.61f,.31f,.06f),new V(.71f,.31f,.45f),0x67C6CE,24,12);
            V fork=new V(-.61f,.57f,-.31f);
            Rod(new V(-.61f,.105f,-.49f),fork,.105f,0xEAA443);
            Rod(fork,new V(-1.08f,1.09f,-.18f),.105f,0xEAA443);
            Rod(fork,new V(-.03f,1.03f,-.18f),.105f,0xEAA443);
            Pearl(new V(-1.08f,1.09f,-.18f),.104f,0xEAA443);
            Pearl(new V(-.61f,.105f,-.49f),.105f,0xEAA443,12);
            Pearl(fork,.109f,0xEAA443);
            for(int i=0;i<3;i++)
            {
                float x=.02f+.42f*i;
                Block(new V(x,.58f,.07f),new V(.053f,.48f,.11f),0x774532);
                Block(new V(x,.98f,-.01f),new V(.205f,.076f,.22f),0xB97842);
                Pearl(new V(x,.98f,-.23f),.034f,0xFFD587,8);
            }
            V clock=new V(.29f,1.79f,-.09f);
            Block(new V(.29f,1.35f,.04f),new V(.065f,.34f,.07f),0x633B36);
            Oval(clock,new V(.48f,.48f,.11f),0xFFFEF6,32,16);
            Ring(clock,.48f,.05f,0x784036);
            Ring(clock-Z*.05f,.436f,.016f,0xF6B245);
            for(int i=0;i<12;i++)
            {
                V u=new V(Cos(i*Tau/12),Sin(i*Tau/12),0);
                Rod(clock+u*.34f-Z*.09f,clock+u*.398f-Z*.09f,.018f,0x283E5B);
            }
            Rod(clock-Z*.13f,clock+new V(-.18f,.12f,-.13f),.033f,0x283E5B);
            Rod(clock-Z*.13f,clock+new V(.18f,.26f,-.13f),.025f,0x283E5B);
            Pearl(clock-Z*.14f,.05f,0xD34024,9);
            for(int i=0;i<20;i++)
            {
                float a=i*.1f-1;
                float b=a+.1f;
                V u=new V(.67f+.61f*a,.53f+.29f*a*a,-.56f);
                V v=new V(.67f+.61f*b,.53f+.29f*b*b,-.56f);
                V keel=new V(.67f+.61f*a,.19f+.61f*a*a,-.42f);
                V next=new V(.67f+.61f*b,.19f+.61f*b*b,-.42f);
                Face(keel,u,v,next,0x2158A5);
                Face(u,u+Z*.29f,v+Z*.29f,v,0x173763);
                Rod(u,v,.028f,0xFFDB83);
                Rod(keel,next,.019f,0x58ABE7);
            }
        }

        void Atelier7Tales()
        {
            // Two parallel picture scrolls. Three matching scenes and a distinct final scene.
            for(int row=0;row<2;row++)
            {
                float y=.55f+1.1f*row;
                int silk=row==0?0x286FA5:0xBD4032;
                Block(new V(0,y,.11f),new V(1.08f,.46f,.047f),0xFFE9B7);
                for(int side=-1;side<=1;side+=2)
                {
                    float x=side*1.1f;
                    Block(new V(0,y+side*.383f,.051f),new V(1.08f,.022f,.015f),silk);
                    Rod(new V(x,y-.49f,0),new V(x,y+.49f,0),.148f,silk);
                    Rod(new V(x,y-.44f,0),new V(x,y+.44f,0),.154f,0xE8BE7B);
                    Rod(new V(x,y-.403f,0),new V(x,y+.403f,0),.161f,0xFFF1C9);
                    for(int end=-1;end<=1;end+=2)
                    {
                        V cap=new V(x,y+end*.49f,0);
                        Oval(cap,new V(.17f,.06f,.17f),silk,16,6);
                    }
                    for(int i=0;i<8;i++)
                    {
                        float a=i*PI/16;
                        float b=(i+1)*PI/16;
                        V u=new V(side*(.84f+.237f*Sin(a)),y,.06f-.19f*(1-Cos(a)));
                        V v=new V(side*(.84f+.237f*Sin(b)),y,.06f-.19f*(1-Cos(b)));
                        V h=Y*(side*.36f);
                        Face(u-h,u+h,v+h,v-h,0xFFE9B7);
                    }
                }
                int[] dyes={0x317C73,0xE08129,0x674983,row==0?0x2474BE:0xD43226};
                for(int i=0;i<4;i++)
                {
                    V center=new V(-.675f+.45f*i,y,-.026f);
                    V w=X*.19f;
                    V h=Y*.283f;
                    Face(center-w,center+h,center+w,center-h,dyes[i]);
                    Charm(center-Z*.02f,.19f,.283f,0x713B35);
                    Charm(center-Z*.036f,.099f,.16f,0xFFF2B1);
                }
            }
        }
    }
}
