using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;
namespace WorldTree
{
    public sealed partial class Valley
    {
        Transform orrery, sphere, needle, bronze;
        V dialBase;
        static V CirclePoint(float theta) => X*Cos(theta)+Y*Sin(theta);
        static V RingPoint(float theta) => X*Cos(theta)+Z*Sin(theta);
        static readonly Color
            CopperLeaf=Ink(0xe19757), Milk=Ink(0xfff3d0), Deep=Ink(0x254774),
            Teal=Ink(0x217f85), Lapis=Ink(0x3d7cbd), NightBlue=Ink(0x273f6e);

        // Silk pennants are pinned at the bar. Vertex alpha weights the gust.
        static void Silk(Batch cloth,V hook,float width,float length,bool river,int mirror)
        {
            const int steps=15;
            int ix=0;
            for(int j=0;j<=steps;j++)
            {
                float t=j/(float)steps;
                for(int i=0;i<=8;i++)
                {
                    float u=(i-4)*.25f;
                    V v=hook+.5f*width*u*X+X*(mirror*length*.16f*t*t)+
                        Z*(length*.144f*t*Sin(t*6+2*u))+Y*(-length*t-.33f*width*t*t*(1-Abs(u)));
                    Color body=Color.Lerp(river?NightBlue:Teal,river?Lapis:Ink(0x67cfa1),t);
                    if(i==0 || i==8 || j==0 || j==14 || Abs(i-4)+Abs(j-6)==3)body=Gold;
                    else if(j==6 && i==4)body=Milk;
                    else if(j==11&&Abs(i-4)<2)body=Foam;
                    body.a=t;
                    ix=cloth.Add(v,body);
                    if(i==0||j==0)continue;
                    cloth.Face(ix-10,ix,ix-1);
                    cloth.Face(ix-10,ix-9,ix);
                }
            }
        }
        void SummitArt(Batch stone,Batch trim,Transform parent,Material wash)
        {
            var cloth=new Batch();
            var metal=new Carving();
            // Surveyor's instruments at the summit. The center stays open to walkers.
            V hub=Z*84.6f+Y*(Height(0,84.6f)+2.97f);
            for(int side=-1;side<=1;side+=2)
            {
                V foot=Z*83.2f+X*(4.79f*side);
                Reserve(foot.x,foot.z,1.04f,.98f);
                foot.y=Height(foot.x,foot.z);
                V top=foot+Y*5.87f;
                stone.Block(foot+Y*.37f,1.31f,1.52f,1.39f,Deep);
                trim.Block(foot+Y*.998f,1.43f,.16f,1.49f,CopperLeaf);
                stone.Block(foot+Y*2.48f,.74f,4.96f,.75f,Slate);
                for(int s=-1;s<=1;s+=2)
                {
                    trim.Block(foot+Y*2.68f+Z*s*.37f,.27f,3.14f,.08f,Deep);
                    trim.Block(foot+Y*2.68f+Z*s*.416f,.057f,2.98f,.041f,Gold);
                }
                for(int n=0;n<4;n++)
                    trim.Block(foot+Y*(4.3f+n*.19f),.9f+.16f*n,.21f,.9f+.16f*n,n%2==0?CopperLeaf:NightBlue);
                trim.Block(top-Y*.78f,1.59f,.127f,1.59f,Gold);
                metal.Rock(top-Y*.28f,new V(.55f,.61f,.55f),0x397db7,.91f);
                metal.Rod(top+Y*.14f,top+Y*1.82f,.49f,0x246176,.024f);
                metal.Pearl(top+Y*1.71f,.136f,0xffc565);
                metal.Ring(top-Z*.61f+Y*.54f,.94f,.046f,0xdeb262);
                for(int j=-1;j<=1;j+=2)
                {
                    V start=foot+Y*.2f+X*.66f*j;
                    metal.Stroke(t=>start+Y*(2.87f*t)+X*(.24f*Sin(PI*t)-.33f*t)*j,.096f,.018f,0xffc06e);
                }
                for(int ring=0;ring<2;ring++)
                {
                    V from=top-Y*(1.47f+ring*.5f);
                    metal.Stroke(t=>V.Lerp(from,hub+X*(1.51f*side),t)-Y*(1.25f*Sin(PI*t)),.045f,.026f,0xf3b45c,16,5);
                }
                V arm=top-Y*1.17f-X*(.19f*side)-Z*.57f;
                trim.Beam(arm,arm+X*(side*2.32f),.09f,.09f,Gold);
                Silk(cloth,arm+X*(side*1.4f),1.46f,3.88f,true,side);
                // A small lantern on either side of the approach.
                V lamp=new V(side*3.8f,Height(side*3.8f,79)+.91f,79);
                metal.Ring(lamp+Y*.56f,.37f,.035f,0xe99652);
                metal.Pearl(lamp+Y*.56f,.16f,0xffed98);
                metal.Rod(lamp,lamp+Y*.33f,.09f,0xa46349);
                foreach(float z in new[]{-15f,10f,17f})
                {
                    V pin=new V(side*6.9f,3.72f,z-.74f);
                    trim.Beam(pin,pin-X*side*2.23f,.11f,.11f,CopperLeaf);
                    Silk(cloth,pin-X*(side*1.39f),.97f,z==10?2.29f:1.86f,false,-side);
                    metal.Pearl(pin-X*side*2.265f,.109f,0xffd272);
                    for(int j=0;j<3;j++)
                    {
                        V a=new V(side*(4.39f+j*.58f),3.69f+Sqrt(6.32f*6.32f-Pow(4.39f+j*.58f,2)),-.66f+z);
                        V b=a-Y*(.711f+.59f*Sin(1+j));
                        metal.Rod(a,b,.021f,0xf4a549);
                        metal.Charm(b,.1f,.24f,0xffd379);
                    }
                }
            }
            metal.Finish(parent,wash,"風見の塔と鈴");
            var dress=new Material(wash);
            dress.SetFloat("_Drift",1.18f);
            cloth.Finish(parent,dress,"風を測る吹流し");

            metal.Ring(V.zero,1.89f,.082f,0x345c84);
            metal.Ring(V.zero,1.81f,.048f,0xffb862);
            metal.Ring(V.zero,1.984f,.033f,0xe8a965);
            for(int i=0;i<36;i++)
            {
                V u=CirclePoint(i*2*PI/36);
                metal.Rod(u*1.96f,u*(i%3==0?1.58f:1.76f),i%3==0?.033f:.016f,0xffde8b);
                if(i%9==0)metal.Pearl(u*2,.131f,0xffe7b4);
            }
            orrery=metal.Finish(parent,wash,"時の軌道");
            orrery.position=dialBase=hub;
            metal.Ring(V.zero,1.5f,.071f,0xe8a568);
            metal.Ring(V.zero,1.36f,.031f,0xffefd1);
            metal.Pearl(X*1.455f,.214f,0x3975ad);
            metal.Pearl(-X*1.455f,.118f,0xfff1bf);
            sphere=metal.Finish(orrery,wash,"水の軌道");
            metal.Ring(V.zero,1.16f,.056f,0x285788,true);
            metal.Ring(V.zero,1.072f,.014f,0xffffbf,true);
            metal.Pearl(-Z*1.14f,.171f,0xff9940);
            bronze=metal.Finish(orrery,wash,"日の軌道");
            metal.Pearl(V.zero,.483f,0x46d5cf,22);
            metal.Ring(V.zero,.579f,.042f,0xffde82,true);
            metal.Ring(V.zero,.579f,.021f,0xfff6c9);
            for(int i=-1;i<=1;i+=2)metal.Rod(Y*(i*.33f),Y*(i*1.241f),.213f,0xf8c164,.01f);
            needle=metal.Finish(orrery,wash,"峠の時針");
        }
        public void ClearPassage(V traveller)
        {
            // Raise the orbital display before the traveller passes under it.
            float z=Abs(traveller.z-dialBase.z);
            float x=Abs(traveller.x-dialBase.x);
            orrery.position=dialBase+Y*(2.48f*Ease(5.4f,1.9f,z)*Ease(6.2f,2.6f,x));
        }
        void TurnInstruments(float t)
        {
            orrery.localRotation=Quaternion.Euler(0,13*Sin(t*.43f),0);
            sphere.localRotation=Quaternion.Euler(44+19*Sin(t*.38f),6,15*t);
            bronze.localRotation=Quaternion.Euler(-23,26*t,29);
            needle.localRotation=Quaternion.Euler(0,t*48,-22);
        }
    }
}
