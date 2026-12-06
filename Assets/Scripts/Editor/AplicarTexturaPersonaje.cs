using UnityEngine;
using UnityEditor;

public class AplicarTexturaPersonaje
{
    [MenuItem("Buenaventura/6. APLICAR TEXTURAS REALES A ATTHAN")]
    public static void AplicarTexturas()
    {
        // 1. Cargar la textura diffuse principal
        Texture2D texDiffuse = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/aTthan_Textures/texture_diffuse.png");
        if (texDiffuse == null)
        {
            texDiffuse = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/aTthan_Textures/shaded.png");
        }

        if (texDiffuse == null)
        {
            Debug.LogError("No se encontro texture_diffuse.png ni shaded.png en Assets/aTthan_Textures/");
            return;
        }

        Texture2D texNormal = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/aTthan_Textures/texture_normal.png");
        Texture2D texMetallic = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/aTthan_Textures/texture_metallic.png");

        // 2. Crear Material URP Lit para aTthan
        string matPath = "Assets/aTthan_Textures/Mat_aTthan_URP.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, matPath);
        }

        mat.mainTexture = texDiffuse;
        mat.color = Color.white;

        if (texNormal != null)
        {
            // Asegurar que la textura este configurada como Normal Map en import settings
            string normalPath = AssetDatabase.GetAssetPath(texNormal);
            TextureImporter importer = AssetImporter.GetAtPath(normalPath) as TextureImporter;
            if (importer != null && importer.textureType != TextureImporterType.NormalMap)
            {
                importer.textureType = TextureImporterType.NormalMap;
                importer.SaveAndReimport();
            }
            if (mat.HasProperty("_BumpMap")) mat.SetTexture("_BumpMap", texNormal);
        }

        if (texMetallic != null && mat.HasProperty("_MetallicGlossMap"))
        {
            mat.SetTexture("_MetallicGlossMap", texMetallic);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.4f);
        }
        else
        {
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.2f);
        }

        EditorUtility.SetDirty(mat);

        // 3. Buscar al personaje en la escena y aplicar el material a todos sus SkinnedMeshRenderers y MeshRenderers
        GameObject player = GameObject.Find("aTthanMaximo T");
        if (player == null) player = GameObject.Find("Player");
        if (player == null)
        {
            CharacterController cc = Object.FindFirstObjectByType<CharacterController>();
            if (cc != null) player = cc.gameObject;
        }

        if (player == null)
        {
            Debug.LogError("No se encontro al jugador en la escena.");
            return;
        }

        int count = 0;
        // Aplicar a SkinnedMeshRenderers
        SkinnedMeshRenderer[] skinnedRends = player.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        foreach (var sr in skinnedRends)
        {
            Material[] mats = new Material[sr.sharedMaterials.Length];
            for (int i = 0; i < mats.Length; i++) mats[i] = mat;
            sr.sharedMaterials = mats;
            EditorUtility.SetDirty(sr);
            count++;
        }

        // Aplicar a MeshRenderers si tiene accesorios (como sombrero o mochila)
        MeshRenderer[] meshRends = player.GetComponentsInChildren<MeshRenderer>(true);
        foreach (var mr in meshRends)
        {
            Material[] mats = new Material[mr.sharedMaterials.Length];
            for (int i = 0; i < mats.Length; i++) mats[i] = mat;
            mr.sharedMaterials = mats;
            EditorUtility.SetDirty(mr);
            count++;
        }

        AssetDatabase.SaveAssets();
        Debug.Log(">> [¡EXITO!] Texturas aplicadas exitosamente a " + count + " mallas de " + player.name);
    }
}
