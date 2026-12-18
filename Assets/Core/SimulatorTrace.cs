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
            var chapter=$"desk={desk} leaf={standing} high={climbing} pick={chosen} lamps={stars} hint={aid} leafMode={replyType} wind={flying} leg={wind.part} gates={wind.stars} bells={logbook.Bells} rights={logbook.correct} pending={logbook.pending} crest={logbook.awakened} cross={logbook.crossings} pass={logbook.mastered} saved={stored!=null} mapYaw={mapYaw:F1}";
            chapter+=" playlist="+PrivateMusic+" playing="+ScorePlaying;
            if(page==Page.Inquiry)
                chapter+=$" inquiry={iqPage} code={iqProfile?.fieldCode} studied={iqConfirmed} measured={iqMeasured} experimentAI={iqAiLab} opened={iqOpened} teaching={iqSeal} completed={iqDuel?.Complete==true} retry={iqTransferRetry}";
            var state=key+" "+chapter;
            if(lastView==state && recordAfter>Time.unscaledTime)return;
            lastView=state;recordAfter=Time.unscaledTime+.5f;
            File.AppendAllText(traceFile,$"{Time.unscaledTime:F2} {key} {Screen.width}x{Screen.height} region={region} z={actor.position.z:F2} yaw={yaw:F1} zoom={stageZoom:F2} notes={mistake!=null} hints={response?.mode} solved={lessonsDone} stage={stage} gate={unlocked} roundtrip={returned} exam={mastered} score={scoreId} {chapter}\n");
        }
    }
}
#endif
