using UnityEngine;
using UnityEditor;

public class FindPlazaGround : Editor
{
    [MenuItem("Buenaventura/Buscar Suelo Plaza")]
    public static void Buscar()
    {
        GameObject plazoletaObj = GameObject.Find("Plazoleta_CAN_v2");
        if (plazoletaObj == null) return;

        Renderer[] rends = plazoletaObj.GetComponentsInChildren<Renderer>(true);
        foreach (var r in rends)
        {
            string n = r.gameObject.name.ToLower();
            if (n.Contains("suelo") || n.Contains("piso") || n.Contains("plaza") || n.Contains("calle") || n.Contains("acera") || n.Contains("pavimento") || n.Contains("base"))
            {
                Debug.Log("Piso/Suelo: " + r.gameObject.name + " | Mat: " + (r.sharedMaterial != null ? r.sharedMaterial.name : "null"));
            }
        }
    }
}
