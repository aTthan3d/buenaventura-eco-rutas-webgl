// =========================================================================================
// PROYECTO: Plazoleta CAN Buenaventura - Experiencia Cultural 3D
// SCRIPT: ThirdPersonMovement.cs
// PROPOSITO: Control integral del personaje: movimiento relativo a la camara, sistema de
//            caminata y sprint, barra de cansancio (estamina), salto con gravedad simulada,
//            interaccion por Raycast con la marimba e interaccion fisica con vehiculos.
// =========================================================================================

using UnityEngine;
using UnityEngine.InputSystem; // API moderna para captura de teclado, mouse y mandos en WebGL

public class ThirdPersonMovement : MonoBehaviour
{
    // -------------------------------------------------------------------------------------
    // REFERENCIAS DE COMPONENTES
    // -------------------------------------------------------------------------------------
    public CharacterController controller;     // Motor fisico de movimiento y colisiones del personaje
    public Transform cameraTransform;         // Referencia a la camara principal para orientar el avance
    public Animator animator;                 // Maquina de estados de animaciones (Mixamo / Avatar)

    // -------------------------------------------------------------------------------------
    // PARAMETROS DE MOVIMIENTO Y FISICAS
    // -------------------------------------------------------------------------------------
    [Header("Configuracion de Movimiento")]
    public float velocidadFija = 3.5f;        // Velocidad regular de caminata en metros por segundo
    public float sprintMultiplier = 2.2f;     // Multiplicador aplicado al correr a maxima velocidad
    private float gravity = -15.0f;           // Aceleracion de la gravedad (valor calibrado para peso natural)
    public float jumpHeight = 2.0f;          // Altura deseada del salto en unidades de Unity (metros)
    
    private float verticalVelocity;           // Velocidad acumulativa en el eje Y (para caidas y saltos)
    private bool isGrounded;                  // Booleano que indica si la base del personaje toca el suelo
    public float turnSmoothTime = 0.05f;      // Tiempo en segundos para completar la rotacion suave
    private float turnSmoothVelocity;         // Variable interna utilizada por la funcion Mathf.SmoothDampAngle
    private float idleTimer = 0f;             // Contador de segundos sin moverse para activar pausas

    // -------------------------------------------------------------------------------------
    // CONTROL DE SALTO E INTERACCION CON MARIMBA
    // -------------------------------------------------------------------------------------
    private bool isJumping = false;           // Estado que indica si se ejecuto la accion de saltar
    private float jumpDelayTimer = 0f;        // Temporizador para sincronizar el despegue con la animacion



    // -------------------------------------------------------------------------------------
    // SISTEMA DE SPRINT (DOBLE TOQUE O SHIFT) Y CANSANCIO (ESTAMINA)
    // -------------------------------------------------------------------------------------
    private float lastDirectionPressTime = 0f;// Marca de tiempo del ultimo toque de una tecla de direccion
    private bool isSprinting = false;          // Bandera que determina si actualmente se encuentra corriendo
    public float maxStamina = 25.0f;           // Capacidad maxima de energia (permite correr ~180-200 metros)
    private float currentStamina;              // Cantidad actual de energia restante en tiempo real
    private bool isExhausted = false;          // Bandera que bloquea el movimiento cuando la energia llega a cero
    private float exhaustTimer = 0f;           // Tiempo que dura el personaje recuperando el aliento

    // Metodo Awake: se ejecuta inmediatamente al instanciarse el objeto antes de Start
    void Awake()
    {
        AutoConectarReferencias();             // Garantizar que ninguna variable publica quede nula
    }

    // Metodo Start: se ejecuta en el primer fotograma activo del juego
    void Start()
    {
        AutoConectarReferencias();             // Doble verificacion de referencias de camara y animador
        currentStamina = maxStamina;           // Inicializar la estamina al 100% de su capacidad
    }

    // Funcion utilitaria ejecutable tanto en ejecucion como desde el menu contextual del editor
    [ContextMenu("Auto Conectar Referencias")]
    public void AutoConectarReferencias()
    {
        // Si no esta asignado en el Inspector, buscar el CharacterController en este mismo GameObject
        if (controller == null) controller = GetComponent<CharacterController>(); if (controller != null) { controller.stepOffset = 0.55f; controller.slopeLimit = 60f; }

        // Si no esta asignado, buscar el componente Animator en este mismo GameObject
        if (animator == null) animator = GetComponent<Animator>();

        // Si existe un Animator, desactivar Root Motion para que las traslaciones sean gobernadas por codigo
        if (animator != null)
        {
            animator.applyRootMotion = false; // Evita que los huesos de las animaciones hundan al personaje en el suelo
        }

        // Si la camara no esta conectada, buscar automaticamente la camara principal activa de la escena
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        // Si el Animator no tiene un Controller asignado, cargarlo dinamicamente desde la carpeta Resources
        if (animator != null && animator.runtimeAnimatorController == null)
        {
            RuntimeAnimatorController rac = Resources.Load<RuntimeAnimatorController>("aTthanMixamoFinal");
            if (rac != null) animator.runtimeAnimatorController = rac;
        }
    }

