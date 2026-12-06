using UnityEngine;
using UnityEditor;

public class AnalyzeUserLayout : Editor
{
    [MenuItem("Buenaventura/Analizar Diseno Usuario")]
    public static void Analizar()
    {
        Debug.Log("=== ANALISIS DEL DISENO DEL USUARIO ===");
        
        GameObject lancha = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (lancha != null)
        {
            Debug.Log(string.Format("LANCHA CONTINENTE: pos={0}, rot={1}", lancha.transform.position, lancha.transform.eulerAngles));
        }

        GameObject ballena = GameObject.Find("Ballena_Yubarta_Colosal");
        if (ballena != null)
        {
            Debug.Log(string.Format("BALLENA: pos={0}, rot={1}", ballena.transform.position, ballena.transform.eulerAngles));
        }

        GameObject jugador = GameObject.Find("aTthan_Principal");
        if (jugador != null)
        {
            Debug.Log(string.Format("JUGADOR: pos={0}", jugador.transform.position));
        }

        GameObject isla = GameObject.Find("Isla_Meseta_Verde_Tropical");
        if (isla != null)
        {
            Renderer r = isla.GetComponent<Renderer>();
            Debug.Log(string.Format("ISLA BOUNDS: center={0}, size={1}, min={2}, max={3}", r.bounds.center, r.bounds.size, r.bounds.min, r.bounds.max));
        }

        // Buscar muelles / pasarelas
        var renderers = GameObject.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        Bounds pierBounds = new Bounds(Vector3.zero, Vector3.zero);
        bool first = true;
        foreach (var r in renderers)
        {
            if (r.gameObject.name.Contains("Muelle") || r.gameObject.name.Contains("Pasarela") || r.gameObject.name.Contains("TablaMuelle"))
            {
                if (r.transform.root.name == "Pasarela_Directa_Muelle_Isla") continue; // Excluir la que vamos a quitar
                if (first) { pierBounds = r.bounds; first = false; }
                else pierBounds.Encapsulate(r.bounds);
            }
        }
        Debug.Log(string.Format("PIER / MUELLES BOUNDS: center={0}, size={1}, min={2}, max={3}", pierBounds.center, pierBounds.size, pierBounds.min, pierBounds.max));
    }
}
