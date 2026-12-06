using UnityEngine;
using UnityEditor;

public class ConfigurarLanchasYRespawn : Editor
{
    [MenuItem("Buenaventura/Configurar Lancha Retorno y Respawn Definitivo")]
    public static void Configurar()
    {
        Debug.Log(">>> [INICIO CONFIGURACION DEFINITIVA LANCHA RETORNO Y RESPAWN] <<<");

        // 1. Cargar la malla de la lancha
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

        // 2. Desactivar el objeto anidado viejo dentro de 'f'
        GameObject lanchaViejaEnF = GameObject.Find("Plazoleta_CAN_v2/f/Lancha_Rapida_Retorno_Isla");
        if (lanchaViejaEnF != null)
        {
            lanchaViejaEnF.SetActive(false);
            EditorUtility.SetDirty(lanchaViejaEnF);
            Debug.Log("[OK] Lancha vieja dentro de 'f' desactivada para que no interfiera.");
        }

        // 3. Crear o actualizar la raiz LIMPIA en la escena a nivel del mar
        Vector3 posMar = new Vector3(55.56f, -1.06f, -0.91f);
        GameObject raizRetorno = GameObject.Find("/Lancha_Rapida_Retorno_Isla");
        if (raizRetorno == null)
        {
            raizRetorno = new GameObject("Lancha_Rapida_Retorno_Isla");
        }

        raizRetorno.transform.SetParent(null);
        raizRetorno.transform.position = posMar; // Nivel del agua (-1.06m)
        raizRetorno.transform.rotation = Quaternion.Euler(0f, 90f, 0f); // Nivelada y orientada
        raizRetorno.transform.localScale = Vector3.one;

        // Rigidbody nivelado al mar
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

        BoxCollider bc = raizRetorno.GetComponent<BoxCollider>();
        if (bc == null) bc = raizRetorno.AddComponent<BoxCollider>();
        bc.size = new Vector3(3.2f, 1.4f, 6.2f);
        bc.center = new Vector3(0f, 0.4f, 0f);

        BoatBobbing bb = raizRetorno.GetComponent<BoatBobbing>();
        if (bb == null) bb = raizRetorno.AddComponent<BoatBobbing>();
        bb.amplitudAltura = 0.07f;
        bb.velocidadAltura = 1.3f;
        bb.amplitudBalanceoRoll = 2.0f;
        bb.amplitudCabeceoPitch = 1.2f;
        bb.ActualizarPosicionBase(posMar, raizRetorno.transform.rotation);

        ControladorLanchaJugador ctrl = raizRetorno.GetComponent<ControladorLanchaJugador>();
        if (ctrl == null) ctrl = raizRetorno.AddComponent<ControladorLanchaJugador>();
        ctrl.esLanchaDeRetorno = true;
        ctrl.velocidadMaxima = 14f;
        ctrl.aceleracion = 8f;

        // Hijo visual
        Transform hijoVis = raizRetorno.transform.Find("Lancha_Visual_Modelo");
        if (hijoVis == null)
        {
            GameObject nuevoVis = new GameObject("Lancha_Visual_Modelo");
            hijoVis = nuevoVis.transform;
            hijoVis.SetParent(raizRetorno.transform, false);
        }

        hijoVis.localPosition = new Vector3(0f, 0f, -2.34f);
        hijoVis.localRotation = Quaternion.Euler(-90f, -90f, 0f);
        hijoVis.localScale = Vector3.one;

        MeshFilter mf = hijoVis.GetComponent<MeshFilter>();
        if (mf == null) mf = hijoVis.gameObject.AddComponent<MeshFilter>();
        if (lanchaMesh != null)
        {
            mf.sharedMesh = lanchaMesh;
            mf.sharedMesh.bounds = new Bounds(Vector3.zero, new Vector3(40f, 40f, 40f));
        }

        MeshRenderer mr = hijoVis.GetComponent<MeshRenderer>();
        if (mr == null) mr = hijoVis.gameObject.AddComponent<MeshRenderer>();
        mr.sharedMaterial = matLancha;
        mr.enabled = true;
        mr.allowOcclusionWhenDynamic = false;

        EditorUtility.SetDirty(hijoVis.gameObject);
        EditorUtility.SetDirty(raizRetorno);
        Debug.Log("[OK] Lancha_Rapida_Retorno_Isla creada en la raiz de la escena a Y=-1.06m (nivel del mar exacto).");

        // 4. Configurar colisionadores del oceano como Triggers
        GameObject oceanoCanal = GameObject.Find("Oceano_Pacifico_Canal.001");
        if (oceanoCanal != null)
        {
            MeshCollider mc = oceanoCanal.GetComponent<MeshCollider>();
            if (mc != null) mc.isTrigger = true;
            EditorUtility.SetDirty(oceanoCanal);
            Debug.Log("[OK] MeshCollider de Oceano_Pacifico_Canal.001 configurado como Trigger.");
        }

        GameObject planoAgua = GameObject.Find("Plano_Soporte_Agua_Segura");
        if (planoAgua != null)
        {
            BoxCollider bcAgua = planoAgua.GetComponent<BoxCollider>();
            if (bcAgua != null) bcAgua.isTrigger = true;
            EditorUtility.SetDirty(planoAgua);
            Debug.Log("[OK] BoxCollider de Plano_Soporte_Agua_Segura configurado como Trigger.");
        }

        // 5. Configurar LimitesEscenario en aTthan_Principal
        GameObject jugador = GameObject.Find("aTthan_Principal");
        if (jugador != null)
        {
            LimitesEscenario limites = jugador.GetComponent<LimitesEscenario>();
            if (limites == null) limites = jugador.AddComponent<LimitesEscenario>();
            limites.nivelAguaRespawn = -0.35f;
            limites.puntoLanchaContinente = new Vector3(80.0f, 0.25f, 66.5f);
            limites.puntoIslaBombo = new Vector3(88.5f, 0.25f, 20.5f);
            limites.puntoMuelleInicio = new Vector3(55.0f, 0.25f, 20.0f);
            EditorUtility.SetDirty(jugador);
            Debug.Log("[OK] LimitesEscenario configurado con respawn inteligente ante caida al mar.");
        }

        // Guardar escena
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();

        AssetDatabase.SaveAssets();
        Debug.Log(">>> [COMPLETADO CON EXITO] CAMBIOS GUARDADOS EN SampleScene_v2.unity <<<");
    }
}
