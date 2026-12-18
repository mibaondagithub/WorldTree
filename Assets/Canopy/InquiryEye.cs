using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    public sealed partial class Journey
    {
        const int EyePixels=384;
        bool iqPhotograph,iqFieldCamera,iqConfirmed,iqRetake,iqBlank;
        int iqFrame;
        float iqAngle;
        string iqMatch="",iqAttribute="",iqVisionSource="",iqMeshCode="";
        Transform iqDisplay,iqStand;
        Vector3 studio=>new Vector3(0,1650,0);
        bool InStudio=>page==Page.Inquiry&&iqPage==InquiryPage.Observe&&!iqFieldCamera;
        // The same geometry moves from the ridge into this small viewing stage.
        Transform BuildModel(string code)
        {
            var m=new Carving();
            if(!m.Showpiece0(code)&&!m.Showpiece1(code)&&!m.Showpiece2(code)&&!m.Showpiece3(code)&&!m.Showpiece4(code)&&!m.Showpiece5(code)&&!m.Showpiece6(code)&&!m.Showpiece7(code))return null;
            return m.Finish(world,pal.Paint(Color.white),"探究 "+code);
        }
        void RemoveDisplay()
        {
            foreach(Transform part in new[]{iqDisplay,iqStand})
                if(part)
                {
                    part.gameObject.SetActive(false);
                    Destroy(part.GetComponent<MeshFilter>().sharedMesh);Destroy(part.gameObject);
                }
            iqDisplay=iqStand=null;iqMeshCode="";
        }
        void DisplayModel(string code)
        {
            if(iqMeshCode==code)return;
            RemoveDisplay();
            iqDisplay=BuildModel(code);
            iqMeshCode=code;
            if(!iqDisplay)return;
            var m=new Carving();
            var p=Vector3.down*.13f;
            m.Oval(p,new Vector3(1.74f,.15f,1.16f),0x365267,48,10);
            m.Oval(p+Vector3.up*.054f,new Vector3(1.64f,.076f,1.11f),0xefe1b4,48,8);
            m.Oval(p+Vector3.up*.073f,new Vector3(1.57f,.057f,1.03f),0x396861,48,8);
            m.Oval(p-Vector3.up*.24f,new Vector3(.82f,.34f,.78f),0x396861,24,8);
            m.Ring(p-Vector3.up*.19f,.74f,.036f,0xf3bd62,true);
            iqStand=m.Finish(world,pal.Paint(Color.white),"展示台");
        }
        void ObserveInquiry()
        {
            ViewInquiry(InquiryPage.Observe);
            iqRetake=false;iqConfirmed=false;iqBlank=false;
            iqMatch=iqAttribute=iqVisionSource="";
        }
        Rect EyeViewport()
        {
            float side=Min(504*ui.Scale,Screen.height*.66f);
            return new Rect(.5f-side/Screen.width*.5f,.5f-side/Screen.height*.5f,side/Screen.width,side/Screen.height);
        }
        Rect EyeFrame()
        {
            var v=EyeViewport();
            float size=v.height*Screen.height/ui.Scale;
            var c=ui.ScreenPt(new Vector2(Screen.width*.5f,Screen.height*.5f));
            return new Rect(c.x-size*.5f,c.y-size*.5f,size,size);
        }
        void InquiryCamera()
        {
            if(!Has(InquiryFeatures.Eye)||iqRegistry==null)return;
            if(InStudio)
            {
                DisplayModel(iqProfile.fieldCode);
                if(iqDisplay)
                {
                    iqDisplay.gameObject.SetActive(!iqBlank);
                    iqStand.gameObject.SetActive(true);
                    iqDisplay.position=iqStand.position=studio;
                    iqDisplay.rotation=iqStand.rotation=Quaternion.Euler(0,iqAngle,0);
                }
                cam.orthographic=false;
                cam.fieldOfView=2*Atan(1.64f/EyeViewport().height/4.8f)*Rad2Deg;
                var tilt=Quaternion.Euler(8,0,0);
                cam.transform.SetPositionAndRotation(studio+Vector3.up*1.07f+tilt*Vector3.back*4.8f,tilt);
            }
            else if(climbing&&stageZoom==0&&iqRegistry.At(standing,canopy)!=null)
            {
                DisplayModel(canopy.fields[standing/8].code);
                if(iqDisplay)
                {
                    int f=Terraces.Column(actor.position.x);
                    var p=new Vector3(f*Terraces.Span+4.65f,0,Terraces.Base+standing%8*Terraces.Pace+.9f);
                    p.y=Terraces.Ground(p.x,p.z)+.85f;
                    iqDisplay.gameObject.SetActive(true);iqStand.gameObject.SetActive(true);
                    iqDisplay.position=iqStand.position=p;
                    iqDisplay.rotation=iqStand.rotation=Quaternion.Euler(0,40,0);
                }
            }
            else if(iqDisplay&&iqStand.gameObject.activeSelf)
            {iqDisplay.gameObject.SetActive(false);iqStand.gameObject.SetActive(false);}
            PoseForIqTest();
            if(iqPhotograph&&page==Page.Inquiry&&iqPage==InquiryPage.Observe)
            {
                iqPhotograph=false;
                byte[] rgb=null;
                try{
                    rgb=CaptureInquiry();
                    SendInquiry(new InquiryRequest{feature="04",step="see",width=EyePixels,height=EyePixels,
                        leafRef=InStudio?"gallery":"valley",frameId="f"+(++iqFrame)},rgb);
                }catch(Exception e){NoticeIq("撮影できません。保存資料も使えます。");if(DryRun)Debug.LogWarning("Eye "+e.GetType().Name);}
                finally{if(rgb!=null)Array.Clear(rgb,0,rgb.Length);}
            }
        }
        partial void PoseForIqTest();
        byte[] CaptureInquiry()
        {
            var v=EyeViewport();
            int w=RoundToInt(EyePixels/v.width),h=RoundToInt(EyePixels/v.height);
            if(w<384||h<384||w>4096||h>4096)throw new ArgumentException();
            var old=RenderTexture.active;
            RenderTexture target=null;
            Texture2D px=null;
            try
            {
                target=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
                var shot=new UniversalRenderPipeline.SingleCameraRequest{destination=target};
                if(!RenderPipeline.SupportsRenderRequest(cam,shot))throw new InvalidOperationException();
                RenderPipeline.SubmitRenderRequest(cam,shot);
                RenderTexture.active=target;
                px=new Texture2D(EyePixels,EyePixels,TextureFormat.RGB24,false);
                px.ReadPixels(new Rect((w-EyePixels)/2,(h-EyePixels)/2,EyePixels,EyePixels),0,0,false);
                var image=px.GetRawTextureData<byte>();
                var result=new byte[EyePixels*EyePixels*3];
                int line=EyePixels*3;
                for(int y=0;y<EyePixels;y++)Unity.Collections.NativeArray<byte>.Copy(image,y*line,result,(EyePixels-1-y)*line,line);
                return result;
            }
            finally
            {
                RenderTexture.active=old;
                if(px)Destroy(px);
                if(target)RenderTexture.ReleaseTemporary(target);
            }
        }
        bool VisibleIq(string key)
        {
            if(!InStudio)return (key=="wheel"||key=="bridge")&&InquiryAnchors.Visible(cam,key,EyeViewport());
            return iqDisplay&&iqDisplay.gameObject.activeInHierarchy&&iqMeshCode==iqProfile.fieldCode&&key==iqProfile.propId&&
                EyeViewport().Contains((Vector2)cam.WorldToViewportPoint(iqDisplay.position+Vector3.up));
        }
        string ObservedName=>iqMatch=="bridge"?"木の橋":iqMatch=="wheel"?"水車":iqProfile.objectJa;
        // A preview must not switch subjects, unlock a discovery or reuse an
        // earlier result. A confirmed valley target changes subjects atomically.
        InquiryProfile ObservedProfile=>iqMatch=="bridge"?iqRegistry.At(59,canopy):
            iqMatch=="wheel"?iqRegistry.At(19,canopy):iqProfile;
        void ConfirmObservedSubject(InquiryProfile target)
        {
            if(target==iqProfile)return;
            string key=iqMatch,attribute=iqAttribute,source=iqVisionSource;
            iqPrevious=iqLabB==null?"":iqProfile.fieldCode+" の実験　"+iqLabB.Facts;
            FreshTopic(target,InquiryRegistry.Leaf(canopy,target.anchorLeaf));
            iqMatch=key;iqAttribute=attribute;iqVisionSource=source;
            ViewInquiry(InquiryPage.Observe);
        }
        void ObserveResult(InquiryRequest q,InquiryReply r)
        {
            if(iqPage!=InquiryPage.Observe||r.frameId!="f"+iqFrame||!VisibleIq(r.objectId)||
                !(r.first>=.19f&&r.first-r.second>=.00399f&&r.first<=1.00001f))
            {
                iqVisionSource="画像照合・保留";
                iqRetake=true;
                NoticeIq("もう少し近づいて、正面から写そう。");return;
            }
            iqMatch=r.objectId;
            bool known=iqMatch=="wheel"?r.attribute=="大きな輪に羽根板が並んでいる"||r.attribute=="中心から外へ棒が伸びている":
                iqMatch=="bridge"?r.attribute=="板が二つの岸を結んでいる"||r.attribute=="道の両側に手すりが並んでいる":
                r.attribute==iqProfile.captions[1]||r.attribute==iqProfile.captions[2];
            iqAttribute=known&&r.tokensOut>0?r.attribute:"";
            iqVisionSource=iqAttribute!=""?"画像照合 ＋ AI応答・画像":"画像照合";
        }
        void ObserveAction(string id)
        {
            switch(id)
            {
                case "inq.capture":
                    if(Live(InquiryFeatures.Eye)&&!iqPhotograph){iqPhotograph=true;iqRetake=false;iqMatch=iqAttribute=iqVisionSource="";}
                    break;
                case "inq.again":ObserveInquiry();break;
                case "inq.aim":ExitInquiry();break;
                case "inq.zoom":iqFieldCamera=false;ObserveInquiry();break;
                case "inq.world":iqFieldCamera=true;ObserveInquiry();break;
                case "inq.left":case "inq.right":case "inq.front":
                    iqAngle=id=="inq.front"?0:Clamp(iqAngle+(id=="inq.left"?-18:18),-54,54);
                    ObserveInquiry();break;
                case "inq.bridge":
                    iqMatch="bridge";iqVisionSource="保存済み観察";iqAttribute="道の両側に手すりが並んでいる";break;
                case "inq.saved":
                    iqMatch=InStudio?iqProfile.propId:"wheel";iqVisionSource="保存済み観察";
                    iqAttribute=InStudio?iqProfile.captions[1]:"輪のふちに板が並んでいる";break;
                case "inq.accept":
                    if(string.IsNullOrEmpty(iqMatch)||iqConfirmed)return;
                    if(iqMatch=="bridge"||iqMatch=="wheel")
                    {
                        if(ObservedProfile==null){NoticeIq("この対象は準備中です。");return;}
                        ConfirmObservedSubject(ObservedProfile);
                    }
                    iqConfirmed=true;
                    bool first=iqSession.discoveries.Add(iqProfile.profileId+"|"+iqMatch);
                    NoticeIq(first?"旅の図鑑に加えました。":"この旅で見つけたことがあります。");
                    break;
            }
        }
    }
}
