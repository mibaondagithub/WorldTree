#if WT_SIMULATOR && UNITY_IOS && !UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WorldTree
{
    // iOS simulator proof only, activated explicitly by the external UI test.
    // Observes the same controls as the device without sending input or modifying the session.
    public sealed partial class Journey
    {
        string traceFile, lastView;
        float recordAfter;
        partial void StartProof()
        {
            if(Environment.GetEnvironmentVariable("WT_UI_TRACE")!="1")return;
            traceFile=Path.Combine(Application.persistentDataPath,"ui-"+Guid.NewGuid().ToString("N")+".txt");
        }
        void LateUpdate()
        {
            if(string.IsNullOrEmpty(traceFile))return;
            bool touch=Touchscreen.current!=null&&Touchscreen.current.primaryTouch.press.isPressed;
            string key=page+"/"+near+"/"+progressVersion+"/"+touch;
            if(lastView==key && recordAfter>Time.unscaledTime)return;
            lastView=key;recordAfter=Time.unscaledTime+.5f;
            File.AppendAllText(traceFile,$"{Time.unscaledTime:F2} {key} {Screen.width}x{Screen.height} region={region} z={actor.position.z:F2} yaw={yaw:F1} zoom={stageZoom:F2} notes={mistake!=null} hints={response?.mode} solved={lessonsDone} stage={stage} gate={unlocked} roundtrip={returned} exam={mastered} score={scoreId}\n");
        }
    }
}
#endif
