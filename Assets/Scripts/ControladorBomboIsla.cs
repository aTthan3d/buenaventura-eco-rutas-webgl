using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controlador interactivo cultural para el Gran Bombo del Pacifico en la Maloca de la Isla.
/// Sistema tradicional de toque a DOS MANOS:
/// - Al acercarse el personaje aTthan (< 3.8m), los tacos pasan automaticamente a sus manos:
///   * Mano Izquierda: Taco de madera cilíndrico para la base / aro (sonido seco "Tac!").
///   * Mano Derecha: Porra acolchada para el parche lateral (sonido profundo "Tum!").
/// - Al alejarse, los tacos regresan al bombo o se guardan.
/// - Tecla [1 / Clic Izq / Q]: Golpe a la base con la mano izquierda.
/// - Tecla [2 / Clic Der]: Golpe al parche lateral con la mano derecha.
/// - Tecla [E / Espacio]: Ritmo completo a dos manos (Currulao tradicional).
/// </summary>
public class ControladorBomboIsla : MonoBehaviour
{
    [Header("Distancias de Proximidad")]
    public float distanciaActivarManos = 3.8f;
    public float distanciaDesactivar = 4.8f;

    // Propiedades de retrocompatibilidad
    public float distanciaInteraccion { get => distanciaActivarManos; set => distanciaActivarManos = value; }
    public Transform porraBaquetaParche { get => porraReposoEnBombo; set => porraReposoEnBombo = value; }
    public Transform paloTacoMadera { get => tacoMaderaReposoEnBombo; set => tacoMaderaReposoEnBombo = value; }

    [Header("Elementos del Bombo en la Maloca (En Reposo)")]
    public Transform porraReposoEnBombo;     // Porra descansando sobre el bombo
    public Transform tacoMaderaReposoEnBombo;// Palo descansando sobre el bombo
    public Transform parcheImpacto;
    public Transform aroBaseMadera;

    [Header("Tacos Equipados en Manos del Personaje")]
    public GameObject tacoManoIzquierda;     // Taco de madera en la mano izquierda
    public GameObject porraManoDerecha;      // Porra acolchada en la mano derecha

    [Header("Metricas Culturales")]
    public int golpesBaseMadera = 0;
    public int golpesParcheCuero = 0;

    private bool jugadorCerca = false;
    private AudioClip sonidoMadera, sonidoParche;
    private Coroutine ritmo;
    private AudioSource audioBombo;
    private Transform jugadorTransform;

    void Start()
    {
        BuscarReferenciasIniciales();
        ConfigurarAudioBombo();
        ConstruirTacosReposoSiFaltan();
        var p=GameObject.Find("Bombo_Isla_Parche_-0.48"); if(p) parcheOpuesto=p.transform;
        var a=GameObject.Find("Bombo_Isla_Aro_-0.48"); if(a) aroOpuesto=a.transform;
    }

    void ConfigurarAudioBombo()
    {
        audioBombo = gameObject.GetComponent<AudioSource>();
        if (audioBombo == null) audioBombo = gameObject.AddComponent<AudioSource>();
        audioBombo.playOnAwake = false;
        audioBombo.spatialBlend = 1.0f; // 100% 3D acustico
        audioBombo.rolloffMode = AudioRolloffMode.Linear;
        audioBombo.minDistance = 3.0f;
        audioBombo.maxDistance = 50.0f;
        sonidoMadera=GenerarAudioClipMaderaAro(); sonidoParche=GenerarAudioClipParcheGrave();
    }

    void BuscarReferenciasIniciales()
    {
        GameObject jugadorObj = GameObject.Find("aTthan_Principal");
        if (jugadorObj != null) jugadorTransform = jugadorObj.transform;

        if (parcheImpacto == null)
        {
            GameObject parcheObj = GameObject.Find("Bombo_Isla_Parche_0.48");
            if (parcheObj != null) parcheImpacto = parcheObj.transform;
        }

        if (aroBaseMadera == null)
        {
            GameObject aroObj = GameObject.Find("Bombo_Isla_Aro_0.48");
            if (aroObj != null) aroBaseMadera = aroObj.transform;
        }
    }

    void ConstruirTacosReposoSiFaltan()
    {
        // 1. Porra de reposo sobre el bombo
        if (porraReposoEnBombo == null)
        {
            GameObject bq = GameObject.Find("Bombo_Isla_Porra_Baqueta");
            if (bq != null) porraReposoEnBombo = bq.transform;
        }

        // 2. Taco de madera de reposo sobre la base
        if (tacoMaderaReposoEnBombo == null)
        {
            GameObject pl = GameObject.Find("Bombo_Isla_Palo_Madera_Base");
            if (pl != null) tacoMaderaReposoEnBombo = pl.transform;
        }
    }

