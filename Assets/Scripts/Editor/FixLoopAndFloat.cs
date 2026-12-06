#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class FixLoopAndFloat : MonoBehaviour
{
    [MenuItem("Herramientas/5. Arreglar Bucle y Flote")]
    public static void FixIssues()
    {
        // 1. Arreglar Bucle (Loop Time) de la animación de caminar
        string animPath = "Assets/aTthanMaximo@Swagger Walk 4unity.fbx";
        ModelImporter importer = AssetImporter.GetAtPath(animPath) as ModelImporter;
        if (importer != null)
        {
            ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
            if (clips.Length > 0)
            {
                clips[0].loopTime = true;
                // También es buena idea habilitar Loop Pose si está disponible
                clips[0].loopPose = true; 
                
                importer.clipAnimations = clips;
                EditorUtility.SetDirty(importer);
                importer.SaveAndReimport();
                Debug.Log("Bucle de animación (Loop Time) activado.");
            }
        }

        // 2. Arreglar el levísimo flote del personaje en escena
        GameObject player = GameObject.Find("aTthan_Principal");
        if (player != null)
        {
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null)
            {
                // El Skin Width (Grosor de piel invisible) por defecto es 0.08 (8 cm). 
                // Esto hace que el personaje flote 8 centímetros. Lo bajamos a 1 cm.
                cc.skinWidth = 0.01f;
                
                // Levantamos el centro de la cápsula un poquitito para que los pies bajen en compensación
                cc.center = new Vector3(0, 0.92f, 0);
            }
            Debug.Log("Físicas ajustadas para eliminar el flote.");
        }
        else
        {
            Debug.LogError("No encontré a aTthan_Principal en la escena. Asegúrate de crearlo primero con el paso 4.");
        }

        Debug.Log("¡Reparaciones completadas!");
    }
}
#endif
