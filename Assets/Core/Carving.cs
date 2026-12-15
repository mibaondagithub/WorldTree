using UnityEngine;
using System;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace WorldTree
{
    // Small original parametric sculptures. Each finished group is a single draw.
    internal partial class Carving
    {
        readonly List<V> p=new List<V>(), n=new List<V>();
        readonly List<Color32> c=new List<Color32>();
        readonly List<int> idx=new List<int>();
        static readonly V X=V.right,Y=V.up,Z=V.forward;
        const float Tau=2*PI;
        public static Color Col(int hex) => new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
        void Add(V pos,V normal,Color tint){p.Add(pos);n.Add(normal.normalized);c.Add(tint);}
        void Connect(int slices,int rows)
        {
            int start=p.Count-(rows+1)*slices;
            for(int k=0;k<rows;k++)
            for(int i=0;i<slices;i++)
            {
                int a=start+k*slices+i,b=start+k*slices+(i+1)%slices;
                idx.Add(a);idx.Add(a+slices);idx.Add(b);
                idx.Add(b);idx.Add(a+slices);idx.Add(b+slices);
            }
        }
        public void Oval(V center,V size,int color,int sides=15,int steps=10,float turn=0,float skew=0,float rumple=0)
        {
            var tone=Col(color);
            var rot=Quaternion.Euler(0,0,turn);
            for(int j=0;j<=steps;j++)
            {
                float lat=PI*(j/(float)steps-.5f);
                for(int k=0;k<sides;k++)
                {
                    float a=k*Tau/sides;
                    V norm=new V(Cos(a)*Cos(lat),Sin(lat),Sin(a)*Cos(lat));
                    V dir=V.Scale(size,norm);
                    dir.x+=skew*norm.y;
                    float lift=rumple*Sin(3*a+j*7+center.z)*Cos(lat);
                    float value=.9f +.1f*norm.y +lift*.36f;
                    Add(center+rot*dir*(1+lift),rot*new V(norm.x/size.x,norm.y/size.y,norm.z/size.z),tone*value);
                }
            }
            Connect(sides,steps);
        }
        // Rounded, curved profile along a line, with a sharp painted edge.
        public void Leaf(V root,V end,V bow,V width,V thick,int dark,int tint,int ribs=11)
        {
            int sides=8;
            for(int j=0;j<=ribs;j++)
            {
                float t=j/(float)ribs, w=.018f+Sin(PI*Pow(t,.87f));
                V pos=V.Lerp(root,end,t)+bow*Sin(t*PI);
                for(int k=0;k<sides;k++)
                {
                    float a=k*Tau/sides, u=Cos(a),v=Sin(a);
                    V normal=(thick.normalized*v+width.normalized*(u*.23f)+bow.normalized*.05f);
                    Color tone=Color.Lerp(Col(dark),Col(tint),(.19f+.81f*t)*(.77f+.23f*Abs(v)));
                    Add(pos+w*(width*u+thick*v),normal,tone);
                }
            }
            Connect(sides,ribs);
        }
        public void Pearl(V p,float r,int color,int sides=13)=>Oval(p,V.one*r,color,sides,Max(3,sides/2));
        public void Stroke(Func<float,V> curve,float begin,float end,int color,int steps=7,int sides=7)
        {
            V right=V.zero;
            for(int j=0;j<=steps;j++)
            {
                float t=j/(float)steps,rad=Lerp(begin,end,t);
                var origin=curve(t);
                V f=(curve(Min(1,t+.002f))-curve(Max(0,t-.002f))).normalized;
                if(j==0)right=V.Cross(f,Abs(f.z)<.96f?Z:X).normalized;
                var up=V.Cross(f,right).normalized;
                right=V.Cross(up,f).normalized;
                for(int k=0;k<sides;k++)
                {
                    float a=k*Tau/sides;
                    var normal=Cos(a)*right+Sin(a)*up;
                    Add(origin+normal*rad,normal,Col(color)*(.87f+.13f*t));
                }
            }
            Connect(sides,steps);
        }
        public void Rod(V a,V b,float r,int color,float end=-1)
            =>Stroke(t=>V.Lerp(a,b,t),r,end<0?r:end,color,1,8);
        public void Ring(V p,float r,float width,int color,bool flat=false,float span=1,float from=0)
            =>Stroke(t=>p+r*(X*Cos(Tau*(from+t*span))+(flat?Z:Y)*Sin(Tau*(from+t*span))),width,width,color,Max(5,RoundToInt(48*span)),6);
        public void Charm(V p,float w,float h,int col)
        {
            Rod(p+Y*h,p+X*w,.024f,col);Rod(p+Y*h,p-X*w,.024f,col);
            Rod(p-Y*h,p+X*w,.024f,col);Rod(p-Y*h,p-X*w,.024f,col);
        }
        public void Rock(V center,V size,int color,float taper=.65f)
        {
            for(int j=0;j<4;j++)
            {
                float r=j==0?.002f:j==1?taper:j==2?1:.69f;
                for(int k=0;k<8;k++)
                {
                    float a=(k+.5f)*PI*.25f;
                    var u=X*Cos(a)+Z*Sin(a);
                    var t=(j==0?-1:j==1?-.31f:j==2?.77f:1);
                    Add(center+V.Scale(size,r*u+t*Y),u+Y*(j==3?2:j==2?.25f:-.4f),Col(color)*(.65f+.12f*j));
                }
            }
            Connect(8,3);
            int i=p.Count-8;
            for(int k=1;k<7;k++){idx.Add(i);idx.Add(i+k+1);idx.Add(i+k);}
        }
        public Transform Finish(Transform parent,Material mat,string name)
        {
            var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            go.transform.SetParent(parent,false);
            var m=new Mesh{name=name};
            if(p.Count>65000)m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            m.SetVertices(p);m.SetNormals(n);m.SetColors(c);m.SetTriangles(idx,0);
            m.RecalculateBounds();
            go.GetComponent<MeshFilter>().sharedMesh=m;
            go.GetComponent<MeshRenderer>().sharedMaterial=mat;
            p.Clear();n.Clear();c.Clear();idx.Clear();
            return go.transform;
        }
    }
}
