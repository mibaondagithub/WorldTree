using System;
using System.Text.RegularExpressions;
using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    // Shares only the keyboard and a cancellable on-device transport with the valley.
    // No score, correct slot, answer, name or history is supplied to the model.
    public sealed partial class Journey
    {
        bool leafTutor;
        string leafReply="",replyType="";
        int passage,queryQuestion=-1;
        static readonly string[] ReadingKinds={"leaf.clue","leaf.lesson","leaf.example"};
        static readonly string[] ReadingNames={"保存ヒント","章の考え方","教科書の例"};
        const string AskAgain="わたしの考えで見落としたところを教えて？";
        [Serializable] sealed class LeafEnvelope
        {
            public string prompt,wrong,question,prior,evidence;
            public string[] choices={"甲","乙","丙","丁"};
            public string[] candidates=ReadingKinds;
        }
        void InviteSpirit()
        {
            if(desk!=Desk.Feedback||finalReport||picked<0||picked==Current.key)return;
            OpenTutor(null);
            leafTutor=true;
            queryQuestion=selectedQuestion;
            leafReply=replyType="";
            passage=0;
        }
        void LeafAdvice(string mode,string clue,int k,string reason)
        {
            waiting=false;
            if(!leafTutor||queryQuestion!=selectedQuestion||page!=Page.Tutor)return;
            latency=RoundToInt(1000*(Time.realtimeSinceStartup-started));
            if(mode=="saved")provider.Cancel();
            leafReply=clue;passage=k;notice=reason;replyType=mode;
            logbook.Guide(selectedQuestion);dirty=true;
        }
        void LeafFallback(string reason)=>LeafAdvice("saved",Current.hint,0,reason);
        void AskLeaf()
        {
            if(waiting||queryQuestion!=selectedQuestion)return;
            StopTyping();notice=replyType=leafReply="";
            string q=string.IsNullOrWhiteSpace(draft)?AskAgain:draft.Trim();
            if(!Guide.Japanese(q,MaxDraft))
            {
                notice="個人情報を含めず、短い日本語で聞いてください。";return;
            }
            started=Time.realtimeSinceStartup;
            if(quiet){LeafFallback("保存ヒントのみの設定");return;}
            var item=new LeafEnvelope {
                question=q,prompt=Topic.title+"　"+Current.prompt,prior=Current.choices[picked],
                evidence=Current.hint+"　"+Topic.idea
            };
            item.wrong=item.choices[picked];
            waiting=true;
            if(!provider.Start(++ticket,JsonUtility.ToJson(item)))LeafFallback("端末内の AI を利用できません");
        }
        internal static bool SafeClue(Canopy.Problem item,Canopy.Leaf lesson,string text)
        {
            if(string.IsNullOrEmpty(text)||text.Length>54||text.Length<5||
                !(text.EndsWith("？")||text.EndsWith("?"))||!Guide.SafeHint(text,"")||
                Regex.IsMatch(text,@"[0-9０-９]|べき|しなさい|選択肢|回答|教えられ|わからない|できません|診断|服用|投与"))return false;
            foreach(string option in item.choices)
                if(option.Length>1&&text.Contains(option))return false;
            string source=item.prompt+" "+lesson.title+" "+lesson.idea+" "+item.hint;
            string Tight(string s)=>Regex.Replace(s,@"[\s！!？?。、「」・]","");
            if(Tight(item.hint)==Tight(text)||Tight(item.prompt)==Tight(text)||
                Regex.Matches(text,"[？?]").Count!=1||text.Contains("。"))return false;

            // Reusing the right vocabulary can still reverse the meaning. When
            // the clue already names a subject for this predicate, do not let
            // the model silently substitute another. Allow 'what' and 'who'.
            string given=Tight(item.hint);
            foreach(Match pair in Regex.Matches(Tight(text),@"([一-龯ァ-ヶー]+)(が[一-龯][ぁ-ん])"))
            {
                string actor=pair.Groups[1].Value;
                if(actor=="何"||actor=="誰")continue;
                string predicate=pair.Groups[2].Value;
                if(!given.Contains(pair.Value)&&Regex.IsMatch(given,@"[一-龯ァ-ヶー]"+predicate))return false;
            }

            // A shared particle does not make a question relevant. Do not introduce
            // out-of-lesson content words. Require two distinct ideographs used by
            // the stored clue, or a longer literal phrase for the all-kana level.
            const string verbs="考分比確見直試変調違同次思戻使書出聞読動数何意味必要最初先後当順整理確認場合方他取置残注目大切関係必要探並両合表言教自前";
            char anchor='\0';bool match=false;
            foreach(char c in text)
            {
                if(c<'\u3400'||c>'\u9fff')continue;
                if(source.IndexOf(c)<0&&verbs.IndexOf(c)<0)return false;
                if(item.hint.IndexOf(c)<0)continue;
                if(anchor=='\0')anchor=c;
                else if(anchor!=c)match=true;
            }
            foreach(Match part in Regex.Matches(text,@"[ァ-ヶー]{2,}"))
                if(!source.Contains(part.Value))return false;
            if(match)return true;
            string clue=Tight(item.hint);
            foreach(Match m in Regex.Matches(text,@"[ぁ-んァ-ヶー\u3400-\u9fff]{4,}"))
                for(int j=0;j+4<=m.Length;j++)
                {
                    var token=m.Value.Substring(j,4);
                    if(clue.Contains(token)&&!"してみようどうなるかなしているときだったらできるかなところをくらべようかんがえてみよう考えてみよう".Contains(token))return true;
                }
            return false;
        }
        void PollLeaf()
        {
            if(Time.realtimeSinceStartup-started>ReplyLimit){LeafFallback("時間内に返事が届きませんでした");return;}
            int status=provider.Poll(ticket,out var r);
            if(status==0)return;
            int k=r==null?-1:Array.IndexOf(ReadingKinds,r.suggestedId);
            if(status<0||k<0||!SafeClue(Current,Topic,r.hintJa))
            {LeafFallback(status<0?"端末内の AI を利用できません":"返事を確認できませんでした");return;}
            LeafAdvice("live",r.hintJa,k,"端末内で生成");
        }
        void SpiritControl(string id)
        {
            if(id=="saved")
            {
                StopTyping();if(!waiting)started=Time.realtimeSinceStartup;
                LeafFallback("手帳からの手紙");return;
            }
            if(waiting)return;
            switch(id)
            {
                case "type":leafReply=replyType="";StartTyping();break;
                case "forget":StopTyping();draft=notice=replyType=leafReply="";break;
                case "submit":AskLeaf();break;
                case "spiritRetry":SetPage(Page.Courses);StartLeaf(selectedQuestion%3,false);break;
                case "spiritRead":SetPage(Page.Courses);ReadTopic();break;
            }
        }
        void DrawSpirit()
        {
            float x=ui.X+141,y=ui.Y,left=ui.X-400;
            ui.Shade(.64f);
            ui.Keeper(Clan,left,y-92,257,294);
            ui.Box(left,y-92,257,294,Gold,0,2);
            ui.Box(left,y+124,278,101,A(Night,.86f),17);
            ui.Label(Patrons[Clan],left,y+105,263,52,28,Gold,true);
            ui.Label(Course.name,left,y+146,259,40,18,Foam);
            ui.Button("back","戻る",left,y+267,230,60,23,4);
            ui.Frame(x,y,783,758);
            ui.Label("精霊に聞く　・　"+Topic.title,x,y-327,682,59,26,Ink,true);
            ui.Rule(x,y-289,669,Amber);
            ui.Left(Current.prompt,x-339,y-235,676,98,21,Ink);
            ui.Left("選んだ答え　"+Current.choices[picked],x-339,y-154,681,59,19,Vermilion);
            ui.Box(x-50,y-77,573,87,Color.white,12);
            ui.Box(x-50,y-77,573,87,editing?Tea:A(Amber,.51f),12,1.7f);
            ui.Left(editing?draft+composition+"│":draft.Length==0?"例　"+AskAgain:draft,x-320,y-77,535,85,20,editing||draft.Length>0?Ink:Muted);
            if(!waiting)
            {
                ui.Register("type",x-50,y-77,573,87);
                ui.Button("forget","消す",x+293,y-77,90,54,19);
                ui.Button("submit",draft.Length==0?"例で聞く":"質問する",x-173,y+6,326,57,21,1);
            }
            else ui.Label(Thinking,x-173,y+6,321,53,20,Tea);
            ui.Button("saved",waiting?"待たずに手帳を開く":"保存ヒントを読む",x+173,y+6,326,57,21,2);
            if(replyType=="")
            {
                ui.Label(notice==""?"個人情報は書かず、短い日本語で聞いてね。":notice,x,y+121,661,71,21,notice==""?Ink:Vermilion,false,TextAnchor.MiddleCenter,true);
                ui.Label(quiet?"今は保存ヒントだけを使います。":"この問いと選んだ答えを端末内の AI に渡します。\n利用できない時は手帳の保存ヒントが開きます。",x,y+202,661,84,19,Muted);
            }
            else
            {
                bool ai=replyType=="live";
                string mode=ai?"端末内の AI 応答　"+(latency/1000f).ToString("F1")+" 秒　・　誤りを含むことがあります":"保存済みヒント　｜　"+notice;
                ui.Box(x,y+80,676,49,ai?C("D2EBE1"):C("F1DDB4"),14);
                ui.Label(mode,x,y+79,657,45,18,ai?Tea:Ink);
                ui.Left(leafReply,x-329,y+(ai?143:183),661,ai?76:130,ai?22:24,Ink);
                if(ai)
                {
                    ui.Box(x,y+234,683,100,C("F3E9CE"),12);
                    string note=passage==0?Current.hint:passage==1?Topic.idea:Topic.example;
                    ui.Left("手帳　／　"+ReadingNames[passage]+"　"+note,x-322,y+233,649,94,18,Tea);
                }
            }
            if(!waiting)
            {
                ui.Button("spiritRead","章を読む",x-168,y+324,307,58,20,2);
                ui.Button("spiritRetry","再挑戦",x+168,y+324,307,58,23,1);
            }
        }
    }
}
