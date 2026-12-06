using UnityEngine;
using UnityEditor;

public class ConfigurarExperienciaCompleta : Editor
{
    [MenuItem("Buenaventura/Aplicar Ajustes Definitivos V2")]
    public static void AplicarTodo()
    {
        Debug.Log(">>> [INICIO] APLICANDO CONFIGURACION COMPLETA BUENAVENTURA V2 <<<");

        // -------------------------------------------------------------
        // 1. REPARAR LANCHA RAPIDA DE RETORNO (x=55.56, y=-1.06, z=-0.91)
        // -------------------------------------------------------------
        GameObject lanchaRetorno = GameObject.Find("Lancha_Rapida_Retorno_Isla");
        Vector3 posMarRetorno = new Vector3(55.56f, -1.06f, -0.91f);

        Mesh lanchaMesh = null;
        var subAssets = AssetDatabase.LoadAllAssetsAtPath("Assets/Plazoleta_CAN_v2.fbx");
        foreach (var a in subAssets)
        {
            if (a is Mesh m && m.name == "Lancha_Rapida_Jugador_Continente")
            {
                lanchaMesh = m;
                break;
            }
        }

        Material matLancha = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Mat_Lancha_Rapida.mat");

        if (lanchaRetorno != null)
        {
            // Desempaquetar y mover fuera de 'f'
            if (PrefabUtility.IsPartOfPrefabInstance(lanchaRetorno))
            {
                PrefabUtility.UnpackPrefabInstance(
                    PrefabUtility.GetOutermostPrefabInstanceRoot(lanchaRetorno),
                    PrefabUnpackMode.Completely,
                    InteractionMode.AutomatedAction
                );
            }

            lanchaRetorno.transform.SetParent(null, true);
        }
        else
        {
            lanchaRetorno = new GameObject("Lancha_Rapida_Retorno_Isla");
        }

        lanchaRetorno.name = "Lancha_Rapida_Retorno_Isla";
        lanchaRetorno.transform.position = posMarRetorno;
        lanchaRetorno.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        lanchaRetorno.transform.localScale = Vector3.one;

        // Limpiar MeshCollider o MeshFilter en la raiz
        foreach (var mc in lanchaRetorno.GetComponents<MeshCollider>()) DestroyImmediate(mc);
        var mfR = lanchaRetorno.GetComponent<MeshFilter>();
        if (mfR != null) DestroyImmediate(mfR);
        var mrR = lanchaRetorno.GetComponent<MeshRenderer>();
        if (mrR != null) DestroyImmediate(mrR);

        // Rigidbody nivelado al mar
        Rigidbody rbRetorno = lanchaRetorno.GetComponent<Rigidbody>();
        if (rbRetorno == null) rbRetorno = lanchaRetorno.AddComponent<Rigidbody>();
        rbRetorno.mass = 1400f;
        rbRetorno.linearDamping = 1.2f;
        rbRetorno.angularDamping = 2.0f;
        rbRetorno.useGravity = false;
        rbRetorno.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rbRetorno.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rbRetorno.interpolation = RigidbodyInterpolation.Interpolate;
        rbRetorno.isKinematic = true;

        BoxCollider bcRetorno = lanchaRetorno.GetComponent<BoxCollider>();
        if (bcRetorno == null) bcRetorno = lanchaRetorno.AddComponent<BoxCollider>();
        bcRetorno.size = new Vector3(3.2f, 1.4f, 6.2f);
        bcRetorno.center = new Vector3(0f, 0.4f, 0f);

        BoatBobbing bbRetorno = lanchaRetorno.GetComponent<BoatBobbing>();
        if (bbRetorno == null) bbRetorno = lanchaRetorno.AddComponent<BoatBobbing>();
        bbRetorno.amplitudAltura = 0.07f;
        bbRetorno.velocidadAltura = 1.3f;
        bbRetorno.ActualizarPosicionBase(posMarRetorno, lanchaRetorno.transform.rotation);

        ControladorLanchaJugador ctrlRetorno = lanchaRetorno.GetComponent<ControladorLanchaJugador>();
        if (ctrlRetorno == null) ctrlRetorno = lanchaRetorno.AddComponent<ControladorLanchaJugador>();
        ctrlRetorno.esLanchaDeRetorno = true;

        // Hijo visual
        Transform visRetorno = lanchaRetorno.transform.Find("Lancha_Visual_Modelo");
        if (visRetorno == null)
        {
            GameObject nuevoVis = new GameObject("Lancha_Visual_Modelo");
            visRetorno = nuevoVis.transform;
            visRetorno.SetParent(lanchaRetorno.transform, false);
        }
        visRetorno.localPosition = new Vector3(0f, 0f, -2.34f);
        visRetorno.localRotation = Quaternion.Euler(-90f, -90f, 0f);
        visRetorno.localScale = Vector3.one;

        MeshFilter mfVis = visRetorno.GetComponent<MeshFilter>();
        if (mfVis == null) mfVis = visRetorno.gameObject.AddComponent<MeshFilter>();
        if (lanchaMesh != null)
        {
            mfVis.sharedMesh = lanchaMesh;
            mfVis.sharedMesh.bounds = new Bounds(Vector3.zero, new Vector3(40f, 40f, 40f));
        }

        MeshRenderer mrVis = visRetorno.GetComponent<MeshRenderer>();
        if (mrVis == null) mrVis = visRetorno.gameObject.AddComponent<MeshRenderer>();
        mrVis.sharedMaterial = matLancha;
        mrVis.enabled = true;
        mrVis.allowOcclusionWhenDynamic = false;

        EditorUtility.SetDirty(visRetorno.gameObject);
        EditorUtility.SetDirty(lanchaRetorno);
        Debug.Log("[OK] Lancha de retorno fijada y nivelada en el mar a Y = -1.06m.");

        // -------------------------------------------------------------
        // 2. DESACTIVAR COLISION SOLIDA DEL AGUA (NO CAMINAR POR EL MAR)
        // -------------------------------------------------------------
        GameObject oceanoObj = GameObject.Find("Oceano_Pacifico_Canal.001");
        if (oceanoObj != null)
        {
            MeshCollider mc = oceanoObj.GetComponent<MeshCollider>();
            if (mc != null) mc.isTrigger = true;
            EditorUtility.SetDirty(oceanoObj);
        }

        GameObject planoAgua = GameObject.Find("Plano_Soporte_Agua_Segura");
        if (planoAgua != null)
        {
            BoxCollider bc = planoAgua.GetComponent<BoxCollider>();
            if (bc != null) bc.isTrigger = true;
            EditorUtility.SetDirty(planoAgua);
        }
        Debug.Log("[OK] Colisionadores del mar configurados como Trigger (el personaje no camina sobre el agua).");

        // -------------------------------------------------------------
        // 3. SEGURIDAD DEL PERSONAJE: RESPAWN INMEDIATO EN TIERRA / LANCHA
        // -------------------------------------------------------------
        GameObject playerObj = GameObject.Find("aTthan_Principal");
        if (playerObj != null)
        {
            LimitesEscenario limites = playerObj.GetComponent<LimitesEscenario>();
            if (limites == null) limites = playerObj.AddComponent<LimitesEscenario>();
            limites.nivelAguaRespawn = -0.35f;
            limites.puntoLanchaContinente = new Vector3(80.0f, 0.25f, 66.5f);
            limites.puntoIslaBombo = new Vector3(88.5f, 0.25f, 20.5f);
            limites.puntoMuelleInicio = new Vector3(55.0f, 0.25f, 20.0f);
            EditorUtility.SetDirty(playerObj);
            Debug.Log("[OK] LimitesEscenario configurado para respawnear en la lancha/orilla mas cercana.");
        }

        // -------------------------------------------------------------
        // 4. BALLENA YUBARTA COLOSAL (Y=-24m a Y=+23m)
        // -------------------------------------------------------------
        GameObject ballenaColosal = GameObject.Find("Ballena_Yubarta_Colosal");
        if (ballenaColosal != null)
        {
            WhaleBreachController wbc = ballenaColosal.GetComponent<WhaleBreachController>();
            if (wbc != null)
            {
                wbc.posicionBaseAgua = new Vector3(68.5f, -24.0f, 32.0f);
                wbc.profundidadFondo = -24.0f;
                wbc.alturaBreachMax = 23.0f;
                wbc.radioOrbitaX = 5.0f;
                wbc.radioOrbitaZ = 7.0f;
                EditorUtility.SetDirty(ballenaColosal);
            }
        }

        // Guardar escena activa
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();

        AssetDatabase.SaveAssets();
        Debug.Log(">>> [COMPLETADO CON EXITO] CAMBIOS GUARDADOS DEFINITIVAMENTE EN SampleScene_v2.unity <<<");
    }
}
