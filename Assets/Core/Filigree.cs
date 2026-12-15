using System;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;

namespace WorldTree
{
    // One vector primitive per retained HUD element. Coordinates in Canvas units.
    public class Filigree : MaskableGraphic
    {
        public enum Form { Panel, Disc, Band, Star, Diamond, Leaf }
        Form form;
        float radius, stroke;
        Color low;
        public void Style(Form f,Color c,Color bottom,float r,float line)
        {
            color=c;
            if(form==f && low==bottom && r==radius && line==stroke) return;
            form=f; low=bottom; radius=r; stroke=line; SetVerticesDirty();
        }
        static Vector2 Rad(float a) => new Vector2(Cos(a),Sin(a));
        Vector2 Point(int i, int segments, Vector2 size, float inset)
        {
            float t = 2*PI*i/segments;
            Vector2 h=size*.5f-Vector2.one*inset;
            if(form==Form.Panel)
            {
                int quarter=segments/4;
                int part=i/quarter;
                float a=(part+(float)(i%quarter)/(quarter-1))*PI*.5f;
                Vector2 shift=new Vector2((part==0||part==3)?1:-1, part<2?1:-1);
                float r=Min(h.x,h.y,Max(0,radius-inset));
                return Vector2.Scale(shift,h-Vector2.one*r)+Rad(a)*r;
            }
            if (form==Form.Star)
                return Vector2.Scale(h,Rad(t))*((i%2==0)?1:.28f);
            if (form==Form.Leaf)
                return new Vector2(h.x*Cos(t),h.y*Sin(t)*Abs(Sin(t)));
            return Vector2.Scale(h,Rad(t));
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var rect=rectTransform.rect;
            if (rect.width<=0 || rect.height<=0) return;
            int segments=form==Form.Diamond?4:form==Form.Star?8:form==Form.Panel?(radius<1?8:36):64;
            bool hollow=stroke>0 && stroke<Min(rect.width,rect.height)/2;
            if(!hollow) vh.AddVert(rect.center,Color.Lerp(low,color,.5f),Vector2.zero);
            for(int i=0;i<segments;i++)
            {
                Vector2 outer=Point(i,segments,rect.size,0);
                var shade=Color.Lerp(low,color,.5f+outer.y/rect.height);
                vh.AddVert(rect.center+outer,shade,Vector2.zero);
                if(hollow) vh.AddVert(rect.center+Point(i,segments,rect.size,stroke),shade,Vector2.zero);
            }
            for(int i=0;i<segments;i++)
            {
                int j=(i+1)%segments;
                if(hollow)
                {
                    vh.AddTriangle(i*2,i*2+1,j*2);
                    vh.AddTriangle(j*2,i*2+1,j*2+1);
                }
                else vh.AddTriangle(0,j+1,i+1);
            }
        }
    }
}
