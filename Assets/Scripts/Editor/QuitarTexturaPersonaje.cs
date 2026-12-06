using UnityEngine;
using UnityEditor;

public class QuitarTexturaPersonaje
{
    [MenuItem("Buenaventura/QUITAR TEXTURA (DEJAR NEUTRO)")]
    public static void Quitar()
    {
        GameObject player = GameObject.Find("aTthan_Principal");
        if (player == null) return;

        Material neutralMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        neutralMat.name = "Mat_aTthan_Neutro";
        neutralMat.color = new Color(0.85f, 0.85f, 0.85f); // Gris suave neutro

        string path = "Assets/aTthan_Textures/Mat_aTthan_Neutro.mat";
        AssetDatabase.CreateAsset(neutralMat, path);

        SkinnedMeshRenderer[] smrs = player.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        foreach (var smr in smrs)
        {
            Material[] mats = new Material[smr.sharedMaterials.Length];
            for (int i = 0; i < mats.Length; i++) mats[i] = neutralMat;
            smr.sharedMaterials = mats;
            EditorUtility.SetDirty(smr);
        }

        EditorUtility.SetDirty(player);
        AssetDatabase.SaveAssets();
        Debug.Log(">> [Buenaventura] Textura retirada. Personaje con material neutro limpio.");
    }
}
