using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    internal sealed partial class Terraces
    {
        static void Roof(Carving m,V p,float r,int color)
        {
            V top=p+Y*r*.64f;
            for(int s=0;s<8;s++)
            {
                float a=s*PI*.25f,b=a+PI*.25f;
                V at=X*Cos(a)+Z*Sin(a),to=X*Cos(b)+Z*Sin(b);
                V pa=p+r*at,pb=p+r*to;
                m.Face(pa,pb,top+r*.18f*to,top+r*.18f*at,color);
                m.Rod(pa,pb,.074f,Brass);
                m.Rod(pa,top+r*.18f*at,.062f,Brass);
            }
            m.Pearl(top,.18f,Brass,8);
            m.Rod(top,top+Y*r*.45f,.09f,Brass,.015f);
        }
        static void House(Carving m,Carving g,V at,Inks ink,int group,int h,int f)
        {
            int wood=ink.Wood,leaf=ink.Leaf;
            m.Block(at-Y*.9f,new V(2.64f,1.05f,2.36f),ink.Stone);
            switch(group)
            {
                case 0:
                    // A white-stone observatory with a polar axis and cut dome.
                    m.Rod(at,at+Y*3.24f,1.78f,0xffeed1,1.67f);
                    m.Oval(at+Y*3.22f,new V(1.99f,.17f,1.99f),wood,12,4);
                    m.Oval(at+Y*3.48f,new V(1.77f,1.9f,1.77f),leaf,14,7);
                    m.Rod(at+Y*4.26f,at+Y*6.35f+Z*2.64f,.32f,wood,.53f);
                    g.Pearl(at+Y*6.35f+Z*2.64f,.41f,ink.Lamp);
                    g.Ring(at+Y*4.2f,2.17f,.05f,Brass,true);
                    break;
                case 1:
                    // Copper bell-house. The open hub leaves the sky visible.
                    for(int i=-1;i<=1;i+=2)
                    {
                        m.Block(at+X*i*1.46f+Y*2.61f,new V(.4f,2.81f,.59f),wood);
                        m.Rod(at+X*i*1.46f+Y*5.33f,at+X*i*1.46f+Y*7.34f,.45f,Brass,.21f);
                    }
                    m.Block(at+Y*5.15f,new V(2.3f,.26f,1.1f),leaf);
                    for(int i=0;i<10;i++)
                    {
                        float a=i*PI*.2f;
                        V c=at+Y*3+Z*.66f;
                        m.Rod(c,c+(X*Cos(a)+Y*Sin(a))*1.85f,.077f,wood);
                        m.Pearl(c+(X*Cos(a)+Y*Sin(a))*1.85f,.251f,Brass,6);
                    }
                    g.Ring(at+Y*3+Z*.66f,1.82f,.145f,0xffbe68);
                    break;
                case 2:
                    // Blue arcade on fluted pillars.
                    for(int i=-1;i<=1;i+=2)
                    {
                        var v=at+Z*i*1.03f;
                        for(int j=-1;j<=1;j+=2)
                        {
                            m.Rod(v+X*j*1.61f,v+X*j*1.61f+Y*3.72f,.32f,Ivory,.2f);
                            m.Oval(v+X*j*1.61f+Y*3.68f,new V(.46f,.28f,.46f),Brass,8,4);
                        }
                        m.Ring(v+Y*3.72f,1.61f,.25f,Ivory,false,.5f);
                        g.Ring(v+Y*3.72f,1.33f,.054f,ink.Lamp,false,.5f);
                    }
                    m.Oval(at+Y*5.56f,new V(2.36f,1,1.76f),leaf,14,6);
                    g.Ring(at+Y*7,.7f,.07f,Brass,false,.72f,.22f);
                    break;
                case 3:
                    // A raised granary and a crown of grain.
                    for(int i=0;i<4;i++)
                    {
                        V p=at+X*(i%2==0?1.62f:-1.62f)+Z*(i>1?1.28f:-1.28f);
                        m.Rod(p,p+Y*2.28f,.17f,wood);
                    }
                    m.Block(at+Y*2.36f,new V(2.2f,1.11f,1.63f),0xc3833c);
                    for(int s=-1;s<=1;s+=2)
                    {
                        m.Face(at+X*3*s+Y*3-Z*2.2f,at+X*3*s+Y*3+Z*2.2f,at+Y*5+Z*2.2f,at+Y*5-Z*2.2f,ink.Wash);
                        for(int i=-2;i<=2;i++)m.Rod(at+Y*5+Z*i,at+X*3*s+Y*3+Z*i,.071f,wood);
                        g.Block(at+Z*s*1.65f+Y*2.44f,new V(.6f,.5f,.06f),Brass);
                    }
                    break;
                case 4:
                    // Stalls and curved strings of market lanterns.
                    for(int i=-1;i<=1;i+=2)
                    {
                        V end=at+X*i*2.15f;
                        m.Rod(end,end+Y*5.8f,.126f,wood);
                        m.Block(at+Z*i*1.17f+Y*1.02f,new V(2,.14f,.49f),wood);
                        for(int k=-3;k<=3;k++)m.Pearl(at+Z*i*1.17f+X*k*.51f+Y*1.25f,.24f,k%2==0?ink.Bloom:Brass,6);
                    }
                    m.Stroke(t=>at+X*(t-.5f)*4.4f+Y*(5.33f-Sin(PI*t)),.055f,.055f,wood);
                    for(int i=-3;i<=3;i++)
                    {
                        V lantern=at+X*i*.55f+Y*(3.91f+.072f*i*i);
                        g.Oval(lantern,new V(.22f,.32f,.22f),i%2==0?0xff7f56:Brass,8,4);
                    }
                    Roof(m,at+Y*2.78f,2.59f,leaf);break;
                default:
                    for(int k=0;k<2+(f+h)%3;k++)
                    {
                        V p=at+Y*2.16f*k;float r=2.9f-.39f*k;
                        m.Block(p+Y,new V(r*.51f,1.08f,r*.51f),wood);
                        for(int i=-1;i<=1;i+=2)
                        {
                            g.Block(p+Z*(.524f*i*r)+Y*1.08f,new V(.36f,.56f,.055f),0xffc578);
                            g.Block(p+X*(.524f*i*r)+Y*1.08f,new V(.055f,.56f,.36f),0xffc578);
                        }
                        Roof(m,p+Y*1.85f,r,leaf);
                    }
                    break;
            }
        }

        void Place(Strip strip,Carving stone,Carving gilt,V origin,int f,int h,Inks ink)
        {
            int group=data.fields[f].group;
            V gate=origin+Z*2.84f,book=gate+X*3.09f;
            stone.Block(book+Y*.18f,new V(.97f,.23f,.69f),ink.Stone);
            stone.Block(book+Y*.55f,new V(.71f,.33f,.44f),ink.Wood);
            stone.Block(book+Y*.97f,new V(.93f,.091f,.58f),Brass);
            stone.Block(book+Y*1.574f,new V(.662f,.606f,.157f),ink.Wood);
            stone.Block(book+Y*1.574f-Z*.145f,new V(.637f,.561f,.032f),Brass);
            stone.Block(book+Y*1.574f-Z*.154f,new V(.592f,.523f,.037f),Oil);
            stone.Block(book+Y*2.19f,new V(.9f,.059f,.291f),ink.Leaf);
            gilt.Block(book+Y*2.235f,new V(.92f,.021f,.319f),Brass);
            stone.Oval(book+Y*2.26f,new V(.836f,.153f,.274f),ink.Wood,9,4);
            for(int i=-1;i<=1;i+=2)
            {
                V tip=book+Y*2.194f+X*(i*.59f);
                stone.Stroke(t=>tip+X*i*t*.437f+Y*t*t*.21f,.113f,.021f,ink.Leaf,6,4);
                gilt.Pearl(tip+X*i*.443f+Y*.22f,.049f,Brass,5);
            }
            for(int s=-1;s<=1;s+=2)
            {
                V pin=book+X*.737f*s;
                stone.Rod(pin,pin+Y*2.14f,.078f,ink.Wood);
                gilt.Pearl(pin+Y*2.21f,.105f,ink.Lamp,6);
            }
            for(int k=0;k<=h;k++)
                gilt.Pearl(book+Y*.55f-Z*.46f+X*(k-h*.5f)*.144f,.055f,Brass,5);
            gilt.Charm(book+Y*2.71f,.147f,.258f,Brass);
            var m=new Carving();
            m.Ring(V.zero,.7f,.042f,Brass);
            for(int i=0;i<6;i++)
            {
                float a=i*PI/3;
                m.Pearl(.7f*(X*Cos(a)+Y*Sin(a)),.083f,Ivory,5);
            }
            m.Charm(V.zero,.19f,.39f,Ivory);
            var seal=strip.seals[h]=m.Finish(strip.root,lamp,"転移の印");
            seal.localPosition=book+Y*2.80f;
            V left=gate-X*3.09f;
            stone.Oval(left,new V(1.05f,.195f,.9f),ink.Stone,12,4);
            gilt.Ring(left+Y*.112f,.941f,.032f,Brass,true);
            m.Oval(V.zero,new V(.66f,.59f,.48f),ink.Leaf,14,8);
            m.Oval(-Z*.374f-Y*.08f,new V(.527f,.369f,.14f),Ivory,13,6);
            for(int s=-1;s<=1;s+=2)
            {
                V eye=X*.218f*s-Z*.491f;
                m.Oval(eye,new V(.084f,.13f,.045f),Oil,8,5);
                m.Pearl(eye+Y*.043f-Z*.039f,.026f,Ivory,6);
                V baseEar=X*.36f*s+Y*.37f;
                float width=group==1?.253f:group==5?.08f:.17f;
                float height=group==2?.55f:group==1?.207f:.297f;
                m.Oval(baseEar+Y*height*.43f,new V(width,height,.119f),ink.Leaf,8,5,-19*s);
                m.Oval(baseEar+Y*height*.46f-Z*.055f,new V(width*.61f,height*.77f,.101f),ink.Bloom,8,5,-19*s);
                if(group==0||h>=6)
                {
                    V end=baseEar+Y*.61f+X*s*.24f;
                    m.Rod(baseEar,end,.069f,Brass,.022f);
                    m.Rod(baseEar+Y*.29f+X*s*.117f,end-X*s*.22f,.043f,Brass,.02f);
                }
                m.Oval(X*s*.55f-Y*.24f,new V(.247f,.12f,.19f),ink.Bloom,9,4,24*s);
                m.Pearl(X*s*.37f-Y*.102f-Z*.463f,.067f,0xf69675,7);
            }
            m.Pearl(-Z*.519f-Y*.102f,.053f,Oil,8);
            m.Charm(-Z*.435f+Y*.26f,.071f,.128f,Brass);
            m.Pearl(-Y*.509f-Z*.24f,.131f,Brass,9);
            if(h>2)m.Ring(Y*.93f,.43f,.028f,Brass,true);
            strip.spirits[h]=m.Finish(strip.root,paint,"問いの木霊");
            strip.spirits[h].localPosition=left+Y;
            if(h==0||h==3||h==7)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    V pillar=gate+X*4.76f*s;
                    stone.Rod(pillar-Y*.26f,pillar+Y*(4.78f+h*.24f),.216f,ink.Wood,.159f);
                    stone.Oval(pillar+Y*(4.51f+h*.24f),new V(.4f,.12f,.33f),Brass,9,4);
                    gilt.Pearl(pillar+Y*(4.93f+h*.24f),.218f,ink.Lamp);
                }
                V c=gate+Y*(4.43f+h*.24f);
                stone.Stroke(t=>c+X*(t-.5f)*10.88f+Y*(.38f*Cos(t*PI*2)),.13f,.13f,ink.Wood,15,8);
                gilt.Stroke(t=>c+X*(t-.5f)*10.88f+Y*(.38f*Cos(t*PI*2)+.141f),.038f,.038f,Brass,15,5);
                for(int k=-3;k<=3;k++)
                {
                    V tail=c+X*k*1.19f+Y*(Abs(k)*.174f-.61f);
                    stone.Rod(tail+Y*.28f,tail-Y*.21f,.026f,Brass);
                    gilt.Oval(tail-Y*.22f,new V(.112f,.19f,.112f),k%2==0?ink.Lamp:Brass,7,4);
                }
            }
            // Only one crest mesh per field. The little inlaid copy is static,
            // so a traveler can read it even when the rotating landmark is edge-on.
            var wheel=strip.wheels[h]=h==0?Emblem(strip.root,f,h,ink):
                Object.Instantiate(strip.wheels[0],strip.root,false);
            var stamp=Object.Instantiate(wheel,strip.root,false);
            stamp.localPosition=book+Y*1.582f-Z*.24f;
            stamp.localScale=new V(.376f,.373f,.063f);
            wheel.localPosition=origin+new V((h%2==0?1:-1)*8.17f,4.64f+h*.48f,4.5f);
            wheel.localScale=V.one*(.97f+h*.118f);
        }
    }
}
