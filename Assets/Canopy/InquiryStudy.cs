using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    public sealed partial class Journey
    {
        InquiryTools iqTools;
        InquiryDuel iqDuel;
        Reading iqLabA,iqLabB,iqTrialA,iqTrialB;
        bool iqAiLab,iqAdvice,iqProposal,iqMeasured,iqOpened,iqTransferRetry,iqCustom;
        string iqExplain="",iqPair="",iqChange="",iqLabel="",iqIntention="",iqStyle="",iqTrialCompare="";
        int iqVariant,iqGuess,iqSeal,iqCorrectA,iqCorrectB,iqMeasuredVariant;
        int iqFlow=1,iqHead=1,iqEff=2;
        readonly double[] iqFlowList={2,4,6},iqHeadList={1.5,3,4.5},iqEffList={0,50,75,100};
        bool WheelStudy=>iqProfile.fieldCode=="1.3";
        static readonly string[] PowerGuess={"半分","同じ","2倍","予想しない"};
        static readonly string[] ChangeGuess={"変わる","変わらない","予想しない"};
        string[] PredictionList=>WheelStudy?PowerGuess:ChangeGuess;
        bool iqLens,iqReplay;
        int iqStep;
        double iqNextStep;
        int StepCount=>Math.Max(iqLabA.Trace.Length,iqLabB.Trace.Length);
        void RestartTrace()
        {
            iqStep=0;
            iqReplay=iqProfile.labKind=="GRAPH"||iqProfile.labKind=="FORM";
            iqNextStep=Time.realtimeSinceStartupAsDouble+.72;
        }
        void TickTrace(double now)
        {
            if(!iqLens||!iqReplay||iqPage!=InquiryPage.Lab||page!=Page.Inquiry||now<iqNextStep)return;
            iqNextStep=now+.72;
            if(iqStep<StepCount-1)iqStep++;
            if(iqProfile.fieldCode=="6.2")Cue("click");
            if(iqStep>=StepCount-1)iqReplay=false;
            dirty=true;
        }
        string Variant=>CaseStudy.Codes[iqVariant].ToString();
        string IqCondition=>iqCustom?CustomCondition:iqProfile.variants[iqVariant];
        string CustomCondition=>Reading.Number(iqFlowList[iqFlow])+" kg/s・"+Reading.Number(iqHeadList[iqHead])+" m・"+Reading.Number(iqEffList[iqEff])+"%";
        void SyncWheelControls()
        {
            if(!WheelStudy)return;
            iqFlow=Variant=="E"?0:Variant=="F"?2:1;
            iqHead=Variant=="B"?0:Variant=="D"?2:1;
            iqEff=Variant=="G"?0:Variant=="H"?1:Variant=="I"?3:2;
        }
        void StartLab()
        {
            ViewInquiry(InquiryPage.Lab);
            iqLens=iqReplay=false;
            iqVariant=1;iqGuess=-1;iqCustom=false;
            iqProposal=iqMeasured=iqOpened=false;
            iqIntention=inqDraft=iqProfile.experimentJa;
            iqTools?.Cancel();iqTools=null;
            SyncWheelControls();
        }
        void OfferLab()
        {
            if(iqGuess<0){NoticeIq("まず変化を予想してみよう。");return;}
            if(!Live(InquiryFeatures.Lab)||string.IsNullOrWhiteSpace(inqDraft))return;
            iqTools?.Cancel();
            iqRun="r"+(++iqSerial);
            var allowed=new string[iqProfile.variants.Length-1];
            for(int i=0;i<allowed.Length;i++)allowed[i]=CaseStudy.Codes[i+1].ToString();
            iqTools=new InquiryTools(iqSession.Id,iqProfile.profileId,iqProfile.revision,iqRun,allowed);
            iqProposal=iqCustom=false;iqIntention=inqDraft;
            SendInquiry(new InquiryRequest{feature="18",step="offer",questionJa=iqIntention});
        }
        void ExecuteLab(bool withModel)
        {
            if(iqGuess<0||iqMeasured){NoticeIq("まず予想を選んでね。");return;}
            if(withModel&&(!iqProposal||iqCustom||!iqTools.Confirm(Variant)))return;
            if(!withModel){iqTools?.Cancel();iqProposal=false;}
            iqTrialA=CaseStudy.Run(iqProfile.fieldCode,"A");
            iqTrialB=iqCustom&&WheelStudy?CaseStudy.Wheel(iqFlowList[iqFlow],iqHeadList[iqHead],iqEffList[iqEff]):
                CaseStudy.Run(iqProfile.fieldCode,Variant);
            if(iqTrialA==null||iqTrialB==null){NoticeIq("実験条件を確認してください。");return;}
            iqChange=CaseStudy.Compare(iqProfile,iqTrialA,iqTrialB,out iqTrialCompare);
            iqStyle=IqCondition;
            if(withModel){iqProposal=false;SendLab("compare");}
            else CommitLab(false,"");
        }
        void SendLab(string step)
        {
            SendInquiry(new InquiryRequest{feature="18",step=step,variantId=Variant,questionJa=iqIntention,
                a=iqRun+"-a",b=iqRun+"-b",observationA=iqTrialA.Facts,observationB=iqTrialB.Facts,
                comparison=step=="explain"?iqTrialCompare:""});
        }
        void CommitLab(bool ai,string reason)
        {
            iqLabA=iqTrialA;iqLabB=iqTrialB;iqMeasuredVariant=iqCustom?-1:iqVariant;
            iqMeasured=true;iqOpened=false;
            iqPair=iqTrialCompare;iqAiLab=ai;iqExplain=reason??"";
            iqDuel?.Cancel();iqDuel=null;
            Cue("click");dirty=true;
        }
        void LabAnswer(InquiryRequest q,InquiryReply r)
        {
            if(iqTools==null||iqPage!=InquiryPage.Lab)return;
            switch(q.step)
            {
                case "offer":
                    if(!iqTools.Offer(r))break;
                    iqVariant=CaseStudy.Codes.IndexOf(r.variantId,StringComparison.Ordinal);
                    SyncWheelControls();
                    iqProposal=true;
                    return;
                case "compare":
                    if(!iqTools.Compare(r))break;
                    SendLab("explain");return;
                case "explain":
                    if(!iqTools.Explain(r,iqChange)||r.reasonJa!=null&&r.reasonJa.Length>90)break;
                    CommitLab(true,r.reasonJa);return;
            }
            iqTools.Cancel();
            NoticeIq("照合できませんでした。手動でも同じ実験ができます。");
        }
        void LabAction(string id)
        {
            if(id.StartsWith("inq.guess")){
                int k=id[id.Length-1]-'0';
                if(k>=0&&k<PredictionList.Length)iqGuess=k;
                return;
            }
            switch(id)
            {
                case "inq.lens" when iqOpened:
                    iqLens=true;RestartTrace();break;
                case "inq.fold":iqLens=iqReplay=false;break;
                case "inq.replay":RestartTrace();iqReplay=true;break;
                case "inq.before":iqReplay=false;iqStep=(iqStep+StepCount-1)%StepCount;break;
                case "inq.after":iqReplay=false;iqStep=(iqStep+1)%StepCount;break;
                case "inq.hold":iqReplay=false;break;
                case "inq.offer":OfferLab();break;
                case "inq.reject":iqProposal=false;iqTools?.Cancel();break;
                case "inq.confirm":ExecuteLab(true);break;
                case "inq.manual":ExecuteLab(false);break;
                case "inq.next":
                    iqVariant=iqVariant%(iqProfile.variants.Length-1)+1;iqCustom=false;
                    SyncWheelControls();
                    iqProposal=false;iqTools?.Cancel();break;
                case "inq.flow":case "inq.head":case "inq.eff":
                    if(!WheelStudy)break;
                    iqCustom=true;
                    if(id=="inq.flow")iqFlow=(iqFlow+1)%3;
                    if(id=="inq.head")iqHead=(iqHead+1)%3;
                    if(id=="inq.eff")iqEff=(iqEff+1)%4;
                    break;
                case "inq.inspect":iqOpened=true;break;
                case "inq.base":NoticeIq("こちらは基準。変えた条件の行を調べよう。");break;
                case "inq.redo":StartLab();break;
            }
        }
        Reading TeachBase=>iqLabB??CaseStudy.Run(iqProfile.fieldCode,"A");
        void StartTeach()
        {
            ViewInquiry(InquiryPage.Teach);
            iqDuel?.Cancel();
            iqRun="r"+(++iqSerial);
            int n=Anchor/8;
            iqCorrectA=(n+iqSerial)&1;
            iqCorrectB=((n/2)+iqSerial)&1;
            iqDuel=new InquiryDuel(iqProfile.profileId,iqRun,iqCorrectA,iqCorrectB,iqKeys.At(iqProfile.profileId));
            iqSeal=0;iqLabel=inqDraft="";
            iqAdvice=iqTransferRetry=false;
        }
        bool TransferReady=>iqDuel.SealA&&iqDuel.SealB;
        void TeachAction(string id)
        {
            if(iqDuel==null||iqDuel.Complete)return;
            switch(id)
            {
                case "inq.submit":
                    if(iqDuel.Turns>=2||!Live(InquiryFeatures.Teach)||string.IsNullOrWhiteSpace(inqDraft))return;
                    iqAdvice=false;
                    SendInquiry(new InquiryRequest{feature="11",step="teach",questionJa=inqDraft,
                        observationB=TeachBase.Facts,confirmed=(iqDuel.SealA?"a":"")+(iqDuel.SealB?"b":"")});
                    return;
                case "inq.cards":
                    if(iqLabel=="missing_a"&&!iqDuel.SealA)iqSeal=0;
                    if(iqLabel=="missing_b"&&!iqDuel.SealB)iqSeal=1;
                    iqAdvice=false;iqLabel="";inqDraft="";return;
                case "inq.a":case "inq.b":
                    if(id=="inq.a"&&!iqDuel.SealA)iqSeal=0;
                    if(id=="inq.b"&&!iqDuel.SealB)iqSeal=1;
                    return;
                case "inq.replay":
                    if(iqLabB==null)StartLab();
                    else {ViewInquiry(InquiryPage.Lab);iqMeasured=true;iqOpened=true;}
                    return;
            }
            if(id.StartsWith("inq.card")&&!TransferReady)
            {
                iqAdvice=false;iqLabel="";
                if(iqDuel.Choose(iqSeal,id[id.Length-1]-'0'))
                {
                    iqSeal=1-iqSeal;
                    Cue("click");
                    NoticeIq(TransferReady?"二つの封印が解けた。次は初めての例だよ。":"その考えを受け取ったよ。もう一つ聞かせて。");
                }else NoticeIq(iqProfile.hintJa);
            }
            else if(id.StartsWith("inq.transfer")&&TransferReady)
            {
                if(iqDuel.Transfer(id[id.Length-1]-'0'))
                {
                    iqSession.completed.Add(iqProfile.profileId);
                    iqNotice="";inqDraft="";Cue("click");
                }else {iqTransferRetry=true;NoticeIq("ここだけやり直せるよ。");}
            }
        }
    }
}
