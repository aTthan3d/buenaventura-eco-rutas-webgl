using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Sistema interactivo de navegacion maritima para la Lancha Rapida del Pacifico.
/// - La lancha se mueve UNICAMENTE cuando el personaje sube a ella.
/// - Al abordar, activa automaticamente Camara POV en primera persona o permite alternar a 3ra persona con [C] / [V].
/// - Vision con raton 360 grados y desplazamiento estilo personaje (WASD relativo a la vista).
/// - Colisiones fisicas reales continuas contra la madera del muelle y la ballena.
/// - Al desembarcar, la lancha permanece exactamente donde el jugador la dejo.
/// </summary>
public class ControladorLanchaJugador : MonoBehaviour
{
    public enum ModoCamaraLancha
    {
        POV_PrimeraPersona,      // Camara en el timon de la lancha con vista 360
        TerceraPersona_Lancha,   // Camara exterior panoramica detras de la embarcacion
        TerceraPersona_Jugador   // Camara libre / jugador
    }

    [Header("Parametros de Navegacion")]
    public float velocidadMaxima = 14f;
    public float aceleracion = 8f;
    public float velocidadGiro = 4.5f;
    public float distanciaInteraccion = 5.5f;
    public float mouseSensitivity = 0.12f;

    [Header("Modo de Camara a Bordo")]
    public ModoCamaraLancha modoCamara = ModoCamaraLancha.POV_PrimeraPersona;
    public float distanciaChaseCam = 6.8f;
    public float alturaChaseCam = 2.4f;

    [Header("Destino Autopiloto Opcional")]
    public Transform muelleDestino;
    public bool esLanchaDeRetorno = false;

    [Header("Estado Interno")]
    public bool jugadorAbordo = false;
    public static ControladorLanchaJugador AlMando { get; private set; }
    static int ultimoCambio = -1;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReiniciarMando(){ AlMando=null; ultimoCambio=-1; }
    private bool enPilotoAutomatico = false;
    private float velocidadActual = 0f;

    // Componentes de Fisica y Audio
    private Rigidbody rb;
    private BoxCollider colisionador;
    private BoatBobbing bobbingScript;
    private AudioSource motorAudio;

    // Referencias del Jugador y Camara
    private Transform jugadorTransform;
    private CharacterController jugadorController;
    private MonoBehaviour jugadorMovementScript;

    private Camera camaraPrincipal;
    private ThirdPersonCamera thirdPersonCameraScript;
    private Transform puntoVistaPOV;

    // Angulos orbitales de camara
    private float camYaw = 0f;
    private float camPitch = 8f;

    void Awake()
    {
        ConfigurarFisicasLancha();
        ConfigurarPuntoPOV();
    }

