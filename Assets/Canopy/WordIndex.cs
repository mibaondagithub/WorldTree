using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static UnityEngine.Mathf;
using static WorldTree.Silk;

namespace WorldTree
{
    // Local, text-only lookup over the readable book. Indexed material excludes
    // correct choices, explanations, hint text, student input and personal notes.
    internal sealed class WordIndex
    {
        readonly string[] titles=new string[Canopy.Leaves];
        readonly string[] bodies=new string[Canopy.Leaves];
        readonly Canopy canopy;
        internal static readonly string[] Subjects={"哲学","経済","公平","証拠","物語","確率","水","光","音","時間"};
        public WordIndex(Canopy data)
        {
            canopy=data;
            for(int n=0;n<Canopy.Leaves;n++)
            {
                var f=data.fields[n/8];var l=data.Lesson(n);
                titles[n]=Fold(l.title+" "+f.name+" "+f.place+" "+Beta.Fields[f.group]+" "+data.heights[n%8]);
                bodies[n]=Fold(l.idea+" "+l.example+" "+l.link+" "+l.quiz[0].prompt+" "+l.quiz[1].prompt+" "+l.quiz[2].prompt);
            }
        }
        static string Fold(string text)
        {
            if(string.IsNullOrEmpty(text))return "";
            var result=new StringBuilder(text.Length);
            string normalized;
            try{normalized=text.Normalize(NormalizationForm.FormKC);}
            catch(ArgumentException){normalized=text;}
            foreach(char c in normalized)
            {
                if(char.IsWhiteSpace(c)||c=='・')continue;
                result.Append(c>='ァ'&&c<='ヶ'?(char)(c-0x60):char.ToLowerInvariant(c));
            }
            return result.ToString();
        }
        public void Find(string query,int height,int filter,BranchBook book,List<int> matches)
        {
            matches.Clear();
            string[] keys=(query??"").Split(new[]{' ','　','\t','\r','\n'},StringSplitOptions.RemoveEmptyEntries);
            for(int k=0;k<keys.Length;k++)keys[k]=Fold(keys[k]);
            // Scan exact field codes separately so 2.1 never captures 2.10 or 2.11.
            var secondary=new List<int>();
            for(int n=0;n<Canopy.Leaves;n++)
            {
                if(height>=0&&n%8!=height)continue;
                switch(filter)
                {
                    case 1:if(book.Read(n))continue;break;
                    case 2:if(!book.NeedsReview(n))continue;break;
                    case 3:if(book.Mastered(n))continue;break;
                    case 4:if(book.Walked(n))continue;break;
                }
                bool include=true,primary=true;
                foreach(var term in keys)
                {
                    if(term.Length==0)continue;
                    if(term.Length>=3&&term.Length<=4&&term[1]=='.'&&term[0]>='1'&&term[0]<='6'
                        &&term[2]>='1'&&term[2]<='9'&&(term.Length==3||char.IsDigit(term[3])))
                    {
                        if(canopy.fields[n/8].code!=term){include=false;break;}
                        continue;
                    }
                    if(titles[n].Contains(term))continue;
                    primary=false;
                    if(!bodies[n].Contains(term)){include=false;break;}
                }
                if(include)(primary?matches:secondary).Add(n);
            }
            matches.AddRange(secondary);
        }
    }

    public sealed partial class Journey
    {
        WordIndex localIndex;
        readonly List<int> results=new List<int>();
        static readonly string[] selectors={"すべて","未読","要復習","未合格","まだ歩いていない"};
        const int RowsOnPage=6;
        string queryText="";
        int levelKey=-1,stateKey,groupPage;
        bool returnToIndex;
        bool LookingUp=>page==Page.Courses&&desk==Desk.Index;
        int PageCount=>Max(1,(results.Count+RowsOnPage-1)/RowsOnPage);

