using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MakeGame
{
    [MenuItem("Last Bet/Build Windows")]
    public static void Build()
    {
        const string path="Assets/Casino.unity";
        if(!System.IO.File.Exists(path)){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var camera=new GameObject("First Person",typeof(Camera),typeof(AudioListener));
            camera.tag="MainCamera";
            new GameObject("Last Bet",typeof(LastBet));
            EditorSceneManager.SaveScene(scene,path);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
        PlayerSettings.companyName="industraze";
        PlayerSettings.productName="Last Bet";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=800;
        PlayerSettings.resizableWindow=true;
        foreach(var shader in new[]{"Standard","Unlit/Color"}){
            string file="Assets/Resources/"+shader.Replace("/","")+".mat";
            if(!System.IO.File.Exists(file))AssetDatabase.CreateAsset(new Material(Shader.Find(shader)),file);
        }
        AssetDatabase.SaveAssets();
        var report=BuildPipeline.BuildPlayer(new[]{path},"Build/LastBet.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Windows build failed");
    }
}
