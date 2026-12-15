using System;
using UnityEngine;

namespace WorldTree
{
    // Aggregate marks only. No learner names, free-form input, timestamps, or event logs.
    [Serializable] internal sealed class BranchBook
    {
        const int Solved=1, Guided=2, Unaided=4, LastWrong=8, Missed=16;
        const int Visited=1, Studied=2, Crossed=4, Passed=8, ByFoot=16, Chimed=32;
        public int edition=2, bookmark;
        public int[] answers=new int[Canopy.Questions], leaves=new int[Canopy.Leaves];
        public int[] exams=new int[Canopy.Leaves];
        public int[] ends=new int[7];
        public int[] badges=new int[Canopy.Count];
        public int[] bonds=new int[6];
        public int visits, read, correct, mastered, crossings, pending, independent, fallen, awakened;
        public int Flags(int n)=>leaves[n];
        public bool HasBell(int n)=>(leaves[n]&Chimed)!=0;
        public int Bells
        {
            get
            {
                int count=0;
                foreach(int entry in leaves)if((entry&Chimed)!=0)count++;
                return count;
            }
        }
        public bool RingBell(int n)
        {
            if(!Mastered(n)||HasBell(n))return false;
            leaves[n]|=Chimed;return true;
        }
        public bool Seen(int n)=>(leaves[n]&Visited)!=0;
        public bool Read(int n)=>(leaves[n]&Studied)!=0;
        public bool Walked(int n)=>(leaves[n]&ByFoot)!=0;
        public bool Bridged(int n)=>(leaves[n]&Crossed)!=0;
        public bool Mastered(int n)=>(leaves[n]&Passed)!=0;
        public bool Earned(int q)=>(answers[q]&Solved)!=0;
        public bool Independent(int q)=>(answers[q]&Unaided)!=0;
        public bool GuidedOnce(int q)=>(answers[q]&Guided)!=0;
        public bool Error(int q)=>(answers[q]&LastWrong)!=0;
        public bool Miss(int q)=>(answers[q]&Missed)!=0;
        // The most recent mistake survives a successful review for the notebook.
        public int Misstep(int q)=>(answers[q]>>5)&3;
        public int Trips(int q)=>answers[q]>>7;
        public int Score(int n)
        {
            int sum=0;
            for(int k=0;k<Canopy.Span;k++)if(Earned(n*Canopy.Span+k))sum++;
            return sum;
        }
        public bool NeedsReview(int n)
        {
            for(int k=0;k<Canopy.Span;k++)if(Error(n*Canopy.Span+k))return true;
            return false;
        }
        public int Total(int f,int count=1)
        {
            int sum=0;
            for(int i=f*8;i<(f+count)*8;i++)sum+=Score(i);
            return sum;
        }
        public int Stamps(int f,int count=1)
        {
            int sum=0;
            for(int i=f*8;i<(f+count)*8;i++)if(Mastered(i))sum++;
            return sum;
        }
        public void Visit(int n,bool walk)
        {
            bookmark=n;
            if(!Seen(n))visits++;
            leaves[n]|=Visited|(walk?ByFoot:0);
        }
        public void Study(int n)
        {
            if(!Read(n))read++;
            leaves[n]|=Studied;
        }
        public bool Cross(int n)
        {
            if(Score(n)==0)return false;
            if(!Bridged(n))crossings++;
            leaves[n]|=Crossed;
            return true;
        }
        public void Guide(int q)=>answers[q]|=Guided;
        public bool Answer(Canopy data,int q,int choice,bool hint)
        {
            if((uint)choice>3)throw new ArgumentOutOfRangeException(nameof(choice));
            bool hit=choice==data.Question(q).key;
            bool first=hit&&!Earned(q);
            if(hint)Guide(q);
            if(hit)
            {
                if(Error(q))pending--;
                answers[q]=(answers[q]&~LastWrong)|Solved;
                if(first)
                {
                    correct++;
                    if(!GuidedOnce(q)&&!Miss(q))
                    {
                        answers[q]|=Unaided;
                        independent++;
                    }
                    int n=q/3;
                    bonds[data.fields[n/8].group]+=2+n%8;
                }
            }
            else
            {
                if(!Error(q))pending++;
                if(!Miss(q))fallen++;
                answers[q]=(answers[q]&31)|LastWrong|Missed|(choice<<5)|(Math.Min(255,Trips(q)+1)<<7);
            }
            return first;
        }
        public int[] Trial(Canopy data,int n)
        {
            // Three questions here and two from a linked, same-height discipline.
            // No retry or answer reveal before the five-question gate closes.
            int next=data.Bridge(n),i=exams[n]%3;
            return new[]{n*3+i,next*3+(i+1)%3,n*3+(i+2)%3,next*3+i,n*3+(i+1)%3};
        }
        public bool FinishExam(Canopy data,int n,int hits)
        {
            if((uint)hits>5)throw new ArgumentOutOfRangeException(nameof(hits));
            exams[n]=Math.Min(999999,exams[n]+1);
            if(hits<4||Mastered(n))return false;
            leaves[n]|=Passed;
            mastered++;
            bonds[data.fields[n/8].group]+=8;
            return true;
        }
        public int Shape
        {
            get
            {
                int count=0;
                for(int i=0;i<6;i++)if((awakened&(1<<i))!=0)count++;
                return count>=6?4:count>=4?3:count>=2?2:count;
            }
        }
        public int Marks
        {
            get
            {
                int sum=0;
                for(int i=0;i<6;i++)if(bonds[i]>0)sum++;
                return sum;
            }
        }
        public int Lead(int omit=-1)
        {
            int best=-1;
            for(int i=0;i<6;i++)if(i!=omit&&bonds[i]>0&&(best<0||bonds[i]>bonds[best]))best=i;
            return best;
        }
        public int AwardCount()
        {
            int c=0;
            foreach(int x in badges)if(x!=0)c++;
            return c;
        }
        public bool Valid()
        {
            if(edition!=2||(uint)bookmark>=Canopy.Leaves||leaves?.Length!=Canopy.Leaves||exams?.Length!=Canopy.Leaves||
               answers?.Length!=Canopy.Questions||badges?.Length!=Canopy.Count||ends?.Length!=7||bonds?.Length!=6||(uint)awakened>63)return false;
            int v=0,r=0,c=0,m=0,x=0,p=0,a=0,f=0;
            for(int n=0;n<leaves.Length;n++)
            {
                if((uint)leaves[n]>=64||(uint)exams[n]>999999||HasBell(n)&&!Mastered(n))return false;
                if(Seen(n))v++;
                if(Read(n))r++;
                if(Mastered(n))m++;
                if(Bridged(n))x++;
            }
            for(int i=0;i<answers.Length;i++)
            {
                if((uint)answers[i]>=32768)return false;
                if(Earned(i))c++;
                if(Error(i))p++;
                if(Miss(i))f++;
                if(Independent(i))a++;
            }
            for(int i=0;i<6;i++)if((uint)bonds[i]>20000)return false;
            for(int i=0;i<ends.Length;i++)
                if((uint)ends[i]>2||(ends[i]>0&&Tale.All[i].Lights(this)!=6))return false;
            foreach(int badge in badges)if((uint)badge>1)return false;
            return visits==v&&read==r&&correct==c&&mastered==m&&crossings==x&&pending==p&&independent==a&&fallen==f;
        }
    }
}
