using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;
using System;

public static class MistbellBuild
{
    // Keep the existing Foundry scene, trial build and import settings intact.
    [MenuItem("Ash/Build Mistbell")]
    public static void Windows(){
        var args=Environment.GetCommandLineArgs();
        int idx=Array.IndexOf(args,"-mistbellOutput");
        string dir=idx>=0&&idx+1<args.Length?args[idx+1]:"Builds/Mistbell";
        Directory.CreateDirectory(dir);
        var report=BuildPipeline.BuildPlayer(new[]{"Assets/Foundry.unity"},Path.Combine(dir,"DUYE4.0.exe"),BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Mistbell build failed");
        if(File.Exists("steam_appid.txt"))File.Copy("steam_appid.txt",Path.Combine(dir,"steam_appid.txt"),true);
    }
}
