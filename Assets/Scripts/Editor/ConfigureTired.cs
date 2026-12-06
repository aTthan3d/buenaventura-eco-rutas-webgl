#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class ConfigureTired : MonoBehaviour
{
    [MenuItem("Herramientas/16. Configurar Cansancio y Stamina")]
    public static void Configure()
    {
        // 1. Configurar Importador
        string path = "Assets/Cansado.fbx";
        ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer != null)
        {
            importer.animationType = ModelImporterAnimationType.Human;
            if (importer.globalScale < 10f) importer.globalScale = 100f; 
            
            ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
            if (clips.Length > 0)
            {
                clips[0].loopTime = false; // Solo se cansa una vez y luego se recupera
                importer.clipAnimations = clips;
            }
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
        }

        // 2. Configurar Animator Controller
        string controllerPath = "Assets/Animaciones/aTthanMixamoFinal.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        
        bool hasTired = false;
        foreach(var p in controller.parameters) { if (p.name == "Tired") hasTired = true; }
        if (!hasTired) controller.AddParameter("Tired", AnimatorControllerParameterType.Trigger);

        var root = controller.layers[0].stateMachine;

        // Crear estado Cansado
        AnimatorState tiredState = root.AddState("Cansado");
        tiredState.motion = GetClip(path);

        // Transición de Any State a Cansado
        var anyToTired = root.AddAnyStateTransition(tiredState);
        anyToTired.AddCondition(AnimatorConditionMode.If, 0, "Tired");
        anyToTired.duration = 0.2f;

        // Regreso de Cansado a Idle
        AnimatorState idleState = null;
        foreach(var s in root.states) { if (s.state.name == "Idle") idleState = s.state; }
        if (idleState != null) {
            var tiredToIdle = tiredState.AddTransition(idleState);
            tiredToIdle.hasExitTime = true;
            tiredToIdle.exitTime = 0.85f;
            tiredToIdle.duration = 0.25f;
        }

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        
        Debug.Log("¡Animación de Cansancio y barra de Stamina lista!");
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
