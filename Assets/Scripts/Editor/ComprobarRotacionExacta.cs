using UnityEngine;
using UnityEditor;

public class ComprobarRotacionExacta : Editor
{
    [MenuItem("Buenaventura/Comprobar Rotacion")]
    public static void Comprobar()
    {
        // Probemos varias rotaciones
        Quaternion[] rots = new Quaternion[]
        {
            Quaternion.Euler(-90f, -90f, 0f),
            Quaternion.Euler(-90f, 90f, 0f),
            Quaternion.Euler(0f, 90f, -90f),
            Quaternion.Euler(0f, -90f, 90f),
            Quaternion.Euler(90f, 0f, 90f),
            Quaternion.Euler(-90f, 0f, -90f),
        };

        foreach (var r in rots)
        {
            Vector3 fwd = r * Vector3.right;    // Raw +X (proa)
            Vector3 up = r * Vector3.forward;   // Raw +Z (arriba)
            Vector3 right = r * Vector3.up;     // Raw +Y (babor/estribor)

            Debug.Log($"Rot {r.eulerAngles}: Proa->{fwd}, Arriba->{up}, Costado->{right}");
        }
    }
}
