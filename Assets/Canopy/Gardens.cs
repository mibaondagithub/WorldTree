using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    internal partial class Carving
    {
        // Five vertices per folded leaf. Alpha controls only bending in the
        // pigment shader. The root stays still while the tip follows the wind.
        public void Frond(V start,V tip,V side,V bow,int baseColor,int light,float sway)
        {
            V dir=tip-start;
            var normal=V.Cross(dir,side).normalized;
            if(normal.y<0)normal=-normal;
            Color a=Col(baseColor),b=Col(light);
            a.a=0;b.a=sway;
            V belly=V.Lerp(start,tip,.48f)+bow;
            int j=p.Count;
            Add(start,normal,a);
            Add(belly-side,normal-side.normalized*.36f,Color.Lerp(a,b,.44f));
            Add(belly+normal*(side.magnitude*.39f),normal,Color.Lerp(a,b,.78f));
            Add(belly+side,normal+side.normalized*.36f,Color.Lerp(a,b,.52f));
            Add(tip-normal*.015f,normal,b);
            idx.Add(j);idx.Add(j+1);idx.Add(j+2);
            idx.Add(j);idx.Add(j+2);idx.Add(j+3);
            idx.Add(j+1);idx.Add(j+4);idx.Add(j+2);
            idx.Add(j+2);idx.Add(j+4);idx.Add(j+3);
        }
        public void Bloom(V center,V normal,float radius,int petals,int dark,int light,float offset)
        {
            var u=V.Cross(normal,X).normalized;
            var v=V.Cross(normal,u);
            for(int i=0;i<petals;i++)
            {
                float a=Tau*i/petals+offset;
                var e=u*Cos(a)+v*Sin(a);
                var across=(u*Sin(a)-v*Cos(a))*(radius*1.69f/petals);
                var tip=center+radius*(e+normal*(.36f+.18f*Sin(a*4)));
                Frond(center,tip,across,-normal*radius*.11f,dark,light,0);
            }
            Pearl(center+normal*(.14f*radius),radius*.22f,0xffc465,4);
        }
    }

    internal sealed partial class Terraces
    {
        void Garden(Carving m,Carving flowers,Carving lamps,V origin,int f,int h,Inks dye)
        {
            int kind=data.fields[f].group;
            bool big=h==0||h==3||h==7;
            int bud=kind==5?0xef6598:kind==2?0x7163d8:kind==0?0xfd775d:dye.Bloom;
            int leaf=kind==5?0x3b6680:kind==4?0x405878:kind==1?0x396b66:dye.Leaf;
            var dice=new System.Random(98081+613*f+h*31);
            float R(float a,float b)=>Lerp(a,b,(float)dice.NextDouble());
            V GroundAt(float dx,float dz)
            {
                float z=origin.z+dz;
                return new V(dx,Height(f,dx,z),z);
            }
            // Twin flowerbeds leave the straight climbs and bridge entrances clear.
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<26;i++)
                {
                    bool byGate=i>=16;
                    float z=byGate?R(1.76f,4.61f):R(-6.85f,-1.76f);
                    float x=s*(byGate?R(4.25f,7.28f):R(1.89f,4.96f));
                    V foot=GroundAt(x,z)-Y*.055f;
                    float len=R(.24f,.58f)*(byGate?1.31f:1f);
                    if(i%7==1)
                        m.Oval(foot,new V(len*.92f,len*.46f,len*.68f),i%2==0?dye.Stone:dye.Wash,7,3,4,0,.22f);
                    for(int k=0;k<6;k++)
                    {
                        float b=i*1.875f+k*2.39f;
                        var e=X*Cos(b)+Z*Sin(b);
                        float y=len*R(.51f,1.12f);
                        int tint=k%5==0?dye.Wash:k==2?dye.Grass:leaf;
                        flowers.Frond(foot,foot+e*(len*R(.5f,1.04f))+Y*y,V.Cross(Y,e)*R(.043f,.128f),
                            Y*(len*.25f),leaf,tint,.9f);
                    }
                    if(i%3==0||i>=16)
                    {
                        var top=foot+Y*(len*1.21f)+X*R(-.105f,.105f);
                        var tilt=(Y+X*R(-.69f,.69f)-Z*R(.27f,1.36f)).normalized;
                        m.Face(foot-X*.013f,top-X*.009f,top+X*.009f,foot+X*.013f,leaf);
                        m.Bloom(top,tilt,R(.117f,.219f),5+(f%3),bud,i%4==0?dye.Bloom:Ivory,i);
                    }
                }
                // Broken strokes of stone and wind-blown petals, never obstacles.
                for(int i=0;i<49;i++)
                {
                    float u=R(.87f,2.21f)*s,z=R(-7.1f,6.73f);
                    if(Abs(z)<1.50f)u=R(2f,12f)*s;
                    V q=GroundAt(u,z)+Y*.017f;
                    float r=R(.032f,.104f);
                    int color=i%3==0?dye.Bloom:i%3==1?Ivory:dye.Wash;
                    var a=(X*Cos(i)+Z*Sin(i))*r;
                    m.Frond(q-a,q+a,V.Cross(Y,a)*.59f,Y*.023f,color,color,0);
                }
                V stand=origin+X*(s*4.76f)+Z*2.84f;
                V mast=stand+Y*(big?4.78f+.24f*h:2.07f);
                m.Block(stand+Y*.151f,new V(.392f,.244f,.389f),dye.Stone,7*s);
                m.Block(stand+Y*.413f,new V(.433f,.062f,.43f),dye.Wood,7*s);
                m.Block(stand+Y*.482f,new V(.318f,.038f,.32f),Brass,7*s);
                if(!big)m.Rod(stand+Y*.45f,mast,.148f,dye.Wood,.119f);
                var cap=mast-Y*.14f;
                m.Rod(cap-Y*.53f,cap-Y*.15f,.236f,dye.Leaf,.239f);
                for(int k=0;k<2;k++)
                {
                    var cuff=cap-Y*(.151f+.382f*k);
                    m.Rod(cuff-Y*.038f,cuff+Y*.038f,.25f,Brass);
                }
                V arm=cap+X*(s*.97f)+Y*.11f;
                m.Stroke(u=>V.Lerp(cap-Y*.45f,arm,u)+Y*(.13f*Sin(u*PI)),.102f,.05f,dye.Wood,6,5);
                var hanger=arm-X*(s*.163f)-Y*.095f;
                m.Rod(hanger,hanger-Y*.37f,.018f,Brass);
                Candle(m,lamps,hanger-Y*.66f,kind,dye);
                if(big)
                {
                    // A vine winds around each high gate without breaking the vista.
                    V Twine(float q)=>stand+new V(Cos(10*q+s)*.244f*s,.46f+(cap.y-stand.y-1.21f)*q,Sin(10*q+s)*.244f);
                    m.Stroke(Twine,.047f,.022f,leaf,19,5);
                    for(int k=0;k<19;k++)
                    {
                        float u=k/19f;
                        var start=Twine(u);
                        var dir=X*Cos(10*u+s)*s+Z*Sin(10*u+s);
                        var high=start+dir*.27f+Y*(k%2==0?.19f:-.14f);
                        flowers.Frond(start,high,V.Cross(Y,dir)*.11f,Y*.085f,leaf,k%2==0?dye.Wash:dye.Leaf,.38f);
                        if(k%4==1)m.Bloom(high,(dir+Y*.49f).normalized,.121f,5,bud,Ivory,k);
                    }
                }
            }
        }

        static void Candle(Carving m,Carving lamp,V o,int group,Inks d)
        {
            // Six silhouettes, from an astronomer's orrery to a silk lantern.
            int hue=group==4?0xff825e:group==5?0xff9dc0:d.Lamp;
            float x=group==1?.255f:group==2?.185f:.275f;
            float y=group==0?.21f:group==3?.378f:.309f;
            if(group==1||group==4)lamp.Block(o,new V(x,y,x),hue,45);
            else lamp.Oval(o,new V(x,y,x),hue,9,5);
            if(group==0)lamp.Ring(o,.395f,.018f,Brass);
            for(int s=-1;s<=1;s+=2)
            {
                var end=o+Y*y*s;
                m.Oval(end,new V(x*.86f,.065f,x*.86f),d.Wood,7,3);
                lamp.Oval(end-Y*.065f*s,new V(x*.7f,.032f,x*.7f),Ivory,9,3);
            }
            if(group==3||group==5)
            {
                for(int k=0;k<6;k++)
                {
                    V span=X*Cos(k*PI/3)+Z*Sin(k*PI/3);
                    m.Stroke(u=>o+span*x*Sin(PI*u)+Y*y*Cos(PI*u),.014f,.014f,Brass,7,4);
                }
            }
            m.Rod(o-Y*y,o-Y*(y+.243f),.043f,Brass,.016f);
            m.Rod(o-Y*(y+.22f),o-Y*(y+.46f),.036f,d.Bloom,.081f);
        }
    }
}
