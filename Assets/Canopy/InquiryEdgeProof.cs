#if UNITY_EDITOR || UNITY_STANDALONE_OSX
using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace WorldTree
{
    public sealed partial class Journey
    {
        bool HasButton(string id)=>ui.Hits.Exists(hit=>hit.Key==id);
        IEnumerator CycleInquiry()
        {
            yield return Tap("start");
            var grade=CaptureWitness();
            bool enabled=iqFlags!=0;
            var start=Time.realtimeSinceStartupAsDouble;
            // Both groups use the same camera and map. The control spends the
            // remainder looking at the field. Real-time runs include inference.
            for(int i=0;i<20;i++)
            {
                yield return Tap("map");yield return new WaitForSecondsRealtime(1.18f);
                yield return Drag(new Vector2(ui.X-65,ui.Y+182),new Vector2(165,-51),27);
                yield return Tap("back");yield return new WaitForSecondsRealtime(1.23f);
                Expect(page==Page.Field&&HasButton("inq.open")==enabled,"field "+i);
                int stepStart=iqEvents;
                if(enabled){
                    yield return Tap("inq.open");yield return Tap("inq.observe");
                    if(HasButton("inq.zoom"))yield return Tap("inq.zoom");
                    yield return ClickIq("inq.capture");
                    Expect(iqMatch=="prop.1.3"&&iqAttribute!="","repeated image");
                    yield return Tap("inq.accept");
                    yield return Tap("inq.search");yield return ClickIq("inq.find");
                    Expect(iqCites!=null&&Array.IndexOf(iqRanks,19)>=0,"repeated retrieval");
                    yield return Tap("inq.exit");
                    Expect(iqSession.discoveries.Count==1&&iqEvents-stepStart==3,"one album entry");
                }
                Expect(grade.Unchanged(CaptureWitness())&&page==Page.Field&&!IqBusy&&
                    !iqSession.Waiting&&!InStudio&&ScorePlaying,"clean return "+i);
                ProofRow("cycles",(i+1).ToString(),(iqEvents-stepStart).ToString(),
                    iqSession.discoveries.Count.ToString(),(iqBackend?.BufferedBytes??0).ToString(),
                    UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong().ToString(),GC.GetTotalMemory(false).ToString());
                var until=start+30.0*(i+1);
                while(Time.realtimeSinceStartupAsDouble<until)yield return null;
            }
            double elapsed=Time.realtimeSinceStartupAsDouble-start;
            Expect(elapsed>=600&&grade.Unchanged(CaptureWitness())&&scoreId>0&&ScorePlaying,"ten minutes "+elapsed);
            iqBackend?.Cancel();
            yield return null;
            Expect((iqBackend?.BufferedBytes??0)==0&&iqPending==null&&!iqPhotograph,"no outstanding buffers");
            yield return Snap("20-return");
        }
        IEnumerator InquirySwitches()
        {
            yield return Tap("start");
            var grades=CaptureWitness();
            bool disabled=iqFlags==0;
            Expect(HasButton("inq.open")==!disabled,"door matches enabled features");
            if(disabled){
                Expect(iqBackend==null&&iqEvents==0,"disabled and idle");
                yield return Tap("map");yield return new WaitForSecondsRealtime(1.1f);
                yield return Tap("back");yield return new WaitForSecondsRealtime(1.1f);
                Expect(page==Page.Field&&grades.Unchanged(CaptureWitness()),"ordinary controls remain");
                yield break;
            }
            yield return Tap("inq.open");
            Expect(iqPage==InquiryPage.Hub&&Anchor==19&&iqOriginLeaf==19,"direct physics 19");
            string[] ids={"inq.observe","inq.search","inq.lab","inq.teach"};
            var pages=new[]{InquiryPage.Observe,InquiryPage.Query,InquiryPage.Lab,InquiryPage.Teach};
            for(int i=0;i<ids.Length;i++)
            {
                bool enabled=Has((InquiryFeatures)(1<<i));
                InspectIq();
                Expect(HasButton(ids[i])==enabled,"entry "+ids[i]+" "+enabled);
                if(!enabled)continue;
                yield return Tap(ids[i]);InspectIq();
                Expect(iqPage==pages[i],"standalone "+ids[i]);
                if(i==0){
                    if(HasButton("inq.zoom"))yield return Tap("inq.zoom");yield return Tap("inq.saved");yield return Tap("inq.accept");
                    Expect(iqConfirmed&&iqSession.discoveries.Count==1,"discovery");
                }
                if(i==1){
                    yield return Tap("inq.keyword");InspectIq();
                    Expect(iqSearchSource=="保存資料・ことば検索","text search independent");
                }
                if(i==2){
                    yield return Tap("inq.guess3");yield return Tap("inq.next");
                    Expect(IqCondition==iqProfile.variants[2]&&iqHead==2,"4.5 m control");
                    yield return Tap("inq.flow");
                    Expect(iqCustom&&iqHead==2&&iqFlow==2,"one manual change");
                    yield return Tap("inq.manual");yield return Tap("inq.inspect");InspectIq();
                    Expect(iqMeasured&&iqLabB.Value==202.5,"local 6 kg/s and 4.5 m");
                }
                if(i==3){
                    yield return Tap("inq.card"+iqCorrectA);
                    yield return Tap("inq.card"+iqCorrectB);
                    yield return Tap("inq.transfer1");
                    Expect(iqDuel.Complete,"cards alone");
                }
                yield return Tap("back");
                Expect(iqPage==InquiryPage.Hub,"standalone hub");
            }
            if(Has(InquiryFeatures.Eye)){
                yield return Tap("inq.observe");if(HasButton("inq.zoom"))yield return Tap("inq.zoom");yield return Tap("inq.saved");
                yield return Tap("inq.accept");
                Expect(iqSession.discoveries.Count==1,"duplicate observation ignored");
            }
            string old=iqSession.Id;
            yield return Tap("inq.exit");
            Expect(grades.Unchanged(CaptureWitness())&&iqEvents==0,"overlay made no progress changes");
            yield return Tap("pause");yield return Tap("confirm");yield return Tap("reset");
            yield return Tap("start");yield return Tap("inq.open");
            Expect(iqSession.Id!=old&&iqSession.discoveries.Count==0&&iqSession.completed.Count==0&&!IqBusy,"fresh journey");
            yield return Tap("inq.exit");
        }
        IEnumerator InquiryDials()
        {
            yield return Tap("rdstart");
            yield return Tap("rdGroup0");yield return Tap("rdField2");yield return Tap("rdHeight3");
            yield return Tap("rdexhibit");yield return Tap("labA2");yield return Tap("labB1");
            var original=desk;
            var grade=CaptureWitness();
            yield return Tap("inq.open");
            Expect(iqOriginLeaf==19&&Anchor==19&&IqLevel==3,"workshop origin");
            yield return Tap("inq.lab");yield return Tap("inq.guess1");
            yield return Tap("inq.eff");yield return Tap("inq.manual");yield return Tap("inq.inspect");
            Expect(iqLabB.Rest==0&&iqLabB.Value==60,"100 percent and zero residual");
            yield return Tap("inq.lens");yield return ProofSnap("100-percent");
            yield return Tap("back");yield return Tap("inq.redo");
            yield return Tap("inq.guess2");yield return Tap("inq.eff");yield return Tap("inq.eff");
            yield return Tap("inq.manual");yield return Tap("inq.inspect");yield return ProofSnap("zero-percent");
            Expect(iqLabB.Value==0&&iqLabB.Rest==60,"0 percent and zero shaft");
            yield return Tap("inq.exit");
            Expect(dialA==2&&dialB==1&&desk==original&&chosen==19&&grade.Unchanged(CaptureWitness()),"workshop dials and progress");
        }
        InquiryReply LateIq(InquiryRequest q)=>new InquiryReply {
            v=q.v,requestRevision=q.requestRevision,sessionId=q.sessionId,requestId=q.requestId,
            profileId=q.profileId,profileRevision=q.profileRevision,runId=q.runId,
            feature=q.feature,step=q.step,frameId=q.frameId,status="ok",source="local_model"
        };
        // Run only in a separate QA app whose index edition has been changed.
        IEnumerator InquiryIndexMismatch()
        {
            yield return Tap("start");
            var before=CaptureWitness();
            yield return Tap("inq.open");yield return Tap("inq.search");
            yield return Tap("inq.clear");
            foreach(char c in "水車")CommitChar(c);
            yield return ClickIq("inq.find");
            Expect(iqSearchSource=="意味検索に失敗"&&iqRanks.Length==0&&iqCites==null&&
                iqEvents==0&&!iqSession.Waiting,"rejected damaged index without attribution");
            yield return ProofSnap("01-index");
            yield return Tap("inq.keyword");
            Expect(iqLastFind=="水車"&&iqSearchSource=="意味検索に失敗 → ことば検索"&&
                iqRanks.Length>0&&iqReasons==null&&iqCites==null,"keyword retry from same query");
            yield return ProofSnap("02-keyword");
            yield return Tap("inq.preview0");InspectIq();
            yield return Tap("inq.exit");
            Expect(before.Unchanged(CaptureWitness())&&page==Page.Field,"return without grading");
        }
        IEnumerator InquiryInterruptions()
        {
            yield return Tap("start");
            var grade=CaptureWitness();
            yield return Tap("inq.open");yield return Tap("inq.search");yield return Tap("inq.clear");
            Expect(editing,"Japanese text entry");
            foreach(char c in "水車の効率")CommitChar(c);
            composition="をしりたい";dirty=true;
            yield return Tap("inq.keyword");
            Expect(iqPage==InquiryPage.Query&&editing&&inqDraft=="水車の効率"&&!IqBusy&&iqEvents==0,"uncommitted IME cannot search");
            SuspendInquiry();
            Expect(!editing&&composition.Length==0&&inqDraft=="水車の効率","pause drops composition only");
            yield return Tap("back");
            yield return Tap("inq.observe");
            if(HasButton("inq.zoom"))yield return Tap("inq.zoom");
            yield return Tap("inq.capture");
            Expect(iqPending!=null&&iqPending.feature=="04","photo in flight");
            var late=LateIq(iqPending);
            SuspendInquiry();yield return null;
            Expect(!IqBusy&&!iqSession.Waiting&&iqMatch=="","photo cancelled on suspension");
            yield return Tap("back");yield return Tap("inq.lab");yield return Tap("inq.guess0");
            yield return Tap("inq.offer");
            Expect(iqPending!=null&&iqPending.feature=="18","experiment in flight");
            var lab=LateIq(iqPending);
            int revision=iqPending.requestRevision;
            InquiryAction("inq.offer");
            Expect(iqPending.requestRevision==revision,"repeated tap did not start twice");
            Expect(!iqSession.Consume(late,Time.realtimeSinceStartupAsDouble)&&iqSession.Waiting,"old image rejected");
            InquiryAction("inq.cancel");yield return null;
            Expect(!iqProposal&&!iqMeasured&&!IqBusy,"no unattended action");
            yield return Tap("back");yield return Tap("inq.search");yield return Tap("inq.find");
            Expect(iqPending!=null&&iqPending.step=="lookup","search active");
            Expect(!iqSession.Consume(lab,Time.realtimeSinceStartupAsDouble)&&iqSession.Waiting,"late experiment rejected");
            FailIq("時間切れ・手元の資料を使えます");yield return null;
            yield return Tap("inq.last");yield return Tap("inq.keyword");
            Expect(iqSearchSource.StartsWith("意味検索に失敗"),"fallback preserves failure source");
            yield return ProofSnap("timeout-source");
            yield return Tap("inq.exit");
            Expect(!IqBusy&&!iqSession.Waiting&&iqSession.discoveries.Count==0&&grade.Unchanged(CaptureWitness()),"no pending effect");
        }
    }
}
#endif
