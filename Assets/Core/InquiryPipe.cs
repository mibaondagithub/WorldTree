using System;
using System.Text;
using System.Runtime.InteropServices;
using UnityEngine;

namespace WorldTree
{
    internal sealed class InquiryPipe : IInquiryBackend
    {
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
        [DllImport("/usr/lib/libSystem.B.dylib")] static extern IntPtr dlopen(string path,int mode);
        [DllImport("/usr/lib/libSystem.B.dylib")] static extern IntPtr dlsym(IntPtr handle,string name);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Available();
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int StartFn(int id,[In] byte[] p,int n);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int PollFn(int id,[Out] byte[] p,int n);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void CancelFn();
        StartFn WTInquiryStart;
        PollFn WTInquiryPoll;
        CancelFn WTInquiryCancel;
        static IntPtr lib;
        static T Bind<T>(string name) where T:Delegate=>Marshal.GetDelegateForFunctionPointer<T>(dlsym(lib,"WTInquiry"+name));
#endif
        public InquiryFeatures Capabilities {get; private set;}
        byte[] buffer;
        int ticket;
        bool warm;
        internal int BufferedBytes=>buffer?.Length??0;
        public InquiryPipe()
        {
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
            try{
                if(lib==IntPtr.Zero)lib=dlopen(System.IO.Path.Combine(Application.dataPath,"PlugIns/libTreeWisdom.dylib"),2);
                if(lib==IntPtr.Zero)return;
                WTInquiryStart=Bind<StartFn>("Start");
                WTInquiryPoll=Bind<PollFn>("Poll");
                WTInquiryCancel=Bind<CancelFn>("Cancel");
                Capabilities=(InquiryFeatures)Bind<Available>("Available")() & InquiryFeatures.All;
            }
            catch(Exception){Capabilities=InquiryFeatures.None;}
#endif
        }
        public void Begin(InquiryRequest request,byte[] rgb)
        {
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
            if(ticket!=0||Capabilities==0||request.requestRevision<=0||request.width<0||request.height<0||
               request.width>512||request.height>512||(rgb?.Length??0)!=request.width*request.height*3)
                throw new InvalidOperationException();
            byte[] json=Encoding.UTF8.GetBytes(JsonUtility.ToJson(request));
            if(json.Length>=65536)throw new ArgumentException();
            var data=new byte[4+json.Length+(rgb?.Length??0)];
            data[0]=(byte)(json.Length&255);data[1]=(byte)(json.Length>>8);
            Buffer.BlockCopy(json,0,data,4,json.Length);
            if(rgb!=null)Buffer.BlockCopy(rgb,0,data,4+json.Length,rgb.Length);
            try{
                if(WTInquiryStart(request.requestRevision,data,data.Length)!=1)throw new InvalidOperationException();
                warm=true;ticket=request.requestRevision;
            }finally{
                Array.Clear(data,0,data.Length);
                Array.Clear(json,0,json.Length);
            }
#else
            throw new PlatformNotSupportedException();
#endif
        }
        public bool Poll(out InquiryReply answer)
        {
            answer=null;
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
            if(ticket==0)return false;
            if(buffer==null)buffer=new byte[65536];
            int n=WTInquiryPoll(ticket,buffer,buffer.Length);
            if(n==0)return false;
            ticket=0;
            if(n>0&&n<buffer.Length)
            {
                try{answer=JsonUtility.FromJson<InquiryReply>(Encoding.UTF8.GetString(buffer,0,n));}
                finally{Array.Clear(buffer,0,n);}
            }
            return true;
#else
            return false;
#endif
        }
        public void Cancel()
        {
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
            if(warm)WTInquiryCancel();
#endif
            ticket=0;warm=false;buffer=null;
        }
        public void Dispose()=>Cancel();
    }
}
