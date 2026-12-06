// =========================================================================================
// PROYECTO: Plazoleta CAN Buenaventura - Experiencia Cultural 3D
// SCRIPT: CarContact.cs
// PROPOSITO: Deteccion de contacto y respuesta sonora para vehiculos (sedanes y mototaxis).
//            Reproduce un sonido de impacto o bocina en audio espacial 3D cuando el personaje
//            colisiona o empuja fisicamente la carroceria del vehiculo.
// =========================================================================================

using UnityEngine;

public class CarContact : MonoBehaviour
{
    // -------------------------------------------------------------------------------------
    // REFERENCIAS DE AUDIO
    // -------------------------------------------------------------------------------------
    public AudioSource audioSource;           // Emisor de audio espacializado en 3D
    public AudioClip contactSound;            // Clip de audio con el sonido de choque/bocina
    private float lastContactTime = 0f;       // Marca de tiempo del ultimo impacto registrado

    // Metodo Awake: inicializa y configura el emisor de audio antes del primer frame
    void Awake()
    {
        // Si no esta asignado, buscar o anadir dinamicamente el componente AudioSource
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Configuracion de sonido tridimensional
        audioSource.spatialBlend = 1.0f;       // 1.0 = Sonido 100% 3D (se atenua con la distancia)
        audioSource.playOnAwake = false;       // No reproducir sonido al cargar la escena
        audioSource.minDistance = 1.0f;        // Distancia donde se escucha al volumen maximo
        audioSource.maxDistance = 25.0f;       // Radio maximo de alcance acustico
    }

    // Metodo invocado cuando el CharacterController del personaje toca la carroceria
    public void OnPlayerContact()
    {
        // Evitar que el sonido se dispare en bucle en cada frame de contacto continuo
        if (Time.time - lastContactTime < 0.6f) return; // Cooldown de 600 milisegundos
        lastContactTime = Time.time;           // Actualizar el tiempo del ultimo contacto

        // Si existe un clip de audio configurado, reproducirlo como disparo unico (PlayOneShot)
        if (contactSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(contactSound, 0.8f); // Volumen al 80%
        }
        
        Debug.Log(">> [Contacto Vehiculo] Auto tocado por el personaje: " + gameObject.name);
    }
}
