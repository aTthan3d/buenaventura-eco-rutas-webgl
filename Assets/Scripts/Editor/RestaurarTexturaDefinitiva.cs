using UnityEngine;
using UnityEditor;

public class RestaurarTexturaDefinitiva
{
    [MenuItem("Buenaventura/7. REPARAR Y APLICAR TEXTURA PERFECTA A ATTHAN")]
    public static void Aplicar()
    {
        // 1. Forzar re-importacion del FBX con sus UVs originales transferidas
        AssetDatabase.ImportAsset("Assets/aTthanMaximo T.fbx", ImportAssetOptions.ForceUpdate);

        // 2. Cargar la textura oficial original
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/aTthan_Textures/texture_diffuse.png");
        Texture2D texNorm = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/aTthan_Textures/texture_normal.png");
        Texture2D texMet = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/aTthan_Textures/texture_metallic.png");

        string matPath = "Assets/aTthan_Textures/Mat_aTthan_URP.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat != null)
        {
            mat.mainTexture = tex;
            if (texNorm != null && mat.HasProperty("_BumpMap")) mat.SetTexture("_BumpMap", texNorm);
            if (texMet != null && mat.HasProperty("_MetallicGlossMap")) mat.SetTexture("_MetallicGlossMap", texMet);
            EditorUtility.SetDirty(mat);
        }

        // 3. Reasignar a aTthanMaximo en la escena
        GameObject player = GameObject.Find("aTthanMaximo T");
        if (player == null) player = GameObject.Find("Player");
        if (player == null)
        {
            CharacterController cc = Object.FindFirstObjectByType<CharacterController>();
            if (cc != null) player = cc.gameObject;
        }

        if (player != null && mat != null)
        {
            SkinnedMeshRenderer[] srs = player.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (var sr in srs)
            {
                Material[] arr = new Material[sr.sharedMaterials.Length];
                for (int i = 0; i < arr.Length; i++) arr[i] = mat;
                sr.sharedMaterials = arr;
                EditorUtility.SetDirty(sr);
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log(">> [¡PERFECCIONADO!] Coordenadas UV transferidas y textura diffuse oficial aplicada.");
    }
}
