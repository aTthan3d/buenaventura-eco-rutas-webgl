using UnityEngine;
using UnityEditor;

public class VerificarEjesBallena : Editor
{
    [MenuItem("Buenaventura/Verificar Ejes Ballena")]
    public static void Verificar()
    {
        GameObject ballena = GameObject.Find("Ballena_Yubarta_Colosal");
        if (ballena == null) ballena = GameObject.Find("Ballena_Yubarta_Salto");

        if (ballena != null)
        {
            MeshFilter mf = ballena.GetComponentInChildren<MeshFilter>();
            if (mf != null && mf.sharedMesh != null)
            {
                Mesh m = mf.sharedMesh;
                Vector3[] verts = m.vertices;
                Vector3 min = verts[0], max = verts[0];
                foreach (var v in verts)
                {
                    min = Vector3.Min(min, v);
                    max = Vector3.Max(max, v);
                }
                Debug.Log($"Malla Ballena '{m.name}' - Bounds min: {min}, max: {max}");
                Debug.Log($"Longitud en X: {max.x - min.x}, Y: {max.y - min.y}, Z: {max.z - min.z}");
            }
        }
    }
}
