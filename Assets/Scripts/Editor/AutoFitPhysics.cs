#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class AutoFitPhysics : MonoBehaviour
{
    [MenuItem("Herramientas/6. Auto-Ajustar Gravedad al Suelo")]
    public static void AutoFit()
    {
        // 1. Arreglar las Animaciones (Bake into Pose) para que la animación no lo levante
        string animPath = "Assets/aTthanMaximo@Swagger Walk 4unity.fbx";
        ModelImporter importer = AssetImporter.GetAtPath(animPath) as ModelImporter;
        if (importer != null)
        {
            ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
            if (clips.Length > 0)
            {
                clips[0].lockRootHeightY = true; // Bake Into Pose (Y)
                clips[0].keepOriginalPositionY = true; // Based Upon: Original
                clips[0].lockRootPositionXZ = true; // Bake Into Pose (XZ)
                
                importer.clipAnimations = clips;
                EditorUtility.SetDirty(importer);
                importer.SaveAndReimport();
            }
        }

        // 2. Arreglar el Character Controller leyendo el tamaño REAL de la malla
        GameObject player = GameObject.Find("aTthan_Principal");
        if (player != null)
        {
            CharacterController cc = player.GetComponent<CharacterController>();
            SkinnedMeshRenderer smr = player.GetComponentInChildren<SkinnedMeshRenderer>();
            
            if (cc != null && smr != null)
            {
                // Medir exactamente cuánto mide el muñeco de los pies a la cabeza
                float height = smr.bounds.size.y;
                
                // El centro local es la mitad de esa altura (si el origen está en los pies)
                // Si el origen está corrido, esta matemática lo compensa
                float localCenterY = (smr.bounds.center.y - player.transform.position.y);
                
                cc.height = height;
                cc.center = new Vector3(0, localCenterY, 0);
                cc.radius = smr.bounds.extents.x * 0.8f; // Un poco más delgado que los brazos
                cc.skinWidth = 0.01f; // Piel súper delgada
                
                // Moverlo un poco arriba para que caiga limpiamente
                player.transform.position = new Vector3(player.transform.position.x, player.transform.position.y + 1f, player.transform.position.z);
                
                Debug.Log($"Físicas ajustadas. Altura real: {height}, Centro real: {localCenterY}");
            }
        }

        Debug.Log("¡Gravedad y animaciones forzadas al piso!");
    }
}
#endif
