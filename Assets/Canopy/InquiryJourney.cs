using System;
using System.Text;
using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    // One reversible overlay. No new visit, answer, warp or save on entry/return.
    public sealed partial class Journey
    {
        InquiryFeatures iqFlags;
        InquiryRegistry iqRegistry;
        InquiryWords iqWords;
        InquiryAnswers iqKeys;
        InquirySession iqSession;
        InquiryProfile iqProfile;
        InquiryPage iqPage;
        InquiryPage iqReturn;
        Page iqOrigin;
        int iqLeaf,iqOriginLeaf,iqPreview,iqRank,iqSerial,iqNoticeUntil;
        string iqRun,iqNotice="",inqDraft="",iqPrevious="",iqLastFind="";
        bool iqMap,iqMapFocus,iqMapRead,iqOffline;
        int[] iqRanks=Array.Empty<int>();
        string[] iqCites,iqReasons;
        string iqSearchSource="";
        InquiryPipe iqBackend;
        InquiryRequest iqPending;
        double iqBegan,iqLast;
        bool Has(InquiryFeatures f)=>(iqFlags&f)!=0;
        bool Live(InquiryFeatures f)=>!quiet&&!iqOffline&&iqBackend!=null&&(iqBackend.Capabilities&f)!=0;
        int Anchor=>InquiryRegistry.Leaf(canopy,iqProfile.anchorLeaf);
        int Reference=>InquiryRegistry.Leaf(canopy,iqProfile.linkRef);
        bool IqField=>iqOrigin==Page.Field;
        string IqLesson(int n)=>canopy.fields[n/8].code+"　"+ShortSteps[n%8]+"　"+canopy.Lesson(n).title;
        int IqLevel=>iqLeaf%8;
        string InquiryInput(string s)
        {
            var b=new StringBuilder();
            foreach(char c in s??"")
            {
                if(b.Length>=MaxDraft)break;
                if(!char.IsSurrogate(c)&&!char.IsControl(c)&&!(c>='\uE000'&&c<='\uF8FF'))b.Append(c);
            }
            return b.ToString();
        }
        void PrepareInquiry()
        {
            iqFlags=InquiryFeatures.All;
            string off=Environment.GetEnvironmentVariable("WT_INQUIRY_OFF")??"";
            foreach(string feature in off.Split(','))
            {
                switch(feature.Trim()){
                    case "04":iqFlags&=~InquiryFeatures.Eye;break;
                    case "01":iqFlags&=~InquiryFeatures.Search;break;
                    case "18":iqFlags&=~InquiryFeatures.Lab;break;
                    case "11":iqFlags&=~InquiryFeatures.Teach;break;
                    case "all":iqFlags=0;break;
                }
            }
            if(iqFlags==0)return;
            try{
                iqRegistry=JsonUtility.FromJson<InquiryRegistry>(Resources.Load<TextAsset>("Inquiry").text);
                iqKeys=JsonUtility.FromJson<InquiryAnswers>(Resources.Load<TextAsset>("InquiryAnswers").text);
                if(iqRegistry.version!=1||iqRegistry.profiles==null||iqKeys.answers==null)throw new ArgumentException();
                var seen=new System.Collections.Generic.HashSet<string>();
                foreach(var p in iqRegistry.profiles)
                {
                    int n=InquiryRegistry.Leaf(canopy,p.anchorLeaf);
                    if(n<0||canopy.fields[n/8].code!=p.fieldCode||!seen.Add(p.profileId)||
                       p.profileId!="inq."+p.fieldCode+".v1"||p.revision!=1||iqKeys.At(p.profileId)==null||
                       InquiryRegistry.Leaf(canopy,p.linkRef)<0||p.propId!="prop."+p.fieldCode)
                        throw new ArgumentException();
                }
            }catch(Exception){iqRegistry=null;Debug.LogWarning("Inquiry data unavailable");}
            if(iqRegistry!=null) {
                try {
                    var raw=Resources.Load<TextAsset>("InquiryWords");
                    if(raw!=null)iqWords=JsonUtility.FromJson<InquiryWords>(raw.text);
                    if(iqWords!=null&&!iqWords.Valid(iqRegistry.bookHash))iqWords=null;
                } catch(Exception){iqWords=null;}
                if(iqWords==null)Debug.LogWarning("Word list unavailable. Searching the textbook alone.");
                iqWords=iqWords??new InquiryWords();
            }
            NewInquirySession();
        }
        void NewInquirySession()
        {
            DestroyInquiry();
            iqSession=new InquirySession();
            iqMap=iqMapFocus=iqMapRead=false;iqSerial=0;
            iqOffline=Environment.GetEnvironmentVariable("WT_INQUIRY_SAVED")=="1";
            iqPrevious=iqLastFind="";
        }
        void DestroyInquiry()
        {
            CloseRequest(true);
            iqBackend=null;
            iqProfile=null;
            iqDuel?.Cancel();
            iqTools?.Cancel();
            iqDuel=null;iqTools=null;
            inqDraft="";
            RemoveDisplay();
        }
        void SuspendInquiry()
        {
            if(page==Page.Inquiry)StopTyping();
            if(iqPending!=null||iqPhotograph)NoticeIq("処理を止めました。もう一度試せます。");
            CloseRequest(true);
        }
        void CloseRequest(bool unload=false)
        {
            iqPhotograph=false;
            bool busy=iqPending!=null;
            if(busy&&iqPending.step=="lookup")iqSearchSource="検索を中止";
            iqSession?.ClearRequest();
            iqPending=null;
            if(busy||unload)iqBackend?.Cancel();
            if(busy)iqTools?.Cancel();
        }
        void NoticeIq(string s)
        {
            iqNotice=s;iqNoticeUntil=CeilToInt(Time.realtimeSinceStartup+5);dirty=true;
        }
        void FreshTopic(InquiryProfile p,int n)
        {
            CloseRequest();
            iqTools?.Cancel();iqDuel?.Cancel();
            iqProfile=p;iqLeaf=n;
            iqRun="r"+(++iqSerial);
            iqRanks=Array.Empty<int>();iqCites=iqReasons=null;
            iqLabA=iqLabB=iqTrialA=iqTrialB=null;iqAiLab=false;iqExplain=iqPair="";
            iqMeasured=iqProposal=iqOpened=iqCustom=iqAdvice=iqTransferRetry=false;
            iqTrialCompare=iqIntention=iqStyle=iqLabel=iqChange=iqSearchSource="";
            iqGuess=-1;iqVariant=1;iqMeasuredVariant=0;
            iqConfirmed=false;iqMatch=iqAttribute=iqVisionSource="";
            iqDuel=null;iqTools=null;iqAngle=0;
            iqFieldCamera=IqField&&!climbing;
            iqLastFind="";
            inqDraft="";
            ViewInquiry(InquiryPage.Hub);
        }
        void ViewInquiry(InquiryPage destination)
        {
            CloseRequest();
            StopTyping();
            iqPage=destination;iqNotice="";
            SetPage(Page.Inquiry);
        }
        void EnterInquiry()
        {
            if(iqFlags==0||stageZoom>.001f||page!=Page.Field&&page!=Page.Courses)return;
            iqOrigin=page;
            int n=page==Page.Courses?chosen:climbing?standing:19;
            iqOriginLeaf=n;
            var p=iqRegistry?.At(n,canopy);
            if(p==null){Say("この分野の探究は準備中です。");Debug.LogWarning("Inquiry missing n="+n);return;}
            if(iqBackend==null&&!quiet)iqBackend=new InquiryPipe();
            iqPrevious="";
            FreshTopic(p,n);
        }
        void ExitInquiry()
        {
            StopTyping();CloseRequest();
            iqTools?.Cancel();iqDuel?.Cancel();
            inqDraft=iqLastFind=iqNotice="";
            iqProfile=null;
            SetPage(iqOrigin);
        }
        void TickInquiry()
        {
            if(iqFlags==0)return;
            if(iqMap)
            {
                if(page==Page.Map&&zoomGoal==0)iqMapFocus=false;
                if(iqMapFocus&&page==Page.Map&&zoomGoal==1&&stageZoom>=.999f)
                {
                    iqMapFocus=false;OpenStars();SelectStar(iqRanks[iqRank]);
                }
                if(page==Page.Field&&stageZoom<=0)
                {
                    iqMap=false;
                    if(iqMapRead){iqMapRead=false;OpenCourses(iqPreview);ReadTopic();iqProfile=null;}
                    else ViewInquiry(InquiryPage.Results);
                }
            }
            double t=Time.realtimeSinceStartupAsDouble;
            TickTrace(t);
            if(iqPending!=null)
            {
                if(page!=Page.Inquiry||quiet||iqOffline||iqSession.Expired(t)){FailIq("時間切れ・手元の資料を使えます");return;}
                try{
                    if(iqBackend.Poll(out var r))
                    {
                        var q=iqPending;
                        if(!iqSession.Consume(r,t)||r.source!="local_model"||r.status!="ok"||string.IsNullOrEmpty(r.model))
                            FailIq(q.step=="lookup"?"検索を中断しました。問いは残っています。":"確認できませんでした。条件やことばを変えてみよう。");
                        else
                        {
                            iqPending=null;
                            iqLast=t;dirty=true;
                            ReceiveInquiry(q,r);
                        }
                    }
                }catch(Exception){FailIq("処理を止めました。保存資料を使えます。");}
                if(iqPending!=null&&Time.frameCount%12==0)dirty=true;
            }
            else if(iqBackend!=null&&(quiet||iqOffline||page==Page.Tutor||t-iqLast>75))iqBackend.Cancel();
            if(iqNotice!=""&&t>iqNoticeUntil){iqNotice="";dirty=true;}
        }
        void FailIq(string message)
        {
            bool lookup=iqPending!=null&&iqPending.step=="lookup";
            CloseRequest(true);
            if(lookup)iqSearchSource="意味検索に失敗";
            iqTools?.Cancel();
            NoticeIq(message);
        }
        void SendInquiry(InquiryRequest q,byte[] rgb=null)
        {
            if(iqPending!=null||iqBackend==null||page!=Page.Inquiry||quiet||iqOffline)return;
            iqBegan=Time.realtimeSinceStartupAsDouble;
            q.runId=iqRun;
            iqSession.Start(q,iqProfile,iqBegan+(q.step=="lookup"?4:q.feature=="04"?19:13));
            iqPending=q;iqNotice="";
            try{iqBackend.Begin(q,rgb);}
            catch(Exception){FailIq("端末のモデルを起動できません。保存資料を使えます。");}
            dirty=true;
        }
        void ReceiveInquiry(InquiryRequest q,InquiryReply r)
        {
            RecordIq(q,r);
            if(q.step=="specimen")return;
            switch(q.feature){
                case "04":ObserveResult(q,r);break;
                case "01":SearchResult(q,r);break;
                case "18":LabAnswer(q,r);break;
                case "11":
                    if(iqDuel!=null&&iqDuel.Suggest(r.requestId,r.label,r.next)){iqLabel=r.label;iqAdvice=true;}
                    else NoticeIq("自分でカードを選べます。");
                    break;
            }
        }
        partial void RecordIq(InquiryRequest q,InquiryReply r);
        void AskInquiry(string suggestion=null)
        {
            ViewInquiry(InquiryPage.Query);
            inqDraft=suggestion??iqProfile.promptJa;
        }
        void FindInquiry(bool manual)
        {
            if(string.IsNullOrWhiteSpace(inqDraft)){NoticeIq("調べたいことばを入力しよう。");return;}
            StopTyping();
            bool afterFailure=iqLastFind==inqDraft&&iqSearchSource=="意味検索に失敗";
            iqRank=0;iqLastFind=inqDraft;
            iqRanks=Array.Empty<int>();iqCites=iqReasons=null;
            ViewInquiry(InquiryPage.Results);
            if(!manual&&Live(InquiryFeatures.Search))
            {
                iqSearchSource="意味検索中";
                SendInquiry(new InquiryRequest{feature="01",step="lookup",questionJa=iqLastFind});
                return;
            }
            iqSearchSource=afterFailure?"意味検索に失敗 → ことば検索":"保存資料・ことば検索";
            iqRanks=iqWords.Search(canopy,iqLastFind);
        }
        void SearchResult(InquiryRequest q,InquiryReply r)
        {
            if(iqPage!=InquiryPage.Results||r.leaves==null||r.leaves.Length>3)throw new ArgumentException();
            for(int i=0;i<r.leaves.Length;i++)
                if((uint)r.leaves[i]>=Canopy.Leaves||Array.IndexOf(r.leaves,r.leaves[i])!=i)throw new ArgumentException();
            if(q.step=="lookup")
            {
                if(r.scores==null||r.scores.Length!=r.leaves.Length)throw new ArgumentException();
                for(int i=0;i<r.scores.Length;i++)if(!(r.scores[i]>=-1&&r.scores[i]<=1.00001f)||(i>0&&r.scores[i]>r.scores[i-1]))throw new ArgumentException();
                iqRanks=r.leaves;
                iqSearchSource="意味検索";
                if(iqRanks.Length>0)SendInquiry(new InquiryRequest{feature="01",step="reasons",questionJa=iqLastFind,leaves=iqRanks});
                return;
            }
            int len=iqRanks.Length;
            if(r.leaves.Length!=len||r.evidenceIds?.Length!=len||r.reasons?.Length!=len)throw new ArgumentException();
            for(int i=0;i<len;i++){
                if(iqRanks[i]!=r.leaves[i])throw new ArgumentException();
                int n=r.leaves[i];
                var stem=canopy.fields[n/8].code+"/"+(n%8)+"#";
                var lesson=canopy.Lesson(n);
                var paragraph=r.evidenceIds[i]==stem+"idea"?lesson.idea:
                    r.evidenceIds[i]==stem+"example"?lesson.example:null;
                if(!InquiryCitation.Matches(paragraph,r.reasons[i]))
                    r.reasons[i]=r.evidenceIds[i]="";
            }
            iqCites=r.evidenceIds;iqReasons=r.reasons;
        }
        void PreviewIq(int n)
        {
            iqReturn=iqPage==InquiryPage.Preview?InquiryPage.Results:iqPage;iqPreview=n;
            ViewInquiry(InquiryPage.Preview);
        }
        void DrawQueryLights(float mid)
        {
            Resonance.Draw(ui,iqRanks,Lamp,OnChart);
            for(int i=0;i<iqRanks.Length;i++)
                ui.Button("inq.rank"+i,"共鳴 "+(i+1),mid+(i-(iqRanks.Length-1)*.5f)*123,181,113,51,19,starIndex==iqRanks[i]?1:4);
        }
        bool InquiryAction(string id)
        {
            if(iqMap&&page==Page.Map)
            {
                if(id=="starRead"){iqMapRead=true;iqPreview=starIndex;CloseMap();return true;}
                if(id=="treeView"||id=="back"){CloseMap();return true;}
                if(id.StartsWith("inq.rank")&&stars){iqRank=id[id.Length-1]-'0';SelectStar(iqRanks[iqRank]);return true;}
                if(!stars)return true;
                return false;
            }
            if(id=="inq.open"&&page!=Page.Inquiry){EnterInquiry();return true;}
            if(page!=Page.Inquiry)return false;
            if(editing&&composition.Length>0&&id!="back"&&id!="inq.exit"&&id!="inq.cancel"&&id!="inq.clear")
            {NoticeIq("文字の変換を確定してください。");return true;}
            if(id=="inq.exit"){ExitInquiry();return true;}
            if(id=="inq.cancel"){CloseRequest();NoticeIq("中止しました。");return true;}
            if(id=="back"||id=="inq.hub")
            {
                if(editing&&id=="back"){StopTyping();return true;}
                if(iqPage==InquiryPage.Lab&&iqLens&&id=="back"){iqLens=iqReplay=false;dirty=true;return true;}
                if(iqPage==InquiryPage.Hub)ExitInquiry();
                else if((iqPage==InquiryPage.Preview||iqPage==InquiryPage.Detail)&&id=="back")ViewInquiry(iqReturn);
                else ViewInquiry(InquiryPage.Hub);
                return true;
            }
            if(iqPending!=null||iqPhotograph)
            {
                if(id=="inq.saved"||id=="inq.manual"||id=="inq.keyword"||id=="inq.cards"||id.StartsWith("inq.preview"))CloseRequest();
                else return true;
            }
            if(id=="inq.type"||id=="inq.clear"||id=="inq.example")
            {
                iqAdvice=false;iqLabel="";
                if(id=="inq.clear"){StopTyping();inqDraft="";}
                if(id!="inq.example"){StartTyping();return true;}
            }
            StopTyping();
            switch(id)
            {
                case "inq.live":
                    iqOffline=!iqOffline;
                    if(iqOffline)CloseRequest(true);
                    return true;
                case "inq.observe" when Has(InquiryFeatures.Eye):ObserveInquiry();return true;
                case "inq.search" when Has(InquiryFeatures.Search):AskInquiry();return true;
                case "inq.lab" when Has(InquiryFeatures.Lab):StartLab();return true;
                case "inq.teach" when Has(InquiryFeatures.Teach):StartTeach();return true;
                case "inq.example":
                    inqDraft=iqPage==InquiryPage.Teach?iqProfile.misconceptionJa:iqPage==InquiryPage.Lab?iqProfile.experimentJa:iqProfile.promptJa;
                    return true;
                case "inq.last":AskInquiry(iqLastFind);return true;
                case "inq.find":case "inq.keyword":FindInquiry(id=="inq.keyword");return true;
                case "inq.map":
                    if(IqField&&iqRanks.Length>0)
                    {
                        iqMap=iqMapFocus=true;SetPage(Page.Field);OpenMap();
                    }
                    return true;
                case "inq.target":PreviewIq(Anchor);return true;
                case "inq.detail":iqReturn=iqPage;ViewInquiry(InquiryPage.Detail);return true;
                case "inq.resume" when iqPage==InquiryPage.Detail:ViewInquiry(iqReturn);return true;
                case "inq.link":PreviewIq(Reference);return true;
                case "inq.read":
                    bool atStart=selectingStart;
                    ExitInquiry();OpenCourses(iqPreview);selectingStart=atStart;ReadTopic();return true;
                case "inq.topic":
                    var p=iqRegistry.At(iqPreview,canopy);
                    if(p==null){NoticeIq("この分野の探究は準備中です。");return true;}
                    iqPrevious=iqLabB==null?"":iqProfile.fieldCode+" の実験　"+iqLabB.Facts;
                    FreshTopic(p,iqPreview);iqFieldCamera=false;return true;
            }
            if(id.StartsWith("inq.preview")){iqRank=id[id.Length-1]-'0';PreviewIq(iqRanks[iqRank]);return true;}
            if(iqPage==InquiryPage.Observe)ObserveAction(id);
            if(iqPage==InquiryPage.Lab)LabAction(id);
            if(iqPage==InquiryPage.Teach)TeachAction(id);
            return true;
        }
    }
}
