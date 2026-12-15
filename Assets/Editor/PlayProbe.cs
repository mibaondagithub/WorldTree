using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.IO;

[InitializeOnLoad]
public static class PlayProbe
{
    const string Key="WTProofPlay";
    static PlayProbe()
    {
        EditorApplication.playModeStateChanged += mode => {
            if(mode == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(Key,false))
            {
                SessionState.SetBool(Key,false);
                string folder=Environment.GetEnvironmentVariable("WT_PROOF");
                int exit=File.Exists(Path.Combine(folder,"pass.txt"))?0:1;
                EditorApplication.delayCall+=()=> EditorApplication.Exit(exit);
            }
        };
    }
    public static void Run()
    {
        var folder=Environment.GetEnvironmentVariable("WT_PROOF");
        if(string.IsNullOrEmpty(folder)||Directory.Exists(folder)) throw new IOException("Supply a new proof path");
        Directory.CreateDirectory(folder);
        EditorSceneManager.OpenScene("Assets/Scenes/FirstWalk.unity", OpenSceneMode.Single);
        SessionState.SetBool(Key,true);
        EditorApplication.delayCall+=()=> {
            var view = EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
            view.Show();
            view.Focus();
            ShaderUtil.allowAsyncCompilation=false;
            view.maximized=true;
            EditorApplication.isPlaying=true;
        };
    }
}
