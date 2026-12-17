using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;
using static WorldTree.Filigree;

namespace WorldTree
{
    public sealed partial class Journey
    {
        Arbor arbor;
        bool stars,starTap;
        int starIndex;
        Vector2 starDown;
        Vector3 savedOrbit;
        int StarGroup=>canopy.fields[starIndex/8].group;
        void SelectStar(int n,bool turn=true)
        {
            starIndex=n;
            arbor.Refresh(n,canopy,logbook);
            if(turn)mapYaw=arbor.Yaw(n);
            dirty=true;
        }
        void OpenStars()
        {
            if(arbor==null)arbor=new Arbor(atlas,pal);
            savedOrbit=new Vector3(mapYaw,mapPitch,mapRange);
            stars=true;arbor.root.gameObject.SetActive(true);
            int f=member>=0?Canopy.Bounds[Branch]+member:focus==7?2:Canopy.Bounds[Branch];
            if(member<0&&climbing&&canopy.fields[standing/8].group==Branch)f=standing/8;
            mapPitch=22;mapRange=11.9f;
            SelectStar(f*8+(climbing?standing%8:0));
        }
        void ShutStars()
        {
            if(!stars)return;
            stars=starTap=false;arbor.root.gameObject.SetActive(false);
            mapYaw=savedOrbit.x;mapPitch=savedOrbit.y;mapRange=savedOrbit.z;
        }
        void SkyCamera()
        {
            var rot=Quaternion.Euler(mapPitch,mapYaw,0);
            var center=ui.Pixel(new Vector2((ui.W-383)*.5f,ui.Y+11));
            float k=2*mapRange/Max(1,Screen.height);
            Vector3 offset=new Vector3(Screen.width*.5f-center.x,Screen.height*.5f-center.y,-40)*k;
            offset.z=-40;
            cam.orthographicSize=mapRange;
            cam.transform.SetPositionAndRotation(arbor.root.position+rot*offset,rot);
        }
        bool OnChart(Vector2 p)=>p.x>12&&p.x<ui.W-399&&p.y>146&&p.y<ui.H-117;
        Vector2 Lamp(int n)=>ui.ScreenPt(cam.WorldToScreenPoint(arbor.At(n)));
        void PickStar(Vector2 at)
        {
            if(!OnChart(at)||!stars)return;
            float nearest=23;
            int hit=-1;
            for(int i=0;i<Canopy.Leaves;i++)
            {
                var p=cam.WorldToScreenPoint(arbor.At(i));
                float r=Vector2.Distance(at,ui.ScreenPt(p))+.31f*(p.z-40);
                if(r<nearest){nearest=r;hit=i;}
            }
            if(hit>=0){SelectStar(hit,false);Cue("click");}
        }
        bool ChartAction(string id)
        {
            if(page!=Page.Map||stageZoom<.999f)return false;
            if(id.StartsWith("reach")){OpenStars();SelectStar(int.Parse(id.Substring(5)));return true;}
            if(id=="stars"){OpenStars();return true;}
            if(!stars)return false;
            switch(id)
            {
                case "treeView":ShutStars();return true;
                case "starRead":OpenCourses(starIndex);ReadTopic();return true;
                case "starNext":SelectStar(canopy.Bridge(starIndex));return true;
                case "north":mapPitch=22;mapRange=11.9f;mapYaw=arbor.Yaw(starIndex);return true;
                case "starHome":SelectStar(climbing?standing:region==Beta.Physics?16:0);return true;
                case "back":case "larger":case "smaller":return false;
            }
            if(id.StartsWith("starTab"))SelectStar(Canopy.Bounds[int.Parse(id.Substring(7))]*8+starIndex%8);
            else if(id.StartsWith("starRow"))SelectStar(starIndex/8*8+int.Parse(id.Substring(7)),false);
            else if(id.StartsWith("starCol"))SelectStar(int.Parse(id.Substring(7))*8+starIndex%8);
            return true;
        }
        void ChartRing(int n,Color hue,int d)
        {
            var p=Lamp(n);
            if(!OnChart(p))return;
            ui.Circle(p.x,p.y,d+2,Night,3);
            ui.Circle(p.x,p.y,d,hue,2);
            ui.Star(p.x,p.y,14,hue);
        }
        void DrawStars()
        {
            int f=starIndex/8,g=StarGroup,start=Canopy.Bounds[g],count=Canopy.Bounds[g+1]-start;
            float w=ui.W,h=ui.H,r=w-202,y=ui.Y,mid=(w-384)*.5f;
            float width=Min(w-419,1034);
            var t=canopy.fields[f];
            if(iqMap)DrawQueryLights(mid);
            ChartRing(canopy.Bridge(starIndex),Jade,26);
            ChartRing(starIndex,Gold,40);
            ui.Button("treeView","世界樹へ",102,50,157,54,20,4);
            ui.Label("知の星図",267,48,164,56,30,Gold,true);
            ui.Label("灯をタップ　・　ドラッグで回転",mid+94,48,Min(346,width-491),47,18,Foam);
            ui.Button("starHome","現在地",w-475,50,133,51,19,4);
            ui.Button("smaller","−",w-347,50,60,51,27,4);
            ui.Button("larger","＋",w-277,50,60,51,27,4);
            ui.Button("north","正面",w-172,50,122,51,18,4);
            ui.Seal("back","x","戻る",w-54,49,59);
            for(int i=0;i<6;i++)ui.Button("starTab"+i,Abbrev[i],mid+width*(i-2.5f)/6,115,width/6-6,51,19,g==i?1:4);
            ui.Box(mid,h-84,width+1,133,A(Night,.84f),18);
            ui.Label("全 42 分野　・　336 の灯　　　"+t.place+"　　"+logbook.Total(f)+" / 24 問",mid,h-115,width-32,43,20,Gold);
            float gap=(width-19)/count;
            for(int i=0;i<count;i++)
            {
                int j=start+i;
                ui.Button("starCol"+j,canopy.fields[j].code,mid+gap*(i-(count-1)*.5f),h-62,gap-5,52,21,j==f?1:4);
            }
            ui.Frame(r,y+34,371,Min(718,h-119),true);
            ui.Label(t.code+"　"+t.name,r,y-274,327,58,25,Gold,true);
            ui.Rule(r,y-241,307,Gold);
            for(int i=0;i<8;i++)
            {
                int n=f*8+i;
                float row=y-207+i*54;
                bool on=n==starIndex;
                var hue=on?Night:logbook.NeedsReview(n)?C("FFB394"):Jade;
                ui.Box(r,row,329,50,on?Gold:A(Slate,.78f),11);
                ui.Label(MarkFor(n),r-143,row-1,35,41,20,hue);
                ui.Label(ShortSteps[i],r-89,row-1,73,39,16,hue);
                ui.Label(canopy.Lesson(n).title,r+45,row-1,203,49,18,on?Night:Bright,false,TextAnchor.MiddleLeft,true);
                ui.Register("starRow"+i,r,row,329,52);
            }
            int other=canopy.Bridge(starIndex);
            ui.Label("この高さで結ぶ枝　・　"+(logbook.Bridged(starIndex)?"転移済み":logbook.Score(starIndex)>0?"開通":"未開通"),r,y+225,330,39,17,Jade);
            ui.Button("starNext",canopy.fields[other/8].name+"  →",r,y+274,321,51,19,4);
            ui.Button("starRead","選んだ石碑を読む",r,y+339,321,57,22,1);
        }
    }
}
