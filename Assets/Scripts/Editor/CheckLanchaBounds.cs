using UnityEngine;
using UnityEditor;

public class CheckLanchaBounds : Editor
{
    [MenuItem("Buenaventura/Verificar Visibilidad Lancha")]
    public static void Verificar()
    {
        GameObject raiz = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (raiz == null)
        {
            Debug.LogError("No raiz");
            return;
        }

        Transform visual = raiz.transform.Find("Lancha_Visual_Modelo");
        if (visual == null)
        {
            Debug.LogError("No visual");
            return;
        }

        Renderer r = visual.GetComponent<Renderer>();
        if (r == null)
        {
            Debug.LogError("No renderer");
            return;
        }

        Debug.Log("=== REVISION DE VISIBILIDAD DE LANCHA ===");
        Debug.Log("Raiz Pos: " + raiz.transform.position);
        Debug.Log("Visual Local Pos: " + visual.localPosition);
        Debug.Log("Visual World Pos: " + visual.position);
        Debug.Log("Visual Local Rot: " + visual.localRotation.eulerAngles);
        Debug.Log("Visual World Rot: " + visual.rotation.eulerAngles);
        Debug.Log("Visual World Scale: " + visual.lossyScale);
        Debug.Log("Renderer bounds center: " + r.bounds.center + " size: " + r.bounds.size);
        Debug.Log("Renderer isVisible: " + r.isVisible);
        Debug.Log("Renderer enabled: " + r.enabled);
        Debug.Log("Material: " + (r.sharedMaterial != null ? r.sharedMaterial.name : "null"));
    }
}