    /// <summary>
    /// Resetea la inercia vertical acumulada (evita rebotes tipo resorte al teletransportar o reaparecer).
    /// </summary>
    public void ResetearVelocidadVertical()
    {
        verticalVelocity = 0f;
    }

    // Metodo Update: se ejecuta una vez por cada fotograma (frame) renderizado
    PosturaMusical posturaInstrumento;
    void Update()
    {
        // 0. Si el menu de seleccion esta activo, congelar input hasta dar Play
        if (MenuSeleccionPersonaje.menuActivo) return;

        if(!posturaInstrumento) TryGetComponent(out posturaInstrumento);
        if(posturaInstrumento && posturaInstrumento.FijaAlTocar) return;

        // 1. Validar la existencia del controlador de personaje
        if (controller == null)
        {
            controller = GetComponent<CharacterController>();
            if (controller == null) return;    // Si aun no existe, esperar al siguiente fotograma
        }

        // 2. Evaluacion del contacto con el terreno
        isGrounded = controller.isGrounded;    // Leer la propiedad nativa de contacto con colisionadores
        if (isGrounded && verticalVelocity < 0 && !isJumping) 
        { 
            verticalVelocity = -2f;            // Pequena fuerza descendente constante para adherir al suelo
        }

        // 3. Gestion del estado de cansancio / agotamiento
        if (isExhausted)
        {
            exhaustTimer -= Time.deltaTime;    // Reducir el cronometro de descanso segundo a segundo
            if (exhaustTimer <= 0)
            {
                isExhausted = false;           // Finalizar el bloqueo de agotamiento
                currentStamina = maxStamina;   // Restablecer la estamina al valor maximo
            }
            
            // Aplicar gravedad residual mientras el personaje descansa
            verticalVelocity += gravity * Time.deltaTime;
            controller.Move(new Vector3(0, verticalVelocity, 0) * Time.deltaTime);
            return;                            // Interrumpir Update para bloquear el control del jugador mientras descansa
        }

        // 4. Captura de entradas de teclado (WASD, Flechas, Shift, Espacio)
        float horizontal = 0f;                 // Eje X: -1 izquierda, +1 derecha
        float vertical = 0f;                   // Eje Z: -1 atras, +1 adelante

        if (Keyboard.current != null)
        {
            // Deteccion de Doble Toque (Double Tap) para activar carrera (Sprint)
            if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame ||
                Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame ||
                Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame ||
                Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
            {
                // Si la diferencia entre pulsaciones consecutivas es menor a 0.38 segundos, se activa el sprint
                if (Time.time - lastDirectionPressTime < 0.38f)
                {
                    isSprinting = true;
                }
                lastDirectionPressTime = Time.time; // Registrar el tiempo exacto de esta pulsacion
            }

            // Atajo alternativo: sostener la tecla Shift (izquierda o derecha) activa sprint continuo
            if (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed)
            {
                isSprinting = true;
            }

            // Lectura continua de los ejes de desplazamiento
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontal -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontal += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) vertical -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) vertical += 1f;
        }

        // Fallback de compatibilidad con Input clasico
        if (horizontal == 0f && vertical == 0f)
        {
            try
            {
                float hLeg = Input.GetAxisRaw("Horizontal");
                float vLeg = Input.GetAxisRaw("Vertical");
                if (Mathf.Abs(hLeg) > 0.05f) horizontal = hLeg;
                if (Mathf.Abs(vLeg) > 0.05f) vertical = vLeg;
                if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) isSprinting = true;
            }
            catch {}
        }

        // 5. Normalizacion del vector de direccion para evitar mayor velocidad en diagonales
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;
        Vector3 moveDir = Vector3.zero;        // Vector final de desplazamiento espacial

        // 6. Administracion de energia durante el Sprint
        if (isSprinting && direction.magnitude >= 0.1f)
        {
            currentStamina -= Time.deltaTime;  // Consumir energia gradualmente en cada segundo de carrera
            if (currentStamina <= 0)
            {
                isExhausted = true;            // Activar el bloqueo por agotamiento
                exhaustTimer = 3.5f;           // Duracion de la recuperacion en segundos
                isSprinting = false;           // Desactivar la carrera
                if (animator != null) animator.SetTrigger("Tired"); // Disparar la animacion de respiracion pesada
                return;                        // Salir del frame actual
            }
        }
        else
        {
            // Si no esta corriendo, regenerar la energia poco a poco hasta el limite maximo
            if (currentStamina < maxStamina) 
            {
                currentStamina += Time.deltaTime * 2.5f;
            }
        }

        // 7. Calculo de rotacion y direccion alineadas con el punto de vista de la camara
        if (direction.magnitude >= 0.1f)
        {
            idleTimer = 0f;                    // Reiniciar el contador de inactividad
            
            // Calcular el angulo trigonometrico del movimiento segun X y Z
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            
            // Sumar la rotacion horizontal actual de la camara para orientar el frente relativo
            if (cameraTransform != null) targetAngle += cameraTransform.eulerAngles.y;

            // Interpolar suavemente el angulo del personaje para evitar giros bruscos
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f); // Aplicar la nueva rotacion

            // Obtener el vector forward orientado hacia el angulo resultante
            moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            
            // Seleccionar velocidad segun el estado de carrera o caminata
            float currentSpeed = (isSprinting && !isExhausted) ? velocidadFija * sprintMultiplier : (isExhausted ? velocidadFija * 0.85f : velocidadFija);
            moveDir = moveDir.normalized * currentSpeed; // Escalar el vector por la velocidad seleccionada
        }
        else 
        { 
            idleTimer += Time.deltaTime;       // Incrementar tiempo de reposo
            isSprinting = false;               // Cancelar carrera si no hay pulsaciones activas
        }

        // 8. Logica del Salto
        bool saltarPresionado = false;
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) saltarPresionado = true;
        try { if (Input.GetKeyDown(KeyCode.Space)) saltarPresionado = true; } catch {}

        if (saltarPresionado && !GolpePercusion.EnZona && isGrounded && !isJumping)
        {
            if (animator != null) animator.SetTrigger("Jump"); // Disparar la animacion de salto
            idleTimer = 0f;                    // Reiniciar el contador de reposo
            isJumping = true;                  // Marcar bandera de salto
            jumpDelayTimer = 0.05f;            // Retardo para coordinar el despegue con la flexion de rodillas
        }

        // 9. Ejecucion del impulso vertical tras el retardo
        if (isJumping)
        {
            jumpDelayTimer -= Time.deltaTime;
            if (jumpDelayTimer <= 0) 
            { 
                // Formula de cinematica: v = sqrt(altura * -2 * gravedad)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity); 
                isJumping = false;             // Resetear bandera de preparacion
            }
        }

        // 11. Sincronizacion de parametros del Animator para transiciones suaves
        if (animator != null)
        {
            // La variable Speed en el Animator gobierna la transicion entre Idle, Walk y Run
            float animSpeed = direction.magnitude * (isSprinting ? 2.0f : 0.8f);
            animator.SetFloat("Speed", animSpeed);
            animator.SetFloat("IdleTime", idleTimer); // Para animaciones de descanso secundario
        }

        // 13. Aplicacion final de la gravedad y ejecucion del movimiento en el CharacterController
        verticalVelocity += gravity * Time.deltaTime; // Sumar la aceleracion gravitatoria
        moveDir.y = verticalVelocity;                 // Asignar el componente vertical al vector total
        controller.Move(moveDir * Time.deltaTime);    // Desplazar el personaje en el espacio tridimensional
    }

    // 14. Deteccion de colisiones solidas con obstaculos y vehiculos en el escenario
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Notificar al componente del automovil para reproducir sonido de golpe o bocina
        CarContact car = hit.collider.GetComponentInParent<CarContact>();
        if (car != null)
        {
            car.OnPlayerContact();             // Invocar evento de impacto sonoro
        }

        // Obtener el Rigidbody del objeto colisionado si lo tiene
        Rigidbody body = hit.collider.attachedRigidbody;

        // Si el objeto es cinematico o no tiene rigidbody, se comporta como pared inamovible
        if (body == null || body.isKinematic) return;

        // No aplicar empuje sobre el suelo o superficies debajo de los pies
        if (hit.moveDirection.y < -0.3f) return;

        // Calcular la direccion del empuje horizontal
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
        if (pushDir.magnitude < 0.1f) return;

        // Aplicar fuerza proporcional segun si el personaje camina o corre
        float pushPower = isSprinting ? 220.0f : 90.0f;
        body.AddForce(pushDir * pushPower, ForceMode.Force);
    }
}