    void ConstruirTacosEnManosJugador()
    {
        if (jugadorTransform == null) return;

        Transform manoIzq = BuscarHueso(jugadorTransform, "LeftHand");
        Transform manoDer = BuscarHueso(jugadorTransform, "RightHand");

        // 1. Mano Izquierda: Taco de Madera para golpear la base
        if (manoIzq != null && tacoManoIzquierda == null)
        {
            Transform existente = manoIzq.Find("Taco_Bombo_ManoIzq");
            if (existente != null)
            {
                tacoManoIzquierda = existente.gameObject;
            }
            else
            {
                tacoManoIzquierda = new GameObject("Taco_Bombo_ManoIzq");
                tacoManoIzquierda.transform.SetParent(manoIzq, false);
                tacoManoIzquierda.transform.localPosition = new Vector3(-0.04f, 0.08f, 0.06f);
                tacoManoIzquierda.transform.localRotation = Quaternion.Euler(65f, -20f, 0f);

                // Palo cilindrico de chonta / madera maciza
                GameObject cilindroPalo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                cilindroPalo.name = "Palo_Madera_Cilindro";
                cilindroPalo.transform.SetParent(tacoManoIzquierda.transform, false);
                cilindroPalo.transform.localScale = new Vector3(0.024f, 0.16f, 0.024f); // 32cm
                cilindroPalo.transform.localPosition = new Vector3(0f, 0.16f, 0f);
                Destroy(cilindroPalo.GetComponent<Collider>());

                Material matMadera = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                matMadera.name = "Mat_TacoBomboMadera";
                matMadera.color = new Color(0.48f, 0.30f, 0.15f); // Madera cafe caoba
                cilindroPalo.GetComponent<MeshRenderer>().material = matMadera;
            }
        }

        // 2. Mano Derecha: Porra Acolchada para golpear el parche lateral
        if (manoDer != null && porraManoDerecha == null)
        {
            Transform existente = manoDer.Find("Porra_Bombo_ManoDer");
            if (existente != null)
            {
                porraManoDerecha = existente.gameObject;
            }
            else
            {
                porraManoDerecha = new GameObject("Porra_Bombo_ManoDer");
                porraManoDerecha.transform.SetParent(manoDer, false);
                porraManoDerecha.transform.localPosition = new Vector3(0.04f, 0.08f, 0.06f);
                porraManoDerecha.transform.localRotation = Quaternion.Euler(75f, 25f, 0f);

                // Mango de la porra
                GameObject mangoPorra = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                mangoPorra.name = "Mango_Porra";
                mangoPorra.transform.SetParent(porraManoDerecha.transform, false);
                mangoPorra.transform.localScale = new Vector3(0.020f, 0.17f, 0.020f);
                mangoPorra.transform.localPosition = new Vector3(0f, 0.17f, 0f);
                Destroy(mangoPorra.GetComponent<Collider>());

                Material matMango = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                matMango.color = new Color(0.55f, 0.35f, 0.18f);
                mangoPorra.GetComponent<MeshRenderer>().material = matMango;

                // Cabeza esferica acolchada de cuero/tela suave
                GameObject cabezaPorra = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                cabezaPorra.name = "Cabeza_Acolchada_Parche";
                cabezaPorra.transform.SetParent(porraManoDerecha.transform, false);
                cabezaPorra.transform.localScale = new Vector3(0.09f, 0.09f, 0.09f);
                cabezaPorra.transform.localPosition = new Vector3(0f, 0.35f, 0f);
                Destroy(cabezaPorra.GetComponent<Collider>());

                Material matAcolchado = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                matAcolchado.color = new Color(0.88f, 0.82f, 0.70f); // Cuero crudo claro
                matAcolchado.SetFloat("_Smoothness", 0.05f);
                cabezaPorra.GetComponent<MeshRenderer>().material = matAcolchado;
            }
        }

        // Por defecto inician desactivados
        if (tacoManoIzquierda != null) tacoManoIzquierda.SetActive(false);
        if (porraManoDerecha != null) porraManoDerecha.SetActive(false);
    }

    Transform BuscarHueso(Transform raiz, string nombreBuscado)
    {
        Transform[] todos = raiz.GetComponentsInChildren<Transform>(true);
        foreach (var t in todos)
        {
            if (t.name.ToLower().Contains(nombreBuscado.ToLower())) return t;
        }
        return null;
    }

