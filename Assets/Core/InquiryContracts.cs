using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldTree
{
    // This is a private, session-scoped practice area. It never owns a BranchBook.
    [Flags] internal enum InquiryFeatures { None=0, Eye=1, Search=2, Lab=4, Teach=8, All=15 }
    internal enum InquiryPage { Hub, Observe, Query, Results, Lab, Teach, Preview, Detail }
    internal static class InquiryCitation
    {
        // Verify the signed book at the point of display, independently of
        // the response producer. A selected quote and a generated focus have
        // different labels. Neither is a free-form answer to the problem.
        const string suffix="」に注目しよう。";
        public static bool Generated(string s)=>!string.IsNullOrEmpty(s)&&s.EndsWith(suffix,StringComparison.Ordinal);
        public static string Label(string s)=>Generated(s)?"AI応答　":"AI選択　";
        public static bool Matches(string paragraph,string s)
        {
            if(string.IsNullOrEmpty(s)||string.IsNullOrEmpty(paragraph)||s.Length>97||s[0]!='『')return false;
            int end=s.IndexOf('』');
            if(end<8||end>52)return false;
            string quote=s.Substring(1,end-1);
            if(quote.IndexOf('。')>=0||quote.IndexOf('『')>=0||
                ("。"+paragraph).IndexOf("。"+quote+"。",StringComparison.Ordinal)<0)return false;
            if(end==s.Length-1)return true;
            int start=end+3,n=s.Length-start-suffix.Length;
            if(!Generated(s)||n<2||n>12||s[end+1]!='の'||s[end+2]!='「')return false;
            string focus=s.Substring(start,n);
            foreach(char c in focus)
                if(!(c>='一'&&c<='龥'||c>='ぁ'&&c<='ん'||c>='ァ'&&c<='ヶ'||c=='々'||c=='ー'))return false;
            return quote.IndexOf(focus,StringComparison.Ordinal)>=0;
        }
    }
    [Serializable] internal sealed class InquiryRegistry
    {
        public int version;
        public string bookHash;
        public InquiryProfile[] profiles;
        public InquiryProfile At(int n,Canopy book)
        {
            if((uint)n>=Canopy.Leaves||profiles==null)return null;
            string code=book.fields[n/8].code;
            foreach(var row in profiles)if(row!=null&&row.fieldCode==code)return row;
            return null;
        }
        public static int Leaf(Canopy book,string address)
        {
            if(string.IsNullOrEmpty(address))return -1;
            for(int f=0;f<book.fields.Length;f++)
            {
                string stem=book.fields[f].code+"/";
                if(address.Length!=stem.Length+1||!address.StartsWith(stem,StringComparison.Ordinal))continue;
                int h=address[stem.Length]-'0';
                return (uint)h<8?Canopy.At(f,h):-1;
            }
            return -1;
        }
    }
    [Serializable] internal sealed class InquiryProfile
    {
        public int revision;
        public string profileId,fieldCode,anchorLeaf,linkRef,propId,objectJa,detailJa,promptJa,linkJa;
        public string[] evidenceIds,captions;
        public string labKind,assumptionJa,resultSchema,fallbackJa,bossJa,misconceptionJa;
        public string[] variants,rubric,transfer,wrong;
        public string experimentJa,questionJa,readoutJa,sourceJa,hintJa;
        public string askA,askB,challenge,again;
    }
    [Serializable] internal sealed class InquiryKey
    {
        public string profileId;
        public int[] accepted;
    }
    [Serializable] internal sealed class InquiryAnswers
    {
        public InquiryKey[] answers;
        public int[] At(string profileId)
        {
            foreach(var key in answers)if(key.profileId==profileId)return key.accepted;
            return null;
        }
    }
    [Serializable] internal sealed class InquiryRequest
    {
        public int v=1,requestRevision,profileRevision,width,height;
        public string sessionId,requestId,profileId,feature,step,frameId,runId,questionJa;
        public string leafRef,variantId,a,b,observationA,observationB,confirmed,comparison;
        public int[] leaves;
    }
    [Serializable] internal sealed class InquiryReply
    {
        public int v,requestRevision,profileRevision;
        public string sessionId,requestId,profileId,feature,step,frameId,runId,status,source;
        public string tool,callId,variantId,a,b,change,label,next,objectId,attribute,reasonJa;
        public float first,second;
        public string clipId;
        public float clipScore,clipNext;
        public int[] leaves;
        public float[] scores;
        public string[] evidenceIds,reasons;
        public string model,modelRevision;
        public int tokensIn,tokensOut,elapsedMs;
    }
    internal interface IInquiryBackend : IDisposable
    {
        InquiryFeatures Capabilities {get;}
        void Begin(InquiryRequest request,byte[] rgb);
        bool Poll(out InquiryReply answer);
        void Cancel();
    }
    internal sealed class InquirySession
    {
        public readonly string Id=Guid.NewGuid().ToString("N");
        public readonly HashSet<string> discoveries=new HashSet<string>();
        public readonly HashSet<string> completed=new HashSet<string>();
        public readonly HashSet<string> calls=new HashSet<string>();
        int revision;
        InquiryRequest pending;
        double expires;
        public bool Waiting=>pending!=null;
        public int Revision=>revision;
        public void ClearRequest(){revision++;pending=null;}
        public void Start(InquiryRequest q,InquiryProfile p,double deadline)
        {
            ClearRequest();
            q.sessionId=Id;q.requestId="q"+revision;q.requestRevision=revision;
            q.profileId=p.profileId;q.profileRevision=p.revision;
            pending=q;expires=deadline;
        }
        public bool Expired(double t)=>pending!=null&&t>=expires;
        public bool Consume(InquiryReply r,double t)
        {
            var q=pending;
            if(r==null||q==null||t>=expires||r.v!=1||r.sessionId!=Id||r.requestId!=q.requestId||
               r.requestRevision!=revision||r.profileId!=q.profileId||r.profileRevision!=q.profileRevision||
               r.feature!=q.feature||r.step!=q.step||(r.runId??"")!=(q.runId??"")||
               (r.frameId??"")!=(q.frameId??""))return false;
            pending=null;
            return true;
        }
    }
}
