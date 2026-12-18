using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    internal partial class Carving
    {
        public bool Showpiece3(string code)
        {
            switch(code)
            {
                case "2.3": Atelier3Moon(); return true;
                case "2.9": Atelier3Balance(); return true;
                case "3.5": Atelier3Theatre(); return true;
                case "5.3": Atelier3Easel(); return true;
                case "5.9": Atelier3Festival(); return true;
                default: return false;
            }
        }

        void Atelier3Moon()
        {
            Block(new V(0,.09f,0),new V(1.27f,.09f,.36f),0x206265);
            Block(new V(0,.19f,0),new V(1.30f,.045f,.39f),0x53B9AA);
            Block(new V(0,.095f,-.37f),new V(1.21f,.012f,.014f),0xEFBC64);
            // Pitch radii share a module. The pinion tooth faces a gap at pi.
            Atelier3Cog(-.81f,10,0,0xE69D35,0xFFDD78,0x97532F);
            Atelier3Cog(.39f,30,PI/30,0x404487,0x747DC9,0x292854);
            Rod(new V(-.81f,1.17f,.21f),new V(-.81f,1.77f,.16f),.021f,0xD8A653);
            V moon=new V(-.72f,2,.15f);
            Stroke(t=>moon+.26f*(X*Cos(1.1f+2*t)+Y*Sin(1.1f+2*t)),.007f,.112f,0xFFE083,14,10);
            Stroke(t=>moon+.26f*(X*Cos(3.1f+2*t)+Y*Sin(3.1f+2*t)),.112f,.007f,0xFFBF42,14,10);
        }

        void Atelier3Cog(float x,int teeth,float phase,int ink,int light,int edge)
        {
            float radius=.03f*teeth;
            V hub=new V(x,1.21f,0);
            Rod(new V(x,.19f,.21f),hub+Z*.21f,.09f,0x307171,.055f);
            Rod(hub+Z*.24f,hub-Z*.15f,.074f,edge);
            for(int i=0;i<teeth*4;i++)
            {
                V Rim(int k,bool inner)
                {
                    float offset=k%4==0?-.29f:k%4==1?-.14f:k%4==2?.14f:.29f;
                    float a=phase+Tau*(k/4+offset)/teeth;
                    float r=inner?radius*.70f:radius+(k%4==1||k%4==2?.047f:-.058f);
                    return hub+r*(X*Cos(a)+Y*Sin(a));
                }
                V a0=Rim(i,false),b0=Rim(i+1,false),u=Rim(i,true),v=Rim(i+1,true);
                V depth=Z*.09f;
                Face(u-depth,v-depth,b0-depth,a0-depth,i%4==1?light:ink);
                Face(u+depth,a0+depth,b0+depth,v+depth,ink);
                Face(a0-depth,b0-depth,b0+depth,a0+depth,edge);
                Face(v-depth,u-depth,u+depth,v+depth,edge);
            }
            for(int k=0;k<5;k++)
            {
                float a=Tau*k/5+.42f;
                V ray=X*Cos(a)+Y*Sin(a);
                Rod(hub,hub+ray*(radius*.79f),radius*.095f,ink,radius*.051f);
                Pearl(hub+ray*(radius*.45f)-Z*(radius*.062f),radius*.037f,light,7);
            }
            Ring(hub-Z*.09f,radius*.74f,.013f,light);
            Pearl(hub-Z*.11f,.109f,edge,12);
            Pearl(hub-Z*.18f,.066f,light,10);
            Pearl(hub+Y*(radius*.8f)-Z*.102f,teeth==10?.044f:.065f,0xFFFFFF,11);
        }

        void Atelier3Balance()
        {
            Oval(new V(0,.12f,.13f),new V(.36f,.12f,.31f),0x294D70);
            Rod(new V(0,.14f,.13f),new V(0,2.1f,.13f),.123f,0xA96437,.044f);
            Rod(new V(0,.18f,.014f),new V(0,1.99f,.083f),.024f,0xFFCE70);
            Stroke(t=>new V(1.6f*t-.8f,1.62f+1.95f*t*(1-t),0),.065f,.065f,0xEBA537,28,10);
            Stroke(t=>new V(1.6f*t-.8f,1.65f+1.95f*t*(1-t),-.05f),.014f,.014f,0xFFEF9E,28);
            Pearl(Y*2.11f,.145f,0xAC6237);
            Pearl(Y*2.11f-Z*.105f,.091f,0xFFDF77);
            for(int s=-1;s<=1;s+=2)
            {
                V hook=new V(s*.8f,1.62f,0);
                V pan=new V(s*.8f,.41f,0);
                Pearl(hook,.088f,0xF4B851);
                for(int j=-1;j<=1;j+=2)
                {
                    V corner=pan+X*(j*.46f);
                    Stroke(t=>hook+(corner-hook)*t+X*(j*.145f*Sin(PI*t)),.018f,.018f,0xA36842,14);
                    Pearl(corner,.041f,0xFFD878,8);
                }
                Oval(pan-Y*.045f,new V(.48f,.116f,.42f),0x3365AB,20,8);
                Ring(pan,.461f,.027f,0x72B7EB,true);
            }
            Atelier3Tin(-.8f,.76f,.226f,0x81DAC0,0x429D92,0xC7F2D6);
            Atelier3Tin(.8f,.135f,.35f,0xF87D6C,0xBB4B55,0xFFB191);
        }

        void Atelier3Tin(float x,float height,float radius,int body,int shade,int top)
        {
            V foot=new V(x,.47f,0);
            V lip=foot+Y*height;
            Rod(foot,lip,radius,body);
            Ring(foot+Y*.026f,radius,.019f,shade,true);
            Ring(lip-Y*.02f,radius,.022f,top,true);
            Oval(lip,new V(radius,.022f,radius),top,24,6);
            for(int i=-3;i<=3;i++)
            {
                V rib=foot+radius*(X*Sin(i*.3927f)-Z*Cos(i*.3927f));
                Rod(rib+Y*.036f,rib+Y*(height-.03f),.009f,i<0?top:shade);
            }
        }

        void Atelier3Theatre()
        {
            // The curved apron faces the viewer. A darker lower lip follows its arc.
            for(int i=0;i<28;i++)
            {
                V Arc(int k)=>new V(-1.26f*Cos(PI*k/28),0,.46f-1.11f*Sin(PI*k/28));
                V a=Arc(i),b=Arc(i+1),h=Y*.28f;
                Face(a,a+h,b+h,b,i%2==0?0x704E91:0x805C9E);
                Face(a+h,a+h+Z*(.47f-a.z),b+h+Z*(.47f-b.z),b+h,0xAC89CB);
                Rod(a+Y*.056f,b+Y*.056f,.042f,0x4E396D);
                Rod(a+h,b+h,.024f,0xEDC278);
            }
            Block(new V(0,2.16f,.33f),new V(1.29f,.049f,.082f),0x743137);
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<5;i++)
                {
                    float x=s*(.87f+i*.071f);
                    Stroke(t=>new V(x+s*.071f*Sin(PI*t),.28f+1.9f*t,.23f-.055f*(i%2)),.104f,.093f,
                        i%2==0?0xD74448:0x8F233B,14,9);
                }
                Oval(new V(s*1.13f,1.02f,.17f),new V(.209f,.065f,.157f),0xFFC561,12,6);
                Pearl(new V(s*1.21f,2.19f,.32f),.108f,0xFFC561);
            }
            Block(new V(0,1.754f,.043f),new V(.966f,.367f,.043f),0xFFF1CD);
            for(int j=0;j<2;j++)
            {
                float y=1.394f+.72f*j;
                Rod(new V(-1.02f,y,0),new V(1.02f,y,0),.036f,0xDFA655);
            }
            Block(new V(0,.355f,-.15f),new V(.43f,.075f,.21f),0x784027);
            Block(new V(0,.707f,-.14f),new V(.282f,.29f,.144f),0xAE6336);
            Block(new V(0,.712f,-.297f),new V(.208f,.206f,.019f),0xD89352);
            Charm(new V(0,.712f,-.322f),.097f,.15f,0xFFDA82);
            Block(new V(0,1.012f,-.145f),new V(.459f,.064f,.242f),0x96502A);
            for(int s=-1;s<=1;s+=2)
                Oval(new V(.177f*s,1.105f,-.17f),new V(.193f,.047f,.194f),0xFFF1CF,12,6,s*9);
        }

        void Atelier3Easel()
        {
            for(int s=-1;s<=1;s+=2)
            {
                Rod(new V(.89f*s,.075f,.31f),new V(.27f*s,2.2f,.31f),.061f,0x372E43);
                Block(new V(.89f*s,.052f,.31f),new V(.093f,.052f,.11f),0x503D45);
            }
            Block(new V(0,.26f,.03f),new V(1.21f,.055f,.35f),0x433247);
            Block(new V(-.71f,.76f,.22f),new V(.49f,.044f,.164f),0x503D45);
            // Open panes keep the two grids visible through the shared opaque mesh.
            // Bits run left to right, top row first. Four shared, three new.
            Atelier3Panel(new V(-.435f,1.53f,.08f),0xDD8423,0xFFCF60,0b01010_00101);
            Atelier3Panel(new V(.435f,1.05f,-.18f),0x008DAA,0x65EEF1,0b11011_10101);
        }

        void Atelier3Panel(V center,int ink,int glint,int marks)
        {
            for(int k=0;k<4;k++)
            {
                float a=k*PI*.5f;
                V u=X*Cos(a)+Y*Sin(a),v=Y*Cos(a)-X*Sin(a);
                V side=center+u*.73f;
                Rod(side-v*.60f,side+v*.60f,.039f,ink);
                Rod(side-v*.6f-Z*.032f,side+v*.6f-Z*.032f,.012f,glint);
                Ring(center+(u+v)*.6f,.13f,.039f,ink,false,.25f,k*.25f);
            }
            for(int i=0;i<10;i++)
            {
                V slot=center+X*((i%5-2)*.26f)+Y*(i<5?.15f:-.15f);
                bool marked=(marks&(1<<i))!=0;
                if(marked)
                    Stroke(t=>slot+.082f*(X*Cos(Tau*t)+Y*Sin(Tau*t)),.029f,.029f,ink,16,6);
                else
                    Pearl(slot,.024f,glint,8);
                if(i%5==0)
                    Rod(slot-X*.21f+Z*.031f,slot+X*1.25f+Z*.031f,.011f,glint);
            }
        }

        void Atelier3Festival()
        {
            for(int i=0;i<3;i++)
            {
                float y=.082f+.164f*i;
                Block(new V(0,y,.12f*i),new V(1.27f-.055f*i,.082f,.65f-.12f*i),i==1?0xB5302B:0xD84930);
                Block(new V(0,y+.056f,.24f*i-.655f),new V(1.28f-.055f*i,.018f,.017f),0xFFAB59);
            }
            Atelier3Doll(-.51f,0x325690,0x86B9CE,0xF7BA65);
            Atelier3Doll(.51f,0x693F70,0xB683A0,0xF48E55);
            V grip=new V(-.786f,1.174f,-.27f);
            Rod(grip-Y*.105f,grip,.027f,0x854326);
            for(int i=0;i<12;i++)
            {
                V Fan(int k)
                {
                    float a=.085f+k*.115f;
                    return X*(-Sin(a))+Y*Cos(a);
                }
                V a0=Fan(i),b0=Fan(i+1);
                V tip=grip+a0*.535f+Z*(i%2==0?.024f:-.024f);
                V next=grip+b0*.535f+Z*(i%2==0?-.024f:.024f);
                Face(grip+a0*.093f,grip+b0*.093f,next,tip,i%2==0?0xFFDC67:0xE99B2C);
                Rod(grip,tip,.009f,0xA65E2B);
                Rod(tip,next,.014f,0xFFF1A6);
            }
            Pearl(grip,.04f,0xFFDA71,8);
            V coil=new V(.93f,1.276f,-.164f);
            for(int k=0;k<4;k++)
                Ring(coil-Z*(k*.039f),.302f-.031f*k,.042f,k%2==0?0x24795D:0x63B85B);
            Stroke(t=>coil+new V(.22f+.058f*Sin(Tau*t),-.05f-.57f*t,-.145f),.036f,.031f,0x378150,16);
            for(int j=-1;j<=1;j++)
                Rod(coil+new V(j*.04f,.16f,-.179f),coil+new V(j*.04f,.344f,-.096f),.022f,0xD7D86A);
        }

        void Atelier3Doll(float x,int coat,int trim,int sash)
        {
            V waist=new V(x,.954f,.084f);
            for(int s=-1;s<=1;s+=2)
            {
                Oval(new V(x+s*.124f,.557f,.046f),new V(.127f,.065f,.185f),0x62372B,10,6);
                Rod(waist+new V(s*.166f,.342f,0),waist+new V(s*.26f,.153f,-.206f),.135f,coat,.112f);
                Pearl(waist+new V(s*.26f,.153f,-.23f),.095f,0xF0AD72,10);
            }
            Rod(waist-Y*.36f,waist+Y*.39f,.296f,coat,.21f);
            Ring(waist-Y*.30f,.277f,.025f,trim,true);
            Rod(waist-Y*.067f,waist+Y*.06f,.269f,sash);
            for(int s=-1;s<=1;s+=2)
                Rod(waist+new V(s*.155f,.401f,-.154f),waist+new V(-s*.062f,.073f,-.246f),.035f,trim);
            V head=waist+Y*.72f;
            Pearl(head+Y*.28f+Z*.085f,.171f,0x402937,12);
            Oval(head+Y*.085f,new V(.371f,.377f,.332f),0x402937,16,10);
            Oval(head-Z*.067f,new V(.339f,.354f,.326f),0xFFD097,18,12);
            Ring(head+Y*.229f,.30f,.043f,sash,true);
            for(int s=-1;s<=1;s+=2)
            {
                V eye=head+new V(.124f*s,-.027f,-.371f);
                Oval(eye,new V(.029f,.048f,.024f),0x352635,8,6);
                Oval(eye+new V(.069f*s,-.076f,.057f),new V(.059f,.032f,.024f),0xED8E69,8,6);
            }
            Stroke(t=>head+new V(.117f*t-.0585f,-.128f-.083f*t*(1-t),-.368f),.012f,.012f,0x813A30);
        }
    }
}
