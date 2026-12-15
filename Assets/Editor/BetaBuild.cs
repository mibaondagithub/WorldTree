using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using WorldTree;

public static class BetaBuild
{
    const string Scene = "Assets/Scenes/FirstWalk.unity";
    const string Settings = "Assets/Settings/";
    const string Id = "org.worldtree.knowledge.beta";
    public static void Prepare()
    {
        if (!Application.isBatchMode) throw new Exception("Prepare in batch mode only.");
        Directory.CreateDirectory(Settings);
        Directory.CreateDirectory("Assets/Scenes");
        AssetDatabase.Refresh();
        var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Settings + "GouacheRenderer.asset");
        if (!renderer)
        {
            renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            renderer.renderingMode = RenderingMode.Forward;
            AssetDatabase.CreateAsset(renderer, Settings + "GouacheRenderer.asset");
        }
        var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Settings + "Gouache.asset");
        if (!urp)
        {
            urp = UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(urp, Settings + "Gouache.asset");
        }
        urp.supportsHDR = false;
        urp.msaaSampleCount = 4;
        urp.renderScale = 1f;
        urp.supportsCameraDepthTexture = false;
        urp.supportsCameraOpaqueTexture = false;
        urp.shadowDistance = 45;
        urp.useSRPBatcher = true;
        EditorUtility.SetDirty(urp);
        GraphicsSettings.defaultRenderPipeline = urp;
        for (int i=0; i<QualitySettings.names.Length; i++)
        {
            QualitySettings.SetQualityLevel(i, false);
            QualitySettings.renderPipeline = urp;
            QualitySettings.vSyncCount = 0;
        }
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Brand/Bell.png");
        if(!icon)throw new Exception("Missing Bell icon");
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{icon},IconKind.Application);
        PlayerSettings.companyName = "WorldTree";
        PlayerSettings.productName = Beta.Title;
        PlayerSettings.bundleVersion = Beta.Version;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, Id);
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, Id);
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPadOnly;
        PlayerSettings.iOS.targetOSVersionString = "16.0";
        PlayerSettings.iOS.buildNumber = "1";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1366;
        PlayerSettings.defaultScreenHeight = 850;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = true;
        PlayerSettings.usePlayerLog = true;
        PlayerSettings.SplashScreen.show = false;
        if (!File.Exists(Scene))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("旅のはじまり", typeof(Journey));
            var camera = new GameObject("風景", typeof(Camera), typeof(AudioListener),typeof(UniversalAdditionalCameraData));
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0, 2.4f, -10);
            camera.transform.rotation = Quaternion.Euler(10,0,0);
            if (!EditorSceneManager.SaveScene(scene, Scene)) throw new IOException(Scene);
        }
        EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(Scene, true)};
        AssetDatabase.SaveAssets();
        Debug.Log("WT prepared " + Scene + " / " + urp.name + " / " + PlayerSettings.productName);
    }

    public static void Mac() => Build(BuildTarget.StandaloneOSX);
    public static void Pad() => Apple(iOSSdkVersion.DeviceSDK);
    public static void Simulator() => Apple(iOSSdkVersion.SimulatorSDK);
    static void Apple(iOSSdkVersion sdk)
    {
        var saved=PlayerSettings.iOS.sdkVersion;
        try
        {
            PlayerSettings.iOS.sdkVersion=sdk;
            Debug.Log("WT iPad SDK "+PlayerSettings.iOS.sdkVersion);
            Build(BuildTarget.iOS);
        }
        finally
        {
            PlayerSettings.iOS.sdkVersion=saved;
            AssetDatabase.SaveAssets();
        }
    }

    static void Build(BuildTarget target)
    {
        bool pad = target == BuildTarget.iOS;
        if (EditorUserBuildSettings.activeBuildTarget != target ||
            !BuildPipeline.IsBuildTargetSupported(pad ? BuildTargetGroup.iOS : BuildTargetGroup.Standalone, target))
            throw new Exception("Missing or inactive platform " + target);
        if (!File.Exists(Scene) || !AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene) ||
            !(GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset) ||
            PlayerSettings.productName != Beta.Title || !Resources.Load<Font>("Fonts/ZenMaruGothic-Medium"))
            throw new Exception("Missing scene, pipeline, title or font. Check configuration.");
#if !ENABLE_INPUT_SYSTEM
        throw new Exception("Input System inactive");
#endif
        var active = EditorSceneManager.OpenScene(Scene,OpenSceneMode.Single);
        if (active.GetRootGameObjects().Count(x=>x.TryGetComponent<Journey>(out _))!=1)
            throw new Exception("One Journey root required");
        string output = Environment.GetEnvironmentVariable("WT_OUTPUT");
        if (string.IsNullOrWhiteSpace(output) || Directory.Exists(output) || !Path.IsPathRooted(output))
            throw new Exception("Choose a fresh absolute WT_OUTPUT path");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new [] { Scene }, locationPathName = output, target = target,
            extraScriptingDefines = pad && PlayerSettings.iOS.sdkVersion==iOSSdkVersion.SimulatorSDK ? new[]{"WT_SIMULATOR"} : new string[0],
            options = BuildOptions.StrictMode
        });
        if (report.summary.result != BuildResult.Succeeded || report.summary.totalErrors > 0)
            throw new Exception("Build failed "+report.summary.result+" "+report.summary.totalErrors);
        if (!File.Exists(Path.Combine(output,pad?"Unity-iPhone.xcodeproj/project.pbxproj":"Contents/Info.plist")))
            throw new Exception("Output absent");
#if UNITY_IOS
        if (pad) AppleTutor.Link(output);
#endif
        Debug.Log("WT built " + target + " " + report.summary.totalSize + " bytes, " + report.summary.totalTime);
    }
}
