using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    public sealed partial class Journey
    {
        int NextCrest
        {
            get
            {
                int best=-1;
                for(int i=0;i<6;i++)
                {
                    if(logbook.bonds[i]==0||(logbook.awakened&(1<<i))!=0)continue;
                    if(best<0||logbook.bonds[i]>logbook.bonds[best])best=i;
                }
                return best;
            }
        }
        bool CanShed=>NextCrest>=0;
        void Shed()
        {
            adorn=NextCrest;
            if(adorn<0){Sheet(Desk.History);return;}
            logbook.awakened|=1<<adorn;
            UpdateCrests();Cue("molt");mood=Mood.Molt;moodUntil=now+3.4f;
            Sheet(Desk.Award);
        }
        void DrawAwakening(float x,float y)
        {
            Banner("脱皮　・　枝の記憶",Patrons[adorn]+"の贈りもの",x,y);
            ui.Keeper(adorn,x-280,y,448,526);
            ui.Box(x-280,y,452,530,Gold,0,3);
            ui.Frame(x+246,y,541,535,true);
            ui.Icon("tree",x+246,y-171,43,FieldLight(adorn));
            ui.Label(MarksShort[adorn],x+246,y-77,451,75,40,Gold,true);
            ui.Rule(x+246,y-21,396,Gold);
            string promise=logbook.Shape>=4?"六つの飾りがそろい、三尾に星の輪が灯った。":
                logbook.Shape==3?"山道で三尾に。六つそろうと星の輪が灯るよ。":
                logbook.Shape==2?"山道で二尾に。四つそろうと三尾になるよ。":
                "別の枝で飾りをもう一つ集めると、山道で二尾になるよ。";
            ui.Label(Beta.Fields[adorn]+"のしるしを手に入れた。\n"+promise,x+246,y+69,465,147,22,Foam,false,TextAnchor.MiddleCenter,true);
            ui.Button("rdwear","飾りをつけて歩く",x+246,y+192,378,60,24,1);
        }
        void ShowErrors()
        {
            reviewIndex=0;
            showAll=logbook.pending==0;
            FindErrors();
        }
        void FindErrors()
        {
            reviews.Clear();
            for(int i=0;i<Canopy.Questions;i++)
                if(showAll?logbook.Miss(i):logbook.Error(i))reviews.Add(i);
            reviewIndex=Clamp(reviewIndex,0,Max(0,reviews.Count-1));
            Sheet(Desk.Notes);
        }
        void DrawReview(float x,float y)
        {
            Banner("まちがいノート","要復習 "+logbook.pending+" 問　・　解き直し済み "+(logbook.fallen-logbook.pending)+" 問",x,y);
            ui.Frame(x,y-14,1064,580);
            Chip("rdpending","要復習のみ",x-362,y-244,221,53,!showAll);
            Chip("rdall","解き直しも含む",x-115,y-244,232,53,showAll);
            ui.Label((reviews.Count==0?0:reviewIndex+1)+" / "+reviews.Count,x+359,y-243,250,52,22,Tea);
            if(reviews.Count==0)
            {
                ui.Icon("book",x,y-85,53,Tea);
                ui.Label("いま復習する問いはありません。",x,y+14,775,66,31,Ink,true);
                ui.Button("rdroutes","学びの枝を選ぶ",x,y+135,374,64,23,1);
                return;
            }
            int q=reviews[reviewIndex];var t=canopy.Question(q);
            ui.Left(canopy.fields[q/24].name+"　・　"+ShortSteps[q/3%8]+"　　"+canopy.Lesson(q/3).title,x-476,y-169,949,48,23,Ink,true);
            ui.Left(t.prompt,x-467,y-81,941,116,23,Ink);
            ui.Left("前の誤答",x-470,y+20,131,53,20,Vermilion);
            ui.Left(t.choices[logbook.Misstep(q)],x-332,y+20,800,77,21,Ink);
            ui.Box(x,y+158,958,161,C("DDEAE0"),14);
            ui.Left("保存済みヒント　・　"+(logbook.Error(q)?"要復習":"解き直し済み")+"　　誤答 "+logbook.Trips(q)+(logbook.Trips(q)==255?" 回以上":" 回"),x-454,y+116,892,45,19,Tea);
            ui.Left(t.hint,x-454,y+180,896,89,22,Ink);
            ui.Button("rdprev","前の問い",x-422,y+332,190,60,21,4);
            ui.Button("rdfollow","次の問い",x-211,y+332,190,60,21,4);
            ui.Button("rdstudy","章を読み直す",x+55,y+332,289,60,22,0);
            ui.Button("rdretry","再挑戦",x+356,y+332,265,62,24,1);
        }
        void DrawLedger(float x,float y)
        {
            Banner("枝の記録","全分野の手帳　・　風の谷の記録は谷の手帳へ",x,y);
            ui.Frame(x-233,y-8,601,579);
            ui.Frame(x+318,y-8,440,579,true);
            int lead=logbook.Lead(),second=logbook.Lead(lead);
            ui.Left("六つの枝の親和度",x-491,y-239,448,59,31,Ink,true);
            ui.Left("初正解と試験の活動量です。正答率とは異なります。",x-490,y-188,513,49,18,Muted);
            int total=0;
            foreach(int i in logbook.bonds)total+=i;
            for(int i=0;i<6;i++)
            {
                float v=y-122+i*61;
                int percent=RoundToInt(100f*logbook.bonds[i]/Max(1,total));
                ui.Keeper(i,x-470,v,45,45);
                ui.Left(Beta.Fields[i],x-431,v,170,44,18,Ink);
                ui.Box(x-184,v,126,12,C("D5D4C4"),5);
                if(percent>0)ui.Box(x-247+percent*.63f,v,percent*1.26f,12,Tea,5);
                ui.Label(percent+"%",x-77,v,73,43,18,Tea);
                if((logbook.awakened&(1<<i))!=0)ui.Star(x-15,v,20,Amber);
                ui.Register("rdGroup"+i,x-227,v,548,54);
            }
            ui.Label(lead<0?"最初の一問から":Patrons[lead]+(second>=0?" と "+Patrons[second]:" の枝"),x+318,y-237,375,56,24,Gold,true);
            ui.Rule(x+318,y-195,331,Gold);
            string[] names={"訪れた石碑","読んだ章","初正解","初回・ヒントなしで正解","合格した章","渡った転移門","復習する問い","雲鯨の鈴"};
            int[] count={logbook.visits,logbook.read,logbook.correct,logbook.independent,logbook.mastered,logbook.crossings,logbook.pending,logbook.Bells};
            for(int i=0;i<names.Length;i++)
            {
                float v=y-161+40*i;
                ui.Left(names[i],x+139,v,235,43,18,Foam);
                ui.Label(count[i].ToString(),x+439,v,79,41,21,Jade);
            }
            if(CanShed)ui.Button("rdaward","脱皮　・　"+MarksShort[NextCrest],x+318,y+198,348,59,22,1);
            else ui.Label("飾りは初正解の枝ごとに一つ。",x+318,y+198,378,61,18,Gold);
            if(toast.Length>0)ui.Label(toast,x,y+289,911,32,17,Jade);
            ui.Button("rdroutes","枝を選ぶ",x-393,y+341,268,60,22,4);
            ui.Button("rdnotes","復習ノート",x-88,y+341,292,60,22,0);
            ui.Button("rdsave","この端末にしおりを保存",x+307,y+341,421,65,23,1);
        }
        void DrawBookmark(float x,float y)
        {
            Banner("旅のしおり","この端末だけに保存",x,y);
            ui.Frame(x,y,882,524);
            ui.Label(stored==null?"しおりを作りますか？":"しおりを上書きしますか？",x,y-183,760,66,33,Ink,true);
            ui.Rule(x,y-133,680,Amber);
            ui.Left("全分野の進み具合、復習用の選択番号、飾り、今選んだ章を残します。風の谷と試験の途中経過、入力した文章は保存しません。",x-369,y-48,743,139,22,Ink);
            ui.Left("今回　"+Course.name+"　・　"+canopy.heights[Elevation]+"　／　初正解 "+logbook.correct+" 問",x-369,y+49,758,48,20,Tea);
            if(stored!=null)ui.Left("前回　初正解 "+stored.correct+" 問。上書きすると前のしおりには戻せません。",x-369,y+106,755,55,19,Vermilion);
            ui.Button("back","やめる",x-176,y+187,296,58,22);
            ui.Button("rdconfirm",stored==null?"保存する":"上書きする",x+176,y+187,296,59,22,stored==null?1:3);
        }
        void DrawDirections(float x,float y)
        {
            Banner("枝の歩き方","旅の案内",x,y);
            ui.Frame(x,y+11,1024,607);
            string[] title={"自由に出発","石碑と木霊","橋と転移門","総合試験","まちがいノート","保存と研究"};
            string[] desc={
                "上の枝、左の分野、右の高さを選びます。出発後は、ふもとから歩いたり、どこからでも章を読んだりできます。",
                "左の輪で移動、右をなぞって見回します。石碑で学び、木霊に挑戦。雲鯨の試練では、雨雲をよけて五問に答えます。",
                "上り道で次の高さへ。左右の橋は隣の分野に続きます。章で一問正解すると、つながる枝への転移門が開きます。",
                "この章の三問と、つながる枝の同じ高さから二問。五問中四問で習得の星です。何度でも受けられます。",
                "最新の誤答と保存ヒントを見て再挑戦。負けたときは「精霊に質問する」から端末内の AI にも聞けます。",
                "記録からしおりを保存できます。研究は資料の読み方を学ぶ創作課題です。学位や実務能力を認定するものではありません。"};
            for(int i=0;i<title.Length;i++)
            {
                float v=y-225+94*i;
                ui.Left(title[i],x-455,v,199,56,22,Tea,true);
                ui.Left(desc[i],x-241,v,696,89,20,Ink);
                if(i<5)ui.Line(x-453,v+46,x+456,v+46,1,A(Amber,.28f));
            }
            ui.Button("back","手帳に戻る",x,y+359,318,54,22,1);
        }
    }
}
