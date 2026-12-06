using UnityEngine;

[ExecuteAlways]
public class AutoAssignMusic : MonoBehaviour
{
    public AudioClip cancion;

    void Start()
    {
        Assign();
    }

    void OnValidate()
    {
        Assign();
    }

    [ContextMenu("Asignar Musica 3D")]
    public void Assign()
    {
        AudioSource src = GetComponent<AudioSource>();
        if (src == null) src = gameObject.AddComponent<AudioSource>();
        if (cancion != null && src.clip != cancion)
        {
            src.clip = cancion;
        }

        src.playOnAwake = true;
        src.loop = true;
        src.spatialBlend = 1.0f; // 100% Espacial 3D (CERO sonido 2D en el resto del mapa)
        src.rolloffMode = AudioRolloffMode.Linear; // Caida lineal perfecta hacia 0 absoluto
        src.minDistance = 2.5f;  // Volumen maximo solo bien cerca a la marimba (< 2.5m)
        src.maxDistance = 26.0f; // A los 26m el volumen es CERO absoluto (muelle y lancha en total silencio)
        src.dopplerLevel = 0.0f; // Sin distorsion de tono
        src.volume = 0.85f;
    }
}
