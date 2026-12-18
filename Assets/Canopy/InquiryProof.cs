#if UNITY_EDITOR || UNITY_STANDALONE_OSX
using System;
using System.IO;
using System.Collections;
using System.Globalization;
using UnityEngine;

namespace WorldTree
{
    // Synthetic touch recordings only. Disabled without an explicit empty
    // WT_PROOF directory. Never export questions, responses or learner data.
    public sealed partial class Journey
    {
        int iqEvents;
        InquiryReply iqSample;
        PracticeWitness CaptureWitness()=>new PracticeWitness(logbook,growth,history,trials,
            progressVersion,lessonsDone,mathScore,physicsScore,standing,chosen,unlocked?1:0,stage);
        partial void RecordIq(InquiryRequest q,InquiryReply r)
        {
            if(!simulated||string.IsNullOrEmpty(proof)||!scenario.StartsWith("inq"))return;
            iqEvents++;
            iqSample=r;
            float t=(float)(Time.realtimeSinceStartupAsDouble-iqBegan);
            string safe=string.Join("\t",q.profileId,q.feature,q.step,q.runId,r.model,r.modelRevision,
                r.tokensIn.ToString(),r.tokensOut.ToString(),r.elapsedMs.ToString(),
                Mathf.RoundToInt(t*1000).ToString(),r.tool,r.variantId,r.change,r.label,r.objectId,
                (r.attribute??"").Length>0?"attribute":"",r.first.ToString("F5",CultureInfo.InvariantCulture),
                r.second.ToString("F5",CultureInfo.InvariantCulture),string.Join(",",r.leaves??Array.Empty<int>()),
                string.Join(",",r.evidenceIds??Array.Empty<string>()),r.clipId,
                r.clipScore.ToString("F5",CultureInfo.InvariantCulture),r.clipNext.ToString("F5",CultureInfo.InvariantCulture),
                (r.reasonJa??"").Length>0?"selected-evidence":"");
            File.AppendAllText(Path.Combine(proof,"stages.tsv"),safe+"\n");
        }
        IEnumerator IdleIq()
        {
            double deadline=Time.realtimeSinceStartupAsDouble+48;
            while(IqBusy&&Time.realtimeSinceStartupAsDouble<deadline)yield return null;
            yield return null;
            Expect(!IqBusy,"inference resolved");
        }
        IEnumerator ClickIq(string button)
        {
            yield return Tap(button);
            yield return IdleIq();
        }
        void InspectIq()
        {
            int overflow=ui.CheckText("inquiry "+iqPage);
            foreach(var item in ui.Hits)
            {
                if(item.Key=="")continue;
                if(ui.Hit(item.Value.center)!=item.Key)throw new Exception("Covered: "+item.Key);
            }
            if(overflow>0)throw new Exception("Inquiry text overflow "+iqPage);
        }
        IEnumerator ProofSnap(string frame)
        {
            yield return Snap(frame);
            InspectIq();
            if(film!=null)yield return new WaitForSecondsRealtime(1.75f);
        }
        IEnumerator InquiryProof()
        {
            if(scenario=="inqSwitch"){yield return InquirySwitches();yield break;}
            if(scenario=="inqDials"){yield return InquiryDials();yield break;}
            if(scenario=="inqCycle"){yield return CycleInquiry();yield break;}
            if(scenario=="inqInterrupt"){yield return InquiryInterruptions();yield break;}
            if(scenario=="inqBadIndex"){yield return InquiryIndexMismatch();yield break;}
            if(scenario=="inqBridge"){yield return BridgeSwitch();yield break;}
            if(scenario=="inqLive"||scenario=="inqManual"||scenario=="inqRoutes"){yield return AllInquiries();yield break;}
            if(scenario=="inqDevelop"||scenario=="inqVision"||scenario=="inqValley"){yield return EyeProof();yield break;}
            bool live=scenario=="inqDemo";
            if(film!=null)yield return new WaitForSecondsRealtime(3.5f);
            yield return Tap("start");
            var witness=CaptureWitness();
            var pos=actor.position;
            var angle=yaw;
            yield return Snap("00-field");
            if(film!=null)yield return new WaitForSecondsRealtime(1.6f);
            yield return Tap("inq.open");
            yield return ProofSnap("01-hub");
            Expect(live==Live(InquiryFeatures.Eye),"capabilities live="+live);
            yield return Tap("inq.observe");
            yield return Tap("inq.zoom");
            yield return ProofSnap("02-object");
            if(live)
            {
                yield return ClickIq("inq.capture");
                yield return ProofSnap("03-vision");
                Debug.Log("IQ vision object="+iqMatch+" attributed="+(iqAttribute!="")+" "+iqNotice);
            }
            if(iqMatch=="")yield return Tap("inq.saved");
            yield return Tap("inq.accept");
            yield return ProofSnap("04-album");
            yield return Tap("inq.search");
            yield return ProofSnap("05-query");
            yield return ClickIq(live?"inq.find":"inq.keyword");
            yield return ProofSnap("06-results");
            if(!live)Expect(Array.IndexOf(iqRanks,19)>=0&&iqCites==null&&iqReasons==null,"saved waterwheel keyword result");
            if(live)
            {
                Expect(Array.IndexOf(iqRanks,19)>=0,"waterwheel in top three");
                var eye=cam.transform.position;
                var view=cam.transform.rotation;
                var sector=region;
                var progress=progressVersion;
                yield return Tap("inq.map");
                yield return new WaitForSecondsRealtime(1.28f);
                Expect(stars&&iqMap,"projection");
                yield return Snap("07-map");
                if(film!=null)yield return new WaitForSecondsRealtime(2.7f);
                yield return Tap("back");
                yield return new WaitForSecondsRealtime(1.2f);
                Expect(!iqMap&&page==Page.Inquiry&&iqPage==InquiryPage.Results,"return from projection");
                var delta=Vector3.Distance(eye,cam.transform.position);
                var rotation=Quaternion.Angle(view,cam.transform.rotation);
                Expect(delta<.1f&&rotation<2&&sector==region&&progress==progressVersion&&
                    witness.Unchanged(CaptureWitness()),FormattableString.Invariant($"map camera d={delta:F4} angle={rotation:F3}"));
            }
            yield return Tap("inq.lab");
            yield return ProofSnap("08-lab");
            yield return Tap("inq.guess0");
            if(live)
            {
                yield return ClickIq("inq.offer");
                yield return ProofSnap("09-offer");
                Expect(iqProposal&&Variant=="B","model proposed head only");
                yield return ClickIq("inq.confirm");
            }
            else yield return Tap("inq.manual");
            yield return ProofSnap("10-calculation");
            Expect(iqMeasured&&iqLabA.Value==90&&iqLabB.Value==45&&iqAiLab==live,"confirmed A and B");
            yield return Tap("inq.inspect");
            yield return ProofSnap("11-bars");
            yield return Tap("inq.teach");
            yield return ProofSnap("12-yokai");
            if(live){
                yield return Tap("inq.example");yield return ClickIq("inq.submit");
                yield return ProofSnap("13-advice");Expect(iqAdvice&&!iqDuel.Complete,"teaching proposal only");
                yield return Tap("inq.cards");
                if(iqSeal!=0)yield return Tap("inq.a");
            }
            yield return Tap("inq.card"+(1-iqCorrectA));
            Expect(!iqDuel.SealA,"wrong concept retries");
            if(film!=null)yield return new WaitForSecondsRealtime(1.6f);
            yield return Tap("inq.card"+iqCorrectA);
            if(film!=null)yield return new WaitForSecondsRealtime(1.6f);
            yield return Tap("inq.card"+iqCorrectB);
            yield return ProofSnap("14-transfer");
            yield return Tap("inq.transfer0");
            Expect(!iqDuel.Complete,"transfer retry");
            if(film!=null)yield return new WaitForSecondsRealtime(1.7f);
            yield return Tap("inq.transfer1");
            Expect(iqDuel.Complete,"both concepts and independent transfer");
            yield return ProofSnap("15-taught");
            yield return Tap("inq.exit");
            Expect(page==Page.Field&&actor.position==pos&&yaw==angle&&witness.Unchanged(CaptureWitness()),"no progression or movement");
            Expect(live?iqEvents>=6:iqEvents==0,"model stages "+iqEvents);
            yield return Snap("16-return");
            // Allow both the end of a track and the normal volume ramp.
            yield return new WaitForSecondsRealtime(1.45f);
            if(players[1-deck].isPlaying||players[deck].clip.length-players[deck].time<5.0f)
                yield return new WaitForSecondsRealtime(5.5f);
            Expect(scoreId>0&&Mathf.Abs(players[deck].volume-musicVolume*.82f)<.02f,"field volume restored");
            yield return SampleMusic(scoreId);
        }
    }
}
#endif
