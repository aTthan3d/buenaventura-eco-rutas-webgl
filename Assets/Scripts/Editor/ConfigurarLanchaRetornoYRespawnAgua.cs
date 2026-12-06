using UnityEngine;
using UnityEditor;

public class ConfigurarLanchaRetornoYRespawnAgua : Editor
{
    [MenuItem("Buenaventura/Reparar Lancha Retorno y Respawn de Agua")]
    public static void Reparar()
    {
        Debug.Log(">>> [INICIO] CONFIGURANDO LANCHA DE RETORNO Y RESPAWN DE AGUA <<<");

        // =========================================================================
        // 1. REPARAR LANCHA RAPIDA DE RETORNO (x=55.56, y=-1.06, z=-0.91)
        // =========================================================================
        // Buscar si existe dentro de f o suelta en la escena
        GameObject lanchaRetornoVieja = GameObject.Find("Lancha_Rapida_Retorno_Isla");
        Vector3 posNivelMar = new Vector3(55.56f, -1.06f, -0.91f);

        // Cargar malla original de la lancha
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

        GameObject raizRetorno = null;
        if (lanchaRetornoVieja != null)
        {
            // Desempaquetar y sacar de f para evitar heredar rotacion X=270 que la elevaba 10m en el aire
            if (PrefabUtility.IsPartOfPrefabInstance(lanchaRetornoVieja))
            {
                PrefabUtility.UnpackPrefabInstance(
                    PrefabUtility.GetOutermostPrefabInstanceRoot(lanchaRetornoVieja),
                    PrefabUnpackMode.Completely,
                    InteractionMode.AutomatedAction
                );
            }

            lanchaRetornoVieja.transform.SetParent(null, true);
            raizRetorno = lanchaRetornoVieja;
        }
        else
        {
            raizRetorno = new GameObject("Lancha_Rapida_Retorno_Isla");
        }

        raizRetorno.name = "Lancha_Rapida_Retorno_Isla";
        raizRetorno.transform.position = posNivelMar; // A nivel del mar exacto (-1.06m)
        raizRetorno.transform.rotation = Quaternion.Euler(0f, 90f, 0f); // Horizontal sobre el agua mirando a lo largo del canal
        raizRetorno.transform.localScale = Vector3.one;

        // Remover colisionadores mesh viejos que esten rotados
        var mcList = raizRetorno.GetComponents<MeshCollider>();
        foreach (var mc in mcList) DestroyImmediate(mc);

        // Remover MeshFilter y MeshRenderer de la raiz (deben ir en el hijo visual)
        var mfRoot = raizRetorno.GetComponent<MeshFilter>();
        if (mfRoot != null) DestroyImmediate(mfRoot);
        var mrRoot = raizRetorno.GetComponent<MeshRenderer>();
        if (mrRoot != null) DestroyImmediate(mrRoot);

        // Configurar Rigidbody fisico estable a nivel del mar
        Rigidbody rb = raizRetorno.GetComponent<Rigidbody>();
        if (rb == null) rb = raizRetorno.AddComponent<Rigidbody>();
        rb.mass = 1400f;
        rb.linearDamping = 1.2f;
        rb.angularDamping = 2.0f;
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.isKinematic = true;

        // BoxCollider de la lancha
        BoxCollider boxCol = raizRetorno.GetComponent<BoxCollider>();
        if (boxCol == null) boxCol = raizRetorno.AddComponent<BoxCollider>();
        boxCol.size = new Vector3(3.2f, 1.4f, 6.2f);
        boxCol.center = new Vector3(0f, 0.4f, 0f);

        // BoatBobbing calibrado al nivel del mar (evita que se eleve al darle play)
        BoatBobbing bobbing = raizRetorno.GetComponent<BoatBobbing>();
        if (bobbing == null) bobbing = raizRetorno.AddComponent<BoatBobbing>();
        bobbing.amplitudAltura = 0.07f;
        bobbing.velocidadAltura = 1.3f;
        bobbing.amplitudBalanceoRoll = 2.0f;
        bobbing.amplitudCabeceoPitch = 1.2f;
        bobbing.ActualizarPosicionBase(posNivelMar, raizRetorno.transform.rotation);

        // Controlador de Navegacion
        ControladorLanchaJugador ctrl = raizRetorno.GetComponent<ControladorLanchaJugador>();
        if (ctrl == null) ctrl = raizRetorno.AddComponent<ControladorLanchaJugador>();
        ctrl.esLanchaDeRetorno = true;
        ctrl.velocidadMaxima = 14f;
        ctrl.aceleracion = 8f;

        // Hijo visual con la malla y material náutico de doble cara
        Transform hijoVisual = raizRetorno.transform.Find("Lancha_Visual_Modelo");
        if (hijoVisual == null)
        {
            GameObject nuevoVis = new GameObject("Lancha_Visual_Modelo");
            hijoVisual = nuevoVis.transform;
            hijoVisual.SetParent(raizRetorno.transform, false);
        }

        hijoVisual.localPosition = new Vector3(0f, 0f, -2.34f);
        hijoVisual.localRotation = Quaternion.Euler(-90f, -90f, 0f);
        hijoVisual.localScale = Vector3.one;

        MeshFilter mf = hijoVisual.GetComponent<MeshFilter>();
        if (mf == null) mf = hijoVisual.gameObject.AddComponent<MeshFilter>();
        if (lanchaMesh != null)
        {
            mf.sharedMesh = lanchaMesh;
            mf.sharedMesh.bounds = new Bounds(Vector3.zero, new Vector3(40f, 40f, 40f));
        }

        MeshRenderer mr = hijoVisual.GetComponent<MeshRenderer>();
        if (mr == null) mr = hijoVisual.gameObject.AddComponent<MeshRenderer>();
        mr.sharedMaterial = matLancha;
        mr.enabled = true;
        mr.allowOcclusionWhenDynamic = false;

        EditorUtility.SetDirty(hijoVisual.gameObject);
        EditorUtility.SetDirty(raizRetorno);
        Debug.Log("[OK] Lancha de retorno fijada a nivel del mar (Y=-1.06m) y desvinculada de transformaciones deformadas.");

        // =========================================================================
        // 2. ELIMINAR COLISION SOLIDA DEL MAR (EVITA CAMINAR SOBRE EL AGUA)
        // =========================================================================
        // A) Oceano Pacifico Canal
        GameObject oceanoObj = GameObject.Find("Oceano_Pacifico_Canal.001");
        if (oceanoObj != null)
        {
            MeshCollider mcOceano = oceanoObj.GetComponent<MeshCollider>();
            if (mcOceano != null)
            {
                // Convertir en Trigger o destruir el collider solido
                mcOceano.isTrigger = true;
                EditorUtility.SetDirty(oceanoObj);
                Debug.Log("[OK] Collider de Oceano_Pacifico_Canal.001 convertido en Trigger (ya no es solido).");
            }
        }

        // B) Plano Soporte Agua Segura
        GameObject planoAgua = GameObject.Find("Plano_Soporte_Agua_Segura");
        if (planoAgua != null)
        {
            BoxCollider bcPlano = planoAgua.GetComponent<BoxCollider>();
            if (bcPlano != null)
            {
                bcPlano.isTrigger = true; // No permite caminar sobre el agua
                EditorUtility.SetDirty(planoAgua);
                Debug.Log("[OK] Plano_Soporte_Agua_Segura convertido en Trigger.");
            }
        }

        // =========================================================================
        // 3. ACTUALIZAR LimitesEscenario PARA RESPAWN INTELIGENTE EN AGUA
        // =========================================================================
        GameObject playerObj = GameObject.Find("aTthan_Principal");
        if (playerObj != null)
        {
            LimitesEscenario limites = playerObj.GetComponent<LimitesEscenario>();
            if (limites == null) limites = playerObj.AddComponent<LimitesEscenario>();

            limites.alturaMinimaMuerte = -0.35f; // Si cae al agua (Y < -0.35m), respawn inmediato
            EditorUtility.SetDirty(playerObj);
            Debug.Log("[OK] LimitesEscenario configurado con deteccion de caida al agua a Y <= -0.35m.");
        }

        // Guardar escena
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();

        AssetDatabase.SaveAssets();
        Debug.Log(">>> [COMPLETADO CON EXITO] CAMBIOS GUARDADOS EN SampleScene_v2.unity <<<");
    }
}
