using UnityEngine;
using UnityEditor;

public class ScannerObjetosEscena
{
    [MenuItem("Buenaventura/Scanner de Posiciones")]
    public static void Escanear()
    {
        foreach (var rend in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (rend.name.ToLower().Contains("piso") || rend.name.ToLower().Contains("parque") || rend.name.ToLower().Contains("carro") || rend.name.ToLower().Contains("plazoleta"))
            {
                Debug.Log("Objeto: " + rend.name + " | Pos: " + rend.transform.position + " | Bounds: " + rend.bounds);
            }
        }
    }
}
