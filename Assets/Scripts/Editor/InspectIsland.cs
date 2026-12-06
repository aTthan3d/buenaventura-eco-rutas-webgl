using UnityEngine;
using UnityEditor;

public class InspectIsland : Editor
{
    [MenuItem("Buenaventura/Inspeccionar Isla y Accesos")]
    public static void Inspeccionar()
    {
        Debug.Log("=== INSPECCION DETALLADA DE ISLA Y ACCESOS ===");
        var go1 = GameObject.Find("Isla_Meseta_Verde_Tropical");
        if (go1 != null)
        {
            var r = go1.GetComponent<Renderer>();
            Debug.Log(string.Format("Isla_Meseta bounds: center={0}, size={1}, min={2}, max={3}", 
                r.bounds.center, r.bounds.size, r.bounds.min, r.bounds.max));
        }

        var tarima = GameObject.Find("Tarima_Isla_Zona_Bombo");
        if (tarima != null)
        {
            var r = tarima.GetComponent<Renderer>();
            Debug.Log(string.Format("Tarima_Bombo bounds: center={0}, size={1}, min={2}, max={3}", 
                r.bounds.center, r.bounds.size, r.bounds.min, r.bounds.max));
        }

        var muelleIsla = GameObject.Find("Muelle_Llegada_Isla");
        if (muelleIsla != null)
        {
            var r = muelleIsla.GetComponent<Renderer>();
            Debug.Log(string.Format("Muelle_Llegada_Isla bounds: center={0}, size={1}, min={2}, max={3}", 
                r.bounds.center, r.bounds.size, r.bounds.min, r.bounds.max));
        }

        var muellePlataforma = GameObject.Find("Muelle_Plataforma_Madera");
        if (muellePlataforma != null)
        {
            var r = muellePlataforma.GetComponent<Renderer>();
            Debug.Log(string.Format("Muelle_Plataforma_Madera bounds: center={0}, size={1}, min={2}, max={3}", 
                r.bounds.center, r.bounds.size, r.bounds.min, r.bounds.max));
        }
    }
}
