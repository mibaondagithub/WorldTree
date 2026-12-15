using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    public sealed partial class Journey
    {
        readonly Transform[] wings=new Transform[2], fins=new Transform[2], eyes=new Transform[4];
        Transform carpTail, carpCrown, leafCrown;
        const int Sea=0x206fb4, Azure=0x63cfea, Moon=0xc9f8ff, GoldThread=0xffc653;
        void BuildFinsAndLeaves(Material mat,Material gleam)
        {
            var m=new Carving();
            // The owl's hood and cheek disks share the blue-green of the arches.
            m.Oval(V.zero,new V(.596f,.622f,.525f),0x126857,23,17);
            m.Oval(-Z*.243f-Y*.166f,new V(.473f,.451f,.342f),0xd0eaa4,20,14);
            m.Oval(Y*.263f,new V(.572f,.399f,.46f),0x48864b,18,10);
            m.Rod(Y*.632f,Y*.744f+X*.071f,.065f,0x965622,.034f);
            m.Pearl(Y*.665f,.114f,0xb77637);
            for(int s=-1;s<=1;s+=2)
            {
                V cheek=X*.217f*s+Y*.116f-Z*.399f;
                m.Oval(cheek,new V(.249f,.255f,.157f),0xfff7d4,21,15);
                for(int k=0;k<3;k++)
                {
                    var vein=X*s*(.28f+.045f*k)-Z*(.54f-.018f*k)-Y*.016f;
                    m.Rod(vein,vein+X*s*.027f+Y*.043f,.009f,0xed7956,.004f);
                    var feather=X*s*(.16f+.065f*k)-Y*(.18f+.113f*k)-Z*(.437f-.075f*k);
                    m.Leaf(feather+Y*.083f,feather+X*s*.132f-Y*.172f,-Z*.043f,X*.113f,Z*.071f,0x236c53,0xa3c668);
                }
                m.Stroke(t=>new V(s*(.004f+.511f*t),.482f-.19f*t+.042f*Sin(4*t),-.436f+.203f*t*t),.012f,.01f,GoldThread,12,6);
                m.Stroke(t=>new V(s*(.021f+.412f*t),-.269f+.109f*t*t,-.576f+.212f*t*t),.018f,.009f,GoldThread,12,6);
                for(int k=0;k<3;k++)m.Oval(new V(s*(.204f+k*.043f),-.553f,-.248f+.019f*k),
                    new V(.037f,.052f,.092f),0xffab42,9,5);
            }
            m.Rod(Y*.104f-Z*.556f,-Z*.69f-Y*.04f,.083f,0xf9a83c,.006f);
            m.Charm(-Z*.48f+Y*.371f,.044f,.069f,GoldThread);
            m.Pearl(-Y*.27f-Z*.58f,.055f,GoldThread);
            m.Pearl(-Y*.286f-Z*.63f,.031f,0x29afa5);
            var owl=guardians[0]=m.Finish(world,mat,"木の葉フクロウ");
            for(int s=-1;s<=1;s+=2)
            {
                V tip=(X*.43f*s+Y*.336f+Z*.064f);
                m.Leaf(V.zero,tip,-Z*.056f,(Y*.10f-X*s*.092f),Z*.041f,0x71952e,0xcfea4b);
                m.Stroke(t=>tip*t-Z*.083f*Sin(t*PI),.012f,.004f,0xffe187);
                for(int j=0;j<3;j++)
                {
                    V v=new V(s*(.125f+j*.142f),-.068f-.043f*j,-.17f);
                    m.Leaf(v,v+Y*-.147f+X*s*.146f-Z*.129f,-Z*.041f,X*.11f,Z*.062f,0x387932,0x8cbe39);
                }
            }
            leafCrown=m.Finish(owl,mat,"双葉");
            leafCrown.localPosition=Y*.584f;
            for(int k=0;k<2;k++)
            {
                int s=k==0?-1:1;
                for(int j=0;j<6;j++)
                {
                    float a=j*.161f-.37f;
                    V tip=new V(s*(.34f+.16f*Cos(3.5f*a)),a,.024f*j);
                    m.Leaf(-X*s*.062f,tip,-Z*(.091f+.016f*j),Y*.128f,Z*.064f,0x3e8937,j>3?0xecdf46:0xbcd942);
                    m.Leaf(V.zero,tip*.72f,-Z*(.173f+.008f*j),Y*.092f,Z*.058f,0x1b6d47,0x82bd2c);
                }
                wings[k]=m.Finish(owl,mat,"若葉の翼");
                wings[k].localPosition=X*(s*.433f);
                eyes[k]=GlassEyes(m,owl,mat,new V(s*.205f,.124f,-.536f),0x2793a5);
            }
            // Rain carp. The forked tail, moving pectoral fins and barbels read in side view.
            m.Oval(Z*.118f,new V(.461f,.456f,.776f),0x2066b5,24,16);
            m.Oval(-Z*.214f-Y*.102f,new V(.46f,.398f,.536f),0xfff0bc,20,14);
            m.Oval(-Z*.235f+Y*.157f,new V(.41f,.312f,.427f),0x2384ce,20,16);
            for(int s=-1;s<=1;s+=2)
            {
                m.Oval(new V(s*.262f,.067f,-.488f),new V(.173f,.199f,.134f),Pearl,17,10);
                for(int j=0;j<4;j++)
                for(int i=0;i<4;i++)
                {
                    float z=.044f+i*.148f+(j%2)*.064f,y=.242f-j*.125f;
                    float sx=.46f*Sqrt(Clamp01(1-Pow((z-.118f)/.776f,2)-Pow(y/.456f,2)));
                    V a=new V(s*sx*.966f,y,z);
                    m.Oval(a,new V(.055f,.084f,.131f),j==0?0x3157b9:j==1?0x1577c8:j==2?0x2b9ad5:0x8bdac7,9,6);
                    m.Stroke(t=>a+X*s*.052f+Y*(.086f*Cos(PI*t))+Z*(.102f*Sin(PI*t)),.008f,.005f,GoldThread,7,4);
                }
                m.Stroke(t=>new V(s*(.121f+.61f*t),-.117f-.17f*Sin(t*PI*1.27f),-.72f+.268f*t*t),.018f,.006f,0xe18c43,13,6);
                m.Pearl(new V(s*.731f,.014f,-.45f),.024f,GoldThread);
                m.Leaf(Y*.393f+X*s*.04f-Z*.17f,Y*.68f+Z*.435f+X*s*.057f,Y*.143f,Z*.137f,X*.045f,0xf3883c,0xffc84d);
                m.Pearl(X*s*.19f-Y*.105f-Z*.691f,.037f,0xff9978);
            }
            m.Ring(-Z*.743f-Y*.033f,.056f,.013f,0xe68843);
            m.Oval(-Z*.746f-Y*.033f,new V(.045f,.039f,.017f),0x842d3b,10,7);
            m.Charm(Y*.289f-Z*.621f,.055f,.079f,GoldThread);
            var fish=guardians[1]=m.Finish(world,mat,"雨つぶコイ");
            m.Ring(V.zero,.436f,.022f,GoldThread,true);
            m.Ring(V.zero,.379f,.008f,Pearl,true);
            for(int k=0;k<4;k++)m.Pearl(X*.436f*Cos(k*PI/2)+Z*.436f*Sin(k*PI/2),.029f,Pearl);
            carpCrown=m.Finish(fish,gleam,"雫の冠");
            for(int k=0;k<2;k++)
            {
                int s=k==0?-1:1;
                eyes[2+k]=GlassEyes(m,fish,mat,new V(s*.271f,.082f,-.611f),0x695dd9);
                eyes[2+k].localScale=V.one*.86f;
                for(int j=0;j<4;j++)
                {
                    V edge=X*s*(.481f-j*.059f)-Y*(.173f+j*.085f)+Z*(.484f+j*.047f);
                    m.Leaf(V.zero,edge,-Z*.114f+Y*.078f,Y*.102f,X*.048f,Sea,j==1?Moon:Azure);
                    m.Stroke(t=>edge*t+Sin(PI*t)*(-Z*.128f+Y*.096f)+X*s*.037f,.012f,.004f,GoldThread);
                }
                fins[k]=m.Finish(fish,mat,"絹のひれ");
                fins[k].localPosition=X*s*.384f-Y*.109f-Z*.215f;
                for(int j=0;j<4;j++)
                {
                    V edge=Z*(.87f-.05f*j)+Y*s*(.631f-.154f*j);
                    V fold=X*(.11f*Sin(j*1.4f))+Y*s*.221f;
                    m.Leaf(V.zero,edge,fold,Y*.171f,X*.055f,Sea,j==2?Moon:Azure,13);
                    m.Stroke(t=>edge*t+fold*Sin(PI*t)+X*.061f,.011f,.004f,GoldThread,14,5);
                    m.Stroke(t=>edge*t+fold*Sin(PI*t)-X*.061f,.009f,.004f,GoldThread,14,5);
                }
            }
            carpTail=m.Finish(fish,mat,"双月の尾");
            carpTail.localPosition=Z*.743f;
        }

        Transform GlassEyes(Carving m,Transform owner,Material mat,V point,int hue)
        {
            m.Oval(V.zero,new V(.118f,.136f,.056f),0x102945);
            m.Oval(-Y*.032f-Z*.036f,new V(.091f,.098f,.031f),hue);
            m.Oval(Y*.022f-Z*.054f,new V(.068f,.083f,.034f),0x171e3d);
            m.Pearl(Y*.057f-X*.032f-Z*.081f,.031f,Pearl,10);
            m.Pearl(-Y*.045f+X*.046f-Z*.064f,.015f,Pearl,8);
            var eye=m.Finish(owner,mat,"星の瞳");
            eye.localPosition=point;
            return eye;
        }
        void AnimateFinsAndLeaves()
        {
            leafCrown.localRotation=Quaternion.Euler(4*Sin(now*3.3f),0,5*Sin(now*2.9f));
            guardians[1].rotation*=Quaternion.Euler(-4+5*Sin(now*2.3f),-36+14*Sin(now*1.5f),0);
            carpTail.localRotation=Quaternion.Euler(8*Cos(now*3.8f),27*Sin(now*3.87f),0);
            carpCrown.localPosition=Y*(.794f+.055f*Cos(now*2.8f));
            carpCrown.localRotation=Quaternion.Euler(7+6*Sin(now*2),0,-11);
            for(int k=0;k<2;k++)
            {
                int s=k==0?-1:1;
                wings[k].localRotation=Quaternion.Euler(13*Cos(now*5.8f),17*s*Cos(now*4.9f),s*(7+27*Sin(6.4f*now)));
                fins[k].localRotation=Quaternion.Euler(-6+16*Sin(now*3),s*(6+24*Sin(now*4.2f)),0);
                float blink=1-.94f*Clamp01((Sin(2.21f*now+k*3)-.984f)*88);
                for(int i=0;i<2;i++)eyes[2*k+i].localScale=new V(1,blink,1)*(k==1?.86f:1f);
            }
        }
    }
}
