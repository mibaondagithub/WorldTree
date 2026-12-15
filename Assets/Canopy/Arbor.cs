using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    // The star chart uses the book's stable, field-major indices. One lantern per lesson.
    internal sealed class Arbor
    {
        internal readonly Transform root;
        readonly V[] points=new V[Canopy.Leaves];
        readonly Carving craft=new Carving();
        readonly Material light;
        Transform route;
        readonly int[] hues={0x73f1ce,0xffaa71,0x8ae7ff,0xffdb6a,0xff95ae,0xcfacf6};
        static readonly V up=V.up;
        static V Dir(float a)=>new V(Sin(a),0,-Cos(a));
        static float Axis(int field)=>(field+.5f)*2*PI/Canopy.Count;
        public float Yaw(int n)
        {
            V p=points[n];
            return -Atan2(p.x,-p.z)*Rad2Deg;
        }
        public V At(int n)=>points[n]+root.position;
        static V Root(float h)=>new V(.53f*Sin(6.5f*h),-6.21f+h*11.4f,.38f*Cos(7*h));
        static V Bough(int g,float u)
        {
            float a=Axis((Canopy.Bounds[g]+Canopy.Bounds[g+1]-1)/2);
            return V.Lerp(Root(.122f),Dir(a)*3.61f-up*3.54f,u)+Sin(u*PI)*(.42f*Dir(a+1.42f)-up*.55f);
        }
        static V Shoot(int f,int g,float v)
        {
            float a=Axis(f)+.252f*(v-.52f);
            float y=-2.78f+v*6.79f+.62f*Cos(g*1.82f)+.24f*Sin(f*1.63f+v);
            return Dir(a)*(4.83f+2.07f*Sin(v*1.96f)+.32f*Cos(f*1.47f))+up*y;
        }
        public Arbor(Transform holder,Palette pal)
        {
            root=new GameObject("知の星図").transform;
            root.SetParent(holder,false);root.localPosition=up*500;
            light=pal.Glow("FFFFFF");
            for(int i=0;i<9;i++)
            {
                float a=i*2*PI/9;
                craft.Stroke(t=>Root(t)+Dir(a+4*t)*(.64f*(1-t)+.076f),.31f,.043f,i%2==0?0x715584:0x5b5579,24);
                craft.Stroke(t=>Root(.02f)+Dir(a+.64f*t)*4.1f*t-up*(t*.65f-.24f*Sin(t*PI)),.26f,.027f,0xb68977);
                V end=Root(.75f)+Dir(a)*2.64f+up*(1.52f+.43f*Sin(i*43));
                craft.Stroke(t=>V.Lerp(Root(.75f),end,t)-up*.48f*Sin(t*PI),.115f,.034f,0x91778d);
                craft.Leaf(end,end+Dir(a)*.73f+up*.85f,up*.31f,Dir(a+1.57f)*.39f,up*.042f,0x6c8599,0x94decf);
            }
            for(int g=0;g<6;g++)
                craft.Stroke(t=>Bough(g,t),.39f,.133f,0x906579,13);
            for(int f=0;f<Canopy.Count;f++)
            {
                int g=0;while(f>=Canopy.Bounds[g+1])g++;
                V r=Bough(g,1);
                craft.Stroke(t=>V.Lerp(r,Shoot(f,g,0),t)-up*.29f*Sin(t*PI),.068f,.043f,0xc08e75);
                craft.Stroke(t=>Shoot(f,g,t),.042f,.019f,0xe6c493,16,5);
                for(int h=0;h<8;h++)points[f*8+h]=Shoot(f,g,h/7f);
                float angle=Axis(f);
                V p=points[f*8+7];
                craft.Leaf(p,p+Dir(angle+.66f)*.69f+up*.77f,-Dir(angle)*.27f,Dir(angle+1.57f)*.18f,up*.029f,0x467584,hues[g],6);
            }
            craft.Finish(root,pal.Paint(Color.white),"星を支える六本の枝");
            for(int i=0;i<3;i++)craft.Ring(up*(-6.71f+i*.04f),4.43f+i*.23f,i==1?.019f:.008f,0xeaba83,true);
            for(int f=0;f<Canopy.Count;f++)
            {
                int g=0;while(f>=Canopy.Bounds[g+1])g++;
                craft.Pearl(Dir(Axis(f))*4.66f-up*6.67f,.07f,hues[g],6);
                for(int h=0;h<8;h++)
                {
                    V p=points[f*8+h];
                    craft.Oval(p,new V(.123f,.184f,.123f)*(h==7?1.28f:1f),hues[g],7,4);
                    craft.Pearl(p+up*.21f,.044f,0xfff0af,5);
                }
            }
            craft.Oval(Root(1),new V(.38f,.94f,.38f),0xffcc7a,7,3);
            craft.Ring(Root(1),.76f,.021f,0xffebbf,true);
            craft.Finish(root,light,"三百三十六の灯");
        }
        public void Refresh(int n,Canopy data,BranchBook book)
        {
            if(route)
            {
                Object.Destroy(route.GetComponent<MeshFilter>().sharedMesh);
                Object.Destroy(route.gameObject);
            }
            for(int i=0;i<points.Length;i++)
            {
                if(!book.Seen(i)&&!book.Read(i)&&book.Score(i)==0&&!book.NeedsReview(i))continue;
                int ink=book.NeedsReview(i)?0xff7967:book.Mastered(i)?0xffed86:book.Score(i)>0?0x63fadb:0xe2fff1;
                craft.Oval(points[i],new V(.225f,.056f,.225f),ink,8,2);
            }
            for(int k=n/8*8;k<n/8*8+7;k++)craft.Rod(points[k],points[k+1],.053f,0xffe4a4);
            V a=points[n], b=points[data.Bridge(n)];
            V Mid(float u)=>V.Lerp(a,b,u)+up*Sin(u*PI)*Min(2.66f,(a-b).magnitude*.52f);
            if(book.Bridged(n))craft.Stroke(Mid,.044f,.03f,0xffed9d,31,6);
            else for(int i=1;i<28;i++)craft.Pearl(Mid(i/28f),.046f,0xffdda1,5);
            craft.Ring(a,.32f,.034f,0xffecbb,true);
            craft.Ring(b,.29f,.027f,0x84ffea,true);
            route=craft.Finish(root,light,"分野を結ぶ星の道");
        }
    }
}
