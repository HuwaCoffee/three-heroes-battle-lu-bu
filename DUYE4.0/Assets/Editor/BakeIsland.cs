using System;
using UnityEditor;
using UnityEditor.Build;

// Stage the archive in Library. Never import generated geometry into Assets.
sealed class BakeIsland : BuildPlayerProcessor
{
    const string BakeMenu="Ash/预生成远征地图缓存";

    [MenuItem(BakeMenu,true)]
    static bool CanBake()=>!EditorApplication.isPlayingOrWillChangePlaymode;

    [MenuItem(BakeMenu)]
    static void BakeForPlayMode()=>Ash.BakeIslandForPlayer();

    public override int callbackOrder=>0;

    public override void PrepareForBuild(BuildPlayerContext context){
        var options=context.BuildPlayerOptions;
        if(options.target!=BuildTarget.StandaloneWindows64&&options.target!=BuildTarget.StandaloneWindows)return;
        if(options.scenes!=null&&options.scenes.Length>0&&Array.IndexOf(options.scenes,"Assets/Foundry.unity")<0)return;
        string path=Ash.BakeIslandForPlayer();
        context.AddAdditionalPathToStreamingAssets(path,System.IO.Path.GetFileName(path));
    }
}
