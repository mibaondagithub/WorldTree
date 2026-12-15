using System;
using System.Text;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace WorldTree
{
    // Local Foundation Models bridge. No network, persistence, tools or credentials.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class OnDevice
    {
        [Serializable]
        public sealed class Reply { public string hintJa, suggestedId; }

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal",EntryPoint="WTWisdomStart")]
        static extern int NativeStart(int id,[In]byte[] data,int length);
        [DllImport("__Internal",EntryPoint="WTWisdomPoll")]
        static extern int NativePoll(int id,[Out]byte[] data,int length);
        [DllImport("__Internal",EntryPoint="WTWisdomCancel")]
        static extern void NativeCancel();
        static bool Connect()=>true;
#elif UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
        [DllImport("/usr/lib/libSystem.B.dylib")]static extern IntPtr dlopen(string path,int mode);
        [DllImport("/usr/lib/libSystem.B.dylib")]static extern IntPtr dlsym(IntPtr handle,string name);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int StartFn(int id,[In]byte[] data,int length);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int PollFn(int id,[Out]byte[] data,int length);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void CancelFn();
        static StartFn NativeStart;
        static PollFn NativePoll;
        static CancelFn NativeCancel;
        static IntPtr handle;
        static bool Connect()
        {
            if(NativeStart!=null && NativePoll!=null && NativeCancel!=null)return true;
#if UNITY_EDITOR_OSX
            string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../Builds/Dev/libTreeWisdom.dylib"));
#else
            string path=Path.Combine(Application.dataPath,"PlugIns/libTreeWisdom.dylib");
#endif
            if(!File.Exists(path))return false;
            handle=dlopen(path,2);
            if(handle==IntPtr.Zero)return false;
            NativeStart=Marshal.GetDelegateForFunctionPointer<StartFn>(dlsym(handle,"WTWisdomStart"));
            NativePoll=Marshal.GetDelegateForFunctionPointer<PollFn>(dlsym(handle,"WTWisdomPoll"));
            NativeCancel=Marshal.GetDelegateForFunctionPointer<CancelFn>(dlsym(handle,"WTWisdomCancel"));
            return true;
        }
#else
        static int NativeStart(int id,byte[] data,int length)=>-1;
        static int NativePoll(int id,byte[] data,int length)=>-1;
        static void NativeCancel(){}
        static bool Connect()=>false;
#endif
        int active;
        readonly byte[] buffer=new byte[4096];
        public bool Start(int id,string payload)
        {
            Cancel();
            try
            {
                if(!Connect())return false;
                var data=Encoding.UTF8.GetBytes(payload);
                if(NativeStart(id,data,data.Length)!=1)return false;
                active=id;return true;
            }
            catch(Exception e){Debug.LogWarning("Local model bridge unavailable "+e.GetType().Name);return false;}
        }
        public int Poll(int id,out Reply reply)
        {
            reply=null;
            if(active!=id || id<1)return -1;
            try
            {
                int n=NativePoll(id,buffer,buffer.Length);
                if(n==0)return 0;
                active=0;
                if(n<0||n>=buffer.Length)return -1;
                reply=JsonUtility.FromJson<Reply>(Encoding.UTF8.GetString(buffer,0,n));
                return reply==null?-1:1;
            }
            catch(Exception){Cancel();return -1;}
            finally {Array.Clear(buffer,0,buffer.Length);}
        }
        public void Cancel()
        {
            if(active==0)return;
            active=0;
            try {NativeCancel();} catch(Exception){ }
        }
    }
}
