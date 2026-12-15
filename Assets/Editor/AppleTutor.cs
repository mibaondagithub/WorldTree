#if UNITY_IOS
using UnityEditor.iOS.Xcode;
using System.IO;

static class AppleTutor
{
    public static void Link(string folder)
    {
        string path=PBXProject.GetPBXProjectPath(folder);
        var project=new PBXProject();
        project.ReadFromFile(path);
        string main=project.GetUnityMainTargetGuid(), library=project.GetUnityFrameworkTargetGuid();
        const string src="Libraries/Wisdom.swift";
        File.Copy("Tools/Native/Wisdom.swift",Path.Combine(folder,src),false);
        var swift=project.AddFile(src,src,PBXSourceTree.Source);
        project.AddFileToBuild(library,swift);
        project.SetBuildProperty(library,"SWIFT_VERSION","5.0");
        project.SetBuildProperty(main,"ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES","YES");
        project.AddFrameworkToProject(library,"FoundationModels.framework",true);
        project.WriteToFile(path);
    }
}
#endif
