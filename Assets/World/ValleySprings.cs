using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace WorldTree
{
    public sealed partial class Valley
    {
        Transform secondFalls,dew,bankDrops;
        // Return water from the terrace to the river, under the indigo trees.
        void Springs(Batch stone,Batch trim,Transform parent,Material wash)
        {
            var seed=new System.Random(46517);
            float R(float a,float b)=>Lerp(a,b,(float)seed.NextDouble());
            var ripples=new Batch();
            var mist=new Carving();
            var plants=new Carving();
            var glow=new Carving();
            Color low=Ink(0x237898), high=Ink(0x6be0df), cap=Ink(0xb0eee0);
            const float left=-8.07f;
            Reserve(left,50.4f,1.86f,10.65f);
            // Cascades with a low head pond, stairs descending in the direction of the bridge.
            for(int k=0;k<5;k++)
            {
                float z=39.85f+4.1f*k;
                float top=1.08f+.63f*k+.132f*k*k, below=k==0?Water:1.08f+.63f*(k-1)+.132f*(k-1)*(k-1);
                V q=new V(left,top,z);
                stone.Block(q+Z*2.06f-Y*((top+2.21f)/2),3,top+1.98f,3.97f,Deep);
                trim.Block(q+Z*2.06f-Y*.079f,2.88f,.145f,4.16f,low);
                for(int s=-1;s<=1;s+=2)
                {
                    stone.Block(q+X*s*1.39f+Z*2.11f-Y*.08f,.28f,.51f,4.29f,Slate);
                    trim.Block(q+X*s*1.39f+Z*2.11f+Y*.22f,.32f,.12f,4.31f,CopperLeaf);
                    trim.Block(q+X*s*1.39f+Y*.15f,.55f,.72f,.52f,NightBlue);
                    trim.Block(q+X*s*1.39f+Y*.54f,.63f,.084f,.59f,Milk);
                    for(int n=0;n<6;n++)
                    {
                        V a=q+X*s*1.53f+Z*R(.33f,3.82f)-Y*R(.03f,.4f);
                        float l=R(.26f,.87f);
                        plants.Stroke(t=>a-Y*t*l+X*s*Sin(t*2.35f)*.21f,.045f,.012f,0x318377,6,5);
                        for(int i=0;i<6;i++)
                            plants.Oval(a-Y*(l*i/6)+X*s*(.08f+.17f*Sin(i*.52f)),
                                new V(.079f,.127f,.087f),i%3==0?0x75b893:0x258977,5,3,s*31);
                    }
                }
                for(int j=0;j<28;j++)
                {
                    float x=left-1.24f+.09f*j;
                    Color c=Color.Lerp(low,high,R(.13f,1));
                    trim.Block(new V(x,top,z+2),.097f,.036f,4.18f,c);
                    trim.Beam(new V(x,top,z),new V(x,top-.17f,z-.282f),.112f,.113f,cap);
                    float drop=top-below;
                    trim.Block(new V(x,top-drop*.53f,z-.263f),.102f,drop-.064f,.12f,c);
                    for(float y=below+.44f;y<top;y+=.5f)
                        ripples.Block(new V(x,y-.22f*Sin(j*1.3f),z-.331f),R(.018f,.06f),R(.12f,.41f),.031f,Foam);
                    for(int v=0;v<2;v++)
                    {
                        var lip=new V(x,below+R(.019f,.15f),z-R(.26f,.65f));
                        mist.Oval(lip,new V(.172f,.116f,.204f),j%3==1?0xbbefeb:0xf0ffe9,6,4);
                    }
                }
                for(int j=0;j<47;j++){
                    var f=q+Z*R(.07f,3.78f)+X*R(-1.07f,1.07f)+Y*.023f;
                    trim.Tri(f,f+X*.043f,f+Z*R(.04f,.46f),cap,Foam);
                }
            }
            for(int j=0;j<28;j++)
            {
                float z=52.72f+j*.092f;
                float w=R(.17f,.51f);
                for(int i=0;i<7;i++)
                {
                    V lip=new V(R(8,12.23f),Water+R(.01f,.176f),z);
                    mist.Oval(lip,new V(w,.102f,w*.61f),0xe7fffd,6,3);
                }
                V flow=new V(11.94f,R(2.29f,7.15f),z);
                for(int k=0;k<6;k++)
                {
                    V p=flow+X*R(.02f,1.02f)+Y*R(.021f,1.2f);
                    glow.Pearl(p,R(.025f,.088f),k%3==1?0xffffff:0x88f9ff,5);
                }
            }
            for(int j=0;j<284;j++)
            {
                V p=new V(R(-38,38),Water+.042f,j%2==0?R(20.28f,23.3f):R(36.68f,39.68f));
                if(Abs(p.x)<4.42f)continue;
                float radius=R(.117f,.348f);
                plants.Oval(p,new V(radius,.032f,.81f*radius),j%3==0?0x389483:0x6fc886,7,3);
                if(j%6!=0)continue;
                for(int i=0;i<7;i++)
                {
                    var ray=RingPoint(i*2*PI/7);
                    plants.Leaf(p,p+ray*.154f+Y*.138f,Y*-.044f,V.Cross(Y,ray)*.062f,Y*.029f,0xff959e,0xfff1cf,4);
                }
                plants.Pearl(p+Y*.091f,.058f,0xffc151,7);
            }
            // A fan of purple blossoms shades the water. Branches stay outside the marked path.
            foreach(V v in new[]{new V(-10.9f,4.7f,52.6f),new V(-10.4f,7.8f,60.72f),
                new V(16.7f,6.28f,47),new V(5.94f,5.47f,61.8f),new V(-6.77f,4.63f,69.1f)})
            {
                Reserve(v.x,v.z,.69f,.64f);
                V foot=new V(v.x,Height(v.x,v.z),v.z);
                float h=v.y;
                plants.Stroke(t=>foot+Y*(t*h-.17f)+X*(.47f*Sin(t*4)),.39f,.144f,0x5e4d72,9,7);
                for(int j=0;j<7;j++)
                {
                    V ray=RingPoint(j*2.4f);
                    var leaf=foot+ray*(R(.19f,.43f)*h)+Y*(h*R(.76f,1.07f));
                    plants.Stroke(t=>V.Lerp(foot+Y*h*.51f,leaf,t)-Y*(.42f*Sin(t*PI)),.172f,.041f,0x675376,6,6);
                    plants.Oval(leaf,new V(1.79f,.79f,1.49f),j%3==0?0x4595a2:0x356483,9,5,0,.232f,.183f);
                    for(int a=0;a<5;a++)
                    {
                        var tip=leaf+RingPoint(a*2.4f)*R(.85f,1.47f)-Y*.22f;
                        plants.Oval(tip,new V(.82f,.42f,.65f),a%2==0?0x978cdf:0x8198db,8,4,0,-.149f,.17f);
                        float len=R(.56f,2.47f);
                        for(int g=0;g<7;g++)
                        {
                            float t=g/7f, r=(1.23f-t)*.226f;
                            plants.Oval(tip+X*(.142f*Sin(g))-.94f*Y*(len*t),
                                new V(r,len*.147f,r),g<3?0x706cb9:g<5?0x9e8ee1:0xd7b5ea,5,3,9);
                        }
                    }
                }
            }
            plants.Finish(parent,wash,"水辺の藤と睡蓮");
            secondFalls=ripples.Finish(parent,wash,"段々滝");
            dew=mist.Finish(parent,wash,"白いしぶき");
            bankDrops=glow.Finish(parent,wash,"水車の雫");
        }
        void Flow(float t)
        {
            secondFalls.localPosition=-Y*Repeat(t*4.8f,.5f);
            dew.localPosition=Y*.055f*Sin(t*7.2f)+X*.052f*Cos(t*6.7f);
            bankDrops.localPosition=Y*.27f*Sin(t*5.26f)+X*.12f*Cos(t*4.2f);
        }
    }
}
