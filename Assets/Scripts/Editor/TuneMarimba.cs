#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Linq;

public class TuneMarimba : MonoBehaviour
{
    [MenuItem("Herramientas/14. Afinar Marimba (Notas Musicales)")]
    public static void Tune()
    {
        MarimbaKey[] keys = Object.FindObjectsByType<MarimbaKey>(FindObjectsSortMode.None);
        
        if (keys.Length == 0) {
            Debug.LogWarning("No se encontraron teclas de marimba.");
            return;
        }

        // Ordenar las teclas de izquierda a derecha (dependiendo de cómo se generaron, usamos Z o X)
        // Generalmente las teclas se alinean en Z en nuestro generador
        keys = keys.OrderByDescending(k => k.transform.position.z).ToArray();

        // Escala de Do Mayor (C4 a C5)
        float[] frequencies = { 261.63f, 293.66f, 329.63f, 349.23f, 392.00f, 440.00f, 493.88f, 523.25f };

        for (int i = 0; i < keys.Length; i++)
        {
            // Asignar frecuencias en orden (si hay más de 8 teclas, repetimos la octava arriba)
            int index = i % frequencies.Length;
            float freq = frequencies[index] * (i >= frequencies.Length ? 2f : 1f); 
            
            keys[i].frequency = freq;
            EditorUtility.SetDirty(keys[i]);
            Debug.Log($"Tecla {keys[i].name} afinada a {freq} Hz.");
        }

        // Asegurarnos de que los colisionadores de las teclas estén correctos para el Raycast
        foreach (MarimbaKey key in keys) {
            if (key.GetComponent<Collider>() == null) {
                key.gameObject.AddComponent<BoxCollider>();
            }
        }

        Debug.Log("¡Marimba afinada en escala de Do Mayor!");
    }
}
#endif
