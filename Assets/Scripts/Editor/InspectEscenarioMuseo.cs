using UnityEngine;
using UnityEditor;

public class InspectEscenarioMuseo : Editor
{
    [MenuItem("Buenaventura/Inspeccionar Escenario")]
    public static void Inspeccionar()
    {
        GameObject obj = GameObject.Find("Escenario Museo URP");
        if (obj == null) return;
        for (int i = 0; i < obj.transform.childCount; i++)
        {
            Transform c = obj.transform.GetChild(i);
            Renderer r = c.GetComponent<Renderer>();
            Debug.Log(string.Format("Escenario child {0}: {1} | Mat: {2}", i, c.name, (r != null && r.sharedMaterial != null) ? r.sharedMaterial.name : "null"));
        }
    }
}
