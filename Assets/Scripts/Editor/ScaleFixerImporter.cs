#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class ScaleFixerImporter : MonoBehaviour
{
    [MenuItem("Herramientas/Arreglar Tamaño Microscópico")]
    public static void FixScale()
    {
        string[] paths = new string[] {
            "Assets/Animaciones/aTthan Walking.fbx",
            "Assets/Animaciones/aTthan Button Pushing.fbx",
            "Assets/Animaciones/AtTHAN Push Stop.fbx",
            "Assets/Animaciones/aTthan Running.fbx",
            "Assets/Animaciones/AtTHAN Swagger Walk.fbx"
        };

        foreach (string path in paths)
        {
            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer != null)
            {
                // Si estaba en 0.01 (típico de Mixamo) lo pasamos a 1, o si está en 1 lo pasamos a 100
                importer.globalScale = 100f; 
                EditorUtility.SetDirty(importer);
                importer.SaveAndReimport();
            }
        }
        
        Debug.Log("¡Escala de todos los archivos de animación corregida desde la raíz!");
    }
}
#endif
