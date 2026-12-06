using UnityEngine;
using UnityEditor;

public class AnalizarVerticesLancha : Editor
{
    [MenuItem("Buenaventura/Analizar Vertices")]
    public static void Analizar()
    {
        GameObject lancha = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (lancha == null) return;
        Transform vis = lancha.transform.Find("Lancha_Visual_Modelo");
        if (vis == null) return;

        MeshFilter mf = vis.GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null) return;

        Vector3[] verts = mf.sharedMesh.vertices;
        Vector3 min = verts[0], max = verts[0];
        foreach (var v in verts)
        {
            min = Vector3.Min(min, v);
            max = Vector3.Max(max, v);
        }

        Vector3 size = max - min;
        Vector3 center = (max + min) * 0.5f;
        Debug.Log($">> [VERTICES REALES] Min: {min}, Max: {max}, Center: {center}, Size: {size}");
    }
}
