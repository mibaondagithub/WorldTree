using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    public sealed partial class Journey
    {
        Guide guide;
        readonly OnDevice provider=new OnDevice();
        Page fromTutor;
        Attempt subject;
        Lesson subjectLesson;
        Hint response;
        int ticket;
        string requestKey;
        string tutorDraft="",composition="",notice="",promptText="";
        string draft
        {
            get=>page==Page.Inquiry?inqDraft:tutorDraft;
            set{if(page==Page.Inquiry)inqDraft=InquiryInput(value);else tutorDraft=value;}
        }
        bool editing,waiting;
        const float ReplyLimit=32f;
        int lastTick=-1;
        string Thinking=>"端末内で考え中…　"+Min((int)ReplyLimit,Max(0,(int)(Time.realtimeSinceStartup-started)))+" 秒";
        float started;
        int latency;
        Keyboard hardware;
        TouchScreenKeyboard software;
        const int MaxDraft=74;
        string Selected=>subject==null?"":LabelFor(subject,subjectLesson);
        string Suggestion=>subject==null?"":Selected=="○"||Selected=="×"?"どこを見直せばいいの？":Selected+"じゃだめなの？ どこで間違えたの？";

        partial void NewTutorSession()
        {
            CloseTutor();
            guide=new Guide();
            subject=null;subjectLesson=null;response=null;
            draft=promptText=notice="";
        }
        partial void OpenTutor(Attempt a)
        {
            fromTutor=page;
            subject=a;
            subjectLesson=a==null?null:trials.Get(a.questionId);
            draft=notice=promptText="";
            latency=0;response=null;
            SetPage(Page.Tutor);
        }
        void OnDestroy(){AudioSettings.OnAudioConfigurationChanged-=ChangedAudio;DestroyInquiry();CloseTutor();}
        partial void CloseTutor()
        {
            StopTyping();waiting=false;provider.Cancel();guide?.Cancel();
            if(leafTutor)
            {
                leafTutor=false;draft=promptText=leafReply=replyType=notice="";
                queryQuestion=-1;
            }
        }
        partial void ReturnTutor()=>SetPage(fromTutor);
        void StopTyping()
        {
            editing=false;
            if(hardware!=null)
            {
                hardware.onTextInput-=CommitChar;
                hardware.onIMECompositionChange-=Composing;
                if(!simulated&&hardware.added)hardware.SetIMEEnabled(false);
                hardware=null;
            }
            if(software!=null)
            {
                software.active=false;software=null;
            }
            composition="";dirty=true;
        }
        void StartTyping()
        {
            StopTyping();
            if(page!=Page.Inquiry){notice="";response=null;}
            editing=true;
            if(TouchScreenKeyboard.isSupported&&Application.isMobilePlatform)
            {
                software=TouchScreenKeyboard.Open(draft,TouchScreenKeyboardType.Default,false,false,false,false,page==Page.Inquiry?"探究のことば":LookingUp?"ことばを検索":"精霊への質問",MaxDraft);
            }
            else
            {
                hardware=Keys;
                if(hardware==null){editing=false;notice="キーボードがありません。質問例を使えます。";return;}
                hardware.onTextInput+=CommitChar;
                hardware.onIMECompositionChange+=Composing;
                if(simulated)return;
                hardware.SetIMEEnabled(true);
                hardware.SetIMECursorPosition(ui.Pixel(new Vector2(ui.X-218,ui.Y-(LookingUp?230:40))));
            }
        }
        void Composing(IMECompositionString s){composition=s.ToString();dirty=true;}
        void CommitChar(char c)
        {
            if(!editing||!char.IsLetterOrDigit(c)&&(char.IsControl(c)||char.IsSurrogate(c)||c>='\uE000'&&c<='\uF8FF'))return;
            if(draft.Length>=MaxDraft)return;
            draft+=c;dirty=true;
        }
        partial void EditQuestion()
        {
            if(!editing)return;
            if(software!=null)
            {
                if(software.text!=draft){draft=software.text;dirty=true;}
                if(software.status!=TouchScreenKeyboard.Status.Visible)StopTyping();
                return;
            }
            if(hardware==null||!hardware.added){StopTyping();return;}
            if(composition.Length==0&&hardware.backspaceKey.wasPressedThisFrame&&draft.Length>0)
            {draft=draft.Substring(0,draft.Length-1);dirty=true;}
            if((hardware.ctrlKey.isPressed||hardware.leftMetaKey.isPressed||hardware.rightMetaKey.isPressed)&&hardware.vKey.wasPressedThisFrame)
            {
                string copy=GUIUtility.systemCopyBuffer;
                if(copy!=null)foreach(char c in copy){if(draft.Length>=MaxDraft)break;CommitChar(c);}
            }
            if(composition.Length==0&&(hardware.enterKey.wasPressedThisFrame||hardware.numpadEnterKey.wasPressedThisFrame))
                StopTyping();
        }
        string Previous()
        {
            int i=history.FindIndex(t=>t.attemptId==subject.attemptId);
            for(int j=i-1;j>=0;j--)
            {
                var prev=history[j];var item=trials.Get(prev.questionId);
                if(!prev.correct)
                    return "前の問題では、"+TopicName(item.conceptId)+"について「"+LabelFor(prev,item)+"」と答えて迷った";
            }
            return "";
        }
        void Ask(bool saved)
        {
            if(waiting||subject==null)return;
            StopTyping();
            response=null;latency=0;notice="";
            requestKey="ask-"+(++ticket);
            promptText=saved||string.IsNullOrWhiteSpace(draft)?Suggestion:draft.Trim();
            string payload=guide.Begin(requestKey,subject,subjectLesson,promptText,Previous());
            if(payload==null)
            {
                notice="短い日本語で聞いてね。名前・住所や記号は使わずに。";
                return;
            }
            started=Time.realtimeSinceStartup;
            waiting=true;
            if(quiet||saved)UseSaved(quiet?"保存ヒントのみの設定":"手帳のヒント");
            else if(!provider.Start(ticket,payload))UseSaved("この端末では現在 AI を使えません");
        }
        void Receive(Hint h,string reason)
        {
            waiting=false;response=h;dirty=true;
            latency=RoundToInt(1000*(Time.realtimeSinceStartup-started));
            if(h==null){notice="もう一度、聞いてみよう。";return;}
            notice=reason;
            usedHints.Add(subject.questionId);
            subject.hintUsed=true;
            trials.NoteHint(subject.attemptId);
            TraceHint(h);
        }
        partial void TraceHint(Hint h);
        void UseSaved(string reason)
        {
            if(!waiting)return;
            provider.Cancel();
            Receive(guide.Saved(requestKey,subject,subjectLesson),reason);
        }
        partial void TickTutor()
        {
            if(!waiting)return;
            int tick=(int)(Time.realtimeSinceStartup-started);
            if(tick!=lastTick){lastTick=tick;dirty=true;}
            if(leafTutor){PollLeaf();return;}
            if(Time.realtimeSinceStartup-started>ReplyLimit){UseSaved("時間内に返事が届きませんでした");return;}
            var state=provider.Poll(ticket,out var answer);
            if(state==0)return;
            if(state<0){UseSaved("AI の返事を取得できませんでした");return;}
            var result=guide.Accept(requestKey,subject,subjectLesson,answer.hintJa,answer.suggestedId);
            if(result==null)UseSaved("返事の内容を確認できませんでした");
            else Receive(result,"端末内で生成　・　"+TopicName(result.sourceIds[0])+"を参照");
        }
        partial void TutorAction(string id)
        {
            if(page!=Page.Tutor)return;
            if(leafTutor){SpiritControl(id);return;}
            if(id=="saved")
            {
                if(waiting)UseSaved("待たずに手帳を開きました");
                else Ask(true);
                return;
            }
            if(waiting)return;
            switch(id)
            {
                case "type":StartTyping();break;
                case "forget":StopTyping();draft=notice=promptText="";response=null;break;
                case "submit":Ask(false);break;
                case "retryNote":
                    bool currentReview=resolved!=null && subject.attemptId==resolved.attemptId &&
                        !string.IsNullOrEmpty(retryFromReview);
                    Challenge(subject.questionId,false,currentReview);
                    break;
                case "studyTopic":
                    if(response!=null)
                    {
                        chapter=Max(0,Array.IndexOf(topics,response.suggestedConceptIds[0]));
                        bookReturn=Page.Tutor;
                        SetPage(Page.Lesson);
                    }
                    break;
            }
        }
        // Give each thought its own line so long Japanese text stays readable.
        static string Readable(string text)
        {
            if(text.Length<23)return text;
            var cuts=new[]{'。','？','！','、',' '};
            int best=-1;
            for(int i=7;i<text.Length-5;i++)
                if(Array.IndexOf(cuts,text[i])>=0 && (best<0||Abs(i-text.Length/2)<Abs(best-text.Length/2))) best=i;
            return best>0?text.Substring(0,best+1).TrimEnd()+"\n"+text.Substring(best+1).TrimStart():text;
        }
        partial void Adviser()
        {
            if(leafTutor){DrawSpirit();return;}
            float x=ui.X+145,y=ui.Y,left=ui.X-384;
            ui.Shade(.60f);
            Crest("Wisp",left,y-65,260);
            ui.Box(left,y+133,278,84,A(Night,.81f),15);
            ui.Label("守りの精霊　ユラ",left,y+118,270,47,25,Gold,true);
            ui.Label("「迷った所を教えて？」",left,y+153,272,41,18,Foam);
            ui.Button("back","戻る",left,y+272,217,61,23,4);
            if(subject==null)
            {
                ui.Frame(x,y,755,496);
                Heading("精霊との会話","鈴狐の旅の友",x,y-132,538);
                ui.Label("草原のフクロウに挑んでみよう。\nまちがえたら、ここで質問できるよ。\n解いた問題は手帳でいつでも復習しよう。",x,y+20,669,155,25,Ink);
                ui.Button("journal","学びの手帳",x,y+168,299,63,23,1);
                return;
            }
            ui.Frame(x,y,767,711);
            ui.Label("精霊に聞く",x,y-301,650,65,34,Ink,true);
            ui.Rule(x,y-260,585,Amber);
            ui.Label(subjectLesson.promptJa,x,y-220,677,66,23,Ink,false,TextAnchor.MiddleCenter,true);
            ui.Label("選んだ答え　"+Selected+"　／　"+TopicName(subjectLesson.conceptId),x,y-164,687,43,20,Vermilion);
            ui.Box(x-50,y-88,563,91,Color.white,12);
            ui.Box(x-50,y-88,563,91,editing?Tea:A(Amber,.47f),12,editing?2.4f:1.3f);
            string input=editing?draft+composition+"│":draft.Length==0?"例　"+Suggestion:draft;
            ui.Left(input,x-313,y-89,530,85,21,editing||draft.Length>0?Ink:Muted);
            if(!waiting)
            {
                ui.Register("type",x-50,y-88,563,91);
                ui.Button("forget","消す",x+286,y-88,89,57,18);
                ui.Button("submit",draft.Length==0?"例で聞く":"質問する",x-166,y+6,306,57,22,1);
            }
            else ui.Label(Thinking,x-166,y+6,294,49,20,Tea);
            ui.Button("saved",waiting?"待たずにヒントを見る":"保存ヒントを見る",x+166,y+6,306,57,21,2);
            if(response==null)
            {
                ui.Label(notice!=""?notice:"入力欄をタップして日本語で質問できます。",x,y+100,659,75,22,notice!=""?Vermilion:Ink);
                ui.Label(quiet?"今は保存済みヒントだけを使います。":"端末内の AI が使えない時は、保存済みヒントを表示します。\n名前などの個人情報は書かないでね。",x,y+183,667,96,19,Muted);
            }
            else
            {
                bool ai=response.mode=="live";
                ui.Box(x,y+84,657,47,ai?C("D2EBE1"):C("F1DDB4"),14);
                string mode=ai?"AI応答　"+(latency/1000f).ToString("F1")+" 秒":"保存済みヒント";
                ui.Label(mode+"　｜　"+notice,x,y+83,635,45,19,ai?Tea:Ink);
                if(ai)
                {
                    ui.Label(Readable(response.hintJa),x,y+142,650,69,22,Ink,false,TextAnchor.MiddleCenter,true);
                    ui.Box(x,y+213,660,67,C("F1E6CC"),11);
                    ui.Label("手帳の補足",x-268,y+213,121,49,19,Amber);
                    ui.Line(x-206,y+194,x-206,y+232,1,A(Amber,.59f));
                    ui.Left(Readable(Guide.Supplement(subject,subjectLesson)),x-192,y+212,511,65,19,Ink);
                }
                else ui.Label(Readable(response.hintJa),x,y+177,633,122,25,Ink,false,TextAnchor.MiddleCenter,true);
            }
            if(!waiting)
            {
                if(response!=null)
                    ui.Button("studyTopic",TopicName(response.suggestedConceptIds[0])+"を読む",x-161,y+286,315,60,21,2);
                ui.Button("retryNote","再挑戦",x+(response!=null?163:0),y+286,281,60,24,1);
            }
        }
    }
}