    void Update()
    {
        if (jugadorTransform == null)
        {
            GameObject jugadorObj = GameObject.Find("aTthan_Principal");
            if (jugadorObj != null) jugadorTransform = jugadorObj.transform;
            return;
        }

        float distancia = Vector3.Distance(transform.position, jugadorTransform.position);

        // TRANSICION: El jugador entra al area del Bombo
        if (distancia <= distanciaActivarManos)
        {
            if (!jugadorCerca)
            {
                jugadorCerca = true;
                GolpePercusion.Zona(true,transform);
                EquiparTacosEnManos(true);
            }

            if(!MenuSeleccionPersonaje.menuActivo) ProcesarToqueBombo();
        }
        // TRANSICION: El jugador se aleja del Bombo
        else if (distancia > distanciaDesactivar)
        {
            if (jugadorCerca)
            {
                jugadorCerca = false;
                GolpePercusion.Zona(false,transform);
                if(ritmo!=null) { StopCoroutine(ritmo); ritmo=null; }
                EquiparTacosEnManos(false);
            }
        }
    }

    void EquiparTacosEnManos(bool equipar)
    {
        if (tacoManoIzquierda == null || porraManoDerecha == null)
        {
            ConstruirTacosEnManosJugador();
        }

        // Cuando estan en las manos, los tacos sobre el bombo se ocultan
        if (porraReposoEnBombo != null) porraReposoEnBombo.gameObject.SetActive(!equipar);
        if (tacoMaderaReposoEnBombo != null) tacoMaderaReposoEnBombo.gameObject.SetActive(!equipar);

        // Se hacen visibles en las manos de aTthan
        if (tacoManoIzquierda != null) tacoManoIzquierda.SetActive(equipar);
        if (porraManoDerecha != null) porraManoDerecha.SetActive(equipar);

        Debug.Log(">> [Gran Bombo] Tacos " + (equipar ? "transferidos a las manos del personaje!" : "devueltos al bombo."));
    }

    void ProcesarToqueBombo()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        // ACCION 1: Golpe sobre la BASE / ARO de madera con MANO IZQUIERDA ([1], [Q] o Clic Izquierdo)
        bool triggerMadera = (keyboard != null && (keyboard.digit1Key.wasPressedThisFrame || keyboard.qKey.wasPressedThisFrame))
                             || (mouse != null && mouse.leftButton.wasPressedThisFrame);

        // ACCION 2: Golpe sobre el PARCHE LATERAL con MANO DERECHA ([2] o Clic Derecho)
        bool triggerParche = (keyboard != null && keyboard.digit2Key.wasPressedThisFrame)
                             || (mouse != null && mouse.rightButton.wasPressedThisFrame);

        // ACCION 3: Ritmo Completo a Dos Manos (Currulao tradicional) con [E] o [Espacio]
        bool triggerRitmoDosManos = (keyboard != null && (keyboard.eKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame));

