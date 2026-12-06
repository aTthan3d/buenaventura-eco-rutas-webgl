using UnityEngine;

/// <summary>
/// Simula el vaiven y balanceo natural de las embarcaciones sobre la marea del Oceano Pacifico.
/// Se aplica a lanchas artesanales y barcos pesqueros con desfases unicos para evitar sincronizacion rigida.
/// Soporta actualizacion de posicion base para que las lanchas permanezcan donde el jugador las deja.
/// </summary>
public class BoatBobbing : MonoBehaviour
{
    [Header("Parametros de Marea")]
    public float amplitudAltura = 0.08f;
    public float velocidadAltura = 1.4f;
    public float amplitudBalanceoRoll = 2.2f;
    public float velocidadRoll = 1.1f;
    public float amplitudCabeceoPitch = 1.4f;
    public float velocidadPitch = 1.3f;

    [HideInInspector]
    public bool estaEnUso = false; // Se activa cuando el jugador conduce la lancha

    private Vector3 posInicialBase;
    private Quaternion rotInicialBase;
    private float offsetFase;
    private bool inicializado = false;

    void Start()
    {
        if (!inicializado)
        {
            posInicialBase = transform.position;
            rotInicialBase = transform.rotation;
            offsetFase = (transform.position.x * 0.35f + transform.position.z * 0.45f) % (Mathf.PI * 2f);
            inicializado = true;
        }
    }

    /// <summary>
    /// Actualiza la posicion y orientacion base donde la lancha quedara fondeada al desembarcar.
    /// Evita que la lancha regrese al muelle inicial.
    /// </summary>
    public void ActualizarPosicionBase(Vector3 nuevaPosicionMundo, Quaternion nuevaRotacionMundo)
    {
        posInicialBase = nuevaPosicionMundo;
        rotInicialBase = nuevaRotacionMundo;
        offsetFase = (nuevaPosicionMundo.x * 0.35f + nuevaPosicionMundo.z * 0.45f) % (Mathf.PI * 2f);
        inicializado = true;
    }

    void Update()
    {
        if (estaEnUso) return; // Si el jugador conduce, ceder control a la navegacion fisica

        if (!inicializado)
        {
            posInicialBase = transform.position;
            rotInicialBase = transform.rotation;
            offsetFase = (transform.position.x * 0.35f + transform.position.z * 0.45f) % (Mathf.PI * 2f);
            inicializado = true;
        }

        float tiempo = Time.time * 1.12f + offsetFase;

        // Desplazamiento vertical suave de marea
        float deltaY = Mathf.Sin(tiempo * velocidadAltura) * amplitudAltura;
        var mar = OceanWaterAnimate.Canal;
        if (mar) deltaY += mar.OndaImpacto(posInicialBase, Time.time) * 0.65f;
        transform.position = new Vector3(posInicialBase.x, posInicialBase.y + deltaY, posInicialBase.z);

        // Balanceo transversal (roll) y cabeceo longitudinal (pitch)
        float roll = Mathf.Sin(tiempo * velocidadRoll) * amplitudBalanceoRoll;
        float pitch = Mathf.Cos(tiempo * velocidadPitch) * amplitudCabeceoPitch;

        transform.rotation = rotInicialBase * Quaternion.Euler(pitch, 0f, roll);
    }
}
