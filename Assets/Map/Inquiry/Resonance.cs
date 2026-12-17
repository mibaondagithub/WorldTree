using System;
using UnityEngine;

namespace WorldTree
{
    internal static class Resonance
    {
        // Canvas units. ChartRing's largest outline has radius 21.
        const float Radius=26, HaloExtent=29, BadgeRadius=14;
        static readonly Color Purple=Silk.C("654399");

        struct Mark
        {
            public Vector2 center, badge;
            public int rank;
        }

        static bool Fits(Vector2 p,float half,float bottom,Func<Vector2,bool> onChart)
        {
            // OnChart is rectangular. The footer starts above its tap boundary.
            var corner=Vector2.one*half;
            return p.y+half<bottom && onChart(p-corner) && onChart(p+corner);
        }

        static bool Clear(Vector2 p,ReadOnlySpan<Mark> marks,int placed)
        {
            for(int i=0;i<marks.Length;i++)
            {
                if(Vector2.Distance(p,marks[i].center)<HaloExtent+BadgeRadius)return false;
                if(i<placed && Vector2.Distance(p,marks[i].badge)<2*BadgeRadius+2)return false;
            }
            return true;
        }

        static void Halo(Silk ui,ReadOnlySpan<Mark> marks,int index)
        {
            var center=marks[index].center;
            for(int k=0;k<index;k++)
                if(Vector2.Distance(center,marks[k].center)<5)return;

            for(int j=0;j<8;j++)
            {
                float angle=j*Mathf.PI/4;
                var p=center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*Radius;
                bool covered=false;
                for(int k=0;k<marks.Length;k++)
                {
                    var other=marks[k].center;
                    if(Vector2.Distance(center,other)>=5 && Vector2.Distance(p,other)<27)covered=true;
                }
                if(!covered)ui.Shape(Filigree.Form.Panel,p.x,p.y,11,4,
                    j%2==0?Purple:Silk.Foam,rot:90-j*45);
            }
        }

        internal static void Draw(Silk ui,int[] leaves,Func<int,Vector2> lamp,Func<Vector2,bool> onChart)
        {
            if(leaves==null || leaves.Length==0)return;
            float bottom=ui.H-151;
            Span<Mark> marks=stackalloc Mark[3];
            int count=0;
            for(int i=0;i<Mathf.Min(3,leaves.Length);i++)
            {
                if((uint)leaves[i]>=Canopy.Leaves)continue;
                var p=lamp(leaves[i]);
                if(Fits(p,HaloExtent,bottom,onChart))
                    marks[count++]=new Mark { center=p, rank=i+1 };
            }
            marks=marks.Slice(0,count);

            // Try eight directions, starting on a different diagonal for each rank.
            int placed=0;
            for(int i=0;i<count;i++)
            {
                var mark=marks[i];
                for(int j=0;j<8;j++)
                {
                    float angle=(2*mark.rank-3+j)*Mathf.PI/4;
                    mark.badge=mark.center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*44;
                    if(!Fits(mark.badge,BadgeRadius,bottom,onChart) || !Clear(mark.badge,marks,placed))continue;
                    marks[placed++]=mark;
                    break;
                }
            }

            // At most 30 retained shapes and three labels. Coincident lamps share a halo.
            for(int i=0;i<placed;i++)
            {
                var mark=marks[i];
                Halo(ui,marks.Slice(0,placed),i);
                var b=mark.badge;
                ui.Circle(b.x,b.y,2*BadgeRadius,Silk.Foam);
                ui.Circle(b.x,b.y,2*BadgeRadius-4,Purple);
                ui.Label(mark.rank==1?"1":mark.rank==2?"2":"3",b.x,b.y,24,28,20,Silk.Foam);
            }
        }
    }
}