        void ClearIndex()
        {
            queryText="";levelKey=-1;stateKey=groupPage=0;returnToIndex=false;
        }
        void ListLessons(bool reset)
        {
            if(localIndex==null)localIndex=new WordIndex(canopy);
            localIndex.Find(queryText,levelKey,stateKey,logbook,results);
            groupPage=reset?0:Clamp(groupPage,0,PageCount-1);
            dirty=true;
        }
        void OpenIndex()
        {
            Sheet(Desk.Index);
            draft=queryText;notice="";returnToIndex=false;
            ListLessons(false);
        }
        void TypeInIndex()
        {
            if(!editing)return;
            EditQuestion();
            if(draft==queryText)return;
            queryText=draft;ListLessons(true);
        }
        bool IndexAction(string id)
        {
            if(id=="idx"&&desk==Desk.Routes){OpenIndex();return true;}
            if(desk==Desk.Lesson&&id=="back"&&returnToIndex){OpenIndex();return true;}
            if(!LookingUp)return false;
            if(id=="idxWrite")
            {
                draft=queryText;StartTyping();return true;
            }
            StopTyping();notice="";
            if(id=="back")
            {
                draft="";Sheet(Desk.Routes);return true;
            }
            if(id.StartsWith("idxRead")&&int.TryParse(id.Substring(7),out int hit))
            {
                if(hit>=0&&hit<results.Count)
                {
                    chosen=results[hit];draft="";ReadTopic();returnToIndex=true;
                }
                return true;
            }
            if(id=="idxPrev"||id=="idxNext")
            {
                groupPage=(groupPage+PageCount+(id=="idxNext"?1:-1))%PageCount;
                dirty=true;return true;
            }
            if(id.StartsWith("idxWord")&&int.TryParse(id.Substring(7),out int word)
                &&(uint)word<WordIndex.Subjects.Length)queryText=WordIndex.Subjects[word];
            if(id=="idxClear")queryText="";
            if(id=="idxReset")ClearIndex();
            if(id=="idxFewer")levelKey=levelKey==-1?7:levelKey-1;
            if(id=="idxMore")levelKey=levelKey==7?-1:levelKey+1;
            if(id=="idxState")stateKey=(stateKey+1)%selectors.Length;
            draft=queryText;ListLessons(true);return true;
        }
        void DrawIndex(float x,float y)
        {
            Banner("ことばで探す","全 336 章　／　この端末の本だけを検索",x,y);
            ui.Frame(x,y-260,1080,96);
            ui.Box(x-113,y-260,826,64,Color.white,11);
            ui.Box(x-113,y-260,826,64,editing?Tea:Amber,11,1.5f);
            bool empty=queryText.Length==0&&!editing;
            string label=empty?"分野名・番号・ことばを入力　　例　経済 時間":queryText+composition+(editing?"│":"");
            ui.Left(label,x-507,y-260,782,58,21,empty?Muted:Ink);
            ui.Register("idxWrite",x-113,y-260,826,64);
            ui.Button("idxClear","消す",x+358,y-260,94,58,19,2);
            ui.Button("idxList","検索",x+468,y-260,108,58,20,1);

            ui.Frame(x-379,y+65,320,503,true);
            ui.Label("気になることば",x-379,y-150,269,47,22,Gold,true);
            for(int k=0;k<WordIndex.Subjects.Length;k++)
            {
                var text=WordIndex.Subjects[k];
                Chip("idxWord"+k,text,x-448+k%2*138,y-97+k/2*48,127,43,text==queryText);
            }
            ui.Rule(x-379,y+130,266,Gold);
            ui.Label("高さ",x-379,y+153,124,33,16,Gold);
            ui.Button("idxFewer","−",x-488,y+194,54,49,24,4);
            ui.Button("idxMore","＋",x-269,y+194,54,49,24,4);
            ui.Label(levelKey<0?"全段階":ShortSteps[levelKey],x-379,y+194,149,43,20,Foam);
            ui.Button("idxState","記録　"+selectors[stateKey],x-379,y+262,275,54,19,4);

            ui.Frame(x+169,y+65,741,503);
            ui.Left("見つかった章　"+results.Count,x-172,y-143,367,45,22,Tea,true);
            ui.Button("idxReset","条件を戻す",x+423,y-144,175,49,18,2);
            ui.Rule(x+169,y-112,679,Amber);
            if(results.Count==0)
            {
                ui.Label("この条件に合う章はありません",x+169,y+29,598,67,28,Ink,true);
                ui.Label("短いことばに変えるか、条件を戻してみよう。",x+169,y+96,624,55,22,Muted);
            }
            for(int r=0;r<RowsOnPage;r++)
            {
                int hit=groupPage*RowsOnPage+r;
                if(hit>=results.Count)break;
                int n=results[hit];var field=canopy.fields[n/8];var chapter=canopy.Lesson(n);
                float cy=y-78+r*57f;
                string id="idxRead"+hit;
                if(ui.Pressed==id||ui.Over==id)ui.Box(x+168,cy,689,55,C("D5E6D7"),8);
                if(r>0)ui.Line(x-168,cy-28,x+506,cy-28,1,A(Amber,.26f));
                ui.Label(MarkFor(n),x-150,cy,38,42,20,logbook.NeedsReview(n)?Vermilion:Tea);
                ui.Left(field.name+"　・　"+ShortSteps[n%8],x-117,cy-12,541,25,15,Muted);
                ui.Left(chapter.title,x-117,cy+11,535,31,21,Ink,true);
                ui.Icon("arrow",x+478,cy,12,Amber);
                ui.Register(id,x+168,cy,689,56);
            }
            if(results.Count>RowsOnPage)
            {
                ui.Button("idxPrev","前へ",x-94,y+268,154,49,19,2);
                ui.Button("idxNext","次へ",x+428,y+268,154,49,19,2);
            }
            ui.Label((results.Count==0?0:groupPage+1)+" / "+PageCount,x+169,y+268,227,43,19,Tea);
            ui.Label(notice.Length==0?"スペースで絞り込み　・　章を開いて「戻る」で検索結果へ":notice,x,y+354,1020,48,18,Foam);
        }
    }
}
