using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;
using static WorldTree.Filigree;

namespace WorldTree
{
    public sealed partial class Journey
    {
        const float paperWidth=1088;
        bool IqBusy=>iqPending!=null||iqPhotograph;
        static readonly Color Violet=C("634589"), Mist=C("E3EDE0"), Sand=C("F0E5CC");
        void InquiryDoor(float width)
        {
            if(iqFlags==0)return;
            float x=width-432;
            ui.Button("inq.open","探 究",x,52,139,54,23,4);
            ui.Star(x-48,52,13,Gold);ui.Star(x+48,52,13,Gold);
        }
        void DrawInquiry()
        {
            float x=ui.X,y=ui.Y;
            bool eye=iqPage==InquiryPage.Observe;
            ui.Shade(eye?.07f:.66f);
            string title=iqPage switch{
                InquiryPage.Query=>"知の共鳴",InquiryPage.Results=>"知の共鳴",InquiryPage.Lab=>"世界樹研究所",
                InquiryPage.Teach=>"逆授業",InquiryPage.Observe=>"万象の瞳",InquiryPage.Preview=>"枝のしおり",InquiryPage.Detail=>"展示の資料",_=>"探究の手帳"};
            if(eye)ui.Box(x,y-352,1088,83,A(Night,.88f),20);
            if(!IqBusy&&string.IsNullOrEmpty(iqNotice))
            {
                ui.Label(title,x,y-357,516,72,43,Gold,true);
                ui.Rule(x-225,y-357,118,Gold);ui.Rule(x+225,y-357,118,Gold);
            }
            ui.Button("back",iqPage==InquiryPage.Hub?"閉じる":"〈　戻る",x-452,y-356,162,57,22,4);
            ui.Button("inq.exit","旅に戻る",x+452,y-356,162,57,21,4);
            if(!eye)ui.Frame(x,y-6,paperWidth,600);
            switch(iqPage)
            {
                case InquiryPage.Hub:InquiryHub(x,y);break;
                case InquiryPage.Observe:InquiryEye(x,y);break;
                case InquiryPage.Query:InquiryQuery(x,y);break;
                case InquiryPage.Results:InquiryResults(x,y);break;
                case InquiryPage.Preview:InquiryExcerpt(x,y);break;
                case InquiryPage.Detail:StudyMaterial(x,y);break;
                case InquiryPage.Lab:InquiryLab(x,y);break;
                case InquiryPage.Teach:InquiryTeach(x,y);break;
            }
            if(IqBusy)
            {
                string operation=iqPhotograph?"撮影":iqPending.step switch{
                    "lookup"=>"意味検索","reasons"=>"本文の根拠を照合","offer"=>"実験条件を解釈",
                    "compare"=>"測定値を照合","explain"=>"結果を説明","teach"=>"説明を聞いています",_=>"画像を照合"};
                ui.Box(x,y-356,696,69,Night,23,0,A(Slate,.98f));
                ui.Label(operation+"　・　端末内で処理中　"+Max(0,(int)(Time.realtimeSinceStartupAsDouble-iqBegan))+" 秒",x-74,y-356,507,58,21,Jade);
                ui.Button("inq.cancel","中止",x+268,y-356,139,52,20,3);
            }
            else if(iqNotice!="")
            {
                ui.Box(x,y-356,696,70,Night,26);
                ui.Label(iqNotice,x,y-357,658,59,21,Gold,false,TextAnchor.MiddleCenter,true);
            }
        }
        void InquiryHub(float x,float y)
        {
            int group=canopy.fields[Anchor/8].group;
            float l=x-258,r=x+258;
            ui.Realm(group,l,y-142,498,253);
            ui.Box(l,y-142,498,253,Amber,1,2);
            ui.Box(l,y-227,498,83,A(Night,.68f),0,0,A(Night,.35f));
            ui.Label(iqProfile.fieldCode+"　"+canopy.fields[Anchor/8].name,l,y-232,469,60,27,Foam,true);
            ui.Label("この分野の探究　・　対象の章",l,y+20,491,39,20,Tea);
            ui.Label(canopy.Lesson(Anchor).title,l,y+72,493,65,29,Ink,true,TextAnchor.MiddleCenter,true);
            ui.Label("いまの高さ　"+ShortSteps[IqLevel]+"　　　対象　"+ShortSteps[Anchor%8],l,y+127,485,45,19,Muted);
            ui.Rule(l,y+157,456,Amber);
            ui.Label(iqPrevious!=""?"参考　"+iqPrevious:iqProfile.promptJa,l,y+210,475,83,22,Ink,false,TextAnchor.MiddleCenter,true);
            ui.Line(x,y-257,x,y+246,1.2f,A(Amber,.38f));
            int j=0;
            void Entry(InquiryFeatures feature,string id,string title,string line,int n)
            {
                if(!Has(feature))return;
                float h=y-207+129*j++;
                bool live=Live(feature);
                ui.Box(r,h,485,112,live?Mist:Sand,15);
                ui.Box(r-206,h,59,82,A(live?Tea:Amber,.10f),9);
                ui.Label(n.ToString("D2"),r-206,h,56,74,27,live?Tea:Amber,true);
                ui.Left(title,r-156,h-19,293,52,27,Ink,true);
                ui.Left(line,r-155,h+23,356,44,18,Slate);
                ui.Label(live?"端末 AI":"保存資料",r+139,h-20,114,43,17,live?Tea:Amber);
                ui.Label("〉",r+219,h,40,62,27,Tea);
                ui.Register(id,r,h,485,112);
            }
            Entry(InquiryFeatures.Eye,"inq.observe","万象の瞳","展示を近くで見る　・　"+iqProfile.objectJa,4);
            Entry(InquiryFeatures.Search,"inq.search","知の共鳴","問いを立てる　・　全336章から探す",1);
            Entry(InquiryFeatures.Lab,"inq.lab","世界樹研究所",MethodName()+"　・　条件を変えて比べる",18);
            Entry(InquiryFeatures.Teach,"inq.teach","逆授業",iqProfile.bossJa+"に教える",11);
            ui.Label("この旅の図鑑　"+iqSession.discoveries.Count+" 件　　　教えた分野　"+iqSession.completed.Count,x+258,y+247,478,43,18,Muted);
            if(!quiet&&iqBackend!=null&&iqBackend.Capabilities!=0)
                ui.Button("inq.live",iqOffline?"端末 AI を使う":"保存資料だけにする",x-356,y+350,333,59,21,4);
            else ui.Label("保存資料と手動操作で遊べます",x-356,y+350,351,56,21,Foam);
            ui.Label("探究の結果は成績に入りません",x+7,y+350,364,54,19,Foam);
            ui.Button("inq.target","対象の章を見る",x+369,y+350,302,60,22,1);
        }
        void InquiryEye(float x,float y)
        {
            var frame=EyeFrame();
            InquiryArt.Reticle(ui,frame);
            float l=x-418,r=x+418;
            ui.Frame(l,y-10,264,482,true);
            ui.Label(InStudio?"立体展示":"風の谷",l,y-205,232,51,26,Gold,true);
            ui.Rule(l,y-169,209,Gold);
            string intro=InStudio?"角度を変えて、形の手掛かりを一つ見つけよう。":"中央の枠に水車か橋を入れて、形を調べよう。";
            if(InStudio&&iqProfile.fieldCode=="1.7")intro="ここでは台ごと回すよ。研究所では星図だけを回して比べよう。";
            ui.Left(intro,l-101,y-91,206,136,20,Foam);
            if(InStudio)
            {
                ui.Button("inq.left","〈 回す",l-55,y+31,104,55,19,4);
                ui.Button("inq.right","回す 〉",l+55,y+31,104,55,19,4);
                ui.Button("inq.front","正面　"+RoundToInt(iqAngle)+"°",l,y+101,214,53,20,4);
                if(IqField&&!climbing)ui.Button("inq.world","谷の風景へ",l,y+171,215,55,20,4);
                else ui.Label("山道の展示と同じ模型",l,y+172,229,57,18,Jade);
            }
            else
            {
                ui.Button("inq.aim","向きを変える",l,y+42,216,55,20,4);
                ui.Button("inq.zoom","展示を近くで見る",l,y+124,219,61,20,1);
            }
            ui.Frame(r,y-10,264,482,true);
            bool matched=iqMatch!="";
            ui.Label(matched?"見えたもの":"観察の記録",r,y-205,231,51,25,Gold,true);
            ui.Rule(r,y-169,207,Gold);
            if(matched)
            {
                ui.Label(ObservedName,r,y-128,235,74,24,Foam,true,TextAnchor.MiddleCenter,true);
                ui.Label(iqAttribute==""?"形は確認できませんでした":iqAttribute,r,y-47,214,100,19,Jade,false,TextAnchor.MiddleCenter,true);
                ui.Label("そこから考えること",r,y+34,237,49,18,Gold);
                ui.Label(ObservedProfile.promptJa,r,y+103,220,109,20,Foam,false,TextAnchor.MiddleCenter,true);
                ui.Label(iqVisionSource,r,y+188,243,46,16,Jade);
                ui.Button("inq.detail","資料を広げる",r,y+276,233,54,20,2);
            }else{
                ui.Label(iqRetake?"画像照合・保留":"ゲームの景色だけを使います。写真は保存されません。",r,y-91,210,132,20,Foam,false,TextAnchor.MiddleCenter,true);
                ui.Label("保存済み観察",r,y+8,212,51,20,Gold);
                ui.Button("inq.saved",InStudio?iqProfile.objectJa:"水車",r,y+76,219,60,21,2);
                if(!InStudio)ui.Button("inq.bridge","木の橋",r,y+153,219,60,21,2);
            }
            if(!matched)
            {
                if(Live(InquiryFeatures.Eye))ui.Button("inq.capture",iqRetake?"撮り直す":"写す",x,y+343,312,67,26,1);
                else {ui.Box(x,y+344,625,65,A(Night,.86f),26);ui.Label("右の保存済み観察から一つ選ぼう",x,y+344,590,61,22,Foam);}
            }
            else
            {
                ui.Button("inq.again","撮り直す",x-318,y+346,235,62,22,4);
                if(!iqConfirmed)ui.Button("inq.accept","これで合っている",x+107,y+346,438,65,24,1);
                else
                {
                    ui.Box(x,y+4,456,165,A(Night,.91f),18);
                    ui.Label("図鑑　・　"+iqProfile.objectJa,x,y-42,429,49,23,Gold,true);
                    ui.Label(iqProfile.detailJa,x,y+24,413,85,20,Foam,false,TextAnchor.MiddleCenter,true);
                    if(Has(InquiryFeatures.Search))ui.Button("inq.search","知の共鳴へ",x+115,y+346,370,64,23,1);
                    else ui.Button("inq.hub","手帳へ",x+115,y+346,370,64,23,1);
                }
            }
        }
        void IqType(float x,float y,float width,string placeholder)
        {
            ui.Box(x,y,width,92,editing?Bright:Mist,12);
            ui.Box(x,y,width,92,editing?Amber:Tea,12,1.5f);
            ui.Left(editing?inqDraft+composition+"│":inqDraft==""?placeholder:inqDraft,x-width/2+16,y,width-32,87,21,
                !editing&&inqDraft==""?Muted:Ink);
            ui.Register("inq.type",x,y,width,92);
        }
        void InquiryQuery(float x,float y)
        {
            ui.Label("問いを立てる",x,y-228,968,58,33,Ink,true);
            ui.Label("気になったことを一文で書こう。問いをタップすると編集できます。",x,y-168,981,60,21,Muted);
            IqType(x,y-67,966,"知りたいことを入力");
            ui.Button("inq.clear","書き直す",x-359,y+32,238,55,20,2);
            ui.Button("inq.example","展示の問い",x-95,y+32,248,55,20,2);
            ui.Label("あと "+Max(0,MaxDraft-inqDraft.Length)+" 字",x+375,y+32,197,46,19,Tea);
            ui.Rule(x,y+93,948,Amber);
            ui.Label("対象の章　　"+IqLesson(Anchor),x,y+144,965,54,23,Ink,true);
            ui.Label(Live(InquiryFeatures.Search)?"端末のモデルが意味を比べ、上位の章から根拠を探します。":"ことば検索では、問いと共通する見出し語や本文を探します。",x,y+206,982,55,21,Muted);
            string words=iqWords.Heading(Anchor);
            if(words.Length>0)ui.Label("見出し語　　"+words,x,y+266,958,53,21,Tea);
            ui.Button("inq.target","対象の章の資料",x-341,y+350,282,60,21,4);
            ui.Button("inq.keyword","ことば検索",x-25,y+350,267,60,21,4);
            if(Live(InquiryFeatures.Search))ui.Button("inq.find","共鳴を探す",x+323,y+350,333,65,24,1);
        }
        void InquiryResults(float x,float y)
        {
            ui.Left(iqSearchSource+"　・　"+iqLastFind,x-473,y-231,936,90,25,Ink,true);
            ui.Rule(x,y-175,959,Amber);
            for(int i=0;i<iqRanks.Length;i++)
            {
                int n=iqRanks[i];
                bool has=iqReasons!=null&&!string.IsNullOrEmpty(iqReasons[i]);
                var t=canopy.Lesson(n);
                string source=iqCites!=null?iqCites[i]??"":"";
                if(iqRanks.Length==1)
                {
                    // Keep the selected paragraph and its source in view while
                    // the player decides whether to open the original chapter.
                    bool example=source.EndsWith("#example");
                    ui.Realm(canopy.fields[n/8].group,x-332,y-24,294,245);
                    ui.Box(x-332,y-24,294,245,Amber,1,2);
                    ui.Box(x-332,y-111,292,69,A(Night,.82f));
                    ui.Label("共鳴  1　"+canopy.fields[n/8].name,x-332,y-111,267,60,22,Foam,true);
                    ui.Left(IqLesson(n),x-154,y-117,628,69,27,Ink,true);
                    string citation=example?"本文の例":"考え方";
                    if(!string.IsNullOrEmpty(source))citation+="　／　"+source;
                    ui.Left(citation,x-154,y-55,620,44,19,Violet);
                    ui.Left(example?t.example:t.idea,x-154,y+33,627,137,21,Ink);
                    ui.Button("inq.preview0","根拠を見る",x-332,y+146,291,59,21,2);
                    ui.Box(x+161,y+146,634,72,Mist,13);
                    string guide=has?InquiryCitation.Label(iqReasons[i])+iqReasons[i]:"本文の抜粋　「根拠を見る」で例と見比べよう。";
                    ui.Left(guide,x-136,y+146,593,66,20,has?Tea:Muted);
                    continue;
                }
                bool two=iqRanks.Length==2;
                float h=two?y-85+i*166:y-113+i*107;
                if(two)
                {
                    ui.Box(x,h,981,145,i==0?Mist:Sand,14);
                    ui.Left(string.IsNullOrEmpty(source)?"本文":source,x+327,h-35,167,40,18,Violet);
                }
                ui.Circle(x-445,h,55,Violet);
                ui.Label((i+1).ToString(),x-445,h,53,51,26,Foam,true);
                ui.Left(IqLesson(n),x-389,h-(two?31:22),686,two?58:46,two?25:23,Ink,true);
                string reason=has?InquiryCitation.Label(iqReasons[i])+iqReasons[i]:"本文　"+FirstLine(t.idea,two?62:47);
                ui.Left(reason,x-389,h+25,687,two?73:51,two?20:18,has?Tea:Muted);
                ui.Button("inq.preview"+i,"根拠を見る",x+393,h+(two?17:0),168,58,19,2);
            }
            if(iqRanks.Length==0&&!IqBusy){
                bool failed=iqSearchSource=="意味検索に失敗";
                ui.Label(failed?"今は意味検索を使えません":"手掛かりが足りません",x,y-68,935,82,31,Tea,true);
                ui.Label(failed?"下の「ことば検索」で同じ問いを資料から探せます。":"ことばを変えるか、対象の章から始めよう。",x,y+2,903,61,21,Slate);
                ui.Button("inq.target","対象の章を見る",x,y+87,353,58,22,1);
            }
            if(iqRanks.Length>0&&IqField)ui.Button("inq.map","星図で探す",x+388,y+231,206,60,22,1);
            ui.Button("inq.link","別の枝から　・　"+canopy.Lesson(Reference).title,x-103,y+231,658,58,20,2);
            ui.Button("inq.last","問いを変える",x-352,y+348,279,60,21,4);
            ui.Button("inq.keyword","ことば検索",x-33,y+348,274,60,21,4);
            if(Has(InquiryFeatures.Lab))ui.Button("inq.lab","研究所へ　・　"+iqProfile.objectJa,x+317,y+348,371,64,22,1);
        }
        static string FirstLine(string s,int max)=>s.Length<=max?s:s.Substring(0,max-1)+"…";
        void InquiryExcerpt(float x,float y)
        {
            bool link=iqPreview==Reference&&iqReturn!=InquiryPage.Hub;
            int n=iqPreview;
            var t=canopy.Lesson(n);
            string refId=canopy.fields[n/8].code+"/"+n%8;
            string source=link?"別の枝から　・　編集部のおすすめ":"対象の章　・　本文";
            int i=System.Array.IndexOf(iqRanks,n);
            if(!link&&i>=0&&iqCites!=null&&iqCites[i]!="")source=InquiryCitation.Label(iqReasons[i])+iqCites[i];
            ui.Left(source,x-473,y-257,960,56,20,Tea);
            ui.Left(IqLesson(n),x-473,y-199,962,55,28,Ink,true);
            ui.Rule(x,y-157,941,Amber);
            ui.Left(refId+"　考え方",x-470,y-112,439,47,20,Tea);
            ui.Left(refId+"　本文の例",x+25,y-112,439,47,20,Tea);
            ui.Left(t.idea,x-470,y+4,441,187,21,Ink);
            ui.Left(t.example,x+25,y+4,441,187,21,Ink);
            ui.Box(x,y+152,966,81,Mist,10);
            ui.Left(link?iqProfile.linkJa:i>=0&&iqReasons!=null&&iqReasons[i]!=""?"なぜ光った？　"+iqReasons[i]:t.link,x-459,y+152,917,76,20,Slate);
            if(n/8!=Anchor/8)ui.Button("inq.topic","この分野で試す",x-231,y+235,421,57,21,2);
            else ui.Label("この分野の探究　・　"+iqProfile.objectJa,x-228,y+236,462,57,21,Tea);
            ui.Button("inq.read","章を読む　・　記録する",x+231,y+235,421,57,21,2);
            ui.Button("inq.hub","探究の手帳へ",x-248,y+348,345,60,21,4);
            if(Has(InquiryFeatures.Lab))ui.Button("inq.lab","研究所へ",x+248,y+348,345,60,22,1);
        }
        string MethodName()=>StudyProfile.labKind switch{
            "GRAPH"=>"道筋と状態","DATA"=>"資料と集計","RULE"=>"規則の照合",
            "QUANT"=>"量と単位","FORM"=>"形とリズム","SOURCE"=>"史料と解釈",_=>"比較"};
        void InquiryLab(float x,float y)
        {
            if(iqLens&&iqMeasured){DrawLens(x,y);return;}
            bool trial=iqPending!=null&&(iqPending.step=="compare"||iqPending.step=="explain");
            ui.Left(MethodName()+"　・　"+canopy.Lesson(Anchor).title,x-471,y-249,716,65,28,Ink,true);
            if(!IqBusy)ui.Button("inq.detail","資料を広げる",x+384,y-249,209,53,20,2);
            ui.Rule(x,y-205,936,Amber);
            if(iqMeasured||trial)
            {
                var a=trial?iqTrialA:iqLabA;var b=trial?iqTrialB:iqLabB;
                ui.Left(trial?"計算結果　・　モデルに観測値を返しています":(iqAiLab?"AI提案":"手動実験")+"　／　計算結果　　"+(iqOpened?"変えた条件を確認しました":"条件を変えた行をタップ"),x-466,y-172,948,55,20,Tea);
                double high=System.Math.Max(.001,System.Math.Max(System.Math.Abs(a.Value)+a.Rest,System.Math.Abs(b.Value)+b.Rest));
                DrawReading("inq.base",x,y-80,"A",iqProfile.variants[0],a,high,false);
                DrawReading("inq.inspect",x,y+55,"B",iqStyle,b,high,iqOpened);
                if(!trial&&iqOpened)
                {
                    string who=iqAiLab&&iqExplain!=""?"AIの着眼点　":"保存資料　";
                    string note=iqAiLab&&iqExplain!=""?iqExplain:iqMeasuredVariant==1?iqProfile.fallbackJa:iqProfile.sourceJa;
                    ui.Left(iqPair,x-468,y+162,942,70,20,Violet);
                    ui.Label(who,x-392,y+230,172,74,20,Tea,true,TextAnchor.MiddleCenter,true);
                    ui.Left(note,x-288,y+230,756,90,20,Ink);
                }
                else if(!trial)
                {
                    ui.Label("予想　・　"+iqProfile.readoutJa+"　「"+PredictionList[iqGuess]+"」　　A と B を見比べよう。",x,y+174,937,67,21,Ink);
                    ui.Label(iqProfile.assumptionJa,x,y+235,948,62,19,Muted);
                }
                if(!trial)ui.Button("inq.redo","条件を変える",x-360,y+349,278,61,22,4);
                if(iqOpened)ui.Button("inq.lens",LensTitle,x-43,y+349,313,61,21,2);
                if(iqOpened&&Has(InquiryFeatures.Teach))ui.Button("inq.teach","この結果で逆授業へ",x+328,y+349,348,65,23,1);
                else if(!trial)ui.Button("inq.hub","探究の手帳へ",x+328,y+349,316,59,22,4);
                return;
            }
            ui.Left("基準 A　　"+iqProfile.variants[0],x-470,y-162,932,68,23,Tea);
            if(iqProposal)
            {
                ui.Label("AI提案　・　変えるのは一つだけ",x,y-85,922,64,28,Violet,true);
                ui.Left("あなたの問い　"+iqIntention,x-436,y-1,874,92,21,Muted);
                ui.Box(x,y+93,915,82,Mist,14);
                ui.Label("B　"+IqCondition,x,y+93,879,78,27,Ink,true,TextAnchor.MiddleCenter,true);
                ui.Label(iqProfile.assumptionJa,x,y+198,930,89,21,Slate,false,TextAnchor.MiddleCenter,true);
                ui.Button("inq.reject","選び直す",x-257,y+349,312,60,22,4);
                ui.Button("inq.confirm","この条件で実行",x+234,y+349,374,65,23,1);
                return;
            }
            ui.Box(x,y-85,953,73,Sand,12);
            ui.Left("B　"+IqCondition,x-453,y-86,WheelStudy?623:898,61,23,Ink);
            if(WheelStudy)ui.Button("inq.next","別の条件　〉",x+354,y-85,208,52,19,2);
            bool live=Live(InquiryFeatures.Lab);
            if(WheelStudy)
            {
                ui.Button("inq.flow","水　"+iqFlowList[iqFlow]+" kg/s",x-327,y-5,290,52,21,iqCustom?1:0);
                ui.Button("inq.head","落差　"+iqHeadList[iqHead]+" m",x,y-5,290,52,21,iqCustom?1:0);
                ui.Button("inq.eff","効率　"+iqEffList[iqEff]+" %",x+327,y-5,290,52,21,iqCustom?1:0);
            }
            else ui.Left(iqProfile.assumptionJa,x-469,y-5,942,74,20,Slate);
            ui.Left("予想　・　"+iqProfile.readoutJa,x-469,y+70,330,69,22,Ink,true);
            string[] choices=PredictionList;
            float pitch=613f/choices.Length;
            for(int i=0;i<choices.Length;i++)ui.Button("inq.guess"+i,choices[i],x-133+pitch*(i+.5f),y+69,pitch-11,58,20,iqGuess==i?1:0);
            if(live)
            {
                IqType(x-100,y+191,756,"変えたい条件を入力");
                ui.Button("inq.clear","書き直す",x+391,y+165,163,50,18,2);
                ui.Button("inq.example","問いの例",x+391,y+226,163,50,18,2);
            }
            else
            {
                ui.Rule(x,y+128,913,Amber);
                ui.Left("保存資料　　"+iqProfile.sourceJa,x-466,y+202,925,113,22,Slate);
            }
            ui.Button("inq.manual","手動で B を試す",x-254,y+349,368,64,22,live?4:1);
            if(live)ui.Button("inq.offer","問いから AI に提案させる",x+225,y+349,437,64,22,1);
            else ui.Label("計算はこの端末の中で行います",x+224,y+349,459,65,20,Foam);
        }
        void DrawReading(string id,float x,float y,string letter,string caption,Reading d,double max,bool marked)
        {
            ui.Box(x,y,964,124,marked?Mist:Sand,12);
            ui.Circle(x-432,y,56,marked?Tea:Slate);
            ui.Label(letter,x-432,y,56,50,27,Foam,true);
            ui.Left(caption,x-384,y-28,398,64,20,Ink);
            ui.Left(d.Facts,x+18,y-28,449,68,20,Tea,true);
            if(WheelStudy)
            {
                InquiryArt.Power(ui,new Rect(x-384,y+18,588,25),d.Value,d.Rest,max);
                ui.Label("軸　／　斜線は残り",x+334,y+31,235,41,18,Slate);
            }
            else
            {
                float step=826f/d.Cells.Length;
                for(int i=0;i<d.Cells.Length;i++)
                {
                    float a=x-383+step*(i+.5f);
                    ui.Box(a,y+30,step-8,41,i%2==0?A(Tea,.14f):A(Amber,.16f),7);
                    ui.Label(d.Cells[i],a,y+30,step-11,38,19,Ink);
                }
            }
            ui.Register(id,x,y,964,124);
        }
        string Advice()=>iqLabel switch{
            "both"=>"二つの観点があります。カードで確かめよう。",
            "missing_a"=>"一つ目の根拠を確認しよう。","missing_b"=>"二つ目の根拠を確認しよう。",
            "contradiction"=>"記録と違うかも。実験を振り返ろう。",
            _=>"判定を保留しました。カードで伝えよう。"};
        string TeachingVoice()
        {
            if(iqDuel.Complete)return "わかったよ。教えてくれてありがとう！";
            if(TransferReady)return iqProfile.again;
            if(iqAdvice)
            {
                if(iqLabel=="contradiction")return iqProfile.challenge;
                if(iqLabel=="missing_a"&&!iqDuel.SealA)return iqProfile.askA;
                if(iqLabel=="missing_b"&&!iqDuel.SealB)return iqProfile.askB;
                if(iqLabel=="both")return "なるほど！ どのカードにその考えが書いてある？";
                if(iqLabel=="abstain")return "ぼくといっしょに、カードを読んでみようよ。";
            }
            if(iqDuel.SealA)return iqProfile.askB;
            if(iqDuel.SealB)return iqProfile.askA;
            if(WheelStudy&&TeachBase.Rest==0)return "全部が軸に届くのは、どんなときなの？";
            return iqProfile.misconceptionJa;
        }
        void InquiryTeach(float x,float y)
        {
            float l=x-332,r=x+173;
            bool won=iqDuel.Complete;
            var baseRow=TeachBase;
            ui.Label(iqProfile.bossJa,l,y-231,341,69,27,Ink,true);
            InquiryArt.Spirit(ui,new Rect(l-137,y-201,274,198),canopy.fields[Anchor/8].group,
                (iqDuel.SealA?1:0)+(iqDuel.SealB?2:0),won);
            ui.Shape(Form.Diamond,l,y+5,20,21,Mist);
            ui.Box(l,y+71,336,132,Mist,15);
            ui.Label(TeachingVoice(),l,y+71,312,121,22,Ink,false,TextAnchor.MiddleCenter,true);
            bool solving=TransferReady&&!won;
            ui.Label(solving?"応用のヒント":iqLabB==null?"教材の例 A":"いまの実験 B",l,y+163,316,44,18,Tea);
            var clue=iqProfile.fieldCode switch{
                "5.5"=>"告知4日以上・証人2人以上",
                "6.3"=>"上 ○○×　下 ×○○（○は賛成）",
                "1.3" when baseRow.Rest==0=>"基準 A　入力120 W・軸90 W・残り30 W",_=>""};
            bool extra=!solving&&clue.Length!=0;
            ui.Label(solving?"前の記録を閉じたよ。新しい条件を確かめよう。":baseRow.Facts,l,y+(extra?204:217),322,extra?59:80,20,Slate,false,TextAnchor.MiddleCenter,true);
            if(extra)ui.Label(clue,l,y+248,322,34,18,Violet,true);
            ui.Line(x-144,y-252,x-144,y+245,1.4f,A(Amber,.45f));
            if(won)
            {
                ui.Label("二つの封印が解けた",r,y-191,592,80,36,Tea,true);
                ui.Rule(r,y-130,543,Amber);
                ui.Left("一　"+iqProfile.rubric[0],r-269,y-66,542,89,23,Ink);
                ui.Left("二　"+iqProfile.rubric[1],r-269,y+42,542,89,23,Ink);
                ui.Label("応用も成功　・　この旅の記録に加えました",r,y+140,551,77,21,Violet);
                ui.Button("inq.teach","もう一度",r,y+228,334,56,21,2);
                ui.Button("inq.hub","探究の手帳へ",x-320,y+349,302,60,21,4);
                ui.Button("inq.link","別の枝へ",x+320,y+349,302,60,21,1);
                return;
            }
            if(TransferReady)
            {
                ui.Label("応用　・　新しい例",r,y-234,548,69,29,Tea,true);
                ui.Left(iqProfile.transfer[0],r-271,y-132,558,133,24,Ink);
                for(int i=0;i<3;i++)IqCard("inq.transfer"+i,r,y+4+91*i,iqProfile.transfer[i+1],i);
                if(iqTransferRetry)ui.Label(iqProfile.hintJa,x+171,y+345,640,81,20,Foam,false,TextAnchor.MiddleCenter,true);
            }
            else
            {
                bool live=Live(InquiryFeatures.Teach)&&iqDuel.Turns<2;
                ui.Left(iqProfile.questionJa,r-278,y-232,559,83,24,Ink,true);
                if(live){
                    IqType(r,y-124,571,"自分のことばで説明　・　カードだけでも遊べます");
                    ui.Button("inq.clear","書き直す",r-197,y-39,172,54,19,2);
                    ui.Button("inq.example","相手の説",r-13,y-39,168,54,19,2);
                    ui.Button("inq.submit","AI に伝える",r+184,y-39,200,54,20,1);
                }
                else ui.Left("保存資料　"+iqProfile.sourceJa,r-275,y-92,550,158,21,Slate);
                for(int i=0;i<2;i++)
                {
                    bool done=i==0?iqDuel.SealA:iqDuel.SealB;
                    ui.Button(i==0?"inq.a":"inq.b",(i==0?"一つ目":"二つ目")+(done?"　解放":"　封印"),r+(i==0?-146:146),y+34,271,51,18,done?2:iqSeal==i?1:0);
                }
                for(int i=0;i<2;i++)
                {
                    bool correct=i==(iqSeal==0?iqCorrectA:iqCorrectB);
                    IqCard("inq.card"+i,r,y+119+i*92,correct?iqProfile.rubric[iqSeal]:iqProfile.wrong[iqSeal],i);
                }
                if(iqAdvice)
                {
                    ui.Box(x+10,y+346,544,69,A(Night,.92f),18);
                    ui.Label("AI判定　"+Advice(),x+12,y+346,537,80,19,Jade,false,TextAnchor.MiddleCenter,true);
                    ui.Button("inq.cards","自分で選ぶ",x+405,y+346,229,60,20,1);
                }
                else ui.Label("根拠を一つずつ選ぼう。勝敗はカードと応用で決まります。",x+118,y+347,730,78,20,Foam);
            }
            if(Has(InquiryFeatures.Lab))ui.Button("inq.replay","実験に戻る",x-399,y+349,236,61,21,4);
        }
        void IqCard(string id,float x,float y,string s,int i)
        {
            ui.Box(x,y,576,81,ui.Pressed==id?Sand:Mist,13);
            ui.Circle(x-248,y,40,Tea);
            ui.Label((i+1).ToString(),x-248,y,42,40,20,Foam);
            ui.Left(s,x-211,y,474,76,21,Ink);
            ui.Register(id,x,y,576,81);
        }
    }
}
