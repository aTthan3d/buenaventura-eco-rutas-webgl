using UnityEngine;
using UnityEditor;

public class FindBigRenderers : Editor
{
    [MenuItem("Buenaventura/Buscar Renderers Grandes")]
    public static void Buscar()
    {
        Renderer[] allRends = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        foreach (var r in allRends)
        {
            if (r.bounds.size.x > 15f || r.bounds.size.z > 15f)
            {
                Debug.Log(string.Format("Big Renderer: {0} (Path: {1}) | Size: {2} | Mat: {3}", 
                    r.gameObject.name, GetPath(r.transform), r.bounds.size, (r.sharedMaterial != null ? r.sharedMaterial.name : "null")));
            }
        }
    }

    static string GetPath(Transform t)
    {
        string path = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            path = t.name + "/" + path;
        }
        return path;
    }
}
