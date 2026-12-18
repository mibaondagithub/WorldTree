using System;

namespace WorldTree
{
    // Independent entropy. Playing music must never alter encounter or card RNG.
    internal sealed class ScoreBag
    {
        internal const int Count=6;
        readonly int[] order=new int[Count];
        readonly Random rng;
        int cursor=Count,last;
        internal ScoreBag(int seed){rng=new Random(seed);}
        internal int Draw()
        {
            if(cursor==Count)
            {
                for(int i=0;i<Count;i++)order[i]=i+1;
                for(int i=Count-1;i>0;i--)
                {
                    int at=rng.Next(i+1);
                    int x=order[i];order[i]=order[at];order[at]=x;
                }
                // Preserve the uniform distribution among permissible first songs.
                if(order[0]==last)
                {
                    int at=rng.Next(1,Count);
                    order[0]=order[at];order[at]=last;
                }
                cursor=0;
            }
            return last=order[cursor++];
        }
    }
}
