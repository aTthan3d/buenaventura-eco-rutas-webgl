using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class AplicarAjustesDefinitivosV2 : Editor
{
    [MenuItem("Buenaventura/Aplicar Todo Definitivo V2")]
    public static void AplicarTodo()
    {
        Debug.Log("=================================================================");
        Debug.Log(">>> INICIANDO APLICACION DEFINITIVA DE AJUSTES BUENAVENTURA V2 <<<");
        Debug.Log("=================================================================");

        // 1. CARGAR MALLA Y CONFIGURAR MATERIAL DE DOBLE CARA (_Cull = 0)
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

        if (lanchaMesh == null)
        {
            Debug.LogError("No se encontro la malla 'Lancha_Rapida_Jugador_Continente' en Plazoleta_CAN_v2.fbx");
            return;
        }

        // Ampliar bounds de la malla compartida para que NINGUNA camara la cullee jamas
        lanchaMesh.bounds = new Bounds(Vector3.zero, new Vector3(80f, 80f, 80f));

        // Material con Doble Cara (Two-Sided) para que sea 100% visible desde cualquier angulo y camara
        Material matLancha = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Mat_Lancha_Rapida.mat");
        if (matLancha == null)
        {
            matLancha = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            matLancha.name = "Mat_Lancha_Rapida";
            matLancha.color = new Color(0.96f, 0.96f, 0.98f);
            AssetDatabase.CreateAsset(matLancha, "Assets/Materials/Mat_Lancha_Rapida.mat");
        }

        matLancha.SetFloat("_Cull", 0); // 0 = Off (Doble cara)
        matLancha.doubleSidedGI = true;
        EditorUtility.SetDirty(matLancha);
        Debug.Log("[1/5] Material Mat_Lancha_Rapida configurado con Doble Cara (_Cull = 0).");

        // 2. CONFIGURAR LANCHA DEL CONTINENTE (LANCHA DEL JUGADOR)
        GameObject lanchaContinente = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (lanchaContinente != null)
        {
            lanchaContinente.transform.position = new Vector3(80.17f, -1.06f, 67.54f);
            lanchaContinente.transform.rotation = Quaternion.Euler(0f, 205f, 0f);

            Rigidbody rbC = lanchaContinente.GetComponent<Rigidbody>();
            if (rbC == null) rbC = lanchaContinente.AddComponent<Rigidbody>();
            rbC.mass = 1400f;
            rbC.linearDamping = 1.2f;
            rbC.angularDamping = 2.0f;
            rbC.useGravity = false;
            rbC.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            rbC.isKinematic = true;

            BoatBobbing bbC = lanchaContinente.GetComponent<BoatBobbing>();
            if (bbC == null) bbC = lanchaContinente.AddComponent<BoatBobbing>();
            bbC.ActualizarPosicionBase(new Vector3(80.17f, -1.06f, 67.54f), Quaternion.Euler(0f, 205f, 0f));
            bbC.estaEnUso = false;

            Transform visC = lanchaContinente.transform.Find("Lancha_Visual_Modelo");
            if (visC == null)
            {
                GameObject g = new GameObject("Lancha_Visual_Modelo");
                visC = g.transform;
                visC.SetParent(lanchaContinente.transform, false);
            }

            visC.localPosition = new Vector3(0f, 0f, -2.34f);
            visC.localRotation = Quaternion.Euler(-90f, -90f, 0f);
            visC.localScale = Vector3.one;

            MeshFilter mfC = visC.GetComponent<MeshFilter>();
            if (mfC == null) mfC = visC.gameObject.AddComponent<MeshFilter>();
            mfC.sharedMesh = lanchaMesh;

            MeshRenderer mrC = visC.GetComponent<MeshRenderer>();
            if (mrC == null) mrC = visC.gameObject.AddComponent<MeshRenderer>();
            mrC.sharedMaterial = matLancha;
            mrC.enabled = true;

            EditorUtility.SetDirty(visC.gameObject);
            EditorUtility.SetDirty(lanchaContinente);
            Debug.Log("[2/5] Lancha_Rapida_Jugador_Continente configurada perfectamente.");
        }

        // 3. CONFIGURAR LANCHA DE RETORNO EN LA ISLA
        // Desactivar cualquier objeto viejo dentro de 'f'
        GameObject lanchaViejaEnF = GameObject.Find("Plazoleta_CAN_v2/f/Lancha_Rapida_Retorno_Isla");
        if (lanchaViejaEnF != null)
        {
            lanchaViejaEnF.SetActive(false);
            EditorUtility.SetDirty(lanchaViejaEnF);
        }

        Vector3 posRetorno = new Vector3(55.56f, -1.06f, -0.91f);
        GameObject lanchaRetorno = GameObject.Find("/Lancha_Rapida_Retorno_Isla");
        if (lanchaRetorno == null)
        {
            lanchaRetorno = new GameObject("Lancha_Rapida_Retorno_Isla");
        }

        lanchaRetorno.transform.SetParent(null);
        lanchaRetorno.transform.position = posRetorno;
        lanchaRetorno.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        lanchaRetorno.transform.localScale = Vector3.one;

        Rigidbody rbR = lanchaRetorno.GetComponent<Rigidbody>();
        if (rbR == null) rbR = lanchaRetorno.AddComponent<Rigidbody>();
        rbR.mass = 1400f;
        rbR.linearDamping = 1.2f;
        rbR.angularDamping = 2.0f;
        rbR.useGravity = false;
        rbR.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rbR.isKinematic = true;

        BoxCollider bcR = lanchaRetorno.GetComponent<BoxCollider>();
        if (bcR == null) bcR = lanchaRetorno.AddComponent<BoxCollider>();
        bcR.size = new Vector3(3.2f, 1.4f, 6.2f);
        bcR.center = new Vector3(0f, 0.4f, 0f);

        BoatBobbing bbR = lanchaRetorno.GetComponent<BoatBobbing>();
        if (bbR == null) bbR = lanchaRetorno.AddComponent<BoatBobbing>();
        bbR.amplitudAltura = 0.07f;
        bbR.velocidadAltura = 1.3f;
        bbR.amplitudBalanceoRoll = 2.0f;
        bbR.amplitudCabeceoPitch = 1.2f;
        bbR.ActualizarPosicionBase(posRetorno, Quaternion.Euler(0f, 90f, 0f));
        bbR.estaEnUso = false;

        ControladorLanchaJugador ctrlR = lanchaRetorno.GetComponent<ControladorLanchaJugador>();
        if (ctrlR == null) ctrlR = lanchaRetorno.AddComponent<ControladorLanchaJugador>();
        ctrlR.esLanchaDeRetorno = true;
        ctrlR.velocidadMaxima = 14f;
        ctrlR.aceleracion = 8f;

        Transform visR = lanchaRetorno.transform.Find("Lancha_Visual_Modelo");
        if (visR == null)
        {
            GameObject g = new GameObject("Lancha_Visual_Modelo");
            visR = g.transform;
            visR.SetParent(lanchaRetorno.transform, false);
        }

        visR.localPosition = new Vector3(0f, 0f, -2.34f);
        visR.localRotation = Quaternion.Euler(-90f, -90f, 0f);
        visR.localScale = Vector3.one;

        MeshFilter mfR = visR.GetComponent<MeshFilter>();
        if (mfR == null) mfR = visR.gameObject.AddComponent<MeshFilter>();
        mfR.sharedMesh = lanchaMesh;

        MeshRenderer mrR = visR.GetComponent<MeshRenderer>();
        if (mrR == null) mrR = visR.gameObject.AddComponent<MeshRenderer>();
        mrR.sharedMaterial = matLancha;
        mrR.enabled = true;

        EditorUtility.SetDirty(visR.gameObject);
        EditorUtility.SetDirty(lanchaRetorno);
        Debug.Log("[3/5] Lancha_Rapida_Retorno_Isla fijada en el nivel del mar Y=-1.06m (sin elevarse al aire).");

        // 4. EVITAR QUE EL PERSONAJE CAMINE POR EL MAR Y CONFIGURAR RESPAWN INTELIGENTE
        GameObject oceanoCanal = GameObject.Find("Oceano_Pacifico_Canal.001");
        if (oceanoCanal != null)
        {
            MeshCollider mc = oceanoCanal.GetComponent<MeshCollider>();
            if (mc != null)
            {
                mc.enabled = false; // Desactivar collider solido para que caiga al mar
                EditorUtility.SetDirty(oceanoCanal);
                Debug.Log("[4/5] MeshCollider solido de Oceano desactivado.");
            }
        }

        GameObject planoAgua = GameObject.Find("Plano_Soporte_Agua_Segura");
        if (planoAgua != null)
        {
            BoxCollider bc = planoAgua.GetComponent<BoxCollider>();
            if (bc != null)
            {
                bc.enabled = false;
                EditorUtility.SetDirty(planoAgua);
            }
        }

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
            Debug.Log("[4/5] LimitesEscenario configurado con caida al mar y reaparicion segura.");
        }

        // 5. AJUSTAR LA BALLENA COLOSAL (Y=-24m SUMERGIDA Y CONTROLADOR)
        GameObject ballena = GameObject.Find("Ballena_Yubarta_Colosal");
        if (ballena == null) ballena = GameObject.Find("Ballena_Yubarta_Salto");

        if (ballena != null)
        {
            WhaleBreachController wbc = ballena.GetComponent<WhaleBreachController>();
            if (wbc == null) wbc = ballena.AddComponent<WhaleBreachController>();
            wbc.profundidadFondo = -24.0f;
            wbc.alturaBreachMax = 23.0f;
            wbc.profundidadSumergida = -24.0f;

            // Fijar su posicion inicial en reposo bajo el agua a -24m
            Vector3 posB = ballena.transform.position;
            posB.y = -24.0f;
            ballena.transform.position = posB;

            EditorUtility.SetDirty(ballena);
            Debug.Log("[5/5] Ballena_Yubarta_Colosal configurada a Y=-24m bajo el agua con salto a +23m.");
        }

        // GUARDAR ESCENA
        var activeScene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);

        Debug.Log("=================================================================");
        Debug.Log(">>> [EXITO TOTAL] TODOS LOS AJUSTES APLICADOS Y ESCENA GUARDADA <<<");
        Debug.Log("=================================================================");
    }
}