        if (triggerRitmoDosManos)
        {
            if(ritmo==null) ritmo=StartCoroutine(EjecutarRitmoCurrulaoDosManos());
        }
        else {
            if(triggerMadera) Tocar(false);
            if(triggerParche) Tocar(true);
        }
    }

    IEnumerator EjecutarRitmoCurrulaoDosManos()
    {
        Tocar(false);
        yield return new WaitForSeconds(.12f);
        if(jugadorCerca) Tocar(true);
        ritmo=null;
    }

    public void Tocar(bool parche)
    {
        if(!jugadorCerca || MenuSeleccionPersonaje.menuActivo) return;
        if(!parcheImpacto || !aroBaseMadera) return;
        if(!puestoMusico){
            var guia=new GameObject("Puesto lateral del bombo");puestoMusico=guia.transform;
            puestoMusico.SetParent(transform,true);
            puestoMusico.position=parcheImpacto.position+new Vector3(.84f,0,.32f);
            puestoMusico.rotation=Quaternion.LookRotation(new Vector3(-.88f,0,-.48f));
        }
        Vector3 normal=parcheOpuesto ? (parcheImpacto.position-parcheOpuesto.position).normalized : Vector3.forward;
        var caja=(parche?parcheImpacto:aroBaseMadera).GetComponent<Renderer>().bounds;
        Vector3 lado=Vector3.ProjectOnPlane(puestoMusico.position-caja.center,normal);
        lado.y=0;lado.Normalize();
        float radio=caja.extents.y;
        Vector3 punto=parche ? caja.center+normal*.032f+lado*(radio*.68f)+Vector3.up*(radio*.35f)
            : caja.center-normal*.16f+lado*(radio*.42f)+Vector3.up*(radio*.87f);
        Vector3 superficie=parche?normal:(Vector3.up*.9f+lado*.42f).normalized;
        PosturaMusical.Del(jugadorTransform).Solicitar(transform,puestoMusico.position,lado,punto,-puestoMusico.forward,()=>
            GolpePercusion.Tocar(parche?porraManoDerecha:tacoManoIzquierda,jugadorTransform,punto,superficie,
                parche?.35f:.32f,parche?.045f:0f,parche?(System.Action)EmitirSonidoParcheLateral:EmitirSonidoBaseMadera));
    }

    public Transform puestoMusico;
    Transform parcheOpuesto, aroOpuesto;
    void OnDisable() {
        if(jugadorCerca) { jugadorCerca=false; GolpePercusion.Zona(false,transform); EquiparTacosEnManos(false); }
        if(ritmo!=null) { StopCoroutine(ritmo); ritmo=null; }
    }
    void OnDestroy() {
        if(sonidoMadera) Destroy(sonidoMadera);
        if(sonidoParche) Destroy(sonidoParche);
    }

    void EmitirSonidoBaseMadera()
    {
        if (audioBombo == null) return;
        audioBombo.pitch = Random.Range(0.97f, 1.05f);
        golpesBaseMadera++;
        RelatoDelSabedor.Golpe(RelatoDelSabedor.Instrumento.Bombo,0,transform);
        audioBombo.PlayOneShot(sonidoMadera, 0.95f);
    }

    void EmitirSonidoParcheLateral()
    {
        if (audioBombo == null) return;
        audioBombo.pitch = Random.Range(0.93f, 1.05f);
        golpesParcheCuero++;
        RelatoDelSabedor.Golpe(RelatoDelSabedor.Instrumento.Bombo,1,transform);
        audioBombo.PlayOneShot(sonidoParche, 1.0f);
    }

    AudioClip GenerarAudioClipParcheGrave()
    {
        int sampleRate = 44100;
        int length = (int)(sampleRate * 0.72f);
        AudioClip clip = AudioClip.Create("BomboParcheThud", length, 1, sampleRate, false);
        float[] samples = new float[length];

        for (int i = 0; i < length; i++)
        {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-t * 8.5f);
            float freq = 62f * Mathf.Exp(-t * 3.0f);
            float tono = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.85f;
            tono += Mathf.Sin(2f * Mathf.PI * (freq * 1.95f) * t) * 0.25f * Mathf.Exp(-t * 14f);
            samples[i] = tono * env;
        }

        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarAudioClipMaderaAro()
    {
        int sampleRate = 44100;
        int length = (int)(sampleRate * 0.24f);
        AudioClip clip = AudioClip.Create("BomboAroMaderaClick", length, 1, sampleRate, false);
        float[] samples = new float[length];

        for (int i = 0; i < length; i++)
        {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-t * 32.0f);
            float freq = 760f * Mathf.Exp(-t * 3.8f);
            float tono = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.65f;
            tono += Mathf.Sin(2f * Mathf.PI * (freq * 1.58f) * t) * 0.35f;
            float ruido = (Random.value * 2f - 1f) * Mathf.Exp(-t * 65f) * 0.22f;
            samples[i] = (tono + ruido) * env;
        }

        clip.SetData(samples, 0);
        return clip;
    }

    void OnGUI()
    {
        if(AtlasEcoRutas.Abierto) return;
        if (!jugadorCerca) return;

        GUIStyle cajaStyle = new GUIStyle(GUI.skin.box);
        cajaStyle.fontSize = 14;
        cajaStyle.fontStyle = FontStyle.Bold;
        cajaStyle.normal.textColor = new Color(1f, 0.90f, 0.40f);
        cajaStyle.alignment = TextAnchor.MiddleCenter;

        string mensaje = string.Format(@"🥁 GRAN BOMBO CULTURAL - TOQUE TRADICIONAL A DOS MANOS
[1 / Clic Izq / Q] Taco a la Base de Madera (Golpes: {0}) | [2 / Clic Der] Porra al Parche Lateral (Golpes: {1})
[E / Espacio] Ritmo Completo Sincopado (Currulao)",
            golpesBaseMadera, golpesParcheCuero);

        GUI.Box(new Rect(Screen.width / 2 - 420, Screen.height - 120, 840, 58), mensaje, cajaStyle);
    }
}
