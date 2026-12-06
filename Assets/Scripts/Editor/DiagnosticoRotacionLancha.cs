using UnityEngine;
using UnityEditor;

public class DiagnosticoRotacionLancha : Editor
{
    [MenuItem("Buenaventura/Calcular Rotacion Correcta Lancha")]
    public static void Calcular()
    {
        // 1. Ver como esta orientado un barco que este bien puesto en el agua
        GameObject barco1 = GameObject.Find("barco_pesca_cabina.001");
        if (barco1 != null)
        {
            Debug.Log($"[Barco Pesca] World rot: {barco1.transform.rotation.eulerAngles}, Up: {barco1.transform.up}, Fwd: {barco1.transform.forward}");
        }

        GameObject lanchaVieja = GameObject.Find("Plazoleta_CAN_v2/f/Lancha_Visual_Modelo");
        if (lanchaVieja != null)
        {
            Debug.Log($"[Lancha FBX en f] World rot: {lanchaVieja.transform.rotation.eulerAngles}, Up: {lanchaVieja.transform.up}, Fwd: {lanchaVieja.transform.forward}");
        }

        GameObject lanchaContinente = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (lanchaContinente != null)
        {
            Transform vis = lanchaContinente.transform.Find("Lancha_Visual_Modelo");
            if (vis != null)
            {
                Debug.Log($"[Lancha Jugador Vis] World rot: {vis.rotation.eulerAngles}, Up: {vis.up}, Fwd: {vis.forward}");
            }
        }
    }
}
