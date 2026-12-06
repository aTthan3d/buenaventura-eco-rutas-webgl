#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class AddMarimbaHit : MonoBehaviour
{
    [MenuItem("Herramientas/11. Configurar Golpe de Marimba")]
    public static void Configure()
    {
        // 1. Configurar Importador
        string path = "Assets/GolpeMarimba.fbx";
        ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer != null)
        {
            importer.animationType = ModelImporterAnimationType.Human;
            if (importer.globalScale < 10f) importer.globalScale = 100f; 
            
            ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
            if (clips.Length > 0)
            {
                clips[0].loopTime = false; // Solo golpea una vez por pulsación
                importer.clipAnimations = clips;
            }
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
        }

        // 2. Configurar Animator Controller
        string controllerPath = "Assets/Animaciones/aTthanMixamoFinal.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        
        bool hasParam = false;
        foreach(var p in controller.parameters) {
            if (p.name == "PlayMarimba") hasParam = true;
        }
        if (!hasParam) controller.AddParameter("PlayMarimba", AnimatorControllerParameterType.Trigger);

        var root = controller.layers[0].stateMachine;

        // Crear estado
        AnimatorState hitState = root.AddState("GolpeMarimba");
        hitState.motion = GetClip(path);

        // Transición de Any State a Golpe (Casi instantánea)
        var anyToHit = root.AddAnyStateTransition(hitState);
        anyToHit.AddCondition(AnimatorConditionMode.If, 0, "PlayMarimba");
        anyToHit.duration = 0.1f;
        
        // Retorno a Idle
        AnimatorState idleState = null;
        foreach(var s in root.states) { if (s.state.name == "Idle") idleState = s.state; }
        
        if (idleState != null) {
            var hitToIdle = hitState.AddTransition(idleState);
            hitToIdle.hasExitTime = true;
            hitToIdle.exitTime = 0.85f; // Casi al terminar la animación
            hitToIdle.duration = 0.15f;
        }

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        
        Debug.Log("¡Golpe de Marimba configurado!");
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
