#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class AddJumpAndIdle : MonoBehaviour
{
    [MenuItem("Herramientas/9. Configurar Salto y Espera")]
    public static void Configure()
    {
        // 1. Configurar Importadores
        string[] paths = { "Assets/Espera.fbx", "Assets/Salto.fbx" };
        foreach(string path in paths)
        {
            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer != null)
            {
                importer.animationType = ModelImporterAnimationType.Human;
                if (importer.globalScale < 10f) importer.globalScale = 100f; // Fix de escala estándar de Mixamo
                
                ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
                if (clips.Length > 0)
                {
                    if (path.Contains("Espera")) {
                        clips[0].loopTime = true; // La espera debe ser infinita
                        clips[0].loopPose = true;
                    } else {
                        clips[0].loopTime = false; // El salto es una sola vez
                    }
                    importer.clipAnimations = clips;
                }
                EditorUtility.SetDirty(importer);
                importer.SaveAndReimport();
            }
        }

        // 2. Configurar Animator Controller
        string controllerPath = "Assets/Animaciones/aTthanMixamoFinal.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        
        // Evitar duplicar parámetros
        bool hasJump = false; bool hasIdleTime = false;
        foreach(var p in controller.parameters) {
            if (p.name == "Jump") hasJump = true;
            if (p.name == "IdleTime") hasIdleTime = true;
        }
        if (!hasJump) controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
        if (!hasIdleTime) controller.AddParameter("IdleTime", AnimatorControllerParameterType.Float);

        var root = controller.layers[0].stateMachine;
        
        // Buscar estados existentes
        AnimatorState idleState = null; AnimatorState walkState = null;
        foreach(var s in root.states) {
            if (s.state.name == "Idle") idleState = s.state;
            if (s.state.name == "Walk") walkState = s.state;
        }

        // Crear nuevos estados
        AnimatorState waitState = root.AddState("EsperaAnimada");
        waitState.motion = GetClip("Assets/Espera.fbx");
        
        AnimatorState jumpState = root.AddState("Salto");
        jumpState.motion = GetClip("Assets/Salto.fbx");

        // Transiciones de Espera
        var idleToWait = idleState.AddTransition(waitState);
        idleToWait.AddCondition(AnimatorConditionMode.Greater, 3.0f, "IdleTime"); // A los 3 segundos se activa
        idleToWait.duration = 0.25f;

        var waitToWalk = waitState.AddTransition(walkState);
        waitToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        waitToWalk.duration = 0.1f;

        var waitToIdle = waitState.AddTransition(idleState);
        waitToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "IdleTime"); // Si se mueve un poco y para
        waitToIdle.duration = 0.1f;

        // Transición de Salto
        var anyToJump = root.AddAnyStateTransition(jumpState);
        anyToJump.AddCondition(AnimatorConditionMode.If, 0, "Jump");
        anyToJump.duration = 0.1f;
        
        var jumpToIdle = jumpState.AddTransition(idleState);
        jumpToIdle.hasExitTime = true;
        jumpToIdle.exitTime = 0.8f; // Regresa al caer
        jumpToIdle.duration = 0.2f;

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        
        Debug.Log("¡Salto y Espera configurados en el Animator!");
    }

    private static AnimationClip GetClip(string path)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
        foreach (Object asset in assets) {
            if (asset is AnimationClip && !asset.name.StartsWith("__preview__")) return asset as AnimationClip;
        }
        return null;
    }
}
#endif
