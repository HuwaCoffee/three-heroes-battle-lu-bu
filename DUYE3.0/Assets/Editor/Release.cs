using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class Release
{
    [MenuItem("Dusk/Build Windows")]
    public static void Build()
    {
        string main = "Assets/DUYE3.0.unity";
        if (!File.Exists(main)) {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var o = new GameObject("DUYE3.0 · 归灯",typeof(Camera),typeof(AudioListener),typeof(Dusk));
            o.tag = "MainCamera";
            var cam = o.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(.04f,.09f,.12f);
            cam.orthographic = true;
            cam.allowHDR = false;
            EditorSceneManager.SaveScene(scene,main);
        }
        EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(main,true)};
        PlayerSettings.companyName="Lantern Crossing";
        PlayerSettings.productName="DUYE3.0";
        PlayerSettings.bundleVersion="3.0";
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.runInBackground=false;
        PlayerSettings.SplashScreen.show=false;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        AssetDatabase.SaveAssets();
        var report=BuildPipeline.BuildPlayer(new[]{main},"Builds/Windows/DUYE3.0.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception("Build failed");
    }
}
