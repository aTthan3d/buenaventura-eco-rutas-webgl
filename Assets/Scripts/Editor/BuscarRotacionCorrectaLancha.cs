using UnityEngine;
using UnityEditor;

public class BuscarRotacionCorrectaLancha : Editor
{
    [MenuItem("Buenaventura/Buscar Orientacion Exacta")]
    public static void Buscar()
    {
        GameObject lancha = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (lancha == null) return;
        Transform vis = lancha.transform.Find("Lancha_Visual_Modelo");
        if (vis == null) return;

        MeshFilter mf = vis.GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null) return;

        Mesh m = mf.sharedMesh;
        Debug.Log($"Malla raw bounds: center={m.bounds.center}, size={m.bounds.size}");

        // Vamos a probar rotaciones (multiplos de 90) para ver cual da size.x ~ 2-3, size.y ~ 1-2, size.z ~ 6-8
        float[] angulos = new float[] { 0, 90, 180, 270 };
        foreach (float rx in angulos)
        {
            foreach (float ry in angulos)
            {
                foreach (float rz in angulos)
                {
                    Quaternion q = Quaternion.Euler(rx, ry, rz);
                    Vector3 sizeRot = q * m.bounds.size;
                    sizeRot = new Vector3(Mathf.Abs(sizeRot.x), Mathf.Abs(sizeRot.y), Mathf.Abs(sizeRot.z));

                    // Queremos que el largo sea Z (~6-7), el ancho sea X (~2.5), y la altura sea Y (~1.3)
                    if (sizeRot.z > 5.5f && sizeRot.z < 8.0f &&
                        sizeRot.x > 2.0f && sizeRot.x < 3.5f &&
                        sizeRot.y > 0.8f && sizeRot.y < 2.5f)
                    {
                        Debug.Log($"CANDIDATO PERFECTO -> Euler({rx}, {ry}, {rz}) -> Size transformado: {sizeRot}");
                    }
                }
            }
        }
    }
}
