using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Filigree;
using static WorldTree.Silk;

namespace WorldTree
{
    internal static class InquiryArt
    {
        static readonly Color DarkJade=C("14645D"), Honey=C("E7A84D");
        static readonly Color[] Dyes={
            C("426C95"), C("AD5935"), C("AD5269"),
            C("507940"), C("34787C"), C("69558B")
        };

        public static void Reticle(Silk ui, Rect frame)
        {
            float s=Min(1f,Min(frame.width,frame.height)/180f);
            if(s<=0)return;
            var c=frame.center;
            for(int i=-1;i<=1;i+=2)
            for(int j=-1;j<=1;j+=2)
            {
                float x=c.x+i*(frame.width/2-8*s), y=c.y+j*(frame.height/2-8*s);
                ui.Box(x-i*19*s,y,31*s,5*s,A(Night,.54f));
                ui.Box(x,y-j*19*s,5*s,31*s,A(Night,.54f));
                ui.Box(x-i*19*s,y,30*s,2.5f*s,Gold);
                ui.Box(x,y-j*19*s,2.5f*s,30*s,Gold);
                ui.Shape(Form.Diamond,x,y,13*s,13*s,Night);
                ui.Shape(Form.Diamond,x,y,9*s,9*s,Gold);
            }
            ui.Circle(c.x,c.y,16*s,A(Night,.38f));
            ui.Shape(Form.Diamond,c.x,c.y,8*s,8*s,A(Gold,.9f));
        }

        public static void Power(Silk ui, Rect rect, double shaft, double other, double maximum)
        {
            float w=rect.width, h=rect.height;
            if(w<=0 || h<=0)return;
            var c=rect.center;
            ui.Box(c.x,c.y,w,h,A(Ink,.15f));
            if(maximum>0 && !double.IsInfinity(maximum))
            {
                float a=shaft>0 ? Clamp01((float)(shaft/maximum)) : 0;
                float b=other>0 ? Clamp01((float)(other/maximum)) : 0;
                float first=w*a, rest=w*Min(1-a,b);
                if(first>0)ui.Box(rect.xMin+first/2,c.y,first,h,DarkJade);
                if(rest>0)
                {
                    float start=rect.xMin+first;
                    ui.Box(start+rest/2,c.y,rest,h,Honey);
                    // Clip diagonals in local coordinates, reserving room for their thickness.
                    float t=Min(2.5f,Min(h,rest)/5);
                    float span=rest+h-4*t;
                    int count=Clamp(CeilToInt(span/12),1,40);
                    for(int i=0;i<count;i++)
                    {
                        float sum=2*t+span*(i+.5f)/count;
                        float left=Max(t,sum-h+t), right=Min(rest-t,sum-t);
                        float mid=(left+right)/2;
                        ui.Shape(Form.Panel,start+mid,rect.yMin+sum-mid,(right-left)*1.414214f,t,
                            A(Amber,.78f),0,0,45);
                    }
                }
            }
            for(int i=1;i<10;i++)
            {
                float tick=h*(i==5 ? .42f : .25f);
                ui.Box(rect.xMin+w*i/10,rect.yMax-tick/2,Min(1.6f,w/20),tick,A(Night,.52f));
            }
        }

        public static void Spirit(Silk ui, Rect rect, int group, int seals, bool complete)
        {
            float s=Min(rect.width/240f,rect.height/180f);
            if(s<=0)return;
            var c=rect.center;
            group=Clamp(group,0,5);
            Color dye=Dyes[group];
            void Draw(Form form,float x,float y,float w,float h,Color color,float angle=0)
                =>ui.Shape(form,c.x+x*s,c.y+y*s,w*s,h*s,color,0,0,angle);

            Draw(Form.Disc,0,77,166,15,A(Night,.17f));
            Draw(Form.Disc,0,33,112,91,dye);
            for(int i=-1;i<=1;i+=2)
            {
                // Fins, folded metal, round ears, shoots, long ears and brush tips.
                Form ear=group switch {
                    1=>Form.Diamond, 2=>Form.Disc, 4=>Form.Disc, _=>Form.Leaf
                };
                float angle=i*(group switch { 0=>22, 1=>48, 2=>0, 3=>64, 4=>78, _=>39 });
                float length=group==2 ? 42 : 70;
                float width=group==4 ? 24 : 39;
                float x=i*(group==4 ? 35 : 51), y=group==0 ? -39 : -49;
                Draw(ear,x,y,length,width,dye,angle);
                Draw(ear,x,y,length-14,width-14,Gold,angle);
                if(group==5)Draw(Form.Leaf,i*64,-43,47,17,dye,i*12);
                if(complete)
                {
                    Draw(Form.Star,i*91,-16,22,30,Honey);
                    Draw(Form.Star,i*105,-38,9,13,Gold);
                }
            }

            Draw(Form.Disc,0,-8,136,108,dye);
            Draw(Form.Disc,0,-3,125,91,Foam);
            // Forehead crest.
            switch(group)
            {
                case 0:
                    Draw(Form.Diamond,0,-32,16,24,dye);
                    Draw(Form.Disc,0,-28,14,14,dye);
                    Draw(Form.Disc,-2,-29,4,4,Jade);
                    break;
                case 1:
                    Draw(Form.Diamond,0,-31,23,23,dye);
                    Draw(Form.Diamond,0,-31,10,10,Foam);
                    break;
                case 2:
                    Draw(Form.Panel,0,-31,20,7,dye);
                    Draw(Form.Panel,0,-31,7,20,dye);
                    break;
                case 3:
                    Draw(Form.Leaf,-6,-33,18,10,dye,-40);
                    Draw(Form.Leaf,6,-30,18,10,dye,40);
                    break;
                case 4:
                    Draw(Form.Panel,0,-31,18,4,dye);
                    Draw(Form.Disc,-8,-31,11,11,dye);
                    Draw(Form.Disc,8,-31,11,11,dye);
                    break;
                case 5:
                    Draw(Form.Star,0,-31,23,26,dye);
                    Draw(Form.Disc,0,-31,5,5,Gold);
                    break;
            }

            for(int i=-1;i<=1;i+=2)
            {
                Draw(Form.Disc,i*42,8,16,7,A(Vermilion,.35f));
                if(complete)
                {
                    Draw(Form.Disc,i*26,-3,20,16,Ink);
                    Draw(Form.Disc,i*26,2,22,16,Foam);
                }
                else
                {
                    Draw(Form.Disc,i*26,-3,14,20,Ink);
                    Draw(Form.Disc,i*26-2,-7,5,5,Bright);
                }
            }
            Draw(Form.Disc,0,11,16,complete ? 17 : 10,Ink);
            if(complete)Draw(Form.Disc,0,15,10,6,Vermilion);
            else Draw(Form.Disc,0,7,19,12,Foam);
            Draw(Form.Diamond,0,4,10,7,dye);

            // The open notebook keeps one seal on each page.
            for(int i=-1;i<=1;i+=2)
            {
                Draw(Form.Panel,i*30,55,62,43,Ink,i*9);
                Draw(Form.Panel,i*30,52,58,38,Paper,i*9);
                Draw(Form.Disc,i*62,54,23,27,dye);
                Draw(Form.Disc,i*61,52,17,20,Foam);
                bool stamped=(seals & (i<0 ? 1 : 2))!=0;
                Draw(Form.Disc,i*29,52,26,26,stamped ? Vermilion : Muted);
                if(stamped)Draw(Form.Star,i*29,52,18,21,Gold);
                else Draw(Form.Disc,i*29,52,21,21,Paper);
            }
        }
    }
}
