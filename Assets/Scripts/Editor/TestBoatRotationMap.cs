using UnityEngine;
using UnityEditor;

public class TestBoatRotationMap : Editor
{
    [MenuItem("Buenaventura/Probar Mapeo Rotacion")]
    public static void Probar()
    {
        // Vector local en la malla:
        // Proa = (1, 0, 0)
        // Arriba = (0, 0, 1)
        // Lado = (0, 1, 0)

        // Queremos que en el objeto padre Unity:
        // Proa -> Vector3.forward (0, 0, 1)
        // Arriba -> Vector3.up (0, 1, 0)

        Quaternion q1 = Quaternion.Euler(-90f, 0f, 90f);
        Quaternion q2 = Quaternion.Euler(-90f, 90f, 0f);
        Quaternion q3 = Quaternion.Euler(0f, 90f, -90f);
        Quaternion q4 = Quaternion.Euler(270f, 90f, 0f);
        Quaternion q5 = Quaternion.Euler(-90f, -90f, 0f);

        ProbarQ("q1 (-90, 0, 90)", q1);
        ProbarQ("q2 (-90, 90, 0)", q2);
        ProbarQ("q3 (0, 90, -90)", q3);
        ProbarQ("q4 (270, 90, 0)", q4);
        ProbarQ("q5 (-90, -90, 0)", q5);
    }

    private static void ProbarQ(string nombre, Quaternion q)
    {
        Vector3 proa = q * new Vector3(1f, 0f, 0f);
        Vector3 arriba = q * new Vector3(0f, 0f, 1f);
        Debug.Log(string.Format("{0} -> Proa en mundo={1}, Arriba en mundo={2}", nombre, proa, arriba));
    }
}
