using UnityEngine;
using UnityEditor;

public class ListRootChildren : Editor
{
    [MenuItem("Buenaventura/Listar Hijos Raiz")]
    public static void Listar()
    {
        GameObject plazoletaObj = GameObject.Find("Plazoleta_CAN_v2");
        if (plazoletaObj == null) return;

        Debug.Log("Direct children of Plazoleta_CAN_v2:");
        for (int i = 0; i < plazoletaObj.transform.childCount; i++)
        {
            Transform child = plazoletaObj.transform.GetChild(i);
            Renderer r = child.GetComponent<Renderer>();
            string matInfo = (r != null && r.sharedMaterial != null) ? r.sharedMaterial.name : "no renderer";
            Debug.Log(string.Format("Child {0}: {1} | Mat: {2}", i, child.name, matInfo));
        }
    }
}
