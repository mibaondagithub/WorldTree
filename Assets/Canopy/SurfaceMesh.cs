using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    internal partial class Carving
    {
        public int Vertices=>p.Count;
        public void Face(V a,V b,V d,V e,int color)
        {
            var normal=V.Cross(b-a,d-a).normalized;
            int j=p.Count;
            var ink=Col(color);
            Add(a,normal,ink);Add(b,normal,ink);Add(d,normal,ink);Add(e,normal,ink);
            idx.Add(j);idx.Add(j+1);idx.Add(j+2);
            idx.Add(j+2);idx.Add(j+3);idx.Add(j);
        }
        public void Block(V center,V half,int pigment,float angle=0)
        {
            var q=Quaternion.Euler(0,angle,0);
            V x=q*X*half.x,y=Y*half.y,z=q*Z*half.z;
            void Side(V a,V b,V c)=>Face(center+a-b-c,center+a+b-c,center+a+b+c,center+a-b+c,pigment);
            Side(y,z,x);Side(-y,x,z);
            Side(x,y,z);Side(-x,z,y);
            Side(z,x,y);Side(-z,y,x);
        }
        public System.Collections.Generic.IEnumerable<int> Mountain(int index,Terraces.Inks ink)
        {
            int j=p.Count;
            const int nx=40,nz=170;
            for(int k=0;k<=nz;k++)
            {
                if(k>0&&k%5==0)yield return 0;
                float z=Lerp(-10,7*Terraces.Pace+12,k/(float)nz);
                float bound=Terraces.Edge(index,z);
                for(int i=0;i<=nx;i++)
                {
                    float t=(i/(float)nx*2-1);
                    float x=t*bound;
                    float h=Terraces.Height(index,x,z);
                    float light=PerlinNoise(100+x*.19f+index*9,200+z*.156f);
                    float wash=PerlinNoise(100+x*.077f+index,50+z*.046f);
                    var c=Color.Lerp(Col(ink.Grass),Col(ink.Wash),wash*.85f+light*.3f-.12f);
                    float q=Clamp01((z-45)/125);
                    c=Color.Lerp(c,Col(ink.Cloud),q*(.25f+light*.31f));
                    float path=Min(Abs(x-.61f*Sin(z*.29f)),Abs(z-Terraces.Highest(z)*Terraces.Pace));
                    float lane=SmoothStep(0,1,InverseLerp(2.52f,1.08f,path+light*.6f));
                    c=Color.Lerp(c,Col(ink.Sand),lane*.95f);
                    c=Color.Lerp(c,Col(ink.Stone),SmoothStep(0,1,InverseLerp(.87f,1,Abs(t)))*.7f);
                    float dx=Terraces.Height(index,x-.2f,z)-Terraces.Height(index,x+.2f,z);
                    float dz=Terraces.Height(index,x,z-.2f)-Terraces.Height(index,x,z+.2f);
                    Add(new V(x,h,z),new V(dx,.4f,dz),c*(.855f+.25f*light));
                    if(i==nx||k==nz)continue;
                    int a=j+k*(nx+1)+i,b=a+nx+1;
                    idx.Add(a);idx.Add(b);idx.Add(a+1);
                    idx.Add(b);idx.Add(b+1);idx.Add(a+1);
                }
            }
            for(int k=0;k<nz;k++)
            {
                int a=j+k*(nx+1);
                for(int s=0;s<2;s++)
                {
                    int b=a+s*nx;
                    V u=p[b],v=p[b+nx+1];
                    V tu=new V(u.x*.75f,u.y-8,u.z);
                    V tv=new V(v.x*.75f,v.y-8,v.z);
                    if(s==1)Face(v,u,tu,tv,ink.Stone);else Face(u,v,tv,tu,ink.Stone);
                }
            }
            for(int i=0;i<nx;i++)
            {
                int a=j+i,b=a+nz*(nx+1);
                Face(p[a],p[a+1],p[a+1]-Y*9,p[a]-Y*9,ink.Stone);
                Face(p[b+1],p[b],p[b]-Y*9,p[b+1]-Y*9,ink.Stone);
            }
        }
        public void Shoot(V at,float length,float angle,int stem,int tip)
        {
            V w=(X*Cos(angle)+Z*Sin(angle))*length*.14f;
            V u=(Z*Cos(angle)-X*Sin(angle))*length*.52f;
            int j=p.Count;
            V n=(u+Y*.128f).normalized;
            Add(at-w,n,Col(stem));Add(at+w,n,Col(stem));
            Add(at+Y*length+u,n,Col(tip));
            idx.Add(j);idx.Add(j+1);idx.Add(j+2);
        }
    }
}
