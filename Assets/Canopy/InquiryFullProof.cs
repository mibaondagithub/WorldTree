#if UNITY_EDITOR || UNITY_STANDALONE_OSX
using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace WorldTree
{
    public sealed partial class Journey
    {
        IEnumerator BridgeSwitch()
        {
            yield return Tap("start");
            var before=CaptureWitness();
            yield return Tap("inq.open");
            yield return Tap("inq.lab");yield return Tap("inq.guess0");yield return Tap("inq.manual");
            Expect(iqLabB.Value==45,"valley experiment");
            yield return Tap("inq.hub");yield return Tap("inq.observe");yield return Tap("inq.bridge");
            yield return Tap("inq.detail");
            Expect(StudyProfile.fieldCode=="2.1"&&Anchor==19&&!iqConfirmed,"bridge preview isolated");
            yield return Tap("inq.resume");yield return Tap("inq.accept");
            Expect(Anchor==59&&iqPrevious.StartsWith("1.3 ")&&iqOriginLeaf==19&&iqTrialA==null&&
                   iqLabB==null&&TeachBase.Unit==" N"&&TeachBase.Value==4,"bridge has own observation");
            yield return Tap("inq.search");
            Expect(inqDraft==iqProfile.promptJa,"bridge query");
            yield return Tap("back");yield return Tap("inq.teach");
            Expect(TeachBase.Value==4&&iqDuel.Turns==0,"no old teaching case");
            yield return Snap("bridge-teach");
            yield return Tap("inq.exit");Expect(before.Unchanged(CaptureWitness()),"valley unchanged");
        }
        bool IncludeIq(string code)
        {
            string selected=Environment.GetEnvironmentVariable("WT_IQ_FIELDS");
            return string.IsNullOrEmpty(selected)||Array.IndexOf(selected.Split(','),code)>=0;
        }
        void ProofRow(string file,params string[] columns)
        {
            File.AppendAllText(Path.Combine(proof,file+".tsv"),string.Join("\t",columns)+"\n");
        }
        static string Mark(bool pass)=>pass?"pass":"fail";
        IEnumerator AllInquiries()
        {
            bool live=scenario=="inqLive",routes=scenario=="inqRoutes";
            yield return Tap("rdstart");
            int used=0;
            foreach(var p in iqRegistry.profiles)
            {
                if(!IncludeIq(p.fieldCode))continue;
                int anchor=InquiryRegistry.Leaf(canopy,p.anchorLeaf),f=anchor/8;
                yield return Tap("rdGroup"+canopy.fields[f].group);
                yield return Tap("rdField"+f);
                for(int j=0;j<(routes?8:1);j++)
                {
                    int h=routes?j:anchor%8;
                    yield return Tap("rdHeight"+h);
                    yield return Tap("rdread");
                    int n=f*8+h;
                    Expect(page==Page.Courses&&chosen==n,"chapter "+n);
                    var before=CaptureWitness();
                    var position=actor.position;
                    yield return Tap("inq.open");
                    Expect(page==Page.Inquiry&&iqOriginLeaf==n&&iqLeaf==n&&Anchor==anchor&&iqProfile==p&&!IqField,"origin "+n);
                    InspectIq();
                    string[] entries={"inq.observe","inq.search","inq.lab","inq.teach"};
                    foreach(string entry in entries)Expect(ui.Hit(ui.Center(entry))==entry,"reachable "+entry);
                    if(!routes)yield return AcrossInquiry(p,live);
                    yield return Tap("inq.exit");
                    Expect(page==Page.Courses&&chosen==n&&position==actor.position&&
                           before.Unchanged(CaptureWitness())&&!IqBusy,"return "+n);
                    ProofRow("routes",p.fieldCode,n.ToString(),anchor.ToString(),"04,01,18,11","pass");
                    yield return Tap("rdroutes");
                    used++;
                }
            }
            Expect(used>0,"paths "+used);
            if(!routes)
                Expect(iqSession.completed.Count==used&&iqSession.discoveries.Count==used,"practice records "+used);
            if(!live)Expect(iqEvents==0,"no model traffic");
        }
        IEnumerator AcrossInquiry(InquiryProfile p,bool live)
        {
            string code=p.fieldCode;
            foreach(var feature in new[]{InquiryFeatures.Eye,InquiryFeatures.Search,InquiryFeatures.Lab,InquiryFeatures.Teach})
                Expect(live==Live(feature),"explicit mode "+feature);
            int initial=iqEvents;
            yield return Tap("inq.observe");
            InspectIq();
            if(live)yield return ClickIq("inq.capture");
            bool observed=live&&iqMatch==p.propId&&iqAttribute!=""&&iqSample!=null&&iqSample.tokensOut>0;
            if(iqMatch=="")yield return Tap("inq.saved");
            if(!live)observed=iqVisionSource=="保存済み観察"&&iqAttribute!=""&&iqMatch==p.propId;
            Expect(iqMatch==p.propId&&!iqConfirmed,"no registration yet");
            yield return Tap("inq.detail");InspectIq();
            yield return Tap("inq.resume");
            yield return Tap("inq.accept");
            Expect(iqConfirmed&&iqSession.discoveries.Contains(p.profileId+"|"+p.propId),"album");
            ProofRow("journey",code,"04",Mark(observed),p.propId,(iqEvents-initial).ToString());
            yield return Tap("inq.search");InspectIq();
            Expect(inqDraft==p.promptJa,"editable question");
            yield return ClickIq(live?"inq.find":"inq.keyword");
            InspectIq();
            int rank=Array.IndexOf(iqRanks,Anchor);
            bool citation=rank>=0&&iqCites!=null&&iqCites[rank]!=""&&iqReasons[rank]!="";
            bool search=live?citation:iqSearchSource=="保存資料・ことば検索"&&rank>=0&&iqCites==null&&iqReasons==null;
            if(citation)
            {
                // Only synthetic journeys write offsets. No generated prose in logs.
                var lesson=canopy.Lesson(Anchor);
                string paragraph=iqCites[rank].EndsWith("#idea",StringComparison.Ordinal)?lesson.idea:lesson.example;
                string s=iqReasons[rank];
                string quote=s.Substring(1,s.IndexOf('』')-1);
                int offset=("。"+paragraph).IndexOf("。"+quote+"。",StringComparison.Ordinal);
                bool focus=InquiryCitation.Generated(s);
                ProofRow("passages",code,iqCites[rank],offset.ToString(),quote.Length.ToString(),focus?"focus":"quote");
            }
            if(live&&Environment.GetEnvironmentVariable("WT_IQ_ART")=="1")yield return ProofSnap(code+"-search");
            // A miss must remain a miss, including when the player can continue
            // by using the explicit chapter shortcut below.
            if(rank>=0)yield return Tap("inq.preview"+rank);
            else
            {
                yield return Tap("inq.last");
                yield return Tap("inq.target");
            }
            Expect(iqPreview==Anchor,"correct chapter");
            InspectIq();
            yield return Tap("back");
            if(rank<0)yield return ClickIq("inq.keyword");
            yield return Tap("inq.link");InspectIq();
            Expect(iqPreview==Reference&&iqPreview!=Anchor,"independent reading");
            yield return Tap("back");
            ProofRow("journey",code,"01",Mark(search),(rank+1).ToString(),citation?iqCites[rank]:"-",p.linkRef);
            yield return Tap("inq.lab");InspectIq();
            yield return Tap("inq.guess0");
            yield return Tap("inq.detail");InspectIq();
            yield return Tap("back");
            Expect(iqGuess==0&&Variant=="B","guess retained");
            if(live)
            {
                yield return ClickIq("inq.offer");InspectIq();
                if(iqProposal&&Variant=="B")yield return ClickIq("inq.confirm");
                else if(iqProposal)yield return Tap("inq.reject");
            }
            bool modelLab=live&&iqMeasured&&iqAiLab&&iqExplain!=""&&iqMeasuredVariant==1;
            if(!iqMeasured)
            {
                if(Variant!="B"){yield return Tap("back");yield return Tap("inq.lab");yield return Tap("inq.guess0");}
                yield return Tap("inq.manual");
            }
            bool measured=iqMeasured&&iqMeasuredVariant==1&&iqLabA.Facts==CaseStudy.Run(code,"A").Facts&&
                iqLabB.Facts==CaseStudy.Run(code,"B").Facts;
            Expect(measured,"measured");
            yield return Tap("inq.inspect");InspectIq();
            Expect(iqOpened,"changed row");
            bool lab=live?modelLab:measured&&!iqAiLab;
            ProofRow("journey",code,"18",Mark(lab),iqChange,iqLabA.Amount,iqLabB.Amount,iqAiLab?"model":"manual");
            if(!lab||Environment.GetEnvironmentVariable("WT_IQ_ART")=="1")yield return Snap(code+"-lab");
            int beforeLens=iqEvents;
            yield return Tap("inq.lens");InspectIq();
            Expect(iqLens&&iqStep==0,"comparison trace begins");
            if(iqReplay)yield return Tap("inq.hold");
            yield return Tap("inq.after");InspectIq();
            Expect(iqStep==1&&StepCount>1,"next measurement");
            if(Environment.GetEnvironmentVariable("WT_IQ_ART")=="1")yield return ProofSnap(code+"-trace");
            yield return Tap("inq.before");
            yield return Tap("inq.fold");
            Expect(!iqLens&&iqStep==0&&iqMeasured&&iqOpened&&iqEvents==beforeLens,"evidence only");
            ProofRow("trace",code,p.labKind,StepCount.ToString(),"pass");
            yield return Tap("inq.teach");InspectIq();
            if(Environment.GetEnvironmentVariable("WT_IQ_ART")=="1")yield return ProofSnap(code+"-teach");
            string label="cards";
            if(live)
            {
                yield return Tap("inq.example");yield return ClickIq("inq.submit");InspectIq();
                label=iqAdvice?iqLabel:"unknown";
                if(Environment.GetEnvironmentVariable("WT_IQ_ART")=="1")yield return ProofSnap(code+"-advice");
                Expect(!iqDuel.SealA&&!iqDuel.SealB&&!iqDuel.Complete,"no auto award");
                if(iqAdvice)yield return Tap("inq.cards");
                if(iqSeal!=0)yield return Tap("inq.a");
            }
            yield return Tap("inq.card"+(1-iqCorrectA));
            Expect(!iqDuel.SealA,"practice correction");
            yield return Tap("inq.card"+iqCorrectA);
            Expect(TeachingVoice()==p.askB,"second concept prompt "+code);
            yield return Tap("inq.card"+iqCorrectB);
            InspectIq();
            if(live&&Environment.GetEnvironmentVariable("WT_IQ_ART")=="1")yield return ProofSnap(code+"-transfer");
            int[] keys=iqKeys.At(p.profileId);
            int wrong=Array.FindIndex(new[]{0,1,2},i=>Array.IndexOf(keys,i)<0);
            if(wrong>=0)
            {
                yield return Tap("inq.transfer"+wrong);
                Expect(iqTransferRetry&&!iqDuel.Complete,"new case correction");
            }
            yield return Tap("inq.transfer"+keys[0]);
            InspectIq();
            Expect(iqDuel.Complete&&iqSession.completed.Contains(p.profileId),"completed "+code);
            ProofRow("journey",code,"11",Mark(!live||label=="contradiction"),label,keys[0].ToString(),(iqEvents-initial).ToString());
            yield return Tap("inq.link");
            var next=iqRegistry.At(iqPreview,canopy);
            if(next!=null&&next.fieldCode!=code)
            {
                yield return Tap("inq.topic");
                Expect(iqProfile==next&&iqPrevious.StartsWith(code+" ")&&iqLabB==null&&iqDuel==null&&
                    inqDraft==""&&iqTools==null&&!IqBusy&&iqRanks.Length==0,"fresh topic");
                ProofRow("links",code,next.fieldCode,"pass");
            }
        }
    }
}
#endif
