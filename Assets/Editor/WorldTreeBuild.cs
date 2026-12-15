using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
public static class WorldTreeBuild
{
    [MenuItem("WorldTree/Export iPad smoke test")]
    public static void ExportIPad()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS, BuildTarget.iOS))
            throw new System.InvalidOperationException("Install iOS Build Support.");
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS)
            throw new System.InvalidOperationException("Switch to iOS before exporting.");
        const string scene = "Assets/DeviceCheck.unity";
        if (!File.Exists(scene))
        {
            // Batch imports start with an unsaved untitled scene on Unity 6000.7.
            // Never replace an interactive editor scene.
            var mode = Application.isBatchMode ? NewSceneMode.Single : NewSceneMode.Additive;
            if (!Application.isBatchMode && string.IsNullOrEmpty(SceneManager.GetActiveScene().path))
                throw new System.InvalidOperationException("Save the active scene before the smoke test.");
            var check = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects,mode);
            try {
                var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                SceneManager.MoveGameObjectToScene(sphere,check);
                if (!EditorSceneManager.SaveScene(check,scene)) throw new IOException(scene);
            } finally { if (mode == NewSceneMode.Additive) EditorSceneManager.CloseScene(check,true); }
        }
        PlayerSettings.productName = WorldTree.Beta.Title;
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS,"org.worldtree.knowledge.dev");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[]{scene}, locationPathName = "Builds/iPad-Smoke",
            target = BuildTarget.iOS, options = BuildOptions.Development
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception(report.summary.result.ToString());
    }
}
