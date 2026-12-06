using UnityEngine;
using UnityEditor;

public class CheckBoatAxes : Editor
{
    [MenuItem("Buenaventura/Verificar Ejes Lancha")]
    public static void Verificar()
    {
        GameObject lancha = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (lancha == null)
        {
            Debug.LogError("No se encontro Lancha_Rapida_Jugador_Continente");
            return;
        }

        Debug.Log("=== REVISION DETALLADA DE EJES DE LA LANCHA ===");
        Debug.Log("Parent: " + (lancha.transform.parent != null ? lancha.transform.parent.name : "null"));
        if (lancha.transform.parent != null)
        {
            Debug.Log("Parent World Rot: " + lancha.transform.parent.rotation.eulerAngles);
        }
        Debug.Log("World Pos: " + lancha.transform.position);
        Debug.Log("Local Pos: " + lancha.transform.localPosition);
        Debug.Log("World Rot: " + lancha.transform.rotation.eulerAngles);
        Debug.Log("Local Rot: " + lancha.transform.localRotation.eulerAngles);
        Debug.Log("World Forward: " + lancha.transform.forward);
        Debug.Log("World Up: " + lancha.transform.up);
        Debug.Log("World Right: " + lancha.transform.right);

        MeshFilter mf = lancha.GetComponent<MeshFilter>();
        if (mf != null && mf.sharedMesh != null)
        {
            Debug.Log("Mesh bounds center: " + mf.sharedMesh.bounds.center + " size: " + mf.sharedMesh.bounds.size);
        }
    }
}
