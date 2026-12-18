// Standalone transport test only. Compile alongside the unmodified InquiryPipe.cs.
// Test callbacks exercise copying, timeouts and errors without loading Unity,
// the native extension, an inference process or a learner's profile.
#if WT_STANDALONE_PIPE_TEST
using System;
using System.Reflection;

namespace UnityEngine
{
    internal static class Application
    {
        // The constructor catches this and leaves the native extension unloaded.
        internal static string dataPath => throw new PlatformNotSupportedException();
    }
    internal static class JsonUtility
    {
        internal static bool Reject;
        internal static string ToJson(object value) => "{\"case\":\"synthetic\"}";
        internal static T FromJson<T>(string text) where T:new()
        {
            if (Reject) throw new FormatException("Synthetic parse failure");
            if (text.Length == 0) throw new InvalidOperationException();
            return new T();
        }
    }
}

namespace WorldTree
{
    internal enum InquiryFeatures { None = 0, All = 15 }
    internal interface IInquiryBackend { }
    internal class InquiryRequest { public int requestRevision, width, height; }
    internal class InquiryReply { }

    internal static class PipeBytes
    {
        static byte[] sent, received;
        static int count, cancellations;
        static bool badStart;
        static int Receive(int id, byte[] target, int capacity)
        {
            Check(id>0 && target.Length==capacity && capacity==65536);
            if (received!=null) Check(ReferenceEquals(target, received));
            received=target;
            Check(IsEmpty(target));
            for(int i=0;i<count;i++) target[i]=(byte)'r';
            return count;
        }
        static int Send(int id, byte[] source, int n)
        {
            Check(id>0 && n==source.Length && !IsEmpty(source));
            sent=source;
            return badStart ? -1 : 1;
        }
        static void Cancel() { cancellations++; }
        static void Check(bool passed)
        {
            if(!passed) throw new Exception("InquiryPipe buffer lifetime");
        }
        static bool IsEmpty(byte[] bytes)
        {
            if(bytes==null) return false;
            foreach(byte b in bytes) if(b!=0) return false;
            return true;
        }
        static void Bind(InquiryPipe pipe,string suffix,string method)
        {
            var field=typeof(InquiryPipe).GetField("WTInquiry"+suffix,BindingFlags.Instance|BindingFlags.NonPublic);
            var target=typeof(PipeBytes).GetMethod(method,BindingFlags.Static|BindingFlags.NonPublic);
            field.SetValue(pipe,Delegate.CreateDelegate(field.FieldType,target));
        }
        static void Main()
        {
            var pipe=new InquiryPipe();
            Check(pipe.Capabilities==InquiryFeatures.None);
            typeof(InquiryPipe).GetProperty("Capabilities").SetValue(pipe,InquiryFeatures.All);
            Bind(pipe,"Start","Send");
            Bind(pipe,"Poll","Receive");
            Bind(pipe,"Cancel","Cancel");
            int id=0;
            var rgb=new byte[384*384*3];
            for(int i=0;i<rgb.Length;i++) rgb[i]=27;
            foreach(int length in new[]{65535,17,1024,1,-1,512,19})
            {
                pipe.Begin(new InquiryRequest{requestRevision=++id,width=384,height=384},rgb);
                Check(IsEmpty(sent) && rgb[0]==27);
                count=0;
                Check(!pipe.Poll(out var _) && pipe.BufferedBytes==65536 && IsEmpty(received));
                count=length;
                UnityEngine.JsonUtility.Reject=length==512;
                bool failed=false;
                try {
                    Check(pipe.Poll(out var reply) && (reply!=null)==(length>0));
                } catch(FormatException) { failed=true; }
                Check(failed==UnityEngine.JsonUtility.Reject);
                Check(IsEmpty(received) && pipe.BufferedBytes==65536 && !pipe.Poll(out _));
            }
            badStart=true;
            bool rejected=false;
            try { pipe.Begin(new InquiryRequest{requestRevision=++id},null); }
            catch(InvalidOperationException) { rejected=true; }
            Check(rejected && IsEmpty(sent));
            badStart=false;
            pipe.Begin(new InquiryRequest{requestRevision=++id},null);
            count=0;
            Check(!pipe.Poll(out _) && pipe.BufferedBytes==65536);
            pipe.Cancel();
            Check(!pipe.Poll(out _) && pipe.BufferedBytes==0 && cancellations==1 && IsEmpty(received));
            pipe.Dispose();
            Check(pipe.BufferedBytes==0 && cancellations==1);
            Console.WriteLine("PASS. Seven polls including native and parser errors. Copied requests and used reply ranges cleared. Warm capacity 65536. Cancelled capacity 0.");
        }
    }
}
#endif
