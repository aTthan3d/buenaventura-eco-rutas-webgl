using UnityEngine;
using UnityEditor;

public class ConfigurarSpawnYLimites
{
    [MenuItem("Buenaventura/5. Reubicar Jugador en Parqueadero y Expandir Limites")]
    public static void ReubicarYExpandir()
    {
        // 1. Eliminar muros invisibles viejos que encerraban al personaje
        GameObject viejosLimites = GameObject.Find("Limites_Invisibles_Plazoleta");
        if (viejosLimites != null)
        {
            GameObject.DestroyImmediate(viejosLimites);
            Debug.Log(">> Muros invisibles viejos eliminados.");
        }

        // 2. Buscar al Jugador
        GameObject player = GameObject.Find("aTthanMaximo T");
        if (player == null) player = GameObject.Find("Player");
        if (player == null)
        {
            CharacterController cc = Object.FindFirstObjectByType<CharacterController>();
            if (cc != null) player = cc.gameObject;
        }

        if (player == null)
        {
            Debug.LogError("No se encontro al jugador en la escena.");
            return;
        }

        // 3. Posicionar al jugador AFUERA, justo en la entrada de la zona de vehiculos / parqueadero
        // Coordenadas seguras al aire libre en la plazoleta de vehiculos
        Vector3 posParqueadero = new Vector3(8.0f, 1.0f, -10.0f);

        CharacterController charCtrl = player.GetComponent<CharacterController>();
        if (charCtrl != null) charCtrl.enabled = false;

        player.transform.position = posParqueadero;
        player.transform.rotation = Quaternion.Euler(0, 0, 0); // Mirando hacia la plazoleta y el mural

        if (charCtrl != null) charCtrl.enabled = true;

        // 4. Ajustar el script LimitesEscenario con un rango MUCHO MAS AMPLIO y libre
        LimitesEscenario limites = player.GetComponent<LimitesEscenario>();
        if (limites != null)
        {
            limites.centroLimites = new Vector3(0f, 5f, -14f);
            limites.tamanoLimites = new Vector3(80f, 40f, 70f); // Rango gigante para que camine por toda la plazoleta
            limites.puntoRespawn = posParqueadero;
            limites.alturaMinimaMuerte = -4.0f;
            limites.usarCajaLimites = false; // Desactivar caja de bloqueo para permitir libertad total
            EditorUtility.SetDirty(limites);
        }

        // 5. Ajustar la camara para que quede apuntando al jugador en su nueva posicion
        Camera cam = Camera.main;
        if (cam != null)
        {
            ThirdPersonCamera scriptCam = cam.GetComponent<ThirdPersonCamera>();
            if (scriptCam != null)
            {
                scriptCam.target = player.transform;
                scriptCam.distance = 4.5f;
            }
            cam.transform.position = posParqueadero + new Vector3(0, 2.0f, -4.5f);
            cam.transform.LookAt(posParqueadero + new Vector3(0, 1.5f, 0));
        }

        Selection.activeGameObject = player;
        EditorGUIUtility.PingObject(player);

        Debug.Log(">> ¡JUGADOR REUBICADO! Ahora inicia afuera en la zona de vehiculos con libertad total de movimiento.");
    }
}
