#if UNITY_EDITOR || UNITY_STANDALONE_OSX
using System;
using System.IO;
using System.Collections;
using System.Globalization;
using UnityEngine;

namespace WorldTree
{
    public sealed partial class Journey
    {
        bool iqRig;
        Vector3 iqEye,iqLook;
        partial void PoseForIqTest()
        {
            if(!simulated||!iqRig||page!=Page.Inquiry||iqPage!=InquiryPage.Observe)return;
            cam.fieldOfView=50;
            cam.transform.SetPositionAndRotation(iqEye,Quaternion.LookRotation(iqLook-iqEye));
        }
        IEnumerator EyeSpecimen(string key)
        {
            iqSample=null;
            byte[] pixels=CaptureInquiry();
            try{
                SendInquiry(new InquiryRequest{feature="04",step="specimen",width=EyePixels,height=EyePixels,
                    frameId="development",leafRef=InStudio?"gallery":"valley"},pixels);
            }finally{Array.Clear(pixels,0,pixels.Length);}
            yield return IdleIq();
            if(iqSample==null||iqSample.scores?.Length!=512)throw new Exception("No reference "+key);
            File.AppendAllText(Path.Combine(proof,"development.tsv"),key+"\t"+
                string.Join("\t",Array.ConvertAll(iqSample.scores,s=>s.ToString("R",CultureInfo.InvariantCulture)))+"\n");
            iqSample=null;
        }
        IEnumerator EyeTrial(string id,string expected,bool capture)
        {
            iqSample=null;
            bool inView=expected=="none"?false:VisibleIq(expected);
            yield return ClickIq("inq.capture");
            string answer=iqMatch==""?"none":iqMatch;
            bool seen=iqSample!=null&&iqSample.model!=null&&iqSample.model.Contains("clip");
            bool ok=seen&&answer==expected&&(expected=="none"||inView&&iqAttribute!=""&&iqSample.tokensOut>0);
            string row=string.Join("\t",id,expected,inView.ToString(),answer,iqAttribute!=""?"attribute":"-",
                ok?"pass":"fail",iqSample?.objectId??"",iqSample?.first.ToString("F6",CultureInfo.InvariantCulture)??"",
                iqSample?.second.ToString("F6",CultureInfo.InvariantCulture)??"",
                iqSample?.clipId??"",iqAttribute==""?"-":iqMatch=="bridge"?
                    (iqAttribute.StartsWith("板")?"1":"2"):iqMatch=="wheel"?
                    (iqAttribute.StartsWith("大きな")?"1":"2"):Array.IndexOf(iqProfile.captions,iqAttribute).ToString());
            File.AppendAllText(Path.Combine(proof,"vision.tsv"),row+"\n");
            if(capture||!ok||Environment.GetEnvironmentVariable("WT_IQ_ART")=="1")yield return Snap(id);
            if(iqMatch!="")yield return Tap("inq.again");
        }
        IEnumerator EyeProof()
        {
            bool calibrate=scenario=="inqDevelop";
            yield return Tap("start");
            yield return Tap("inq.open");
            if(scenario!="inqValley")
            {
                foreach(var p in iqRegistry.profiles)
                {
                    if(!calibrate&&!IncludeIq(p.fieldCode))continue;
                    int n=InquiryRegistry.Leaf(canopy,p.anchorLeaf);
                    FreshTopic(p,n);iqFieldCamera=false;ObserveInquiry();
                    if(calibrate){
                        foreach(float angle in new[]{-29f,6f,32f}){
                            iqAngle=angle;yield return null;yield return null;
                            yield return EyeSpecimen(p.propId);
                        }
                        if(n==19){iqBlank=true;yield return null;yield return null;yield return EyeSpecimen("empty");iqBlank=false;}
                    }
                    else
                    {
                        yield return null;yield return null;
                        yield return EyeTrial(p.fieldCode+"-front",p.propId,true);
                        yield return Tap("inq.right");
                        yield return EyeTrial(p.fieldCode+"-side",p.propId,false);
                        iqBlank=true;yield return null;yield return null;
                        yield return EyeTrial(p.fieldCode+"-absent","none",false);
                        iqBlank=false;
                    }
                }
            }
            if(calibrate||scenario=="inqValley")
            {
                FreshTopic(iqRegistry.At(19,canopy),19);iqFieldCamera=true;ObserveInquiry();
                iqRig=true;
                foreach(var key in new[]{"wheel","bridge"})
                {
                    bool wheel=key=="wheel";
                    var center=InquiryAnchors.Center(key);
                    for(int j=0;j<(calibrate?5:10);j++)
                    {
                        float s=calibrate?(j-2)*.39f:(j-4.5f)*.172f;
                        // Development and held-out radii and elevation samples are disjoint.
                        Vector3 offset=wheel?
                            new Vector3(6*s,calibrate?1:2.1f*(j%3)-1.4f,calibrate?-18f:-15.8f-.64f*j):
                            new Vector3(s*5,calibrate?5:3.3f+.46f*j,calibrate?-19:-16-.75f*j);
                        iqEye=center+offset;iqLook=center;
                        float prior=zone;
                        zone=calibrate?.41f:.08f+.087f*j;
                        yield return null;yield return null;
                        if(calibrate)yield return EyeSpecimen(key);
                        else yield return EyeTrial(key+"-"+j,key,j==0||j==9);
                        if(j%2==0)
                        {
                            iqLook=iqEye+new Vector3(offset.x,j%4==0?38:6,offset.z);
                            yield return null;yield return null;
                            if(calibrate)yield return EyeSpecimen(j%4==0?"sky":"land");
                            else yield return EyeTrial("away-"+key+"-"+j,"none",j==0);
                        }
                        zone=prior;
                    }
                }
                if(!calibrate)
                {
                    // Two views originally taken to be positives. The arch
                    // fills the frame, so the correct action is to abstain.
                    foreach(int j in new[]{0,8})
                    {
                        iqLook=InquiryAnchors.Center("bridge");
                        iqEye=iqLook+new Vector3((j-4.5f)*.172f*11,3.3f+.46f*j,-16-.75f*j);
                        yield return null;yield return null;
                        yield return EyeTrial("occluded-"+j,"none",true);
                    }
                }
                iqRig=false;
            }
            yield return Tap("inq.exit");
            Expect(iqSession.discoveries.Count==0,"no registration without confirmation");
        }
    }
}
#endif
