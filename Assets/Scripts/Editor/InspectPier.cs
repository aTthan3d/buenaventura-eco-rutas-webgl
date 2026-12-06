using UnityEngine;
using UnityEditor;

public class InspectPier : Editor
{
    [MenuItem("Buenaventura/Inspeccionar Pier")]
    public static void Inspeccionar()
    {
        Debug.Log("=== OBJETOS EN ZONA PIER (X: 30-55, Z: 18-30) ===");
        var renderers = GameObject.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        foreach (var r in renderers)
        {
            Vector3 p = r.transform.position;
            if (p.x >= 30f && p.x <= 55f && p.z >= 18f && p.z <= 30f && p.y >= -1f && p.y <= 2f)
            {
                Debug.Log(string.Format("PIER OBJ: '{0}' pos={1} scale={2} col={3}",
                    r.gameObject.name, p, r.transform.lossyScale, (r.GetComponent<Collider>() != null)));
            }
        }
    }
}
