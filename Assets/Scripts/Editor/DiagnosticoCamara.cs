using UnityEngine;
using UnityEditor;

public class DiagnosticoCamara
{
    [MenuItem("Buenaventura/4. REPARAR Y ENFOCAR CAMARA AL JUGADOR AHORA")]
    public static void RepararCamara()
    {
        // 1. Buscar a la Camara Principal
        Camera cam = Camera.main;
        if (cam == null)
        {
            cam = Object.FindFirstObjectByType<Camera>();
        }

        if (cam == null)
        {
            Debug.LogError(">> [ERROR] No existe ninguna Camera en la escena. Creando una nueva MainCamera...");
            GameObject nuevaCam = new GameObject("Main Camera");
            nuevaCam.tag = "MainCamera";
            cam = nuevaCam.AddComponent<Camera>();
            nuevaCam.AddComponent<AudioListener>();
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
            Debug.LogError(">> [ERROR] No se encontro al jugador (aTthanMaximo T o CharacterController) en la escena.");
            return;
        }

        Debug.Log(">> Jugador detectado en: " + player.name + " | Posicion: " + player.transform.position);

        // 3. Asegurar componente ThirdPersonCamera en la camara
        ThirdPersonCamera scriptCam = cam.GetComponent<ThirdPersonCamera>();
        if (scriptCam == null)
        {
            scriptCam = cam.gameObject.AddComponent<ThirdPersonCamera>();
        }

        // Asignar el target directamente y serializarlo
        scriptCam.target = player.transform;
        scriptCam.distance = 4.5f;
        scriptCam.cameraMode = 0; // Tercera persona atras por defecto

        // 4. Asegurar que ThirdPersonMovement en el jugador tenga la camara asignada
        ThirdPersonMovement mov = player.GetComponent<ThirdPersonMovement>();
        if (mov != null)
        {
            mov.cameraTransform = cam.transform;
            EditorUtility.SetDirty(mov);
        }

        // 5. Posicionar la camara inmediatamente detras del jugador
        Vector3 posAtras = player.transform.position + (player.transform.rotation * new Vector3(0, 2.0f, -4.5f));
        cam.transform.position = posAtras;
        cam.transform.LookAt(player.transform.position + new Vector3(0, 1.5f, 0));

        EditorUtility.SetDirty(scriptCam);
        EditorUtility.SetDirty(cam.gameObject);

        // Seleccionar la camara para que el usuario la vea en el Inspector
        Selection.activeGameObject = cam.gameObject;
        EditorGUIUtility.PingObject(cam.gameObject);

        Debug.Log(">> ¡CAMARA REPARADA Y ENFOCADA! El Target ha sido asignado permanentemente a: " + player.name);
    }
}
