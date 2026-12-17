using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    internal partial class Carving
    {
        public bool Showpiece0(string code)
        {
            switch(code)
            {
                case "1.3": CarveMillStream(); return true;
                case "2.1": CarveCartSpan(); return true;
                default: return false;
            }
        }

        void CarveMillStream()
        {
            const int bark=0x673B32, cedar=0xAD6038, honey=0xE4A45D, brass=0xFFD378;
            V hub=new V(0,1.23f,0);

            // A plank in the wheel's radial frame. Stain the long edges separately.
            void Plank(V center,V radial,V tangent,float depth,int stain)
            {
                V z=Z*depth;
                void Side(V a,V b,V d,int ink)
                    =>Face(center+a-b-d,center+a+b-d,center+a+b+d,center+a-b+d,ink);
                Side(radial,tangent,z,honey);
                Side(-radial,z,tangent,bark);
                Side(tangent,z,radial,cedar);
                Side(-tangent,radial,z,bark);
                Side(z,radial,tangent,stain);
                Side(-z,tangent,radial,stain);
            }

            // The rear bearing sits behind the bottom spoke.
            Block(new V(0,.62f,.44f),new V(.105f,.62f,.09f),bark);
            Rod(hub+Z*.54f,hub-Z*.36f,.12f,bark);
            Ring(hub+Z*.19f,.835f,.068f,bark);
            Ring(hub-Z*.19f,.835f,.078f,cedar);
            Ring(hub-Z*.255f,.84f,.018f,honey);
            for(int i=0;i<12;i++)
            {
                float angle=Tau*i/12;
                V ray=X*Cos(angle)+Y*Sin(angle);
                V across=Y*Cos(angle)-X*Sin(angle);
                Plank(hub+ray*.965f,ray*.117f,across*.077f,.238f,i%2==0?0xB96C3D:0x99502F);
                Plank(hub+ray*1.065f,ray*.014f,across*.08f,.243f,honey);
                if(i<6)
                    Plank(hub,ray*.85f,across*.047f,.124f+.004f*i,i%2==0?0xC87F49:cedar);
                Pearl(hub+ray*.836f-Z*.27f,.033f,brass,7);
            }
            Oval(hub-Z*.235f,new V(.215f,.215f,.096f),bark,16,8);
            Ring(hub-Z*.314f,.142f,.032f,honey);
            Oval(hub-Z*.355f,new V(.097f,.097f,.047f),brass,12,6);

            // Overlapping washes of water, with a broken wake on the downstream side.
            Oval(new V(0,.115f,0),new V(1.33f,.115f,.73f),0x42648D,24,8);
            Oval(new V(0,.175f,0),new V(1.29f,.094f,.68f),0x429DAA,24,8);
            for(int i=0;i<5;i++)
            {
                float z=-.53f+.19f*i;
                Stroke(t=>new V(2*t-1,.248f-.15f*z*z-.035f*Pow(2*t-1,2),z+.039f*Sin(12*t+i)),
                    .021f,.009f,i%2==0?0x95E4D8:0x64C4C9,16,5);
            }
            for(int i=0;i<13;i++)
            {
                float x=-.48f+.102f*i;
                Oval(new V(x,.253f+.028f*Sin(2*i),-.32f+.049f*Cos(i)),
                    new V(.128f,.065f,.083f),i%3==0?0xAFE6E2:0xFFF9DF,8,4);
                if(i>7) Pearl(new V(x,.36f+.078f*Sin(i*3),-.29f),.033f,0xFFF9EB,7);
            }
            for(int s=-1;s<=1;s+=2)
            {
                Rock(new V(1.08f*s,.19f,.07f),new V(.23f,.165f,.25f),0x717987);
                Rock(new V(.98f*s,.19f,-.16f),new V(.16f,.101f,.16f),0xA1A698);
                for(int i=-1;i<=1;i++)
                    Leaf(new V(1.11f*s,.32f,.07f),new V((1.12f+.14f*i)*s,.69f-.12f*i*i,.02f),
                        Y*.043f,X*.041f,Z*.013f,0x286759,0xBCD468,5);
            }
        }

        void CarveCartSpan()
        {
            const int slate=0x405570, stone=0x829BA6, cream=0xFFE3A0, red=0xCA342E;
            const float unit=.38f, deck=1.28f;
            // Seven long inlays delimit six metres between the bearing centres.
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*3*unit;
                Block(new V(x,.079f,0),new V(.197f,.079f,.435f),slate);
                for(int j=0;j<5;j++)
                {
                    float width=.149f-.009f*j;
                    Block(new V(x,.242f+j*.17f,0),new V(width,.082f,.32f),j%2==0?stone:0xA4B6B6);
                }
                Block(new V(x,.58f,0),new V(.098f,.43f,.305f),slate);
                Block(new V(x,1.025f,0),new V(.188f,.035f,.405f),slate);
                Block(new V(x,1.075f,0),new V(.134f,.015f,.345f),0xD59253);
                Pearl(new V(x,1.026f,-.405f),.03f,cream,8);
            }
            Block(new V(0,1.16f,0),new V(1.31f,.07f,.367f),0x265466);
            Block(new V(0,1.102f,0),new V(1.32f,.015f,.379f),0x163B50);
            for(int j=0;j<21;j++)
                Block(new V((j-10)*.126f,deck-.025f,0),new V(.062f,.025f,.39f),
                    j%3==0?0xD79355:0xEDB875);
            for(int j=-6;j<=6;j++)
            {
                float h=j%2==0?.055f:.029f;
                Block(new V(j*unit*.5f,1.226f-h,-.375f),new V(.016f,h,.012f),cream);
            }

            // The first load case places the cart two divisions from the left.
            V bed=new V(-unit,deck+.264f,0);
            for(int s=-1;s<=1;s+=2)
            {
                V axle=bed+X*(s*.224f)-Y*.139f;
                Rod(axle-Z*.29f,axle+Z*.29f,.034f,slate);
                for(int k=-1;k<=1;k+=2)
                {
                    V wheel=axle+Z*(k*.234f);
                    Oval(wheel,new V(.125f,.125f,.052f),0x352D3B,16,8);
                    Ring(wheel+Z*(k*.04f),.081f,.015f,0xE69046);
                    Pearl(wheel+Z*(k*.055f),.039f,cream,9);
                }
            }
            Block(bed,new V(.378f,.044f,.258f),0x852735);
            for(int j=0;j<3;j++)
                Block(bed+Y*(.087f+.088f*j),new V(.349f+.012f*j,.042f,.244f),
                    j==1?red:0xEB4939);
            Block(bed+Y*.318f,new V(.399f,.024f,.264f),0xA6252B);
            for(int s=-1;s<=1;s+=2)
            {
                V strap=bed+X*(s*.296f)-Z*.251f;
                Block(strap+Y*.16f,new V(.026f,.138f,.014f),0x992731);
                for(int j=0;j<2;j++) Pearl(strap+Y*(.069f+j*.177f)-Z*.014f,.018f,cream,7);
            }
            // A tied grain sack and a raised drawbar.
            V sack=bed+Y*.351f;
            Oval(sack,new V(.239f,.186f,.177f),0xEDBD71,14,8,0,.024f,.06f);
            Oval(sack+Y*.213f,new V(.093f,.065f,.08f),cream,10,5,-12);
            Ring(sack+Y*.165f,.079f,.018f,0x28756D,true);
            V grip=bed+new V(.769f,.231f,0);
            Rod(bed+X*.33f,grip,.028f,0x843D32);
            Rod(grip-Z*.145f,grip+Z*.145f,.041f,red);
            Pearl(grip-Z*.145f,.042f,red,8);
        }
    }
}
