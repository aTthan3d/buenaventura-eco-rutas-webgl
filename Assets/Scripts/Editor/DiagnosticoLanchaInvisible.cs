using UnityEngine;
using UnityEditor;

public class DiagnosticoLanchaInvisible : Editor
{
    [MenuItem("Buenaventura/Diagnosticar Lancha Invisible")]
    public static void Diagnosticar()
    {
        Debug.Log("=== DIAGNOSTICO DE LANCHA INVISIBLE ===");
        var todos = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (var go in todos)
        {
            if (go.name.Contains("Lancha") && (go.scene.name != null))
            {
                MeshFilter mf = go.GetComponent<MeshFilter>();
                MeshRenderer mr = go.GetComponent<MeshRenderer>();
                Debug.Log(string.Format("OBJ: '{0}' (path: {1})\n  Mesh: {2}\n  Renderer enabled: {3}\n  Mats count: {4}",
                    go.name,
                    GetPath(go.transform),
                    (mf != null && mf.sharedMesh != null ? mf.sharedMesh.name : "NULL"),
                    (mr != null ? mr.enabled.ToString() : "NO RENDERER"),
                    (mr != null && mr.sharedMaterials != null ? mr.sharedMaterials.Length : 0)));
                if (mr != null && mr.sharedMaterials != null)
                {
                    for (int i = 0; i < mr.sharedMaterials.Length; i++)
                    {
                        var m = mr.sharedMaterials[i];
                        Debug.Log(string.Format("    Mat[{0}]: {1} (shader: {2})", i, (m != null ? m.name : "NULL"), (m != null && m.shader != null ? m.shader.name : "NULL")));
                    }
                }
            }
        }
    }

    private static string GetPath(Transform t)
    {
        if (t.parent == null) return "/" + t.name;
        return GetPath(t.parent) + "/" + t.name;
    }
}
