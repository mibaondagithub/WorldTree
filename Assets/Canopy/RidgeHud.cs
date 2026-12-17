using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;
using static WorldTree.Filigree;

namespace WorldTree
{
    public sealed partial class Journey
    {
        Transform[] charms;
        void UpdateCrests()
        {
            if(charms==null)
            {
                charms=new Transform[6];
                var m=new Carving();var lit=pal.Glow("FFFFFF");
                for(int i=0;i<6;i++)
                {
                    int color=Terraces.Dyes[i].Lamp;
                    for(int j=-1;j<=1;j+=2)
                    {
                        Vector3 a=new Vector3(.38f*j,.55f,-.18f-.017f*i);
                        Vector3 b=a+new Vector3(j*(.24f+i*.047f),.56f-i*.09f,0);
                        if(i==0||i==3)
                        {
                            m.Stroke(t=>Vector3.Lerp(a,b,t)+Y*(.082f*Sin(t*PI)),.027f,.01f,color);
                            m.Rod(b-.12f*Y,b+X*.1f*j,.025f,Honey,.012f);
                        }
                        else if(i==1||i==4)
                        {
                            m.Ring(b,.108f,.013f,color);m.Pearl(b,.044f,Honey,7);
                            m.Rod(a,b,.014f,Honey);
                        }
                        else m.Leaf(a,b,Y*.05f,new Vector3(.011f,.054f,0),Z*.018f,color,0xfff6cb,7);
                        m.Pearl(b,.035f,0xffe681,7);
                    }
                    charms[i]=m.Finish(avatar,lit,MarksShort[i]);
                    // Built on first departure, after BuildPortrait has assigned the
                    // traveller's layer. A parent alone does not transfer that layer.
                    charms[i].gameObject.layer=avatar.gameObject.layer;
                }
            }
            for(int i=0;i<6;i++)charms[i].gameObject.SetActive(climbing&&(logbook.awakened&(1<<i))!=0);
        }
        void Backdrop(float opacity)
        {
            var center=ui.ScreenPt(new Vector2(Screen.width*.5f,Screen.height*.5f));
            ui.Pic("Crown",center.x,center.y,(Screen.width+2)/ui.Scale,(Screen.height+2)/ui.Scale,true);
            ui.Shade(opacity);
        }
        void WalkingPad()
        {
            float h=ui.H;
            float x=125,y=h-132;
            pad=ui.Circle(x,y,152,A(Night,.27f));
            ui.Circle(x,y,149,A(Foam,.84f),2).SetParent(pad,true);
            ui.Circle(x,y,113,A(Bright,.48f),1.4f).SetParent(pad,true);
            for(int k=0;k<4;k++)
            {
                float a=k*PI*.5f;
                ui.Shape(Form.Diamond,x+Cos(a)*65,y+Sin(a)*65,10,10,Foam).SetParent(pad,true);
            }
            thumb=ui.Circle(x,y,55,A(Foam,.78f));ui.Circle(x,y,49,A(Tea,.63f),2).SetParent(thumb,true);
        }
        string BranchSummary(int group)
        {
            int start=Canopy.Bounds[group],count=Canopy.Bounds[group+1]-start;
            int solved=logbook.Total(start,count),stars=logbook.Stamps(start,count);
            return "初正解　"+solved+" / "+count*24+" 問\n習得　"+stars+" / "+count*8+" 章";
        }
        void CrownStrip(float x,float y,float width)
        {
            int f=standing/8,h=standing%8,other=canopy.Bridge(standing);
            if(filter==3||filter==5||filter==6)
            {
                bool plan=filter==5;
                int goal=other;
                string left="現在の石碑",right="分野を越える問い";
                if(plan)
                {
                    goal=standing;
                    for(int k=0;k<Canopy.Leaves;k++)
                    {
                        int j=(standing+k)%Canopy.Leaves;
                        if(logbook.pending>0?logbook.NeedsReview(j):logbook.Score(j)<3){goal=j;break;}
                    }
                    left=logbook.pending>0?"復習　"+logbook.pending+" 問":"正解　"+logbook.correct+" / 1008";
                    right=logbook.pending>0?"まず見直す石碑":logbook.correct==1008?"全問達成":"次の一歩";
                }
                if(filter==6)
                {
                    left=logbook.Bridged(standing)?"転移済み":logbook.Score(standing)>0?"転移門　開通":"一問正解で開通";
                    right="転移先　／　通過済み "+logbook.crossings;
                }
                float dx=width*.257f,cell=width*.405f;
                ui.Label(left,x-dx,y-23,cell,38,18,Gold);
                ui.Label(right,x+dx,y-23,cell,38,18,Jade);
                ui.Label(canopy.Lesson(standing).title,x-dx,y+16,cell,51,20,Bright,true,TextAnchor.MiddleCenter,true);
                ui.Label(canopy.Lesson(goal).title,x+dx,y+16,cell,51,20,Bright,true,TextAnchor.MiddleCenter,true);
                Direction(x-30,y,x+30,Gold);
                ui.Register("reach"+goal,x+dx,y,cell,89);
                return;
            }
            float gap=(width-42)/8;
            for(int i=0;i<8;i++)
            {
                int n=f*8+i;
                float at=x+gap*(i-3.5f);
                bool here=i==h;
                float Elev(int j)=>filter==1?y+3-5.8f*j:y-16;
                if(i>0)ui.Line(at-gap,Elev(i-1),at,Elev(i),1.44f,Gold);
                ui.Circle(at,Elev(i),28,here?Gold:logbook.Seen(n)?Tea:Slate);
                string icon=filter==4?logbook.Walked(n)?"●":logbook.Seen(n)?"◇":"○":filter==1?(i+1).ToString():MarkFor(n);
                ui.Label(icon,at,Elev(i)-1,29,29,18,here?Night:Foam);
                string caption=filter==4?logbook.Walked(n)?"踏破":logbook.Seen(n)?"到着":"未踏":ShortSteps[i];
                ui.Label(caption,at,y+29,gap-3,32,16,here?Gold:Foam);
                ui.Register("reach"+n,at,y,gap-3,90);
            }
        }
        void DrawArrival()
        {
            ui.Begin();
            dirty=false;pad=thumb=painting=null;
            var mid=ui.ScreenPt(new Vector2(Screen.width*.5f,Screen.height*.5f));
            float w=(Screen.width+4)/ui.Scale,h=(Screen.height+4)/ui.Scale;
            ui.Realm(Clan,mid.x,mid.y,w,h);
            ui.Box(mid.x,mid.y,w,h,A(Night,.16f),0,0,A(Night,.76f));
            float x=ui.X,y=ui.H*.62f;
            ui.Box(mid.x,y+121,w,395,A(Night,0),0,0,A(Night,.77f));
            ui.Label(Course.code+"　　 "+Course.name+"　　 "+canopy.heights[Elevation],x,y-60,ui.W-106,44,22,Gold,true);
            ui.Label(Course.place,x,y+3,ui.W-135,77,49,A(Night,.87f),true);
            ui.Label(Course.place,x,y,ui.W-135,77,49,Bright,true);
            ui.Label(Topic.title,x,y+64,ui.W-126,60,27,Bright,true,TextAnchor.MiddleCenter,true);
            float glow=Sin(Time.unscaledTime*8)*.5f+.5f;
            float at=ui.H-99;
            ui.Line(x-200,at,x-104,at,1.5f,A(Gold,.74f));
            ui.Line(x+104,at,x+200,at,1.5f,A(Gold,.74f));
            for(int i=0;i<5;i++)
            {
                float u=x+39*(i-2);
                bool ready=i<arrivalLamps;
                float side=i==arrivalLamps?16+glow*6:16;
                ui.Shape(Form.Diamond,u,at,side,side,ready?Gold:A(Gold,.68f),0,ready?0:1.5f);
                if(i==arrivalLamps)ui.Star(u,at,8+glow*6,Bright);
            }
            ui.Label(arrivalWarp?"転移の道を結んでいます":"山道を照らしています",x,at+43,505,47,19,Bright);
            ui.End();
        }