    void Start()
    {
        bobbingScript = GetComponent<BoatBobbing>();
        ConfigurarAudioMotor();
        BuscarJugadorYCamara();
        AutoConfigurarDestinos();

        // Al iniciar, la lancha esta amarrada / quieta (NO se mueve sola)
        if (rb != null)
        {
            if (!rb.isKinematic) rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    void ConfigurarFisicasLancha()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        rb.mass = 1400f;
        rb.linearDamping = 1.2f;
        rb.angularDamping = 2.0f;
        rb.useGravity = false; // Mantiene el nivel de flotacion sobre el mar
        rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        colisionador = GetComponent<BoxCollider>();
        if (colisionador == null) colisionador = gameObject.AddComponent<BoxCollider>();
        if(colisionador.size==Vector3.one) colisionador.size = new Vector3(3.2f, 1.4f, 6.2f);
        colisionador.isTrigger=false;colisionador.enabled=true;
    }

    void ConfigurarPuntoPOV()
    {
        puntoVistaPOV = transform.Find("PuntoVistaPOV");
        if (puntoVistaPOV == null)
        {
            GameObject povObj = new GameObject("PuntoVistaPOV");
            puntoVistaPOV = povObj.transform;
            puntoVistaPOV.SetParent(transform, false);
            // Altura a nivel de ojos del timonel mirando hacia la proa
            puntoVistaPOV.localPosition = new Vector3(0f, 1.35f, 0.35f);
            puntoVistaPOV.localRotation = Quaternion.identity;
        }
    }

    void ConfigurarAudioMotor()
    {
        motorAudio = gameObject.GetComponent<AudioSource>();
        if (motorAudio == null) motorAudio = gameObject.AddComponent<AudioSource>();
        motorAudio.loop = true;
        motorAudio.spatialBlend = 0.5f;
        motorAudio.minDistance = 6f;
        motorAudio.maxDistance = 80f;
    }

    void BuscarJugadorYCamara()
    {
        if (jugadorTransform == null)
        {
            GameObject jugadorObj = GameObject.Find("aTthan_Principal");
            if (jugadorObj != null)
            {
                jugadorTransform = jugadorObj.transform;
                jugadorController = jugadorObj.GetComponent<CharacterController>();
                Component[] comps = jugadorObj.GetComponents<MonoBehaviour>();
                foreach (var c in comps)
                {
                    if (c != null && c.GetType().Name == "ThirdPersonMovement")
                    {
                        jugadorMovementScript = c as MonoBehaviour;
                        break;
                    }
                }
            }
        }

        if (camaraPrincipal == null)
        {
            camaraPrincipal = Camera.main;
            if (camaraPrincipal != null)
            {
                thirdPersonCameraScript = camaraPrincipal.GetComponent<ThirdPersonCamera>();
            }
        }
    }

    void AutoConfigurarDestinos()
    {
        if (muelleDestino == null)
        {
            string nombreBuscado = esLanchaDeRetorno ? "Plataforma_Embarcadero_Lancha" : "Tarima_Isla_Zona_Bombo";
            GameObject targetObj = GameObject.Find(nombreBuscado);
            if (targetObj != null) muelleDestino = targetObj.transform;
        }
    }

    void Update()
    {
        BuscarJugadorYCamara();
        if (jugadorTransform == null) return;

        float distanciaAlJugador = Vector3.Distance(transform.position, jugadorTransform.position);
        Keyboard keyboard = Keyboard.current;

        // 1. Interaccion de Abordar / Desembarcar con tecla [E]
        if (keyboard != null && keyboard.eKey.wasPressedThisFrame) Interactuar();

        // 2. Control de Camaras y Atajos a bordo
        if (jugadorAbordo)
        {
            // Alternar modos de camara con teclas [C] o [V]
            if (keyboard != null && (keyboard.cKey.wasPressedThisFrame || keyboard.vKey.wasPressedThisFrame))
            {
                AlternarModoCamara();
            }

            // Alternar piloto automatico con [Espacio]
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
            {
                enPilotoAutomatico = !enPilotoAutomatico;
            }

        }
    }

    private Transform leftUpLeg, rightUpLeg, leftLeg, rightLeg, leftArm, rightArm;
    private bool bonesInicializados = false;

    void InicializarHuesos()
    {
        if (jugadorTransform == null) return;
        Transform[] bones = jugadorTransform.GetComponentsInChildren<Transform>();
        foreach (var b in bones)
        {
            string n = b.name.ToLower();
            if (n.Contains("leftupleg")) leftUpLeg = b;
            else if (n.Contains("rightupleg")) rightUpLeg = b;
            else if (n.Contains("leftleg") && !n.Contains("up")) leftLeg = b;
            else if (n.Contains("rightleg") && !n.Contains("up")) rightLeg = b;
            else if (n.Contains("leftarm") && !n.Contains("fore")) leftArm = b;
            else if (n.Contains("rightarm") && !n.Contains("fore")) rightArm = b;
        }
        bonesInicializados = true;
    }

    void AplicarPosturaSentado()
    {
        if (!bonesInicializados) InicializarHuesos();

        // Flexionar muslos hacia adelante (~70 grados)
        if (leftUpLeg != null) leftUpLeg.localRotation *= Quaternion.Euler(-70f, 0f, 0f);
        if (rightUpLeg != null) rightUpLeg.localRotation *= Quaternion.Euler(-70f, 0f, 0f);

        // Doblar rodillas hacia abajo (~75 grados)
        if (leftLeg != null) leftLeg.localRotation *= Quaternion.Euler(75f, 0f, 0f);
        if (rightLeg != null) rightLeg.localRotation *= Quaternion.Euler(75f, 0f, 0f);

        // Brazos hacia adelante sujetando el timon
        if (leftArm != null) leftArm.localRotation *= Quaternion.Euler(-25f, 15f, 0f);
        if (rightArm != null) rightArm.localRotation *= Quaternion.Euler(-25f, -15f, 0f);
    }

    void LateUpdate()
    {
        if (jugadorAbordo)
        {
            ActualizarCamaraActiva();
            AplicarPosturaSentado();
        }
    }

    void AlternarModoCamara()
    {
        int totalModos = System.Enum.GetValues(typeof(ModoCamaraLancha)).Length;
        modoCamara = (ModoCamaraLancha)(((int)modoCamara + 1) % totalModos);

        if (modoCamara == ModoCamaraLancha.TerceraPersona_Jugador && thirdPersonCameraScript != null)
        {
            thirdPersonCameraScript.enabled = true;
            thirdPersonCameraScript.target = transform;
        }
        else
        {
            if (thirdPersonCameraScript != null) thirdPersonCameraScript.enabled = false;
        }

        Debug.Log(">> [Lancha] Modo de Camara cambiado a: " + modoCamara);
    }

    void FixedUpdate()
    {
        if (!jugadorAbordo)
        {
            if (rb != null && !rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.isKinematic = true;
            }
            return;
        }

        // Conduccion activa con fisicas de colision
        if (enPilotoAutomatico)
        {
            EjecutarPilotoAutomaticoFisico();
        }
        else
        {
            ControlEstiloPersonajeFisico();
        }
    }

    void SubirALancha()
    {
        if(AlMando || ultimoCambio==Time.frameCount)return;
        AlMando=this;ultimoCambio=Time.frameCount;
        jugadorAbordo = true;
        enPilotoAutomatico = false;
        velocidadActual = 0f;

        // Activar fisicas dinamicas
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
        }

        if (bobbingScript != null) bobbingScript.estaEnUso = true;

        // Desactivar movimiento y colisiones del personaje a pie
        if (jugadorController != null) jugadorController.enabled = false;
        if (jugadorMovementScript != null) jugadorMovementScript.enabled = false;

        // Apagar animacion de correr/caminar de inmediato para que quede sentado
        if (jugadorTransform != null)
        {
            Animator anim = jugadorTransform.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetFloat("Speed", 0f);
                anim.SetFloat("IdleTime", 0f);
                anim.ResetTrigger("Jump");
                anim.ResetTrigger("Tired");
                anim.Play("Idle", 0, 0f);
            }
        }

