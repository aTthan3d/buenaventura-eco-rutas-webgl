using UnityEngine;
using UnityEditor;

public class FindLanchaMesh : Editor
{
    [MenuItem("Buenaventura/Buscar Malla Lancha")]
    public static void Buscar()
    {
        Debug.Log("=== BUSCANDO MALLAS DE LANCHA EN PROYECTO ===");
        string[] guids = AssetDatabase.FindAssets("t:Mesh lancha");
        foreach (var g in guids)
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            Debug.Log("Mesh path: " + p);
            var assets = AssetDatabase.LoadAllAssetsAtPath(p);
            foreach (var a in assets)
            {
                if (a is Mesh m)
                {
                    Debug.Log(string.Format("  -> Mesh en {0}: '{1}' (vcount: {2})", p, m.name, m.vertexCount));
                }
            }
        }

        // Tambien buscar todos los FBX
        string[] fbxGuids = AssetDatabase.FindAssets("t:Model");
        foreach (var g in fbxGuids)
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            var assets = AssetDatabase.LoadAllAssetsAtPath(p);
            foreach (var a in assets)
            {
                if (a is Mesh m && m.name.ToLower().Contains("lancha"))
                {
                    Debug.Log(string.Format("  [Model] {0} -> Mesh: '{1}' (vcount: {2})", p, m.name, m.vertexCount));
                }
            }
        }
    }
}
