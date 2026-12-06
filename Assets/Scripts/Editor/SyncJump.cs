#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class SyncJump : MonoBehaviour
{
    [MenuItem("Herramientas/10. Sincronizar Salto Instántaneo")]
    public static void Configure()
    {
        string controllerPath = "Assets/Animaciones/aTthanMixamoFinal.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        
        if (controller != null)
        {
            var root = controller.layers[0].stateMachine;
            foreach(var trans in root.anyStateTransitions)
            {
                // Si es la transición al salto, hacerla súper rápida
                if (trans.destinationState.name == "Salto") {
                    trans.duration = 0.02f; 
                    trans.hasExitTime = false;
                }
            }
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            Debug.Log("¡Transición de salto hecha casi instantánea!");
        }
    }
}
#endif