        void RidgeHud()
        {
            float w=ui.W,h=ui.H;
            if(noHud){ui.Register("reveal",w-52,48,104,96);ui.Register("reveal",w-62,231,91,91);return;}
            int current=standing/8,level=standing%8;
            var turf=canopy.fields[current];
            ui.Box(198,63,341,60,A(Night,.83f),30);
            ui.Left(turf.name,105,62,212,48,23,Foam,true);
            ui.Icon("arrow",341,63,13,Gold);
            ui.Seal("map","tree","世界樹",61,59,78);ui.Register("map",232,63,268,56);
            ui.Seal("rdlibrary","book","全分野",w-310,51,60);
            InquiryDoor(w);
            ui.Seal("rdnotes","diamond","復習",w-229,51,60);
            ui.Seal("rdhistory","fox","記録",w-148,51,60);
            ui.Seal("pause","pause","休憩",w-66,51,60);
            if(logbook.pending>0)
            {
                ui.Circle(w-202,31,28,Vermilion);
                ui.Label(logbook.pending.ToString(),w-202,31,29,27,15,Bright);
            }
            ui.Seal("quarter","diamond",quarter?"近景":"俯瞰",w-62,156,53);
            ui.Seal("hide","eye","",w-62,231,47);
            ui.Box(196,158,342,88,A(Night,.7f),14,0,A(Night,.49f));
            ui.Shape(Form.Diamond,53,141,20,24,Gold,0,1.7f);ui.Star(53,141,10,Gold);
            ui.Left((level+1)+"　"+canopy.heights[level]+"　　"+logbook.Score(standing)+" / 3 問",75,140,276,36,20,Gold);
            ui.Left(canopy.Lesson(standing).title,43,176,308,37,22,Bright,true);
            ui.Register("rdlibrary",196,158,342,88);
            ui.Button("rdhike",level==7?"山を下る方向へ":"上の段を向く",134,240,213,48,18,4);
            ui.Button("rdlow","風の谷へ戻る",120,298,186,48,18,4);
            if(backtrack>=0)ui.Button("rdbacklink","転移元へ戻る",120,355,186,48,18,4);
            WalkingPad();
            if(near!="")
            {
                ui.Button("windRace",logbook.HasBell(standing)?"★ 雲鯨の試練":"雲鯨の試練",w-174,h-254,268,60,22,4);
                ui.Button("rdstone","石碑を読む",w-174,h-177,270,63,25,0);
                ui.Button("rdduel","木霊に挑む",w-174,h-96,270,67,25,1);
            }
            else ui.Button("rdlibrary","八つの高さ",w-174,h-108,243,62,24,1);
            float c=ui.X,channel=Min(w-656,730);
            if(!string.IsNullOrEmpty(toast))
            {
                ui.Box(c,h-129,channel,52,A(Night,.83f),25);
                ui.Label(toast,c,h-130,channel-22,45,21,Bright);
            }
            float span=Min(channel,596);
            ui.Box(c,h-59,span+6,67,A(Night,.71f),17);
            for(int s=-1;s<=1;s+=2)
            {
                string id=s<0?"rdleft":"rdright";
                float x=c+s*span*.25f;
                ui.Label(s<0?"左の橋を向く":"右の橋を向く",x,h-76,span*.48f,29,16,Gold);
                ui.Label(canopy.fields[Canopy.Wrap(current+s)].name,x,h-48,span*.46f,34,19,Bright);
                ui.Register(id,x,h-59,span*.5f-4,66);
            }
            ui.Line(c,h-81,c,h-37,1.36f,Gold);
        }
    }
}
