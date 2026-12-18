using System;
using System.Collections.Generic;
using System.Text;

namespace WorldTree
{
    // Text-only search for a full Japanese question. No dependency on the current
    // chapter, exhibit, suggestions, answer keys, progress or model availability.
    [Serializable] internal sealed class InquiryWords
    {
        public string bookHash;
        public string[] headwords,readings;

        public bool Valid(string expected)
        {
            if(string.IsNullOrEmpty(expected)||bookHash!=expected||headwords?.Length!=Canopy.Leaves||
               readings?.Length!=Canopy.Leaves)return false;
            for(int n=0;n<Canopy.Leaves;n++)
                if(headwords[n]==null||readings[n]==null)return false;
            return true;
        }
        public string Heading(int n)=>headwords?[n]??"";

        // Match kana variants and full-width forms. Preserve word boundaries so
        // that adjacent headwords cannot accidentally synthesize a search term.
        static string Fold(string input)
        {
            string s=input??"";
            try {s=s.Normalize(NormalizationForm.FormKC);}
            catch(ArgumentException){}
            var b=new StringBuilder(s.Length);
            foreach(char c in s)
            {
                if(char.IsLetterOrDigit(c)||c=='ー'||c=='々')
                    b.Append(c>='ァ'&&c<='ヶ'?(char)(c-96):char.ToLowerInvariant(c));
                else if(b.Length>0&&b[b.Length-1]!=' ')b.Append(' ');
            }
            return b.ToString().TrimEnd();
        }
        static bool Kanji(char c)=>c>='一'&&c<='龠';
        static bool Contains(string corpus,string term)=>corpus.IndexOf(term,StringComparison.Ordinal)>=0;

        // The cache contains textbook text only. A new search builds fresh scores.
        string[] titles,topics,body,heads;
        Canopy cached;
        void Index(Canopy book)
        {
            if(cached==book)return;
            titles=new string[Canopy.Leaves];
            topics=new string[Canopy.Leaves];
            body=new string[Canopy.Leaves];
            heads=new string[Canopy.Leaves];
            for(int n=0;n<Canopy.Leaves;n++)
            {
                var t=book.Lesson(n);
                titles[n]=Fold(t.title);
                heads[n]=Fold(Heading(n));
                topics[n]=titles[n]+" "+heads[n];
                body[n]=topics[n]+" "+Fold(t.idea+" "+t.example+" "+readings?[n]);
            }
            cached=book;
        }
        public int[] Search(Canopy book,string input)
        {
            string q=Fold(input);
            if(q.Length==0)return Array.Empty<int>();
            Index(book);
            int count=Canopy.Leaves;
            double[] score=new double[count];
            // Count each matching n-gram once. Common particles carry very little
            // weight. Terms appearing in fewer lessons discriminate better.
            var seen=new HashSet<string>(StringComparer.Ordinal);
            int[] found=new int[count];
            for(int i=0;i<q.Length;i++)
            {
                bool kanji=false;
                for(int size=1;size<=3&&i+size<=q.Length;size++)
                {
                    char c=q[i+size-1];
                    if(c==' ')break;
                    kanji|=Kanji(c);
                    if(size==1&&!kanji)continue;
                    string gram=q.Substring(i,size);
                    if(!seen.Add(gram))continue;
                    int freq=0;
                    for(int n=0;n<count;n++)if(Contains(body[n],gram))found[freq++]=n;
                    if(freq==0||freq>count*2/5)continue;
                    double idf=Math.Pow(Math.Log((count+1.0)/(freq+1)),1.6);
                    for(int j=0;j<freq;j++)
                    {
                        int n=found[j];
                        bool topic=Contains(topics[n],gram);
                        score[n]+=idf*(topic?2.3:1)*(size==1?1.08:1)*(kanji?1:topic?.40:.16);
                    }
                }
            }
            double best=0;
            for(int n=0;n<count;n++)
            {
                if(titles[n]==q)score[n]+=10000;
                else if(Contains(topics[n],q))score[n]+=250;
                else if(Contains(body[n],q))score[n]+=100;
                else if(q.Length<4)score[n]=0;
                if(heads[n].Length!=0)
                    foreach(var word in heads[n].Split(' '))
                        if(word.Length>=2&&Contains(q,word))score[n]+=14;
                best=Math.Max(best,score[n]);
            }
            // Returning nothing is intentional for short fragments with no exact
            // match, or when the only overlap consists of incidental particles.
            double cutoff=Math.Max(56,best*.60);
            var hits=new List<int>();
            for(int n=0;n<count;n++)if(score[n]>=cutoff)hits.Add(n);
            hits.Sort((a,b)=>score[a]==score[b]?a.CompareTo(b):score[b].CompareTo(score[a]));
            return hits.GetRange(0,Math.Min(hits.Count,3)).ToArray();
        }
    }
}
