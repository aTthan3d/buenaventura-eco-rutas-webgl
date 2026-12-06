#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class UpdateNewAtthan : MonoBehaviour
{
    [MenuItem("Herramientas/Configurar Nuevo aTthanMaximo T")]
    public static void ConfigureNewModel()
    {
        string path = "Assets/aTthanMaximo T.fbx";
        ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer != null)
        {
            // Arreglar tamaño
            importer.globalScale = 100f; 
            // Forzar Humanoid
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
            Debug.Log("aTthanMaximo T configurado con tamaño y huesos correctos.");
        }
    }
}
#endif
