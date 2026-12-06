using UnityEngine;
using UnityEditor;

public class ProbarTexturaShaded
{
    [MenuItem("Buenaventura/Probar Textura Alternativa Shaded")]
    public static void ProbarShaded()
    {
        Texture2D texShaded = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/aTthan_Textures/shaded.png");
        Material mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/aTthan_Textures/Mat_aTthan_URP.mat");
        if (mat != null && texShaded != null)
        {
            mat.mainTexture = texShaded;
            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssets();
            Debug.Log(">> Cambiado a shaded.png");
        }
    }
}
