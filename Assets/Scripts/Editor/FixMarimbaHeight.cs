#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class FixMarimbaHeight : MonoBehaviour
{
    [MenuItem("Herramientas/12. Corregir Altillo y Marimba")]
    public static void CreatePlatform()
    {
        // 1. Limpiar el error anterior
        GameObject oldPlatform = GameObject.Find("Altillo_Marimba");
        GameObject marimba = GameObject.Find("Marimba de Chonta");
        
        if (marimba != null && oldPlatform != null) {
            marimba.transform.SetParent(null); // Rescatar la marimba
            DestroyImmediate(oldPlatform);     // Destruir la plataforma aplastante
        }

        if (marimba != null) {
            // Restaurar su escala y ponerla en el piso original
            marimba.transform.localScale = Vector3.one; 
            marimba.transform.position = new Vector3(marimba.transform.position.x, 0, marimba.transform.position.z);
        }

        // 2. Crear una TARIMA PARA EL JUGADOR (Podio)
        GameObject podium = GameObject.CreatePrimitive(PrimitiveType.Cube);
        podium.name = "Altillo_Jugador";
        
        // Ponerla frente a la marimba
        Vector3 marimbaPos = marimba != null ? marimba.transform.position : Vector3.zero;
        
        // El podio mide 0.6 de alto, así que el centro en Y es 0.3
        podium.transform.localScale = new Vector3(3f, 0.6f, 1.5f);
        podium.transform.position = new Vector3(marimbaPos.x, 0.3f, marimbaPos.z - 1.2f);

        // Material elegante
        MeshRenderer renderer = podium.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = new Color(0.15f, 0.15f, 0.15f); // Gris oscuro
            renderer.sharedMaterial = mat;
        }

        Debug.Log("¡Podio del jugador creado! La marimba recuperó su forma.");
    }
}
#endif
