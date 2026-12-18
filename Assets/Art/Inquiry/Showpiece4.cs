using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    internal partial class Carving
    {
        public bool Showpiece4(string code)
        {
            switch(code)
            {
                case "1.4": Atelier4Glass(); return true;
                case "2.4": Atelier4Juice(); return true;
                case "2.10": Atelier4Cut(); return true;
                case "4.2": Atelier4Pasture(); return true;
                case "5.4": Atelier4Plazas(); return true;
                case "6.2": Atelier4Beats(); return true;
                default: return false;
            }
        }

        void Atelier4Glass()
        {
            Block(Y*.09f,new V(1.31f,.09f,.21f),0x192E56);
            Block(new V(0,.13f,-.21f),new V(1.28f,.012f,.01f),0x6787A9);
            for(int i=0;i<3;i++)
            {
                float x=-.89f+.89f*i;
                V at=new V(x,1.23f,0);
                int rim=i==0?0xAD671F:i==1?0x912748:0x536484;
                float w=i==2?.325f:.397f, h=i==2?.94f:w;
                Block(new V(x,.25f,0),new V(.19f,.08f,.16f),rim);
                Rod(new V(x,.31f,0),at,.064f,0x354C71);
                Block(at,new V(w,h,.076f),rim);
                Block(at-Z*.078f,new V(w-.033f,h-.033f,.013f),
                      i==0?0xFFDF21:i==1?0xF32E36:0xFFFFF8);
                if(i==2)continue;
                V glint=at-Z*.096f;
                for(int k=0;k<2;k++)
                {
                    V a=glint-X*.31f+Y*(.03f+.16f*k);
                    V b=glint+Y*.31f-X*(.03f+.16f*k);
                    Rod(a,b,k==0?.029f:.012f,i==0?0xFFF9AF:0xFFAC97);
                }
                Block(glint-Y*.317f,new V(.35f,.03f,.008f),i==0?0xFFB624:0xCA2438);
            }
            Rod(new V(-.49f,1.23f,0),new V(-.39f,1.23f,0),.037f,0xFFDE39);
            Rod(new V(.39f,1.23f,0),new V(.59f,1.23f,0),.037f,0xF53538);
            Oval(new V(.81f,1.23f,-.097f),new V(.112f,.14f,.012f),0xFF493C);
        }

        // A turned rim with a closed front. Rise controls the tilt toward the viewer.
        void Atelier4Disk(V at,float radius,float depth,int face,int side,float rise=0)
        {
            V up=(Y+Z*rise).normalized, back=V.Cross(X,up)*depth;
            V Edge(int i)=>radius*(X*Cos(i*Tau/32)+up*Sin(i*Tau/32));
            for(int i=0;i<32;i++)
            {
                V a=Edge(i),b=Edge(i+1);
                Face(at+a,at+b,at+b+back,at+a+back,side);
            }
            for(int i=0;i<32;i+=2)
            {
                V a=Edge(i),b=Edge(i+1),d=Edge(i+2);
                Face(at,at+d,at+b,at+a,face);
                Face(at+back,at+a+back,at+b+back,at+d+back,side);
            }
        }

        void Atelier4Juice()
        {
            for(int s=-1;s<=1;s+=2)
            {
                V foot=X*(s*.946f);
                int juice=s<0?0xFFB623:0xF36791;
                int edge=s<0?0xBE6622:0xB73F66;
                Oval(foot+Y*.087f,new V(.31f,.087f,.31f),edge);
                Stroke(t=>foot+Y*(.09f+1.03f*t),.31f,.338f,juice,4,24);
                Oval(foot+Y*1.12f,new V(.338f,.3f,.338f),juice,24,12);
                Stroke(t=>foot+Y*(1.34f+.62f*t),.15f,.113f,0xC8ECE9,3,20);
                Ring(foot+Y*1.96f,.135f,.038f,0x7EBDBE,true);
                Oval(foot+Y*1.96f,new V(.11f,.009f,.11f),0x365274);
                Ring(foot+Y*1.72f,.131f,.024f,edge,true);
                Stroke(t=>foot+new V(-.195f+.063f*t*t,.43f+.9f*t,-.264f-.028f*t+.074f*t*t*t),
                       .014f,.04f,0xFFF3CF);
                Pearl(foot+new V(-.196f,.32f,-.25f),.034f,0xFFF4DD);
            }
            Oval(Y*.098f,new V(.48f,.098f,.35f),0x165568);
            Rod(Y*.11f,Y*.73f,.31f,0x258C91,.18f);
            V dial=new V(0,.373f,-.337f);
            Atelier4Disk(dial,.247f,.17f,0xFFF4D1,0x134864);
            Ring(dial,.24f,.025f,0xC98036);
            for(int i=-3;i<=3;i++)
            {
                V d=X*Sin(.45f*i)+Y*Cos(.45f*i);
                Rod(dial+d*.16f,dial+d*.2f,.011f,0x27536B);
            }
            Rod(dial-Z*.021f,dial+new V(.097f,.132f,-.021f),.023f,0xDC4D39,.005f);
            Pearl(dial-Z*.024f,.042f,0x243964);
            Atelier4Disk(Y*.85f,.584f,.103f,0x42C7B6,0x17787F,2.08f);
            V lip=Y*1.39f;
            Stroke(t=>Y*(.86f+.15f*t),.145f,.33f,0x8297AF,2,32);
            Stroke(t=>Y*(1.01f+.38f*t),.33f,.476f,0xB9C9D8,4,32);
            Ring(Y*1.01f,.328f,.014f,0xD0E6EB,true);
            Ring(lip,.47f,.035f,0xEBF8FF,true);
            Oval(lip,new V(.445f,.031f,.445f),0x72869B,24,8);
        }

        void Atelier4Cut()
        {
            // Unfold the two depth layers into four rows so no unit hides another.
            V right=new V(.8660254f,0,-.5f);
            V up=new V(-.12f,.9707729f,-.2078461f);
            V back=V.Cross(right,up);
            void Cube(V at,float half,int column,int row,int layer)
            {
                void Pair(V axis,V u,V v,int inward,int light,int shade)
                {
                    for(int s=-1;s<=1;s+=2)
                    {
                        V center=at+axis*(half*s),a=u*(half*s),b=v*half;
                        int ink=inward==0?(s>0?light:shade):
                            s==inward?(s>0?0xFFDE75:0xF3A62D):(s>0?0x66C8F4:0x336EB8);
                        Face(center-a-b,center+a-b,center+a+b,center-a+b,ink);
                        Rod(center-a-b,center+a-b,.006f,0x313961);
                        Rod(center-a+b,center+a+b,.006f,0x313961);
                    }
                }
                // Turn the two all-blue or all-gold views to show both surface types.
                int cutX=column==row&&column==-layer?column:-column;
                Pair(right,up,back,cutX,0x393581,0x282857);
                Pair(up,back,right,-row,0x8989DB,0x252658);
                Pair(back,right,up,-layer,0x313776,0x5155AF);
            }
            Cube(new V(-.69f,.38f*(up.y+back.y)+.006f,0),.38f,0,0,0);
            for(int j=0;j<4;j++)
            for(int i=0;i<2;i++)
                Cube(new V(.342f+.642f*i,.286f+.578f*j,0),.19f,2*i-1,2*(j%2)-1,j<2?-1:1);
        }

        void Atelier4Pasture()
        {
            for(int s=-1;s<=1;s+=2)
            {
                V plot=new V(.627f*s,1.06f,0);
                Block(plot,new V(.62f,1.06f,.112f),0x644433);
                Block(plot-Z*.132f,new V(.615f,1.047f,.05f),s<0?0xB8DE59:0x287352);
                for(int i=0;i<5;i++)
                for(int j=0;j<8;j++)
                {
                    V root=plot+new V(.234f*(i-2)+.032f*Sin(j*4+i),.251f*(j-3.5f)-.06f,-.184f);
                    for(int k=-1;k<=1;k+=2)
                    {
                        V tip=root+new V(.042f*k+.018f,.047f*(s<0?1:3),-.016f);
                        Leaf(root,tip,-Z*.012f,X*.024f,Z*.005f,
                             s<0?0x87AC3E:0x17523C,s<0?0xE6F783:0x72B864,3);
                    }
                }
            }
            for(int i=0;i<10;i++)
            {
                float a=i*Tau/10;
                V track=new V(-1.01f+.224f*i,1.05f+.71f*Sin(a-.94f),-.253f);
                float angle=Atan2(.446f*Cos(a-.94f),.224f);
                V across=Y*Cos(angle)-X*Sin(angle);
                for(int s=-1;s<=1;s+=2)
                {
                    V toe=track+across*(s*.072f);
                    float turn=angle*Rad2Deg-90-s*8;
                    Oval(toe+Z*.017f,new V(.068f,.121f,.028f),0xE9B971,10,5,turn);
                    Oval(toe,new V(.052f,.108f,.025f),0x653422,10,5,turn);
                }
            }
        }

        void Atelier4Plazas()
        {
            // Overhead composition, with the diagonal threads at different depths.
            V west=new V(-.677f,.625f,0),east=new V(.677f,.625f,0);
            V[] people={
                west+X*.36f,west+Y*.326f,west-X*.36f,west-Y*.326f,
                east-X*.36f,east+new V(.212f,.273f,0),east+new V(.212f,-.273f,0)
            };
            foreach(V plaza in new[]{west,east})
            {
                Atelier4Disk(plaza,.625f,.173f,0x69478D,0x412F66);
                Ring(plaza,.584f,.022f,0xB095D0);
                Ring(plaza,.539f,.009f,0xDAAFDA);
            }
            for(int i=0;i<people.Length;i++)
            {
                V at=people[i]-Z*.145f;
                for(int j=i+1;j<people.Length;j++)
                {
                    if(i<4&&j>=4&&!(i==0&&j==4))continue;
                    V lift=Z*(i==1&&j==3?.069f:.012f);
                    Rod(at-lift,people[j]-Z*.145f-lift,.023f,0xFFCA43);
                }
                Oval(at+Z*.085f,new V(.131f,.113f,.053f),0x423366,12,6);
                Rod(at-Y*.119f,at+Y*.061f,.098f,0xFFEDC8,.051f);
                Oval(at-Y*.119f,new V(.098f,.024f,.098f),0xE7C894,12,6);
                Oval(at,new V(.128f,.049f,.074f),0xFFF0CB,12,6);
                Pearl(at+Y*.104f,.088f,0xFFF9E2,12);
                Pearl(at-Z*.077f,.032f,0xE49332,8);
            }
        }

        void Atelier4Beats()
        {
            // Seven drumheads for the long-vowel example. The ribbon lands on beats four and five.
            for(int i=0;i<7;i++)
            {
                V at=new V((i-3)*.374f,.181f,-.139f);
                Atelier4Disk(at,.18f,.284f,0xEE4526,0x8F2C29);
                Ring(at,.159f,.016f,0xFFC779);
                for(int k=0;k<8;k++)
                {
                    float a=Tau*k/8;
                    Pearl(at+.132f*(X*Cos(a)+Y*Sin(a))-Z*.009f,.014f,0xFFECAD,6);
                }
            }
            V Band(float t)=>new V(-1.21f+2.42f*t,.79f+1.19f*Sin(PI*t)+.17f*Sin(2*Tau*t),
                                   .14f*Cos(Tau*t));
            V Hem(float t)=>new V(-.065f*Cos(PI*t),.093f,.03f*Sin(2*Tau*t));
            for(int i=0;i<40;i++)
            {
                float a=i/40f,b=(i+1)/40f;
                V low=Band(a)-Hem(a),high=Band(a)+Hem(a);
                V nextLow=Band(b)-Hem(b),nextHigh=Band(b)+Hem(b);
                Face(low,high,nextHigh,nextLow,i<11||i>=31?0x399FD9:0x68CEFA);
                Face(low,nextLow,nextHigh,high,0x2874AE);
            }
            Stroke(t=>Band(t)+Hem(t),.013f,.013f,0xC7F7FF,40);
            Stroke(t=>Band(t)-Hem(t),.018f,.018f,0x2676BA,40);
            for(int i=0;i<2;i++)
            {
                float t=.5f+i*.1545f;
                V start=Band(t)-Hem(t),end=new V(.374f*i,.323f,-.16f);
                Stroke(u=>V.Lerp(start,end,u)+X*(.059f*Sin(Tau*u)),.032f,.019f,0x48B8EF,20);
                Pearl(end,.045f,0xFFCD5D);
            }
        }
    }
}
