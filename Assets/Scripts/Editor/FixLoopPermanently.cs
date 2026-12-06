#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class FixLoopPermanently : MonoBehaviour
{
    [MenuItem("Herramientas/8. Sellar Bucle y Velocidad")]
    public static void FixIssues()
    {
        // 1. Sellar Loop en el FBX
        string animPath = "Assets/aTthanMaximo@Swagger Walk 4unity.fbx";
        ModelImporter importer = AssetImporter.GetAtPath(animPath) as ModelImporter;
        if (importer != null)
        {
            ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
            if (clips.Length > 0)
            {
                clips[0].loopTime = true;
                clips[0].loopPose = true; 
                importer.clipAnimations = clips;
                EditorUtility.SetDirty(importer);
                importer.SaveAndReimport();
            }
        }

        // 2. Asegurar que las transiciones no tengan Exit Time en el Animator
        string controllerPath = "Assets/Animaciones/aTthanMixamoFinal.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if (controller != null)
        {
            foreach (var state in controller.layers[0].stateMachine.states)
            {
                foreach (var trans in state.state.transitions)
                {
                    trans.hasExitTime = false; // Forzar a false
                }
            }
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
        }

        Debug.Log("¡Bucle infinito y transiciones selladas!");
    }
}
#endif
