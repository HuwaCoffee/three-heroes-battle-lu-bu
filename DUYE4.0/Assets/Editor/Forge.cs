using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
public static class Forge {
 [MenuItem("Ash/Build")]
 public static void Build(){
   foreach(string path in Directory.GetFiles("Assets/Resources","*.png")){
    var t=(TextureImporter)AssetImporter.GetAtPath(path.Replace('\\','/'));
    t.textureCompression=TextureImporterCompression.Uncompressed;
    t.maxTextureSize=4096;t.mipmapEnabled=true;t.wrapMode=TextureWrapMode.Clamp;t.npotScale=TextureImporterNPOTScale.None;t.SaveAndReimport();
   }
   string main="Assets/Foundry.unity";
   var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   var o=new GameObject("Foundry",typeof(Camera),typeof(AudioListener),typeof(Ash));
   o.tag="MainCamera";var c=o.GetComponent<Camera>(); c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=Color.black;c.orthographic=true;c.allowHDR=false;
   EditorSceneManager.SaveScene(scene,main);
   EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(main,true)};
   PlayerSettings.companyName="Lantern Crossing";
   PlayerSettings.productName="DUYE4.0";
   PlayerSettings.bundleVersion="4.0.0";
   PlayerSettings.defaultScreenWidth=1440;PlayerSettings.defaultScreenHeight=810;
   PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
   PlayerSettings.runInBackground=false;PlayerSettings.SplashScreen.show=false;
   PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
   AssetDatabase.SaveAssets();
   var r=BuildPipeline.BuildPlayer(new[]{main},"Builds/Windows-Ready/DUYE4.0.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
   if(r.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed");
   // For this private development build only. Use the game's assigned App ID for release.
   File.WriteAllText("Builds/Windows-Ready/steam_appid.txt","480");
 }
}

