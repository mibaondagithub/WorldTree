using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    internal partial class Carving
    {
        public bool Showpiece5(string code)
        {
            switch(code)
            {
                case "1.5": Atelier5Basin(); return true;
                case "2.5": Atelier5Cord(); return true;
                case "2.11": Atelier5Stage(); return true;
                case "4.3": Atelier5Watch(); return true;
                case "5.5": Atelier5Village(); return true;
                case "6.3": Atelier5Bell(); return true;
                default: return false;
            }
        }

        void Atelier5Basin()
        {
            for(int i=0;i<3;i++)
            {
                float x=-.78f+.74f*i, h=i==1?2.29f:i==0?1.86f:2.01f;
                V foot=new V(x,.78f,.32f), tip=new V(x-.05f,h,.32f);
                Rock(new V(x,.405f,.35f),new V(.447f,.405f,.40f),0x446D68);
                Rod(foot,tip,.43f,i==1?0x516E89:0x719497,.004f);
                Rod(V.Lerp(foot,tip,.48f),tip,.24f,0xFCFFFF,.006f);
                Leaf(new V(x-.05f,h-.03f,.30f),new V(x+.16f,1.13f,.005f),
                    new V(0,0,-.035f),X*.09f,-Z*.045f,0xEDF8FE,0xB8DBE7,6);
            }
            // A sloping cutaway keeps both meanders visible at eye level.
            Block(new V(0,.03f,-.29f),new V(1.089f,.03f,.36f),0x436851);
            Face(new V(-1.09f,.06f,.07f),new V(1.09f,.06f,.07f),
                 new V(1.09f,1.12f,.07f),new V(-1.09f,1.12f,.07f),0x476E62);
            for(int i=0;i<32;i++)
            {
                float a=i/32f, b=(i+1)/32f;
                float l=-.11f+.34f*Sin(a*12), r=-.11f+.34f*Sin(b*12);
                float w=.18f-.105f*a, v=.18f-.105f*b;
                V u=new V(l,.06f+1.06f*a,-.65f+.72f*a);
                V t=new V(r,.06f+1.06f*b,-.65f+.72f*b);
                Face(u-X*(w*.76f),t-X*(v*.76f),t+X*v,u+X*w,i<16?0x2378C0:0x439ED6);
                Face(u-X*w,t-X*v,t-X*(v*.76f),u-X*(w*.76f),0xABE8F4);
                for(int s=-1;s<=1;s+=2)
                {
                    V e=u+X*(s*w), f=t+X*(s*v);
                    V g=new V(s*1.09f,u.y,u.z), j=new V(s*1.09f,t.y,t.z);
                    V lowG=new V(g.x,0,g.z), lowJ=new V(j.x,0,j.z);
                    if(s==1) Face(lowG,g,j,lowJ,0x476E62);
                    else Face(lowJ,j,g,lowG,0x476E62);
                    if(s==1) Face(e,f,j,g,0x81B56C);
                    else Face(g,j,f,e,0xA4C76E);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                Rock(new V(s*.92f,.42f,.03f),new V(.41f,.42f,.62f),0x527E5F);
                for(int i=0;i<4;i++)
                {
                    float x=s*(.74f+.1f*(i%2)), y=.69f+.09f*i;
                    Rod(new V(x,y,-.31f+.1f*i),new V(x,y+.4f,-.31f+.1f*i),.125f,0x205F58,.003f);
                }
            }
            Block(new V(.94f,.78f,-.52f),new V(.135f,.78f,.085f),0xDA993A);
            Block(new V(.94f,.78f,-.61f),new V(.11f,.76f,.012f),0xFFDA76);
            for(int i=0;i<12;i++)
                Block(new V(.91f,.12f+.12f*i,-.63f),new V(i%3==0?.096f:.054f,.018f,.012f),0x201C23);
        }

        void Atelier5Cord()
        {
            Block(new V(0,.69f,.08f),new V(1.29f,.69f,.17f),0x165962);
            for(int s=-1;s<=1;s+=2)
            {
                Block(new V(s*1.23f,.7f,-.1f),new V(.04f,.69f,.035f),0x39877F);
                Rod(new V(s*.98f,1.29f,.05f),new V(s*.98f,1.72f,.05f),.09f,0x226D70);
                Rod(new V(s*.98f,1.67f,.1f),new V(s*.98f,1.67f,-.26f),.052f,0xAC693A);
                Pearl(new V(s*.98f,1.67f,-.26f),.07f,0xFDCD66,10);
                Ring(new V(s*.98f,1.67f,-.18f),.21f,.052f,0xCB2835);
                for(int i=0;i<4;i++)
                    Rod(new V(s*(.73f-.03f*i),1.61f,-.18f),new V(s*(.73f-.03f*i),1.73f,-.18f),.016f,0xFF8060);
            }
            Rod(new V(-.8f,1.67f,-.18f),new V(.8f,1.67f,-.18f),.049f,0xE32D34);
            for(int i=0;i<3;i++)
            {
                float y=1.13f-.435f*i;
                Block(new V(0,y,-.14f),new V(1.13f,.146f,.063f),0xD8AA68);
                Block(new V(0,y+.02f,-.2f),new V(1.12f,.127f,.02f),0xFFF4DA);
                for(int j=0;j<=14;j++)
                    Block(new V(-.98f+.14f*j,y+.09f,-.226f),new V(.013f,j%2==0?.063f:.035f,.009f),0x24202A);
                float stop=i==0?.42f:i==1?.98f:.56f;
                Rod(new V(-.98f,y-.056f,-.244f),new V(stop,y-.056f,-.244f),.018f,0xBD4942);
                Pearl(new V(stop,y-.056f,-.25f),.054f,0xD82E36,9);
            }
        }

        void Atelier5Stage()
        {
            Block(new V(0,.9f,.17f),new V(1.27f,.9f,.18f),0x533277);
            for(int i=0;i<4;i++)
            {
                float x=-.9f+.6f*i;
                Block(new V(x,1.21f,-.035f),new V(.285f,.285f,.045f),0xC68F65);
                Block(new V(x,1.21f,-.084f),new V(.25f,.25f,.015f),i==2?0xFFBD32:0x241D46);
                Rod(new V(x,1.46f,-.12f),new V(x,1.29f,-.12f),.009f,0xE6C392);
                int cloth=i==0?0x89A8CE:i==1?0xE79B99:i==2?0x207366:0xB192DA;
                Oval(new V(x,1.025f,-.155f),new V(.129f,.105f,.081f),cloth,10,6);
                Oval(new V(x,1.21f,-.15f),new V(.126f,.112f,.094f),i==2?0xFFF8CD:0xD3BBAB,12,7);
                for(int s=-1;s<=1;s+=2)
                {
                    Pearl(new V(x+s*.05f,1.22f,-.24f),.019f,0x241635,7);
                    Oval(new V(x+s*.089f,1.318f,-.15f),new V(.047f,i%2==0?.103f:.051f,.045f),cloth,8,5,-s*24);
                }
                Oval(new V(x,1.767f,-.108f),new V(.32f,.188f,.143f),0x9551A4,14,8);
                Stroke(t=>new V(x-.28f+.56f*t,1.765f-.122f*Sin(PI*t),-.249f),.016f,.016f,0xFFD984);
            }
            for(int s=-1;s<=1;s+=2)
            {
                Oval(new V(s*1.23f,1.24f,-.145f),new V(.104f,.75f,.126f),0x813885,12,8);
                Oval(new V(s*1.23f,.857f,-.162f),new V(.108f,.054f,.138f),0xDFAB52,10,5);
            }
            Block(new V(0,.805f,-.135f),new V(1.19f,.035f,.12f),0xAB72BB);
            Oval(new V(0,.397f,-.139f),new V(.33f,.33f,.16f),0x291839,24,9);
            Ring(new V(0,.397f,-.258f),.276f,.029f,0xFFCA72);
            Oval(new V(0,.397f,-.294f),new V(.235f,.235f,.134f),0xF02E39,24,12);
            Oval(new V(-.067f,.492f,-.409f),new V(.063f,.026f,.018f),0xFFA493,10,5,28);
        }

        void Atelier5Watch()
        {
            for(int s=-1;s<=1;s+=2)
            {
                Block(new V(s*.35f,1.02f,.15f),new V(.05f,1.02f,.079f),0x684737);
                Block(new V(s*.35f,.5f,-.04f),new V(.31f,.5f,.128f),0x194C40);
                Block(new V(s*.35f,.5f,-.17f),new V(.278f,.461f,.019f),0x39855B);
                for(int i=0;i<8;i++)
                {
                    // Two slots per picture. Four shared rests and two shared others.
                    bool rest=i<4 || (s<0 && i==6) || (s>0 && i==7);
                    float x=s*.35f+(i%2==0?-.134f:.134f), y=.839f-.224f*(i/2);
                    Block(new V(x,y,-.197f),new V(.113f,.077f,.013f),0x174E40);
                    Oval(new V(x+(rest?-.046f:.046f),y,-.222f),new V(.065f,.065f,.035f),0xFFD05F,12,6);
                }
            }
            for(int i=0;i<2;i++)
                Block(new V(0,1.38f+.6f*i,.13f),new V(1.106f,.05f,.057f),0x684737);
            for(int i=0;i<8;i++)
            {
                float x=-.9f+.6f*(i%4), y=i<4?1.98f:1.38f;
                int fur=i%3==0?0xA75330:i%3==1?0x626082:0xD98A40;
                Block(new V(x,y,.026f),new V(.288f,.288f,.061f),0x905836);
                Block(new V(x,y,-.044f),new V(.261f,.261f,.018f),i%2==0?0xFFEAC0:0xDAEFE3);
                for(int s=-1;s<=1;s+=2)
                {
                    Oval(new V(x+s*.116f,y+.114f,-.102f),new V(.061f,i%2==0?.114f:.062f,.045f),fur,8,4,-s*19);
                    Oval(new V(x+s*.097f,y-.145f,-.148f),new V(.077f,.04f,.044f),fur,8,4);
                }
                Oval(new V(x,y-.016f,-.115f),new V(.178f,.145f,.078f),fur,12,6);
                Oval(new V(x,y-.072f,-.19f),new V(.084f,.061f,.025f),0xFFF2CE,9,4);
                Pearl(new V(x,y-.044f,-.218f),.026f,0x372333,7);
                for(int s=-1;s<=1;s+=2)
                    Oval(new V(x+s*.077f,y+.018f,-.19f),new V(i<4?.045f:.023f,i<4?.011f:.032f,.015f),0x261A2C,8,4);
            }
        }

        void Atelier5Village()
        {
            for(int i=0;i<5;i++)
                Block(new V(0,.42f+i*.26f,.126f),new V(1.016f,.126f,.09f),i%2==0?0x955834:0x804330);
            for(int s=-1;s<=1;s+=2)
            {
                Block(new V(s*.915f,.825f,0),new V(.085f,.825f,.174f),0x5F392C);
                Block(new V(s*.915f,.24f,-.18f),new V(.091f,.047f,.018f),0xD59347);
                for(int i=0;i<7;i++)
                {
                    float z=-.434f+.157f*i;
                    Rod(new V(0,2.2f,z),new V(s*1.2f,1.61f,z),.102f,i%2==0?0xB42B2B:0xDC4232,.119f);
                }
                Oval(new V(s*1.2f,1.61f,.037f),new V(.076f,.126f,.577f),0x982B2C,12,6,-s*26);
                Rod(new V(0,2.13f,-.512f),new V(s*1.2f,1.54f,-.512f),.052f,0x7A272B);
                float x=s*.375f;
                Ring(new V(x,1.434f,-.157f),.108f,.026f,0xE8A84A);
                Pearl(new V(x,1.535f,-.166f),.046f,0xF4D382,10);
                Block(new V(x,.912f,-.134f),new V(.233f,.449f,.069f),0xFFEBC7);
                // Fold the tag into a pointed tip, with a darker reverse edge.
                V a=new V(x-.233f,.463f,-.203f), b=new V(x+.233f,.463f,-.203f);
                V d=new V(x+.008f,.24f,-.203f), e=new V(x-.008f,.24f,-.203f);
                Face(a,b,d,e,0xFFEBC7);
                Face(a,e,e+Z*.138f,a+Z*.138f,0xD19D69);
                Face(d,b,b+Z*.138f,d+Z*.138f,0xD19D69);
                Face(b+Z*.138f,a+Z*.138f,e+Z*.138f,d+Z*.138f,0xE6BA88);
                Pearl(new V(x,1.294f,-.212f),.038f,0x985730,9);
                if(s<0)
                {
                    // Four days on a bound calendar.
                    Block(new V(x,.997f,-.223f),new V(.164f,.156f,.017f),0xA94531);
                    for(int i=0;i<4;i++)
                        Block(new V(x-.069f+.138f*(i%2),.915f+.124f*(i/2),-.25f),new V(.054f,.044f,.012f),0xFFF2CC);
                }
                else
                {
                    Pearl(new V(x,1.084f,-.231f),.089f,0x316B66,12);
                    Oval(new V(x,.902f,-.23f),new V(.147f,.091f,.055f),0x316B66,12,6);
                }
                Leaf(new V(x-.09f,.45f,-.225f),new V(x+.107f,.702f,-.225f),
                    new V(0,0,-.024f),new V(.084f,-.063f,0),-Z*.027f,0x29675B,0x99B962,7);
            }
            Block(new V(0,1.613f,-.031f),new V(1.095f,.073f,.152f),0x693629);
            Rod(new V(0,2.206f,.56f),new V(0,2.206f,-.55f),.127f,0x91202D);
            Pearl(new V(0,2.206f,-.553f),.091f,0xFFD074,12);
        }

        void Atelier5Bell()
        {
            Block(new V(0,.62f,.02f),new V(1.087f,.62f,.171f),0x14274A);
            for(int s=-1;s<=1;s+=2)
            {
                Block(new V(s*1.022f,.62f,-.16f),new V(.025f,.593f,.019f),0xB57848);
                Rod(new V(s*.88f,1.23f,.09f),new V(s*.35f,1.66f,.09f),.056f,0x754731);
            }
            for(int i=0;i<6;i++)
            {
                float x=.65f*(i%3-1), y=i<3?.91f:.33f;
                bool lit=i!=2 && i!=3;
                Ring(new V(x,y,-.207f),.235f,.036f,0xB78754);
                Oval(new V(x,y,-.213f),new V(.211f,.211f,.125f),lit?0xFF9D14:0x454854,20,10);
                if(lit)
                {
                    Oval(new V(x,y,-.292f),new V(.162f,.162f,.077f),0xFFDF68,16,8);
                    Oval(new V(x-.048f,y+.064f,-.361f),new V(.057f,.033f,.014f),0xFFF8CD,9,4,33);
                }
            }
            Ring(new V(0,2.167f,0),.121f,.044f,0xA16338);
            Pearl(new V(0,1.375f,0),.125f,0x733D27,14);
            Oval(new V(0,1.943f,0),new V(.356f,.2f,.356f),0xCD8841,24,8);
            Rod(new V(0,1.94f,0),new V(0,1.643f,0),.355f,0xBA7239,.409f);
            Rod(new V(0,1.643f,0),new V(0,1.448f,0),.409f,0xD8944D,.64f);
            Ring(new V(0,1.448f,0),.623f,.047f,0x8B4928,true);
            Ring(new V(0,1.487f,0),.603f,.026f,0xFFCB67,true);
            Ring(new V(0,1.652f,0),.416f,.023f,0x8B4928,true);
            Ring(new V(0,1.915f,0),.365f,.019f,0xF8C672,true);
            for(int i=-2;i<=2;i++)
                Charm(new V(.385f*Sin(.51f*i),1.784f,-.385f*Cos(.51f*i)),.047f,.065f,0xF4C575);
        }
    }
}
