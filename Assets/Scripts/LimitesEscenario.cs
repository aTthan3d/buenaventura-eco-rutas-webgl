using UnityEngine;

/// <summary>
/// Sistema de limites y seguridad para Buenaventura.
/// - Evita que el personaje camine por el mar.
/// - Si cae al mar (Y < -0.35m), reaparece de inmediato en el punto seguro mas cercano
///   (en el muelle al lado de la lancha que puede manejar, o en la orilla de la isla) para que no haya ningun bug.
/// </summary>
public class LimitesEscenario : MonoBehaviour
{
    [Header("Deteccion de Caida al Mar")]
    public float nivelAguaRespawn = -0.85f; // Nivel donde el personaje realmente cae al mar (agua esta a -1.06m)
    public float alturaMinimaMuerte = -20.0f;

    [Header("Compatibilidad con Scripts Anteriores")]
    public bool usarCajaLimites = false;
    public Vector3 centroLimites = Vector3.zero;
    public Vector3 tamanoLimites = new Vector3(200f, 50f, 200f);
    public Vector3 puntoRespawn = new Vector3(80.0f, 0.25f, 66.5f);

    [Header("Puntos Seguros de Reaparicion")]
    // 1. Muelle continental junto a la lancha manejable
    public Vector3 puntoLanchaContinente = new Vector3(80.0f, 0.25f, 66.5f);
    // 2. Orilla de la Isla del Bombo
    public Vector3 puntoIslaBombo = new Vector3(88.5f, 0.25f, 20.5f);
    // 3. Inicio del muelle continental
    public Vector3 puntoMuelleInicio = new Vector3(55.0f, 0.25f, 20.0f);

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null)
        {
            controller = GetComponentInParent<CharacterController>();
        }
    }

    void LateUpdate()
    {
        // Si el personaje esta a bordo de una lancha navegando, no intervenir
        if (transform.parent != null && transform.parent.name.ToLower().Contains("lancha"))
        {
            return;
        }

        Vector3 pos = transform.position;

        // 1. Si cae al vacio absoluto por debajo de -3.0m, reaparecer siempre
        if (pos.y < -3.0f)
        {
            ReaparecerEnPuntoMasCercano(pos);
            return;
        }

        // 2. Deteccion inteligente de suelo firme (muelles, arena, pasto, tarima de la isla)
        // Permite recorrer con 100% de libertad toda la isla (playa a Y=-1.12m y pasto a Y=-0.42m)
        bool sobreTierraFirme = false;
        if (Physics.Raycast(pos + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 2.5f))
        {
            string colName = hit.collider.gameObject.name.ToLower();
            if (!colName.Contains("oceano") && !colName.Contains("water") && !colName.Contains("agua"))
            {
                sobreTierraFirme = true;
            }
        }

        // Si esta pisando tierra firme en cualquier parte de la isla o muelles, no interrumpir
        if (sobreTierraFirme)
        {
            return;
        }

        // 3. Solo si NO tiene tierra firme bajo sus pies y su altura llega al agua (Y < -1.25m), cayo al mar
        if (pos.y < -1.25f)
        {
            ReaparecerEnPuntoMasCercano(pos);
        }
    }

    public void ReaparecerEnPuntoMasCercano(Vector3 puntoCaida)
    {
        Vector2 pos2D = new Vector2(puntoCaida.x, puntoCaida.z);

        // 0. Plazoleta CAN (Centro de la plaza principal frente a la tarima)
        Vector3 puntoPlazoleta = new Vector3(23.46f, 0.20f, 6.0f);

        // 1. Muelle continental junto a la lancha que vamos a manejar (X ~ 76, Z ~ 65.5)
        Vector3 puntoMuelleLanchaContinente = new Vector3(76.0f, 0.35f, 65.55f);

        // 2. Zona frontal del muelle continental (Plazoleta CAN) (X ~ 55, Z ~ 20)
        Vector3 puntoMuelleFrontal = new Vector3(55.0f, 0.35f, 20.0f);

        // 3. Isla del Bombo - meseta verde firme (X=84, Y=-0.30m, Z=20.87m)
        Vector3 puntoIsla = new Vector3(84.0f, -0.30f, 20.87f);

        // Seleccionar con precision el punto seguro que este MAS CERCA horizontalmente al punto de caida
        Vector3 puntoOptimo = puntoPlazoleta;
        float menorDist = Vector2.Distance(pos2D, new Vector2(puntoPlazoleta.x, puntoPlazoleta.z));

        float distMuelleFrontal = Vector2.Distance(pos2D, new Vector2(puntoMuelleFrontal.x, puntoMuelleFrontal.z));
        if (distMuelleFrontal < menorDist)
        {
            menorDist = distMuelleFrontal;
            puntoOptimo = puntoMuelleFrontal;
        }

        float distLanchaContinente = Vector2.Distance(pos2D, new Vector2(puntoMuelleLanchaContinente.x, puntoMuelleLanchaContinente.z));
        if (distLanchaContinente < menorDist)
        {
            menorDist = distLanchaContinente;
            puntoOptimo = puntoMuelleLanchaContinente;
        }

        float distIsla = Vector2.Distance(pos2D, new Vector2(puntoIsla.x, puntoIsla.z));
        if (distIsla < menorDist)
        {
            menorDist = distIsla;
            puntoOptimo = puntoIsla;
        }

        foreach (var muelle in FindObjectsByType<MuelleEco>(FindObjectsSortMode.None))
        {
            Vector3 sitio = muelle.transform.position;
            float distancia = Vector2.Distance(pos2D, new Vector2(sitio.x, sitio.z));
            if (distancia < menorDist)
            {
                menorDist = distancia;
                puntoOptimo = sitio;
            }
        }

        // Teletransportar con seguridad apagando temporalmente el CharacterController
        if (controller != null) controller.enabled = false;
        transform.position = puntoOptimo;

        // Resetear la velocidad vertical acumulada para eliminar cualquier rebote
        ThirdPersonMovement mov = GetComponent<ThirdPersonMovement>();
        if (mov != null)
        {
            mov.ResetearVelocidadVertical();
        }

        if (controller != null) controller.enabled = true;

        Debug.Log(">> [LimitesEscenario] Caida al mar: El personaje reaparecio seguro en tierra firme en " + puntoOptimo);
    }
}
