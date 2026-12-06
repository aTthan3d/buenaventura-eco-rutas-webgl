using UnityEngine;
using UnityEditor;

public class AuditColliders : Editor
{
    [MenuItem("Buenaventura/Auditar Colisionadores")]
    public static void Auditar()
    {
        Debug.Log("=== AUDITORIA DE COLISIONADORES EN ESCENA ===");
        var renderers = GameObject.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        int total = renderers.Length;
        int sinCol = 0;
        foreach (var r in renderers)
        {
            if (r.GetComponent<Collider>() == null && r.GetComponentInParent<Collider>() == null)
            {
                sinCol++;
                if (sinCol <= 25)
                {
                    Debug.Log(string.Format("SIN COLISION: {0} ({1})", r.gameObject.name, r.transform.position));
                }
            }
        }
        Debug.Log(string.Format("Resumen: {0} renderers en escena, {1} sin colisionador.", total, sinCol));
    }
}
