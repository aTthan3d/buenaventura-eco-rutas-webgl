using UnityEngine;
using UnityEditor;

public class UbicarEnParqueaderoLibre
{
    [MenuItem("Buenaventura/5. UBICAR JUGADOR AL LADO DE LOS VEHICULOS (SIN BUGS)")]
    public static void UbicarLibre()
    {
        // 1. Desactivar o remover cualquier LimitesEscenario que cause el rebote eterno
        GameObject player = GameObject.Find("aTthanMaximo T");
        if (player == null) player = GameObject.Find("Player");
        if (player == null)
        {
            CharacterController cc = Object.FindAnyObjectByType<CharacterController>();
            if (cc != null) player = cc.gameObject;
        }

        if (player == null)
        {
            Debug.LogError("No se encontro al jugador.");
            return;
        }

        LimitesEscenario limites = player.GetComponent<LimitesEscenario>();
        if (limites != null)
        {
            // Apagar la caja de limites y el respawn agresivo para que no lo teletransporte en bucle
            limites.usarCajaLimites = false;
            limites.alturaMinimaMuerte = -50.0f; // Solo si cae al vacio absoluto
            EditorUtility.SetDirty(limites);
        }

        // Destruir muros invisibles residuales si los hay
        GameObject viejosLimites = GameObject.Find("Limites_Invisibles_Plazoleta");
        if (viejosLimites != null) GameObject.DestroyImmediate(viejosLimites);

        // 2. Buscar exactamente donde esta el suelo del parqueadero o los carros
        Vector3 posSueloParqueo = Vector3.zero;
        bool encontrado = false;

        // Intentar buscar el objeto Piso_Parqueadero o similar
        foreach (var rend in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            string n = rend.name.ToLower();
            if (n.Contains("parque") || (n.Contains("carro") && !n.Contains("chasis")))
            {
                posSueloParqueo = rend.bounds.center;
                posSueloParqueo.y = rend.bounds.max.y; // Justo sobre la superficie
                encontrado = true;
                break;
            }
        }

        // Si no se detecta por nombre, usar coordenadas calculadas en base a la foto:
        // En la foto el edificio esta a la izquierda y la palmera al fondo.
        // Hacia adelante y al costado (+Z o -Z segun rotacion) esta el parqueadero despejado
        Vector3 spawnFinal = encontrado ? (posSueloParqueo + new Vector3(2.5f, 0.5f, 0f)) : new Vector3(8.0f, 0.5f, -14.0f);

        // Disparar un Raycast vertical hacia abajo para que el personaje pise exactamente el suelo firme
        RaycastHit hit;
        if (Physics.Raycast(spawnFinal + Vector3.up * 10f, Vector3.down, out hit, 50f))
        {
            spawnFinal = hit.point + Vector3.up * 0.1f;
            Debug.Log(">> Suelo firme detectado mediante Raycast en: " + spawnFinal);
        }

        // 3. Teletransportar al personaje
        CharacterController charCtrl = player.GetComponent<CharacterController>();
        if (charCtrl != null) charCtrl.enabled = false;

        player.transform.position = spawnFinal;
        player.transform.rotation = Quaternion.Euler(0, 0, 0);

        if (charCtrl != null) charCtrl.enabled = true;

        if (limites != null)
        {
            limites.puntoRespawn = spawnFinal;
        }

        // 4. Ubicar la camara justo detras
        Camera cam = Camera.main;
        if (cam != null)
        {
            ThirdPersonCamera scriptCam = cam.GetComponent<ThirdPersonCamera>();
            if (scriptCam != null)
            {
                scriptCam.target = player.transform;
                scriptCam.distance = 4.5f;
            }
            cam.transform.position = spawnFinal + new Vector3(0, 2.0f, -4.5f);
            cam.transform.LookAt(spawnFinal + new Vector3(0, 1.5f, 0));
        }

        Selection.activeGameObject = player;
        EditorGUIUtility.PingObject(player);

        Debug.Log(">> [LISTO] Personaje liberado y ubicado exactamente sobre el suelo firme de la zona de vehiculos.");
    }
}
