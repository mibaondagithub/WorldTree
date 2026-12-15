using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System;
using System.IO;

[InitializeOnLoad]
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class PlayProbe
{
    const string Key="WTProofPlay";
    const string Began="WTProofIsPlaying";
    static double ready;
    static PlayProbe()
    {
        EditorApplication.update+=OpenGame;
        EditorApplication.playModeStateChanged += mode => {
            if(!SessionState.GetBool(Key,false))return;
            if(mode==PlayModeStateChange.EnteredPlayMode)
                SessionState.SetBool(Began,true);
            if(mode == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(Began,false))
            {
                SessionState.SetBool(Key,false);
                SessionState.SetBool(Began,false);
                string folder=Environment.GetEnvironmentVariable("WT_PROOF");
                int exit=File.Exists(Path.Combine(folder,"pass.txt"))?0:1;
                EditorApplication.delayCall+=()=> EditorApplication.Exit(exit);
            }
        };
    }
    static void OpenGame()
    {
        if(!SessionState.GetBool(Key,false)||SessionState.GetBool(Began,false)||
            EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||
            EditorApplication.timeSinceStartup<ready)return;
        ready=EditorApplication.timeSinceStartup+5;
        var view = EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
        view.Show();
        view.Focus();
        ShaderUtil.allowAsyncCompilation=false;
        if(!view.maximized)view.maximized=true;
        Debug.Log("WT editor enter play");
        EditorApplication.EnterPlaymode();
    }
    public static void Run()
    {
        var folder=Environment.GetEnvironmentVariable("WT_PROOF");
        if(string.IsNullOrEmpty(folder)||Directory.Exists(folder)) throw new IOException("Supply a new proof path");
        Directory.CreateDirectory(folder);
        EditorSceneManager.OpenScene("Assets/Scenes/FirstWalk.unity", OpenSceneMode.Single);
        SessionState.SetBool(Key,true);
        ready=EditorApplication.timeSinceStartup+.75;
        Debug.Log("WT editor loaded");
    }
}
