using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SetupSceneV2
{
    [MenuItem("Tools/Setup V2 Scene")]
    public static void ExecuteSetup()
    {
        Debug.Log("[SetupSceneV2] Eliminando definitivamente GameObjects de camaras intrusas...");

        var activeScene = EditorSceneManager.GetActiveScene();
        if (activeScene.path != "Assets/Scenes/SampleScene_v2.unity")
        {
            activeScene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene_v2.unity");
        }

        // 1. DESTRUIR TOTALMENTE LOS GAMEOBJECTS DE CAMARAS INTRUSAS
        Camera[] allCams = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int destroyed = 0;
        foreach (Camera c in allCams)
        {
            if (c != null && c.gameObject != null && c.gameObject.name != "Main Camera")
            {
                string cName = c.gameObject.name;
                Object.DestroyImmediate(c.gameObject);
                destroyed++;
                Debug.Log("[SetupSceneV2] GameObject de camara intrusa destruido: '" + cName + "'");
            }
        }
        Debug.Log("[SetupSceneV2] Total GameObjects de camaras intrusas destruidos: " + destroyed);

        // 2. ASEGURAR QUE PLAZOLETA CAN V2 ESTE EN (0,0,0)
        GameObject v2 = GameObject.Find("Plazoleta_CAN_v2");
        if (v2 != null)
        {
            v2.transform.position = Vector3.zero;
            v2.transform.rotation = Quaternion.identity;
            v2.transform.localScale = Vector3.one;
        }

        // 3. DESACTIVAR OBJETOS VIEJOS DE LA V1
        string[] viejos = new string[] { "Plazoleta_CAN_Buenaventura", "Marimba_Cultural_3D", "Altillo_Jugador", "Piso Pasillo" };
        foreach (string v in viejos)
        {
            GameObject obj = GameObject.Find(v);
            if (obj != null) obj.SetActive(false);
        }

        // 4. POSICIONAR AL JUGADOR aTthan EN LA PLAZA FRENTE A LA TARIMA MIRANDO HACIA ELLA
        GameObject player = GameObject.Find("aTthan_Principal");
        if (player != null)
        {
            player.SetActive(true);
            // Ubicado de frente a la tarima (a 2 metros de distancia, sobre la explanada de la plaza)
            player.transform.position = new Vector3(23.46f, 0.20f, 6.0f);
            player.transform.rotation = Quaternion.Euler(0f, 180f, 0f); // Mirando hacia la marimba (hacia Z=2.39)

            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = true;
                cc.stepOffset = 0.4f;
                cc.slopeLimit = 45f;
            }

            ThirdPersonMovement tpm = player.GetComponent<ThirdPersonMovement>();
            if (tpm != null)
            {
                tpm.enabled = true;
                tpm.AutoConectarReferencias();
            }
        }

        // 5. CONFIGURAR LA MARIMBA 2.0
        GameObject marimba2 = GameObject.Find("Marimba_Cultural_2.0");
        if (marimba2 == null) marimba2 = new GameObject("Marimba_Cultural_2.0");
        marimba2.transform.position = new Vector3(23.46f, 0.85f, 2.39f);
        marimba2.transform.rotation = Quaternion.identity;
        marimba2.SetActive(true);

        BoxCollider boxCol = marimba2.GetComponent<BoxCollider>();
        if (boxCol == null) boxCol = marimba2.AddComponent<BoxCollider>();
        boxCol.isTrigger = true;
        boxCol.size = new Vector3(4.5f, 2.5f, 4.5f);
        boxCol.center = new Vector3(0f, 0.3f, 0f);

        AudioSource audioSrc = marimba2.GetComponent<AudioSource>();
        if (audioSrc == null) audioSrc = marimba2.AddComponent<AudioSource>();
        AudioClip clipFolk = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Rumba Marimbera.mp3");
        if (clipFolk != null) audioSrc.clip = clipFolk;
        audioSrc.loop = true;
        audioSrc.playOnAwake = true;
        audioSrc.spatialBlend = 0.7f;
        audioSrc.minDistance = 2.0f;
        audioSrc.maxDistance = 25.0f;
        audioSrc.volume = 0.85f;

        ControladorMarimbaCultural ctrl = marimba2.GetComponent<ControladorMarimbaCultural>();
        if (ctrl == null) ctrl = marimba2.AddComponent<ControladorMarimbaCultural>();
        ctrl.musicaAmbiente = audioSrc;
        ctrl.distanciaSilenciar = 3.5f;
        ctrl.distanciaReanudar = 5.0f;

        // 6. CALIBRAR MAIN CAMERA - TERCERA PERSONA DIRECTA
        GameObject mainCam = GameObject.Find("Main Camera");
        if (mainCam != null)
        {
            mainCam.tag = "MainCamera";
            Camera cam = mainCam.GetComponent<Camera>();
            if (cam != null)
            {
                cam.enabled = true;
                cam.depth = 10;
                cam.nearClipPlane = 0.2f;
                cam.farClipPlane = 1000f;
                cam.clearFlags = CameraClearFlags.Skybox;
            }

            // Ubicada detras del jugador en la direccion en que mira (Z=6 + 3.5 = 9.5)
            mainCam.transform.position = new Vector3(23.46f, 1.8f, 9.5f);
            mainCam.transform.rotation = Quaternion.Euler(10f, 180f, 0f);

            ThirdPersonCamera tpc = mainCam.GetComponent<ThirdPersonCamera>();
            if (tpc == null) tpc = mainCam.AddComponent<ThirdPersonCamera>();
            tpc.enabled = true;
            tpc.target = player != null ? player.transform : null;
            tpc.distance = 3.5f;
            tpc.cameraMode = 0;
            tpc.mouseSensitivity = 0.10f;
            tpc.yMinLimit = -10f;
            tpc.yMaxLimit = 55f;
            tpc.BuscarTargetSiFalta();
        }

        // 7. GUARDAR
        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);
        Debug.Log("[SetupSceneV2] ¡Escena calibrada y guardada sin camaras intrusas!");
    }
}
