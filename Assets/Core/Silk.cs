using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;
using static WorldTree.Filigree;
using UText = UnityEngine.UI.Text;

namespace WorldTree
{
    public class Silk
    {
        public static readonly Color
            Ink=C("253447"), Slate=C("38465B"), Night=C("1A2C42"), Foam=C("FFF9E7"),
            Paper=C("F7F1DF"), Gold=C("F5D999"), Amber=C("A56B29"), Tea=C("187D79"),
            Vermilion=C("B44F37"), Jade=C("A2EFDA"), Muted=C("5F6877"), Bright=C("FFFCF3");
        public static Color C(string hex) => Palette.Hex(hex);
        public static Color A(Color c,float a) { c.a=a;return c; }
        public float W {get;private set;}
        public float H {get;private set;}
        public float Scale {get;private set;}
        public float X=>W*.5f;
        public float Y=>H*.5f;
        public Rect Safe {get;private set;}
        public readonly List<KeyValuePair<string,Rect>> Hits=new List<KeyValuePair<string,Rect>>();
        readonly Font body=Resources.Load<Font>("Fonts/ZenMaruGothic-Medium");
        readonly Font display=Resources.Load<Font>("Fonts/ShipporiMincho-SemiBold");
        readonly Dictionary<string,Texture2D> art=new Dictionary<string,Texture2D>();
        readonly Canvas canvas;
        readonly RectTransform paper;
        readonly List<UText> texts=new List<UText>();
        readonly List<Filigree> shapes=new List<Filigree>();
        readonly List<RawImage> paintings=new List<RawImage>();
        int nt,ng,ni;
        public string Pressed="";
        public string Over="";
        public bool NoArt;
        public Silk(Transform owner)
        {
            var root=new GameObject("手帳",typeof(RectTransform),typeof(Canvas));
            root.transform.SetParent(owner,false);
            canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=20;
            paper=new GameObject("余白",typeof(RectTransform)).GetComponent<RectTransform>();
            paper.SetParent(root.transform,false);
            paper.anchorMin=paper.anchorMax=paper.pivot=new Vector2(0,1);
            Resize();
        }
        int sw,sh;
        public bool Resize()
        {
            if (sw==Screen.width && sh==Screen.height && Screen.safeArea==Safe) return false;
            sw=Screen.width;sh=Screen.height;
            Safe=Screen.safeArea;
            if (Safe.width<1 || Safe.height<1) Safe=new Rect(0,0,Max(1,sw),Max(1,sh));
            Scale=Max(.01f,Min(Safe.height/820f,Safe.width/1160f));
            W=Safe.width/Scale; H=Safe.height/Scale;
            canvas.scaleFactor=Scale;
            paper.anchoredPosition=new Vector2(Safe.xMin,Safe.yMax-sh)/Scale;
            paper.sizeDelta=new Vector2(W,H);
            return true;
        }
        public Vector2 ScreenPt(Vector2 p) => new Vector2(p.x-Safe.xMin,Safe.yMax-p.y)/Scale;
        public Vector2 Pixel(Vector2 p) => new Vector2(Safe.xMin+p.x*Scale,Safe.yMax-p.y*Scale);
#if UNITY_EDITOR || UNITY_STANDALONE_OSX
        readonly TextGenerator sizeProbe=new TextGenerator();
        readonly HashSet<string> textReports=new HashSet<string>();
        public int CheckText(string where)
        {
            int issues=0;
            for(int i=0;i<nt;i++)
            {
                var t=texts[i];
                if(string.IsNullOrWhiteSpace(t.text))continue;
                var box=t.rectTransform.rect.size;
                var settings=t.GetGenerationSettings(box);
                settings.resizeTextForBestFit=false;
                settings.fontSize=t.resizeTextMinSize;
                settings.verticalOverflow=VerticalWrapMode.Truncate;
                sizeProbe.Populate(t.text,settings);
                if(sizeProbe.characterCountVisible<t.text.TrimEnd().Length)
                {
                    if(textReports.Add(t.text)&&textReports.Count<65)
                        Debug.Log("WT layout "+where+" size="+box+" chars="+sizeProbe.characterCountVisible+"/"+t.text.Length+" "+t.text.Replace("\n"," "));
                    issues++;
                }
            }
            for(int i=0;i<Hits.Count;i++)
            {
                var item=Hits[i];
                if(Hit(item.Value.center)==item.Key)continue;
                if(textReports.Add(item.Key))Debug.Log("WT covered "+item.Key+" at "+where);
                issues++;
            }
            return issues;
        }
#endif
        public void Begin() { nt=ng=ni=0; Hits.Clear(); }
        public void End()
        {
            for(int i=nt;i<texts.Count;i++) texts[i].gameObject.SetActive(false);
            for(int i=ng;i<shapes.Count;i++) shapes[i].gameObject.SetActive(false);
            for(int i=ni;i<paintings.Count;i++) paintings[i].gameObject.SetActive(false);
        }
        public string Hit(Vector2 pt)
        {
            for(int i=Hits.Count-1;i>=0;i--) if(Hits[i].Value.Contains(pt)) return Hits[i].Key;
            return "";
        }
        public Vector2 Center(string id)
        {
            for(int i=Hits.Count-1;i>=0;i--) if(Hits[i].Key==id) return Hits[i].Value.center;
            throw new System.Exception("No active control "+id);
        }
        public void Register(string id,float x,float y,float w,float h)
        {
            if(!string.IsNullOrEmpty(id)) Hits.Add(new KeyValuePair<string,Rect>(id,new Rect(x-w/2,y-h/2,w,h)));
        }
        T Take<T>(List<T> list,ref int next,float x,float y,float w,float h,float rot=0) where T:Graphic
        {
            T g;
            if(next==list.Count)
            {
                g=new GameObject(typeof(T).Name,typeof(RectTransform),typeof(CanvasRenderer),typeof(T)).GetComponent<T>();
                g.rectTransform.SetParent(paper,false);g.raycastTarget=false;
                g.rectTransform.anchorMin=g.rectTransform.anchorMax=new Vector2(0,1);
                list.Add(g);
            }
            else g=list[next];
            next++;
            if(!g.gameObject.activeSelf) g.gameObject.SetActive(true);
            var tr=g.rectTransform;
            if (tr.parent!=paper)tr.SetParent(paper,false);
            tr.SetAsLastSibling();
            tr.anchoredPosition=new Vector2(x,-y);
            tr.sizeDelta=new Vector2(w,h);
            tr.localScale=Vector3.one;
            tr.localEulerAngles=new Vector3(0,0,rot);
            return g;
        }
        public RectTransform Pic(string id,float x,float y,float w,float h,bool cover=false,float alpha=1)
        {
            if(!art.TryGetValue(id,out var tex)) art[id]=tex=Resources.Load<Texture2D>("Ink/"+id);
            if(!tex) throw new System.Exception("Missing illustration "+id);
            float scale=cover?Max(w/tex.width,h/tex.height):Min(w/tex.width,h/tex.height);
            var g=Take(paintings,ref ni,x,y,scale*tex.width,scale*tex.height);
            g.texture=tex;g.uvRect=new Rect(0,0,1,1);g.color=A(Color.white,alpha);
            return g.rectTransform;
        }
        public void Realm(int group,float x,float y,float width,float height)
        {
            var tr=Pic("Realm"+(group/3),x,y,width,height);
            var img=tr.GetComponent<RawImage>();
            float ratio=(float)img.texture.width*3/img.texture.height;
            float u=Min(1f,width/height/ratio)*.983f,v=Min(1f,ratio*height/width)*.982f;
            tr.sizeDelta=new Vector2(width,height);
            img.uvRect=new Rect(.5f-u*.5f,(2-group%3+.5f-v*.5f)/3,u,v/3);
        }
        public void Vignette(int i,float x,float y,float width,float height)
        {
            var tr=Pic("Tales",x,y,width,height);
            var img=tr.GetComponent<RawImage>();
            float ratio=(float)img.texture.width/img.texture.height*2f;
            float u=Min(1f,width/height/ratio)*.958f,v=Min(1f,ratio*height/width)*.953f;
            tr.sizeDelta=new Vector2(width,height);
            img.uvRect=new Rect(((i%2)+.5f-u*.5f)*.5f,(3-(i/2)+.5f-v*.5f)*.25f,u*.5f,v*.25f);
        }
        public void Keeper(int i,float x,float y,float width,float height)
        {
            var tr=Pic("Keepers",x,y,width,height);
            var img=tr.GetComponent<RawImage>();
            float u=Min(1f,width/height)*.975f;
            float v=Min(1f,height/width)*.975f;
            tr.sizeDelta=new Vector2(width,height);
            img.uvRect=new Rect(((i%3)+.5f-u*.5f)/3f,(1-(i/3)+.5f-v*.5f)*.5f,u/3,v/2);
        }
        public UText Label(string msg,float x,float y,float w,float h,int font,Color c,bool serif=false,TextAnchor anchor=TextAnchor.MiddleCenter,bool wrap=false)
        {
            UText t=Take(texts,ref nt,x,y,w,h);
            t.font=serif?display:body;
            t.supportRichText=false;
            t.alignment=anchor;t.color=c;
            t.horizontalOverflow=HorizontalWrapMode.Wrap;
            t.verticalOverflow=VerticalWrapMode.Truncate;
            t.lineSpacing=1.04f;
            t.fontSize=font;t.resizeTextForBestFit=true;
            t.resizeTextMinSize=Max(11,font-(wrap?7:5));t.resizeTextMaxSize=font;
            t.text=msg;
            return t;
        }
        public UText Left(string msg,float l,float y,float w,float h,int size,Color c,bool serif=false)
            =>Label(msg,l+w/2,y,w,h,size,c,serif,TextAnchor.MiddleLeft,true);
        public RectTransform Shape(Form f,float x,float y,float w,float h,Color c,float r=0,float line=0,float rot=0,Color? bottom=null)
        {
            var g=Take(shapes,ref ng,x,y,w,h,rot);g.Style(f,c,bottom??c,r,line>0?Max(1.22f/Scale,line):line);
            return g.rectTransform;
        }
        public RectTransform Box(float x,float y,float w,float h,Color c,float r=0,float edge=0,Color? bottom=null)
            => Shape(Form.Panel,x,y,w,h,c,r,edge,0,bottom);
        public RectTransform Circle(float x,float y,float d,Color c,float stroke=0)
            =>Shape(Form.Disc,x,y,d,d,c,0,stroke);
        public void Star(float x,float y,float d,Color c) =>Shape(Form.Star,x,y,d,d*1.18f,c);
        public void Line(float a,float b,float x,float y,float width,Color c)
            =>Shape(Form.Panel,(a+x)/2,(b+y)/2,Vector2.Distance(new Vector2(x,y),new Vector2(a,b)),Max(1.4f/Scale,width),c,0,0,Atan2(b-y,x-a)*Rad2Deg);
        public void Rule(float x,float y,float w,Color c)
        {
            Line(x-w/2,y,x-9,y,1.25f,c);Line(x+9,y,x+w/2,y,1.25f,c);
            Shape(Form.Diamond,x,y,10,10,c);
            Circle(x-w/2,y,3,c);Circle(x+w/2,y,3,c);
        }
        public void Shade(float a=.44f)=>Box(X,Y,W+240,H+180,A(Night,a));
        public void Frame(float x,float y,float w,float h,bool dark=false)
        {
            Box(x,y+7,w+8,h+6,A(Night,.19f),23);
            Box(x,y,w,h,dark?A(Night,.965f):Bright,19,0,dark?A(Slate,.985f):C("F3EBD8"));
            Box(x,y,w-3,h-3,dark?Gold:C("EDDCBA"),18,2);
            Box(x,y,w-17,h-17,A(dark?Gold:Amber,.54f),13,1.35f);
            foreach(int i in new[]{-1,1})
                foreach(int j in new[]{-1,1})
                {
                    float l=x+i*(w/2-14),t=y+j*(h/2-14);
                    Shape(Form.Diamond,l,t,10,10,dark?Gold:Amber);
                    Line(l-i*6,t,l-i*24,t,1.4f,dark?Gold:Amber);
                    Line(l,t-j*6,l,t-j*24,1.4f,dark?Gold:Amber);
                }
        }
        public void Button(string id,string text,float x,float y,float w,float h=56,int size=23,int style=0)
        {
            bool hi=id==Over||id==Pressed;
            Color bg=style==1?Tea:style==2?Slate:style==3?Vermilion:style==4?A(Night,.81f):Paper;
            Color fg=style==0?Ink:Foam;
            Register(id,x,y,w,h);
            if(id==Pressed)y+=2;
            if(hi)bg=Color.Lerp(bg,Gold,.24f);
            Box(x,y+3,w+2,h+2,A(Night,.21f),h*.5f);
            Box(x,y,w,h,bg,h*.5f,0,Color.Lerp(bg,Ink,.055f));
            Box(x,y,w-5,h-5,A(style==0?Amber:Gold,hi?.97f:.66f),h*.5f-2.5f,hi?2:1.25f);
            if(w>135)
            {
                Shape(Form.Diamond,x-w/2+16,y,6,8,style==0?Amber:Gold);
                Shape(Form.Diamond,x+w/2-16,y,6,8,style==0?Amber:Gold);
            }
            Label(text,x,y-1,w-(w>135?37:12),h-4,size,fg);
        }
        public void Icon(string name,float x,float y,float r,Color c)
        {
            void L(float a,float b,float d,float e) =>Line(x+r*a,y+r*b,x+r*d,y+r*e,r*.108f,c);
            void Petal(float a,float b,float w,float h,float rot) =>Shape(Form.Leaf,x+a*r,y+b*r,w*r,h*r,c,0,0,rot);
            switch(name)
            {
                case "tree":
                    L(0,.8f,0,-.43f);L(-.46f,.85f,0,.56f);L(.46f,.85f,0,.56f);
                    L(0,.28f,-.49f,-.08f);L(0,.28f,.49f,-.08f);
                    Petal(0,-.62f,.77f,.42f,90);Petal(-.54f,-.28f,.82f,.46f,-34);
                    Petal(.54f,-.28f,.82f,.46f,34);Star(x,y+.34f*r,.34f*r,Gold);break;
                case "book":
                    L(0,-.55f,0,.83f);
                    for(int i=-1;i<=1;i+=2)
                    {L(0,.74f,i*.81f,.54f); L(i*.81f,.54f,i*.81f,-.79f);L(i*.81f,-.79f,0,-.54f);
                     L(i*.22f,-.21f,i*.6f,-.32f);L(i*.22f,.08f,i*.6f,-.03f);}
                    break;
                case "pause":Box(x-.31f*r,y,.25f*r,1.31f*r,c,2);Box(x+.31f*r,y,.25f*r,1.31f*r,c,2);break;
                case "x":L(-.55f,-.55f,.55f,.55f);L(-.55f,.55f,.55f,-.55f);break;
                case "eye":Petal(0,0,1.9f,1.08f,0);Circle(x,y,r*.64f,Night);Circle(x,y,r*.33f,c);break;
                case "arrow":L(-.28f,-.51f,.25f,0);L(.25f,0,-.28f,.51f);break;
                default: Shape(Form.Diamond,x,y,r*1.48f,r*1.8f,c,0,1.7f);Star(x,y,r*.86f,c);break;
            }
        }
        public void Seal(string id,string name,string label,float x,float y,float d=60)
        {
            Register(id,x,y+(label.Length>0?9:0),d+10,d+(label.Length>0?26:6));
            Circle(x,y+2,d+2,A(Night,.22f));Circle(x,y,d,A(Night,id==Over||id==Pressed?.94f:.76f));
            Circle(x,y,d-4,Gold,id==Over?2.3f:1.2f);
            if(name=="fox"||name=="orb")Pic(name=="fox"?"Kit":"Wisp",x,y,d*.93f,d*.93f);
            else Icon(name,x,y,d*.31f,Foam);
            if(label.Length>0)
            {
                float a=y+d/2+9;
                Box(x,a,Max(48,17.5f*label.Length+18),25,A(Night,.77f),12.5f);
                Label(label,x,a-1,107,30,18,Foam);
            }
        }
    }
}
