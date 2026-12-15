using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace WorldTree
{
    public sealed partial class Valley
    {
        static readonly Color Slate = Ink(0x42648d), Foam = Ink(0xe0fff4);

        void Mill(Batch stone, Batch trim, Transform parent, Material wash)
        {
            V axle = Beta.Mill+Y*6.57f;
            var rotor = new Batch();
            for (int i=0;i<48;i++)
            {
                float a = PI*i/24, b = PI*(i+1)/24;
                V r = Polar(a), t = Polar(a+PI*.5f);
                for (int side=-1;side<=1;side+=2)
                {
                    V p = Z*(side*.91f);
                    rotor.Arc(p,4.45f,5,a,b,.22f,i%2==0?Copper:Ink(0xdc9055));
                    rotor.Arc(p,4.82f,4.93f,a,b,.27f,Gold);
                    rotor.Arc(p,2.04f,2.25f,a,b,.17f,Copper);
                    if (i%4!=0) continue;
                    rotor.Box(p+r*2.55f,r*4.45f,t*.26f,Z*.19f,Timber);
                    rotor.Box(p+r*2.52f,r*4.16f,t*.088f,Z*.235f,Gold);
                    rotor.Box(p+r*4.63f,r*.21f,t*.21f,Z*.34f,Gold);
                }
                if (i%2==0)
                {
                    rotor.Box(r*4.95f,r*.88f,t*.18f,Z*1.87f,Ink(0xa65035));
                    rotor.Box(r*5.34f,r*.09f,t*.23f,Z*1.99f,Copper);
                }
                rotor.Arc(V.zero,.34f,1.01f,a,b,2.3f,Copper);
                rotor.Arc(V.zero,.76f,.88f,a,b,2.42f,Gold);
                rotor.Arc(V.zero,.28f,.53f,a,b,2.56f,Jade);
            }
            rotor.Block(V.zero,.61f,.61f,2.74f,Gold);
            wheel = rotor.Finish(parent,wash,"銅の水車");
            wheel.localPosition = axle;
            stone.Block(axle+Z*1.93f,.56f,.56f,3.7f,Timber);
            for (int s=-1;s<=1;s+=2)
                stone.Beam(axle+Z*1.85f,axle+Z*1.85f+X*(s*1.38f)-Y*8.8f,.57f,.62f,Timber);

            for (int i=0;i<=4;i++)
            {
                float x = 13.5f + i*7;
                V p = new V(x,5,54);
                Reserve(x,54,1.48f,1.58f);
                stone.Block(p-Y*3.7f,1.53f,7.4f,2.11f,Slate);
                stone.Block(p-Y*.28f,2.14f,.56f,2.44f,Copper);
                if (i==4) break;
                for (int j=0;j<17;j++)
                    stone.Arc(p+X*3.5f,2.74f,3.58f,PI*j/17,PI*(j+1)/17,2,
                        Color.Lerp(Slate,Ink(0xaec6ce),Rand(.28f,.73f)));
                stone.Block(p+X*3.5f+Y*4,7,1.12f,2.32f,Slate);
                trim.Block(p+X*3.5f+Y*3.71f,7,.18f,2.44f,Copper);
                trim.Block(p+X*3.5f+Y*4.59f,7,.14f,1.83f,Ink(0x6fcede));
            }
            stone.Block(new V(12.85f,9,54),1.3f,1.12f,2.32f,Slate);
            trim.Block(new V(12.85f,9.59f,54),1.3f,.14f,1.83f,Ink(0x6fcede));
        }

        void Canal(Transform parent, Material wash)
        {
            var river = new Batch();
            var lines = new Batch();
            var froth = new Batch();
            for (int x=-47;x<47;x++)
            for (int z=20;z<40;z++)
            {
                float depth = Ease(10,5,Abs(z-30));
                Color c = Color.Lerp(Ink(0x65cace),Ink(0x387aab),depth*.72f+.17f*Cos(.8f*x+2*z)+Rand(0,.12f));
                V p = new V(x,Water,z);
                river.Quad(p,p+Z,p+Z+X,p+X,c);
            }
            river.Block(new V(10.25f,Water-.05f,48.4f),9,.1f,16.8f,Ink(0x529fbe));
            for (int i=0;i<490;i++)
            {
                V p = new V(Rand(-44,44),Water+Rand(.016f,.057f),Rand(20.23f,39.77f));
                float length = Rand(.21f,1.71f);
                lines.Tri(p,p+Z*Rand(.024f,.123f),p+X*length,Foam,Ink(0x80dee0));
            }
            for (int side=-1;side<=1;side+=2)
            for (int i=-42;i<42;i++)
            {
                if (side>0 && i>=6 && i<15) continue;
                V bank = new V(i+.5f,-1,30+10*side);
                river.Block(bank,1,2,.04f,Ink(side<0?0x838f78:0x57748a)*Rand(.79f,1.06f));
                river.Block(bank+Y*.85f,1,.29f,.21f,Ink(side<0?0x9fb558:0x89ae99));
                froth.Block(bank-Y*.36f-Z*(side*.13f),Rand(.5f,1.6f),.04f,Rand(.18f,.55f),Foam);
            }
            // Short tapered returns close the exposed cuts at the race mouth.
            foreach (float x in new float[]{6,14.5f})
            {
                V a = new V(x,Land(x,40),40), b = new V(x+.5f,Land(x+.5f,40),40);
                river.Quad(a,b,new V(b.x,-2.2f,40),new V(a.x,-2.2f,40),Slate);
            }
            var falls = new Batch();
            for (int i=0;i<14;i++)
            {
                float z = 53.09f+i*.13f;
                Color c = Color.Lerp(Ink(0x53a8d2),Foam,Rand(.14f,.89f));
                river.Beam(new V(12.25f,9.6f,z),new V(11.96f,9.24f,z),.19f,.14f,c);
                river.Block(new V(11.96f,4,z),.2f,10.66f,.14f,c);
                for (int j=0;j<11;j++)
                    falls.Block(new V(11.85f,j-.87f+.19f*Sin(i*4),z),.033f,.49f,.052f,Foam);
            }
            for (int i=0;i<96;i++)
            {
                V p = new V(Rand(6.6f,13.1f),Water+.055f, Rand(41,55.5f));
                froth.Block(p,Rand(.28f,1.28f),.033f,.076f,Foam);
            }
            for (int i=0;i<56;i++)
            {
                V p = new V(Rand(11.09f,12.67f),Water+Rand(.02f,.38f),Rand(52.3f,55.36f));
                froth.Box(p,(X+Y)*.27f,(Y-X)*.31f,Z*.38f,Foam);
            }
            river.Finish(parent,wash,"水路");
            streaks = lines.Finish(parent,wash,"さざ波");
            eddies = froth.Finish(parent,wash,"白波");
            spray = falls.Finish(parent,wash,"滝");
        }
    }
}
