using UnityEditor;
using UnityEngine;

public static class BuildWebGLHelper
{
    [MenuItem("Build/Build WebGL Now")]
    public static void DoBuild()
    {
        string[] scenes = new string[] { "Assets/Scenes/EcoRutasCAN.unity" };
        string outputPath = "WebGL_EcoRutas";
        
        BuildPlayerOptions options = new BuildPlayerOptions();
        options.scenes = scenes;
        options.locationPathName = outputPath;
        options.target = BuildTarget.WebGL;
        options.options = BuildOptions.None;
        
        Debug.Log("[BuildWebGLHelper] Iniciando compilacion WebGL v2.0...");
        var report = BuildPipeline.BuildPlayer(options);
        Debug.Log("[BuildWebGLHelper] Resultado v2.0: " + report.summary.result + " en " + report.summary.totalTime.TotalSeconds + "s");
    }
}
