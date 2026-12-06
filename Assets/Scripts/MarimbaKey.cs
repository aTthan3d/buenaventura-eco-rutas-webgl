// =========================================================================================
// PROYECTO: Plazoleta CAN Buenaventura - Experiencia Cultural 3D
// SCRIPT: MarimbaKey.cs
// PROPOSITO: Representar cada tabla de chonta interactiva de la Marimba de Chonta.
//            Genera sintesis acustica de alta fidelidad para la nota musical asignada,
//            produce retroalimentacion visual luminosa al ser golpeada por el taco
//            y soporta colisiones directas o eventos de ejecucion manual.
// =========================================================================================

using System.Collections;
using UnityEngine;

public class MarimbaKey : MonoBehaviour
{
    // -------------------------------------------------------------------------------------
    // PARAMETROS MUSICALES DE LA NOTA
    // -------------------------------------------------------------------------------------
    [Header("Datos de la Nota")]
    public int indiceNota = 0;                 // Indice del 0 al 7 (1 a 8 en teclado)
    public string nombreNota = "DO";           // Nombre de la nota (DO, RE, MI, FA, SOL, LA, SI, DO')
    public float frequency = 261.63f;          // Frecuencia fundamental en Hertz
    public float frecuencia { get => frequency; set => frequency = value; } // Alias de compatibilidad

    [Header("Componentes y Visuales")]
    public AudioSource audioSource;            // Emisor de audio 3D posicional
    public AudioClip audioClipNota;            // Clip de audio sintetizado con timbre de chonta
    public MeshRenderer meshRenderer;          // Renderizador para el destello luminoso

    private Material materialInstancia;        // Material propio para no alterar otras teclas
    private Color colorOriginalMadera;         // Tono cafe madera natural de la chonta
    private Color colorDestelloGolpe = new Color(1.0f, 0.85f, 0.25f, 1.0f); // Oro calido brillante
    private Coroutine coroutineDestello;        // Referencia a la animacion de luz

    [System.NonSerialized] public ControladorMarimbaCultural instrumento;

    void Awake()
    {
        InicializarComponentes();
    }

    // Permite reasignar la nota con su frecuencia especifica y regenerar su timbre acustico
    public void AsignarNota(int index, string nombre, float freq)
    {
        indiceNota = index;
        nombreNota = nombre;
        frequency = freq;
        audioClipNota = GenerarClipChonta(nombre, freq);
        
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.pitch = 1.0f;
        }
    }

    // Configura el AudioSource, el material y el clip de audio de la tecla
    public void InicializarComponentes()
    {
        // 1. Configurar AudioSource
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        audioSource.spatialBlend = 0.85f;      // Espacializacion 3D inmersiva
        audioSource.minDistance = 2.0f;
        audioSource.maxDistance = 25.0f;
        audioSource.playOnAwake = false;
        audioSource.dopplerLevel = 0.0f;

        // 2. Generar o actualizar el clip acustico con la frecuencia especifica de esta tabla
        if (frequency > 20f)
        {
            audioClipNota = GenerarClipChonta(nombreNota, frequency);
        }

        // 3. Configurar material y colores
        if (meshRenderer == null)
        {
            meshRenderer = GetComponent<MeshRenderer>();
        }

        if (meshRenderer != null)
        {
            materialInstancia = meshRenderer.material;
            if (materialInstancia != null)
            {
                colorOriginalMadera = materialInstancia.color;
            }
        }
    }

    // Metodo publico invocado al golpear la tecla con el taco de la marimba
    public void Hit()
    {
        // Si por alguna razon el clip no se habia creado, generarlo de inmediato con su frecuencia
        if (audioClipNota == null && frequency > 20f)
        {
            audioClipNota = GenerarClipChonta(nombreNota, frequency);
        }

        // 1. Reproducir la nota con su frecuencia natural exacta (Escala afinada de Do a Do)
        if (audioSource != null && audioClipNota != null)
        {
            audioSource.pitch = 1.0f; // Tono exacto y puro sin distorsion de doble pitch
            audioSource.PlayOneShot(audioClipNota, 1.0f);
        }

        if(instrumento) RelatoDelSabedor.Golpe(RelatoDelSabedor.Instrumento.Marimba,indiceNota,instrumento.transform);
        // 2. Destello visual reactivo en la madera
        if (meshRenderer != null && materialInstancia != null)
        {
            if (coroutineDestello != null) StopCoroutine(coroutineDestello);
            coroutineDestello = StartCoroutine(AnimarDestelloLuz());
        }

        Debug.Log($">> [Marimba Chonta] Golpeada nota {indiceNota + 1}: {nombreNota} ({frequency:F1} Hz)");
    }

    // Rutina de animacion para el destello luminoso de percusion
    private IEnumerator AnimarDestelloLuz()
    {
        float duracion = 0.22f;
        float tiempo = 0f;

        materialInstancia.EnableKeyword("_EMISSION");

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / duracion;

            Color col = Color.Lerp(Color.Lerp(colorOriginalMadera,colorDestelloGolpe,.18f), colorOriginalMadera, t);
            materialInstancia.color = col;
            materialInstancia.SetColor("_EmissionColor", Color.Lerp(colorDestelloGolpe * 0.055f, Color.black, t));

            yield return null;
        }

        materialInstancia.color = colorOriginalMadera;
        materialInstancia.SetColor("_EmissionColor", Color.black);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!instrumento && (other.CompareTag("Player") || other.name.Contains("Taco") || other.name.Contains("aTthan")))
        {
            Hit();
        }
    }

    void OnMouseDown()
    {
        if (!instrumento) Hit();
    }

    // -------------------------------------------------------------------------------------
    // SINTETIZADOR PROCEDIMENTAL DE TABLA DE CHONTA (ACUSTICA NATIVA DEL PACIFICO)
    // -------------------------------------------------------------------------------------
    public static AudioClip GenerarClipChonta(string nombre, float freq, float duracion = 1.35f, int sampleRate = 44100)
    {
        int totalSamples = Mathf.FloorToInt(sampleRate * duracion);
        float[] buffer = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / sampleRate;

            // Envolvente percusiva: ataque ultrarrapido (4ms) y decaimiento resonante de madera
            float ataque = Mathf.Clamp01(t / 0.004f);
            
            // Las notas agudas decaen ligeramente mas rapido que las notas graves (acustica real)
            float velocidadDecaimiento = 4.2f + (freq / 400.0f);
            float decaimiento = Mathf.Exp(-velocidadDecaimiento * t);

            // 1. Tono fundamental de la chonta
            float onda1 = Mathf.Sin(2f * Mathf.PI * freq * t);

            // 2. Segundo armonico (octava superior) caracteristico del labrado tradicional
            float onda2 = 0.38f * Mathf.Sin(2f * Mathf.PI * (freq * 2.0f) * t) * Mathf.Exp(-9.0f * t);

            // 3. Resonancia grave de la camara de guadua/resonador inferior
            float ondaSub = 0.18f * Mathf.Sin(2f * Mathf.PI * (freq * 0.5f) * t) * Mathf.Exp(-5.5f * t);

            // 4. Componente transitorio del golpe inicial de la bola de caucho
            float transitorio = (Random.value * 2f - 1f) * Mathf.Exp(-35f * t) * 0.22f;

            buffer[i] = (onda1 + onda2 + ondaSub + transitorio) * ataque * decaimiento * 0.88f;
        }

        AudioClip clip = AudioClip.Create("NotaChonta_" + nombre, totalSamples, 1, sampleRate, false);
        clip.SetData(buffer, 0);
        return clip;
    }
}
