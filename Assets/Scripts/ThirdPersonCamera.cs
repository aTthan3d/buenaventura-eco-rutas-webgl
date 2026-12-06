// =========================================================================================
// PROYECTO: Plazoleta CAN Buenaventura - Experiencia Cultural 3D
// SCRIPT: ThirdPersonCamera.cs
// PROPOSITO: Sistema orbital multicamara que ofrece 4 modos de visualizacion:
//            0: Tercera persona clasica trasera (para exploracion)
//            1: Primera persona subjetiva POV (para inmersion al tocar la marimba)
//            2: Tercera persona frontal (para apreciar al personaje)
//            3: Vista cenital "Ojo de Ave" (para apreciacion urbanistica y arquitectonica)
// =========================================================================================

using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    // -------------------------------------------------------------------------------------
    // VARIABLES DE OBJETIVO Y DISTANCIA
    // -------------------------------------------------------------------------------------
    public Transform target;                  // Transform del personaje u objeto a seguir
    public float distance = 4.2f;             // Distancia en metros que separa la camara del objetivo
    
    [Header("Sensibilidad y Control Orbital")]
    [Range(0.05f, 1.0f)]
    public float mouseSensitivity = 0.35f;    // Sensibilidad calibrada para rotacion agil y fluida
    public float yMinLimit = -15f;            // Limite inferior de inclinacion vertical (evita atravesar el suelo)
    public float yMaxLimit = 60f;             // Limite superior de inclinacion vertical (evita giros imposibles)

    // -------------------------------------------------------------------------------------
    // CONFIGURACION MODO OJO DE AVE (BIRD'S EYE VIEW)
    // -------------------------------------------------------------------------------------
    [Header("Configuracion Ojo de Ave")]
    public float birdEyeDistance = 14.0f;     // Distancia elevada para el plano general panoramico
    public float birdEyePitch = 48.0f;        // Angulo de inclinacion hacia abajo (picado)

    // -------------------------------------------------------------------------------------
    // ESTADO INTERNO DE ROTACION Y MODOS
    // -------------------------------------------------------------------------------------
    private float x = 0.0f;                   // Angulo acumulado de rotacion horizontal (Yaw)
    private float y = 10.0f;                  // Angulo acumulado de rotacion vertical (Pitch)
    
    public int cameraMode = 0; 

    void Awake()
    {
        BuscarTargetSiFalta();
    }

    void Start()
    {
        cameraMode = 0;
        BuscarTargetSiFalta();

        if (target != null)
        {
            x = target.eulerAngles.y;
            y = 10.0f;
            ActualizarPosicionCamara();
        }

        Camera cam = GetComponent<Camera>();
        if (cam != null)
        {
            cam.nearClipPlane = 0.05f; // Evita recorte de geometria cercana o pantalla gris
        }
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void BuscarTargetSiFalta()
    {
        if (target == null)
        {
            GameObject player = GameObject.Find("aTthan_Principal");
            if (player == null) player = GameObject.Find("aTthanMaximo T");
            if (player == null) player = GameObject.Find("Player");
            
            if (player == null)
            {
                CharacterController cc = Object.FindFirstObjectByType<CharacterController>();
                if (cc != null) player = cc.gameObject;
            }
            
            if (player != null)
            {
                target = player.transform;
                Debug.Log(">> [ThirdPersonCamera] Target re-conectado con exito a: " + player.name);
            }
        }
    }

    private bool encuadreMusical;

    void LateUpdate()
    {
        if(AtlasEcoRutas.Abierto) return;
        BuscarTargetSiFalta();
        if (target == null) return;
        if (MenuSeleccionPersonaje.menuActivo) return;

        // 1. Reactivar el bloqueo del cursor al hacer clic dentro de la ventana de juego
        bool clickCapturado = false;
        if (Mouse.current != null && (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame)) clickCapturado = true;
        try { if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) clickCapturado = true; } catch {}

        if (clickCapturado && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // 2. Alternar entre los 4 modos de camara pulsando la tecla C o F5
        bool alternarCamara = false;
        if (Keyboard.current != null && (Keyboard.current.cKey.wasPressedThisFrame || Keyboard.current.f5Key.wasPressedThisFrame)) alternarCamara = true;
        try { if (Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.F5)) alternarCamara = true; } catch {}
        if (alternarCamara)
        {
            cameraMode = (cameraMode + 1) % 4;
        }

        var estacion=GolpePercusion.Estacion;
        if(estacion && cameraMode==0) {
            Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
            Vector3 centro=estacion.position+Vector3.up*.55f;
            Vector3 frente=Vector3.ProjectOnPlane(centro-target.position,Vector3.up).normalized;
            if(frente.sqrMagnitude<.01f) frente=target.forward;
            Vector3 lateral=Vector3.Cross(Vector3.up,frente);
            Vector3 foco=Vector3.Lerp(centro,target.position+Vector3.up,0.23f);
            Vector3 ojo=foco+frente*1.9f+lateral*1.55f+Vector3.up*1.65f;
            float suavidad=1f-Mathf.Exp(-8f*Time.deltaTime);
            transform.position=Vector3.Lerp(transform.position,ojo,suavidad);
            transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(foco-transform.position),suavidad);
            encuadreMusical=true;
            return;
        }
        if(encuadreMusical) {
            encuadreMusical=false;
            Cursor.lockState=CursorLockMode.Locked; Cursor.visible=false;
        }

        // 3. Lectura de movimiento orbital del raton (Soporte dual: Nuevo Input System + Input Clasico)
        float deltaX = 0f;
        float deltaY = 0f;
        float scrollDelta = 0f;

        if (Mouse.current != null)
        {
            Vector2 mDelta = Mouse.current.delta.ReadValue();
            deltaX = mDelta.x;
            deltaY = mDelta.y;
            scrollDelta = Mouse.current.scroll.ReadValue().y;
        }

        try
        {
            float mX = Input.GetAxis("Mouse X");
            float mY = Input.GetAxis("Mouse Y");
            if (Mathf.Abs(deltaX) < 0.001f && Mathf.Abs(mX) > 0.001f) deltaX = mX * 8.0f;
            if (Mathf.Abs(deltaY) < 0.001f && Mathf.Abs(mY) > 0.001f) deltaY = mY * 8.0f;
            float scr = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scrollDelta) < 0.001f && Mathf.Abs(scr) > 0.001f) scrollDelta = scr * 10f;
        }
        catch {}

        if (Mathf.Abs(deltaX) > 0.001f || Mathf.Abs(deltaY) > 0.001f)
        {
            x += deltaX * mouseSensitivity;
            y -= deltaY * mouseSensitivity;
            y = ClampAngle(y, yMinLimit, yMaxLimit);
        }

        if (Mathf.Abs(scrollDelta) > 0.01f)
        {
            distance = Mathf.Clamp(distance - Mathf.Sign(scrollDelta) * 0.5f, 2.0f, 10.0f);
        }

        // 4. Calcular y aplicar las coordenadas matematicas finales de la camara
        ActualizarPosicionCamara();
        
        // 5. Liberar el cursor con Escape
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void ActualizarPosicionCamara()
    {
        if (target == null) return;

        Quaternion rotation = Quaternion.Euler(y, x, 0);
        Vector3 pivot = target.position + new Vector3(0, 1.25f, 0);
        Vector3 position = Vector3.zero;

        // MODO 0: Tercera Persona Tradicional Detras del Personaje
        if (cameraMode == 0)
        {
            Vector3 desiredDir = rotation * new Vector3(0.0f, 0.0f, -1.0f);
            float finalDist = distance;

            // Anticolision: ignora triggers para no recortar dentro de la marimba o kiosko
            RaycastHit hit;
            if (Physics.SphereCast(pivot, 0.16f, desiredDir, out hit, distance, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.transform != target && !hit.transform.IsChildOf(target))
                {
                    finalDist = Mathf.Clamp(hit.distance - 0.20f, 1.2f, distance);
                }
            }

            position = pivot + desiredDir * finalDist;
            transform.rotation = rotation;
            transform.position = position;
        }
        // MODO 1: Primera Persona (POV - Punto de vista a la altura de los ojos)
        else if (cameraMode == 1)
        {
            position = target.position + new Vector3(0, 1.4f, 0) + rotation * new Vector3(0.0f, 0.0f, 0.4f);
            transform.rotation = rotation;
            transform.position = position;
        }
        // MODO 2: Tercera Persona Frontal (Camara enfrentada al personaje)
        else if (cameraMode == 2)
        {
            position = pivot + rotation * new Vector3(0.0f, 0.0f, distance);
            transform.rotation = Quaternion.LookRotation(pivot - position);
            transform.position = position;
        }
        // MODO 3: Vista Cenital "Ojo de Ave" (Panoramica aerea del escenario)
        else if (cameraMode == 3)
        {
            Quaternion birdRot = Quaternion.Euler(birdEyePitch, x, 0);
            position = pivot + birdRot * new Vector3(0.0f, 0.0f, -birdEyeDistance);
            transform.rotation = birdRot;
            transform.position = position;
        }
    }

    static float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360F) angle += 360F;
        if (angle > 360F) angle -= 360F;
        return Mathf.Clamp(angle, min, max);
    }
}