        // Ubicar al personaje sentado en el asiento del timonel
        jugadorTransform.SetParent(transform);
        jugadorTransform.localPosition = new Vector3(0f, 0.12f, -0.52f);
        jugadorTransform.localRotation = Quaternion.identity;

        // Iniciar orientacion de camara alineada con la proa
        camYaw = transform.eulerAngles.y;
        camPitch = 8f;
        modoCamara = ModoCamaraLancha.POV_PrimeraPersona;

        if (thirdPersonCameraScript != null) thirdPersonCameraScript.enabled = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (motorAudio != null)
        {
            motorAudio.pitch = 0.85f;
            motorAudio.Play();
        }

        Debug.Log(">> [Lancha] Jugador a bordo. Modo POV activado. Presiona [C] para cambiar de camara.");
    }

    void Desembarcar()
    {
        if(AlMando!=this)return;
        var muelle=MuelleEco.Cercano(transform.position);
        if(FindFirstObjectByType<MuelleEco>() && !muelle) return;
        AlMando=null;ultimoCambio=Time.frameCount;
        jugadorAbordo = false;
        enPilotoAutomatico = false;
        velocidadActual = 0f;

        if (rb != null)
        {
            if (!rb.isKinematic) rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        if (motorAudio != null) motorAudio.Stop();

        // IMPORTANTE: Fijar la nueva posicion base de la lancha para que no regrese al muelle inicial
        if (bobbingScript != null)
        {
            bobbingScript.ActualizarPosicionBase(transform.position, transform.rotation);
            bobbingScript.estaEnUso = false;
        }

        // Restaurar camara de tercera persona al personaje
        if (thirdPersonCameraScript != null)
        {
            thirdPersonCameraScript.enabled = true;
            thirdPersonCameraScript.target = jugadorTransform;
        }

        if (camaraPrincipal != null)
        {
            camaraPrincipal.transform.SetParent(null);
        }

        // Desacoplar al jugador de la lancha
        jugadorTransform.SetParent(null);

        // Resetear animador a Idle al desembarcar
        if (jugadorTransform != null)
        {
            Animator anim = jugadorTransform.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetFloat("Speed", 0f);
                anim.SetFloat("IdleTime", 0f);
                anim.Play("Idle", 0, 0f);
            }
        }

        Vector3 puntoDesembarque = muelle ? muelle.transform.position : CalcularPuntoDesembarqueSeguro();

        if (jugadorController != null)
        {
            jugadorController.enabled = false;
            jugadorTransform.position = puntoDesembarque;
            jugadorController.stepOffset = 0.55f; // Permite caminar libremente por toda la isla
            jugadorController.slopeLimit = 60.0f;
            jugadorController.enabled = true;
        }
        else
        {
            jugadorTransform.position = puntoDesembarque;
        }

        if (jugadorMovementScript != null)
        {
            jugadorMovementScript.enabled = true;
            ThirdPersonMovement tpm = jugadorMovementScript as ThirdPersonMovement;
            if (tpm != null) tpm.ResetearVelocidadVertical();
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log(">> [Lancha] Jugador desembarco exitosamente en punto seguro: " + puntoDesembarque);
    }

    Vector3 CalcularPuntoDesembarqueSeguro()
    {
        Vector3 posActual = transform.position;

        // 1. Si la lancha esta en la zona de la Isla del Bombo (cerca de X=91.89, Z=20.87)
        float distAIsla = Vector2.Distance(new Vector2(posActual.x, posActual.z), new Vector2(91.89f, 20.87f));
        if (distAIsla < 28.0f)
        {
            // Desembarcar en el pasto firme de la isla a Y=-0.30m (suelo a -0.42m), al aire libre fuera de la caseta
            return new Vector3(84.0f, -0.30f, 20.87f);
        }

        // 2. Si la lancha esta en el muelle de embarque continental (Z > 45)
        if (posActual.z > 45.0f)
        {
            return new Vector3(76.0f, 0.35f, 65.55f);
        }

        // 3. Muelle frontal continental
        return new Vector3(55.0f, 0.35f, 20.0f);
    }

    void ActualizarCamaraActiva()
    {
        if (camaraPrincipal == null) return;

        // Lectura de raton para rotacion orbital 360
        Mouse mouse = Mouse.current;
        if (mouse != null)
        {
            Vector2 delta = mouse.delta.ReadValue();
            camYaw += delta.x * mouseSensitivity;
            camPitch -= delta.y * mouseSensitivity;
            camPitch = Mathf.Clamp(camPitch, -25f, 55f);
        }

        switch (modoCamara)
        {
            case ModoCamaraLancha.POV_PrimeraPersona:
                if (puntoVistaPOV != null)
                {
                    camaraPrincipal.transform.position = puntoVistaPOV.position;
                    camaraPrincipal.transform.rotation = Quaternion.Euler(camPitch, camYaw, 0f);
                }
                break;

            case ModoCamaraLancha.TerceraPersona_Lancha:
                // Camara exterior panoramica detras de la embarcacion
                Quaternion rotCam = Quaternion.Euler(camPitch, camYaw, 0f);
                Vector3 offsetDetras = rotCam * new Vector3(0f, alturaChaseCam, -distanciaChaseCam);
                Vector3 targetPos = transform.position + offsetDetras;
                camaraPrincipal.transform.position = Vector3.Lerp(camaraPrincipal.transform.position, targetPos, Time.deltaTime * 12f);
                camaraPrincipal.transform.LookAt(transform.position + Vector3.up * 1.0f);
                break;

            case ModoCamaraLancha.TerceraPersona_Jugador:
                // Vista estandar siguiendo al conductor
                break;
        }
    }

    Vector3 VelocidadSegura(Vector3 velocidad){
        float paso=velocidad.magnitude*Time.fixedDeltaTime;
        if(paso<.0001f)return Vector3.zero;
        if(rb.SweepTest(velocidad.normalized,out var impacto,paso+.12f,QueryTriggerInteraction.Ignore)){
            velocidadActual=0;
            return velocidad.normalized*Mathf.Max(0,impacto.distance-.12f)/Time.fixedDeltaTime;
        }
        return velocidad;
    }

    void ControlEstiloPersonajeFisico()
    {
        Keyboard keyboard = Keyboard.current;
        float inputAvance = 0f;
        float inputLateral = 0f;

        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) inputAvance += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) inputAvance -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) inputLateral += 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) inputLateral -= 1f;
        }

        // Vector de orientacion horizontal de la camara
        Vector3 camFwd = Quaternion.Euler(0f, camYaw, 0f) * Vector3.forward;
        Vector3 camRight = Quaternion.Euler(0f, camYaw, 0f) * Vector3.right;

        // Direccion de movimiento solicitada relativa a la vision del raton
        Vector3 direccionDeseada = (camFwd * inputAvance + camRight * inputLateral).normalized;

        if (direccionDeseada.sqrMagnitude > 0.01f)
        {
            velocidadActual = Mathf.MoveTowards(velocidadActual, velocidadMaxima, aceleracion * Time.fixedDeltaTime);

            // Orientar la proa de la lancha suavemente hacia donde mira la camara/raton
            Quaternion rotDeseada = Quaternion.LookRotation(camFwd);
            rb.MoveRotation(Quaternion.Slerp(transform.rotation, rotDeseada, Time.fixedDeltaTime * velocidadGiro));

            // Velocidad fisica continua: colisiona con el muelle y con la ballena mediante PhysX
            Vector3 velocidadFisica = transform.forward * (inputAvance * velocidadActual) + transform.right * (inputLateral * velocidadActual * 0.45f);
            velocidadFisica.y = 0f;
            rb.linearVelocity = VelocidadSegura(velocidadFisica);
        }
        else
        {
            velocidadActual = Mathf.MoveTowards(velocidadActual, 0f, (aceleracion * 1.6f) * Time.fixedDeltaTime);
            Vector3 velResidual = transform.forward * velocidadActual;
            velResidual.y = 0f;
            rb.linearVelocity = VelocidadSegura(velResidual);
        }

        if (motorAudio != null)
        {
            motorAudio.pitch = Mathf.Lerp(0.85f, 1.45f, velocidadActual / velocidadMaxima);
        }
    }

    void EjecutarPilotoAutomaticoFisico()
    {
        if (muelleDestino == null) AutoConfigurarDestinos();
        if (muelleDestino == null) return;

        Vector3 objetivo = muelleDestino.position;
        objetivo.y = transform.position.y;

        Vector3 direccion = (objetivo - transform.position).normalized;
        float distanciaRestante = Vector3.Distance(transform.position, objetivo);

        if (distanciaRestante > 6.0f)
        {
            Quaternion rotDeseada = Quaternion.LookRotation(direccion);
            rb.MoveRotation(Quaternion.Slerp(transform.rotation, rotDeseada, Time.fixedDeltaTime * 3.5f));

            velocidadActual = Mathf.MoveTowards(velocidadActual, velocidadMaxima, aceleracion * Time.fixedDeltaTime);
            Vector3 vel = transform.forward * velocidadActual;
            vel.y = 0f;
            rb.linearVelocity = VelocidadSegura(vel);

            camYaw = transform.eulerAngles.y;
        }
        else
        {
            velocidadActual = Mathf.MoveTowards(velocidadActual, 0f, aceleracion * Time.fixedDeltaTime);
            rb.linearVelocity = Vector3.zero;
            if (velocidadActual <= 0.1f) enPilotoAutomatico = false;
        }

        if (motorAudio != null)
        {
            motorAudio.pitch = Mathf.Lerp(0.85f, 1.35f, velocidadActual / velocidadMaxima);
        }
    }

    public void Interactuar(){
        if(!jugadorTransform || ultimoCambio==Time.frameCount || MenuSeleccionPersonaje.menuActivo || AtlasEcoRutas.Abierto || EstacionPercusionCosta.EnUso)return;
        if(AlMando==this)Desembarcar();
        else if(!AlMando && Vector3.Distance(transform.position,jugadorTransform.position)<=distanciaInteraccion && EsLaMasCercana())SubirALancha();
    }
    bool EsLaMasCercana(){
        float distancia=(transform.position-jugadorTransform.position).sqrMagnitude;
        foreach(var otra in FindObjectsByType<ControladorLanchaJugador>(FindObjectsSortMode.None)){
            if(otra==this || !otra.isActiveAndEnabled)continue;
            float d=(otra.transform.position-jugadorTransform.position).sqrMagnitude;
            if(d<=otra.distanciaInteraccion*otra.distanciaInteraccion &&
                (d<distancia || (d==distancia && string.CompareOrdinal(otra.name,name)<0)))return false;
        }
        return true;
    }
    void OnGUI()
    {
        if(AtlasEcoRutas.Abierto) return;
        if (jugadorTransform == null) return;
        float dist = Vector3.Distance(transform.position, jugadorTransform.position);

        GUIStyle cajaStyle = new GUIStyle(GUI.skin.box);
        cajaStyle.fontSize = 14;
        cajaStyle.fontStyle = FontStyle.Bold;
        cajaStyle.normal.textColor = Color.yellow;
        cajaStyle.alignment = TextAnchor.MiddleCenter;

        if (!AlMando && dist <= distanciaInteraccion && EsLaMasCercana())
        {
            string texto = esLanchaDeRetorno ?
                "🛥️ [E] Abordar Lancha Rapida - Retorno al Continente" :
                "🛥️ [E] Abordar Lancha Rapida (Camaras Multiples [C/V] y Manejo 360)";
            GUI.Box(new Rect(Screen.width / 2 - 290, Screen.height - 110, 580, 48), texto, cajaStyle);
        }
        else if (jugadorAbordo)
        {
            string nombreModo = modoCamara switch
            {
                ModoCamaraLancha.POV_PrimeraPersona => "POV 1RA PERSONA (TIMON)",
                ModoCamaraLancha.TerceraPersona_Lancha => "3RA PERSONA EXTERIOR (LANCHA)",
                _ => "3RA PERSONA ESTANDAR"
            };

            string estadoPiloto = enPilotoAutomatico ? " [PILOTO AUTO ACTIVO]" : "";
            string info = string.Format(@"🚤 LANCHA RAPIDA DEL PACIFICO - MODO: {0}{1}
[W/S] Acelerar / Reversa | [Raton] Vision 360 | [C / V] Alternar Camara | [Espacio] Piloto Auto | [E] Desembarcar",
                nombreModo, estadoPiloto);
            GUI.Box(new Rect(Screen.width / 2 - 380, Screen.height - 120, 760, 58), info, cajaStyle);
        }
    }
}
