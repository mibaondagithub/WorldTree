using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace WorldTree
{
    public sealed partial class Valley
    {
        static readonly Color Gold = Ink(0xffcd70), Copper = Ink(0xc77a4e),
            Timber = Ink(0x744335), Bone = Ink(0xf3e8c9), Jade = Ink(0x387878);

        void Bridge(Batch solid, Batch trim)
        {
            // A continuous swept deck shares the analytic arch with Height.
            for (int i=0;i<50;i++)
            {
                float z = 20+.4f*i;
                V a = new V(-3.8f,Deck(z),z), b = new V(-3.8f,Deck(z+.4f),z+.4f);
                V width = X*7.6f;
                solid.Slab(a,a+width,b+width,b,-Y*.32f, Ink(0xd38c56)*Rand(.79f,1.09f));
                trim.Block(a+width*.5f,7.56f,.012f,.023f,Timber);
                for (int j=0;j<4;j++)
                {
                    V p = V.Lerp(a,b,Rand(.13f,.86f))+Y*.009f+X*Rand(1,6.5f);
                    trim.Tri(p,p+Z*.026f,p+X*Rand(.3f,1.03f),Timber,Copper);
                }
            }
            for (int side=-1;side<=1;side+=2)
            for (int i=0;i<=10;i++)
            {
                float z = 20+2*i;
                V p = new V(3.68f*side,Deck(z),z);
                if (i==0 || i==10) Reserve(p.x,z,.27f,.32f);
                solid.Block(p+Y*.42f,.33f,1.52f,.33f,Timber);
                trim.Block(p+Y*1.11f,.41f,.13f,.41f,Copper);
                trim.Block(p+Y*1.2f,.34f,.07f,.34f,Gold);
                if (i%5==0)
                {
                    solid.Block(p-Y*1.2f,.5f,2.25f,.5f,Timber);
                    trim.Block(p+Y*1.43f,.25f,.4f,.25f,Bone);
                    trim.Block(p+Y*1.66f,.51f,.1f,.51f,Jade);
                }
                if (i==10) continue;
                V q = new V(p.x,Deck(z+2),z+2);
                solid.Beam(p+Y*.93f,q+Y*.93f,.17f,.19f,Copper);
                solid.Beam(p+Y*.34f,q+Y*.34f,.12f,.13f,Timber);
                trim.Beam(p+Y*.36f,q+Y*.92f,.08f,.08f,Gold);
                trim.Beam(p+Y*.92f,q+Y*.36f,.08f,.08f,Gold);
            }
        }

        void Gates(Batch solid, Batch trim)
        {
            foreach (float z in new float[]{ -15, 10, 17 })
            {
                V center = Z*z+Y*3.7f;
                for (int sign=-1;sign<=1;sign+=2)
                {
                    V p = center+X*(6.85f*sign);
                    Reserve(p.x,z,1.31f,1.32f);
                    solid.Block(p-Y*2.5f,1.14f,5,1.26f,Bone);
                    solid.Block(p-Y*3.7f,1.93f,2.1f,1.95f,Ink(0x9ea796));
                    solid.Block(p-Y*2.55f,1.63f,.24f,1.6f,Gold);
                    solid.Block(p-Y*.24f,1.62f,.48f,1.63f,Jade);
                    trim.Block(p-Y*.05f,1.7f,.1f,1.72f,Gold);
                    trim.Block(p-Y*1.45f,.23f,1.94f,1.3f,Jade);
                    trim.Box(p-Y*1.46f,(X+Y)*.36f,(Y-X)*.36f,Z*1.35f,Gold);
                }
                for (int i=0;i<31;i++)
                {
                    float a = PI*i/31, b = PI*(i+1)/31;
                    bool key = i==15;
                    solid.Arc(center,key?5.86f:6.28f,key?7.96f:7.42f,a,b,1.21f,
                        key?Jade:Bone*Rand(.88f,1.03f));
                    trim.Arc(center,6.37f,6.53f,a,b,1.26f,Jade);
                    trim.Arc(center,7.16f,7.25f,a,b,1.27f,Gold);
                    if (i%3==0) trim.Arc(center,6.63f,7.04f,a+.038f,b-.038f,1.3f,Gold);
                }
                trim.Box(center+Y*6.81f,(X+Y)*.32f,(Y-X)*.32f,Z*1.39f,Gold);
            }

            // A compass rose on the summit, open on the valley side.
            for (int i=0;i<32;i++)
            {
                float angle = PI*i/16;
                V a = Summit(angle-.062f,2.7f), b = Summit(angle+.062f,2.7f);
                trim.Tri(a,b,Summit(angle,i%4==0?.52f:2.23f),i%4==0?Gold:Bone,Jade,true);
                if (i>16 || i==8 || i%4!=0) continue;
                V p = Summit(angle,3.8f);
                Reserve(p.x,p.z,.73f,.73f);
                solid.Block(p,.78f,1.48f,.78f,Slate);
                trim.Block(p+Y*.77f,.88f,.12f,.88f,Copper);
                trim.Block(p+Y*.91f,.57f,.19f,.57f,Bone);
            }

            // Break up the two trails with old inlaid pavers and pieces of stone.
            var tileSeed=new System.Random(2035);
            float R(float a,float b)=>Lerp(a,b,(float)tileSeed.NextDouble());
            for(float z=-20;z<86;z+=R(.72f,1.18f))
            {
                if(z>19&&z<41 || Abs(z-Beta.Ridge.z)<3.9f)continue;
                bool north=z>40;
                if(R(0,1)<(north?.21f:.37f))continue;
                float x=Road(z)+R(-.38f,.38f);
                Color stone= north?Color.Lerp(Ink(0x70959c),Ink(0xb9c6bc),R(.21f,.77f))
                    :Color.Lerp(Ink(0xcfa770),Ink(0xffebb8),R(.32f,.83f));
                float span=R(.31f,.77f),edge=R(-.34f,.34f);
                Sliver(x,z,span,R(.16f,.34f),edge,stone);
                int side=R(0,1)<.5f?-1:1;
                Sliver(x+side*(span+.29f),z+R(-.17f,.17f),R(.1f,.26f),R(.09f,.24f),R(-.31f,.31f),stone*.87f);
                if(R(0,1)>.47f)
                    Sliver(x-side*(span+.28f),z-.13f,.18f,.15f,0,stone*.93f);
                void Sliver(float px,float pz,float w,float h,float angle,Color wash)
                {
                    V top=new V(px,Height(px,pz)+.029f,pz);
                    V corner=V.zero,first=V.zero;
                    for(int j=0;j<=7;j++)
                    {
                        float a=j*PI*2/7+angle;
                        float q=px+w*Cos(a)*R(.71f,1.14f);
                        float s=pz+h*Sin(a)*R(.75f,1.19f)+angle*(q-px)*.32f;
                        V point=new V(q,Height(q,s)+.017f,s);
                        if(j==0)first=point;
                        else
                        {
                            if(j==7)point=first;
                            trim.Tri(top,point,corner,wash*R(.94f,1.04f),wash*.91f);
                        }
                        corner=point;
                    }
                }
            }
            foreach(float z in new[]{-11f,.2f,9f,18f,43f,53f,65f,74f})
            {
                var tone=z<20?Jade:Slate;
                float x=Road(z);
                for(int j=0;j<32;j++)
                {
                    if(j%8==0) continue;
                    float a=j*PI/16,b=(j+1)*PI/16;
                    trim.Quad(Tile(x,z,a,.7f),Tile(x,z,b,.7f),Tile(x,z,b,.745f),Tile(x,z,a,.745f),j%8==4?Gold:tone);
                }
                for(int j=0;j<4;j++)
                {
                    float a=j*PI/2;
                    trim.Tri(Tile(x,z,a-.18f,.24f),Tile(x,z,a,.81f),Tile(x,z,a+.18f,.24f),tone,Gold,true);
                }
            }
        }

        V Summit(float a, float r)
        {
            V p = Beta.Ridge + (X*Cos(a)+Z*Sin(a))*r;
            return p+Y*(Height(p.x,p.z)+.042f);
        }

        V Tile(float x, float z, float angle, float radius)
        {
            x += 1.18f*Cos(angle)*radius;
            z += .83f*Sin(angle)*radius;
            return new V(x,Height(x,z)+.054f,z);
        }
    }
}
