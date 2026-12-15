using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldTree
{
    // The letters and order are a stable on-disk address space. A code is never a float.
    [Serializable] internal sealed class Canopy
    {
        [Serializable] internal sealed class Problem
        {
            public string prompt, hint, answer, id;
            public string[] choices;
            public int key;
        }
        [Serializable] internal sealed class Leaf
        {
            public string title, idea, example, link;
            public int destination;
            public Problem[] quiz;
        }
        [Serializable] internal sealed class Reference
        {
            public string credit, why, url;
        }
        [Serializable] internal sealed class Trail
        {
            public string code, name, place, mystery;
            public int group;
            public Reference reading;
            public Leaf[] lessons;
        }
        public int edition;
        public string[] heights;
        public Trail[] fields;
        public const int Count=42, Heights=8, Span=3, Leaves=Count*Heights, Questions=Leaves*Span;
        public static readonly int[] Bounds={0,7,18,23,28,37,42};
        public static int Wrap(int f)=>(f%Count+Count)%Count;
        public static int At(int f,int h)=>f*Heights+h;
        public Leaf Lesson(int n)=>fields[n/Heights].lessons[n%Heights];
        public Problem Question(int q)=>Lesson(q/Span).quiz[q%Span];
        public int Bridge(int n)=>At(Lesson(n).destination,n%Heights);
        public static Canopy Open()
        {
            var text=Resources.Load<TextAsset>("Canopy");
            if(!text)throw new InvalidOperationException("Missing Canopy");
            var data=JsonUtility.FromJson<Canopy>(text.text);
            data.Check();
            return data;
        }
        void Check()
        {
            if(edition!=2||fields.Length!=Count||heights.Length!=Heights)
                throw new InvalidOperationException("Book edition");
            var ids=new HashSet<string>();
            for(int f=0;f<Count;f++)
            {
                var a=fields[f];
                int group=a.group;
                var r=Fields.Index[group][f-Bounds[group]];
                if(a.code!=r.Code||a.name!=r.Name||a.lessons.Length!=Heights||!a.reading.url.StartsWith("https://"))
                    throw new InvalidOperationException("Trail "+f);
                var keys=new int[4];
                for(int h=0;h<Heights;h++)
                {
                    var l=a.lessons[h];
                    if(l.destination==f||(uint)l.destination>=Count||l.quiz.Length!=Span)
                        throw new InvalidOperationException("Crossing "+f);
                    for(int k=0;k<Span;k++)
                    {
                        var q=l.quiz[k];
                        if(q.choices.Length!=4||(uint)q.key>=4||!ids.Add(q.id)||q.id!=a.code+"/"+h+"/"+k)
                            throw new InvalidOperationException("Question "+q.id);
                        keys[q.key]++;
                    }
                }
                foreach(int n in keys)if(n!=6)throw new InvalidOperationException("Unbalanced "+f);
            }
        }
    }
}
