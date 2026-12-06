using UnityEngine;
using UnityEditor;

public class InspeccionarVerticesDetalle : Editor
{
    [MenuItem("Buenaventura/Inspeccionar Detalle Vertices")]
    public static void Inspeccionar()
    {
        GameObject lancha = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (lancha == null) return;
        Transform vis = lancha.transform.Find("Lancha_Visual_Modelo");
        if (vis == null) return;

        MeshFilter mf = vis.GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null) return;

        Vector3[] verts = mf.sharedMesh.vertices;
        // Tomemos muestras en los extremos de los ejes X, Y, Z
        // 1. Extremo +X vs -X
        // 2. Extremo +Y vs -Y
        // 3. Extremo +Z vs -Z
        Vector3 maxVx = Vector3.zero, minVx = Vector3.zero;
        Vector3 maxVy = Vector3.zero, minVy = Vector3.zero;
        Vector3 maxVz = Vector3.zero, minVz = Vector3.zero;

        float maxValX = float.MinValue, minValX = float.MaxValue;
        float maxValY = float.MinValue, minValY = float.MaxValue;
        float maxValZ = float.MinValue, minValZ = float.MaxValue;

        foreach (var v in verts)
        {
            if (v.x > maxValX) { maxValX = v.x; maxVx = v; }
            if (v.x < minValX) { minValX = v.x; minVx = v; }
            if (v.y > maxValY) { maxValY = v.y; maxVy = v; }
            if (v.y < minValY) { minValY = v.y; minVy = v; }
            if (v.z > maxValZ) { maxValZ = v.z; maxVz = v; }
            if (v.z < minValZ) { minValZ = v.z; minVz = v; }
        }

        Debug.Log($">> [EJE X] Min={minValX:F2} en {minVx}, Max={maxValX:F2} en {maxVx}");
        Debug.Log($">> [EJE Y] Min={minValY:F2} en {minVy}, Max={maxValY:F2} en {maxVy}");
        Debug.Log($">> [EJE Z] Min={minValZ:F2} en {minVz}, Max={maxValZ:F2} en {maxVz}");
    }
}
