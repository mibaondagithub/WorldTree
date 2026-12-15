#if UNITY_EDITOR || UNITY_STANDALONE_OSX
using UnityEngine;
using System;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace WorldTree
{
    public static class BookChecks
    {
        static void Need(bool pass,string issue)
        {
            if(!pass)throw new InvalidOperationException(issue);
        }
        // Rows are the first dial. Digit positions within each row are the second.
        // This answer matrix is maintained separately from the scene's solution rules.
        static readonly string[] winners={
            "12 21","21","12 21","12 21","21","11","12",
            "22","21","22","10","12","21","12","12","11","12","11",
            "21","12","11","11","21",
            "11","11","21","12","21",
            "21","12","12","12","10 20","20 21 22","01","11","12",
            "21","12","11","20","21"
        };
        public static void Routes()
        {
            Need(winners.Length==42,"answer matrix");
            int combinations=0,checks=0,answers=0;
            var unique=new HashSet<string>();
            for(int f=0;f<42;f++)
            {
                for(int i=0;i<3;i++)for(int j=0;j<3;j++)
                {
                    var u=Exhibit.Play(f,i,j);
                    var frame=f+":"+i+","+j;
                    if(i+j==0)Need(unique.Add(u.Name),"repeated title "+frame);
                    Need(u.First.Length==4&&u.Second.Length==4&&u.Bars.Length==3,"labels "+frame);
                    foreach(int amount in u.Amount)Need(amount>=0&&amount<=1458,"range "+frame);
                    Need(u.Solved==Array.Exists(winners[f].Split(' '),k=>k==i.ToString()+j),"solution "+frame);
                    if(u.Solved)answers++;
                    combinations++;
                }
                for(int h=0;h<8;h++)
                {
                    var pos=Terraces.Start(f*8+h);
                    Need(Terraces.Allows(pos.x,pos.z)&&Terraces.Leaf(pos)==f*8+h,"spawn "+f+" "+h);
                    float z=Terraces.Base+Terraces.Pace*h;
                    for(int s=-1;s<=1;s+=2)
                    {
                        for(int n=0;n<=352;n++)
                        {
                            float x=pos.x+s*n*.125f;
                            Need(Terraces.Allows(x,z)&&Abs(Terraces.Ground(x,z)-h*Terraces.Rise)<.001f,"deck "+f+" "+h);
                            checks++;
                        }
                        var end=Terraces.Rebase(new Vector3(pos.x+s*Terraces.Span,0,z));
                        Need(Terraces.Leaf(end)==Canopy.At(Canopy.Wrap(f+s),h),"neighbor "+f+" "+h);
                    }
                }
                float before=0;
                for(int n=0;n<=7*176;n++)
                {
                    float x=f*Terraces.Span,z=Terraces.Base+n*.125f,h=Terraces.Ground(x,z);
                    Need(Terraces.Allows(x,z)&&h>=before-.001f&&h-before<=.091f,"slope "+f+" "+n);
                    before=h;checks++;
                }
            }
            var wind=new CloudPath();
            for(int n=0;n<Canopy.Leaves;n++)
            for(int stage=0;stage<2;stage++)
            for(int finger=-1;finger<=2;finger++)
            {
                wind.Start(n,stage);
                for(int frame=0;frame<210&&!wind.ended;frame++)
                {
                    wind.Position(finger==2?wind.target:finger);
                    wind.Tick(.06f);
                }
                Need(wind.ended&&(finger==2?wind.stars==5:!wind.enough),"sky gates "+n);
            }
            Debug.Log("WT cloud passes checked for 336 sites x 2 stages x 4 steering patterns");
            Debug.Log("WT 42 ridge routes OK samples="+checks+" exhibits="+combinations+" winning="+answers);
        }
        public static void Content()
        {
            var data=Canopy.Open();
            // Regression from early on-device trials. A paint-related question can
            // share the topic's noun and still miss the opportunity-cost reasoning.
            var econ=data.Lesson(29*8+1);
            var item=econ.quiz[0];
            Need(!Journey.SafeClue(item,econ,"絵の具がなかったら、どんな絵を描くかな？"),"irrelevant tutor");
            Need(!Journey.SafeClue(item,econ,"ほかの活動を五つ考えてみるかな？"),"disclosed number");
            Need(!Journey.SafeClue(item,econ,item.hint),"do not re-label saved hint");
            Need(!Journey.SafeClue(item,econ,"何をしたいかな？　なぜかな？"),"only one prompt");
            Need(Journey.SafeClue(item,econ,"絵付けができないとき、何が残るかな？"),"grounded clue");
            var supply=data.Lesson(24*8+6);
            var trade=supply.quiz[0];
            Need(!Journey.SafeClue(trade,supply,"合計が足りない側をどう作る？"),"changed subject of shortage");
            Need(Journey.SafeClue(trade,supply,"肉が足りない側の合計はどうなるかな？"),"original subject");
            Need(Journey.SafeClue(trade,supply,"何が足りない側の合計を調べるかな？"),"question about subject");
            var journal=new BranchBook();
            var index=new WordIndex(data);var results=new List<int>();
            index.Find("",-1,4,journal,results);
            Need(results.Count==336,"whole index");
            index.Find("５．２　機会費用",1,0,journal,results);
            Need(results.Count==1&&results[0]==29*8+1,"indexed economics");
            index.Find("2.1",-1,0,journal,results);
            Need(results.Count==8&&results[7]==7*8+7,"code lookup");
            foreach(var subject in WordIndex.Subjects)
            {
                index.Find(subject,-1,0,journal,results);
                Need(results.Count>0,"subject "+subject);
            }
            for(int n=0;n<Canopy.Leaves;n++)
            {
                index.Find(data.Lesson(n).title,n%8,0,journal,results);
                Need(results.Contains(n),"indexed chapter "+n);
            }
            int correct=0,wrong=0;
            var seen=new HashSet<int>();
            for(int n=0;n<Canopy.Leaves;n++)
            {
                journal.Visit(n,true);journal.Study(n);journal.Study(n);
                Need(!journal.Cross(n)&&!journal.RingBell(n),"early bridge or bell "+n);
                for(int k=0;k<3;k++)
                {
                    int q=n*3+k;
                    var t=data.Question(q);
                    for(int offset=1;offset<4;offset++)
                    {
                        int pick=(t.key+offset)%4;
                        Need(!journal.Answer(data,q,pick,false)&&journal.Error(q)&&journal.Misstep(q)==pick,"miss "+t.id);
                        wrong++;
                    }
                    journal.Guide(q);
                    Need(journal.Answer(data,q,t.key,true)&&journal.GuidedOnce(q)&&journal.Trips(q)==3&&!journal.Error(q),"retry "+t.id);
                    Need(!journal.Answer(data,q,t.key,false),"repeat "+t.id);correct++;
                }
                Need(journal.Cross(n)&&journal.Cross(n),"bridge "+n);
                for(int i=0;i<3;i++)
                {
                    var test=journal.Trial(data,n);
                    seen.Clear();int here=0;
                    foreach(int q in test)
                    {
                        Need(seen.Add(q)&&(q/3==n||q/3==data.Bridge(n)),"unique "+n);
                        if(q/3==n)here++;
                    }
                    Need(here==3&&seen.Count==5,"mixture "+n);
                    Need(journal.FinishExam(data,n,3+i)==(i==1),"exam "+n);
                }
            }
            for(int n=0;n<Canopy.Leaves;n++)Need(journal.RingBell(n)&&!journal.RingBell(n),"unique bell "+n);
            Need(correct==1008&&wrong==3024&&journal.visits==336&&journal.read==336&&journal.crossings==336&&journal.correct==1008&&
                 journal.fallen==1008&&journal.mastered==336&&journal.pending==0&&journal.independent==0&&journal.Marks==6&&journal.Valid(),"totals");
            for(int f=0;f<42;f++)journal.badges[f]=1;
            Tale.Validate();
            for(int i=0;i<7;i++)
            {
                Need(Tale.All[i].Lights(journal)==6,"story coverage "+i);
                journal.ends[i]=1+(i%2);
            }
            Need(journal.Valid(),"festival");
            string saved=JsonUtility.ToJson(journal);
            var copy=JsonUtility.FromJson<BranchBook>(saved);
            Need(copy.Valid()&&copy.Bells==336&&copy.AwardCount()==42&&JsonUtility.ToJson(copy)==saved,"bookmark round trip");
            copy.ends[2]=3;
            Need(!copy.Valid(),"invalid ending");copy.ends[2]=1;
            copy.answers[0]=-1;
            Need(!copy.Valid(),"invalid marks");
            Debug.Log("WT loaded 336 / keys 1008 / rejected 3024 / repeats 1008 / cross-field tests 1008 / bookmarks roundtrip OK");
        }
    }
}
#endif
