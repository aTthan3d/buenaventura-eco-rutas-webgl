#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class ConfigureRun : MonoBehaviour
{
    [MenuItem("Herramientas/15. Configurar Sprint (Correr)")]
    public static void Configure()
    {
        // 1. Configurar Importador
        string path = "Assets/Correr.fbx";
        ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer != null)
        {
            importer.animationType = ModelImporterAnimationType.Human;
            if (importer.globalScale < 10f) importer.globalScale = 100f; 
            
            ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
            if (clips.Length > 0)
            {
                clips[0].loopTime = true; // Correr es un ciclo infinito
                clips[0].loopPose = true;
                importer.clipAnimations = clips;
            }
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
        }

        // 2. Configurar Animator Controller
        string controllerPath = "Assets/Animaciones/aTthanMixamoFinal.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        
        var root = controller.layers[0].stateMachine;

        // Buscar el estado de Caminar
        AnimatorState walkState = null;
        foreach(var s in root.states) { if (s.state.name == "Walk") walkState = s.state; }

        // Crear estado Correr
        AnimatorState runState = null;
        foreach(var s in root.states) { if (s.state.name == "Correr") runState = s.state; }
        if (runState == null) {
            runState = root.AddState("Correr");
        }
        runState.motion = GetClip(path);

        if (walkState != null) {
            // Transición Caminar -> Correr (Si Speed > 1.5)
            var walkToRun = walkState.AddTransition(runState);
            walkToRun.AddCondition(AnimatorConditionMode.Greater, 1.5f, "Speed");
            walkToRun.hasExitTime = false;
            walkToRun.duration = 0.15f;

            // Transición Correr -> Caminar (Si Speed < 1.5)
            var runToWalk = runState.AddTransition(walkState);
            runToWalk.AddCondition(AnimatorConditionMode.Less, 1.5f, "Speed");
            runToWalk.hasExitTime = false;
            runToWalk.duration = 0.15f;
            
            // Transición de Correr -> Idle (Si frena en seco, Speed < 0.1)
            AnimatorState idleState = null;
            foreach(var s in root.states) { if (s.state.name == "Idle") idleState = s.state; }
            if (idleState != null) {
                var runToIdle = runState.AddTransition(idleState);
                runToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
                runToIdle.hasExitTime = false;
                runToIdle.duration = 0.15f;
            }
        }

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        
        Debug.Log("¡Animación de Correr configurada en el Animator!");
    }

    private static AnimationClip GetClip(string p)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(p);
        foreach (Object asset in assets) {
            if (asset is AnimationClip && !asset.name.StartsWith("__preview__")) return asset as AnimationClip;
        }
        return null;
    }
}
#endif
