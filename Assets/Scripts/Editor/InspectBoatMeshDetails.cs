using UnityEngine;
using UnityEditor;

public class InspectBoatMeshDetails : Editor
{
    [MenuItem("Buenaventura/Inspeccionar Malla Lancha")]
    public static void Inspeccionar()
    {
        GameObject lancha = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (lancha == null) return;

        MeshFilter mf = lancha.GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null) return;

        Mesh mesh = mf.sharedMesh;
        Vector3[] vertices = mesh.vertices;
        float minX = float.MaxValue, maxX = float.MinValue;
        float minY = float.MaxValue, maxY = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;

        foreach (var v in vertices)
        {
            if (v.x < minX) minX = v.x;
            if (v.x > maxX) maxX = v.x;
            if (v.y < minY) minY = v.y;
            if (v.y > maxY) maxY = v.y;
            if (v.z < minZ) minZ = v.z;
            if (v.z > maxZ) maxZ = v.z;
        }

        Debug.Log(string.Format("LIMITES MALLA LOCAL: X=[{0:F2}, {1:F2}], Y=[{2:F2}, {3:F2}], Z=[{4:F2}, {5:F2}]",
            minX, maxX, minY, maxY, minZ, maxZ));
    }
}
