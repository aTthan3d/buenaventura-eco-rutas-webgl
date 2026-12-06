using UnityEngine;
using UnityEditor;

public class InspectPlazoletaRenderers : Editor
{
    [MenuItem("Buenaventura/Listar Renderers Plazoleta")]
    public static void Listar()
    {
        GameObject plazoletaObj = GameObject.Find("Plazoleta_CAN_v2");
        if (plazoletaObj == null)
        {
            Debug.LogError("No se encontro Plazoleta_CAN_v2");
            return;
        }

        Renderer[] rends = plazoletaObj.GetComponentsInChildren<Renderer>(true);
        Debug.Log("Total Renderers en Plazoleta_CAN_v2: " + rends.Length);
        foreach (var r in rends)
        {
            string matName = (r.sharedMaterial != null) ? r.sharedMaterial.name : "NULL";
            if (r.name.Contains("Oceano") || r.name.Contains("Agua") || r.name.Contains("Mar") || 
                r.name.Contains("Plaza") || r.name.Contains("Piso") || r.name.Contains("Suelo") ||
                r.name.Contains("Muelle") || r.name.Contains("Ballena") || r.name.Contains("Barco") ||
                r.name.Contains("Lancha") || r.name.Contains("Bombo"))
            {
                Debug.Log("Renderer: " + r.gameObject.name + " | Mat: " + matName);
            }
        }
    }
}
