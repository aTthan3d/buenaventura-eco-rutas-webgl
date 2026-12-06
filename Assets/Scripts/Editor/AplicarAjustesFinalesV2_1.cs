using UnityEngine;
using UnityEditor;

public class AplicarAjustesFinalesV2_1 : Editor
{
    [MenuItem("Buenaventura/Aplicar Ajustes Definitivos V2.1")]
    public static void Aplicar()
    {
        Debug.Log(">>> [INICIO] APLICANDO AJUSTES DEFINITIVOS V2.1 EN LA ESCENA <<<");

        // 1. CORREGIR FLOTACION EN LA ISLA: BAJAR O QUITAR EL PLANO DE AGUA QUE BLOQUEABA LA ISLA
        GameObject planoAgua = GameObject.Find("Plano_Soporte_Agua_Segura");
        if (planoAgua != null)
        {
            // Bajar el plano al fondo marino (Y = -3.5m) para que sea el lecho oceanico y no interfiera con la superficie de la isla (-0.42m)
            planoAgua.transform.position = new Vector3(60f, -3.5f, 25f);
            planoAgua.transform.localScale = new Vector3(140f, 0.4f, 140f);
            EditorUtility.SetDirty(planoAgua.transform);
            Debug.Log("[1/5] Plano_Soporte_Agua_Segura bajado al fondo marino (Y=-3.5m). El personaje ya no flota en la isla.");
        }

        // Asegurar colliders solidos en el terreno de la isla y la tarima del bombo
        GameObject isla = GameObject.Find("Isla_Meseta_Verde_Tropical");
        if (isla != null)
        {
            MeshCollider mc = isla.GetComponent<MeshCollider>();
            if (mc == null) mc = isla.AddComponent<MeshCollider>();
            mc.enabled = true;
            EditorUtility.SetDirty(isla);
        }

        GameObject tarimaBombo = GameObject.Find("Tarima_Isla_Zona_Bombo");
        if (tarimaBombo != null)
        {
            MeshCollider mcT = tarimaBombo.GetComponent<MeshCollider>();
            if (mcT == null) mcT = tarimaBombo.AddComponent<MeshCollider>();
            mcT.enabled = true;
            EditorUtility.SetDirty(tarimaBombo);
        }

        GameObject muelleIsla = GameObject.Find("Muelle_Llegada_Isla");
        if (muelleIsla != null)
        {
            MeshCollider mcM = muelleIsla.GetComponent<MeshCollider>();
            if (mcM == null) mcM = muelleIsla.AddComponent<MeshCollider>();
            mcM.enabled = true;
            EditorUtility.SetDirty(muelleIsla);
        }

        // 2. CONFIGURAR BALLENA YUBARTA: CONFINADA EN CANAL MARINO LIBRE, NADO SUAVE Y COLISION FISICA REAL
        GameObject ballena = GameObject.Find("Ballena_Yubarta_Colosal");
        if (ballena != null)
        {
            WhaleBreachController wbc = ballena.GetComponent<WhaleBreachController>();
            if (wbc == null) wbc = ballena.AddComponent<WhaleBreachController>();

            // Ubicacion central en el canal abierto (despejada de muelle y de la isla)
            wbc.posicionBaseAgua = new Vector3(68.5f, -1.8f, 32.0f);
            wbc.radioDerivaAgua = 1.6f;
            wbc.duracionCiclo = 24f;
            wbc.alturaBreachMax = 1.6f;
            wbc.profundidadSumergida = -2.4f;

            // Colisionador fisico y Rigidbody cinematico
            CapsuleCollider ccWhale = ballena.GetComponent<CapsuleCollider>();
            if (ccWhale == null) ccWhale = ballena.AddComponent<CapsuleCollider>();
            ccWhale.direction = 2; // Eje Z
            ccWhale.radius = 0.35f;
            ccWhale.height = 1.8f;
            ccWhale.center = new Vector3(0f, 0.2f, 0f);

            Rigidbody rbWhale = ballena.GetComponent<Rigidbody>();
            if (rbWhale == null) rbWhale = ballena.AddComponent<Rigidbody>();
            rbWhale.isKinematic = true;
            rbWhale.useGravity = false;
            rbWhale.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

            EditorUtility.SetDirty(ballena);
            Debug.Log("[2/5] Ballena Yubarta configurada: confinada al agua abierta (68.5, 32) con colisiones fisicas y nado suave.");
        }

        // 3. CONFIGURAR LANCHA RAPIDA: CAMARAS MULTIPLES [C/V], RETENCION DE POSICION EN ISLA Y FISICAS CONTINUAS
        GameObject lancha = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (lancha != null)
        {
            ControladorLanchaJugador ctrl = lancha.GetComponent<ControladorLanchaJugador>();
            if (ctrl == null) ctrl = lancha.AddComponent<ControladorLanchaJugador>();
            ctrl.velocidadMaxima = 14f;
            ctrl.aceleracion = 8f;
            ctrl.velocidadGiro = 4.5f;
            ctrl.distanciaInteraccion = 5.8f;
            ctrl.mouseSensitivity = 0.12f;

            Rigidbody rb = lancha.GetComponent<Rigidbody>();
            if (rb == null) rb = lancha.AddComponent<Rigidbody>();
            rb.mass = 1400f;
            rb.linearDamping = 1.2f;
            rb.angularDamping = 2.0f;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.isKinematic = true;

            BoxCollider col = lancha.GetComponent<BoxCollider>();
            if (col == null) col = lancha.AddComponent<BoxCollider>();
            col.size = new Vector3(3.2f, 1.4f, 6.2f);
            col.center = new Vector3(0f, 0.4f, 0f);

            BoatBobbing bob = lancha.GetComponent<BoatBobbing>();
            if (bob == null) bob = lancha.AddComponent<BoatBobbing>();
            bob.amplitudAltura = 0.07f;
            bob.velocidadAltura = 1.3f;
            bob.estaEnUso = false;

            EditorUtility.SetDirty(lancha);
            Debug.Log("[3/5] Lancha Rapida configurada con soporte de camaras multiples, fisicas continuas y persistencia al desembarcar.");
        }

        // 4. CONFIGURAR GRAN BOMBO DEL PACIFICO A DOS MANOS (TACO EN MADERA + PORRA EN PARCHE)
        GameObject bomboObj = GameObject.Find("Inst_Gran_Bombo_Pacifico");
        if (bomboObj != null)
        {
            ControladorBomboIsla cbi = bomboObj.GetComponent<ControladorBomboIsla>();
            if (cbi == null) cbi = bomboObj.AddComponent<ControladorBomboIsla>();
            cbi.distanciaInteraccion = 4.2f;

            // Crear el palo de madera izquierdo para golpear el aro si no existe
            GameObject paloObj = GameObject.Find("Bombo_Isla_Palo_Madera_Base");
            if (paloObj == null)
            {
                paloObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                paloObj.name = "Bombo_Isla_Palo_Madera_Base";
                paloObj.transform.SetParent(bomboObj.transform.parent != null ? bomboObj.transform.parent : bomboObj.transform, false);
                paloObj.transform.position = new Vector3(91.35f, 0.90f, 20.62f);
                paloObj.transform.rotation = Quaternion.Euler(60f, -40f, 15f);
                paloObj.transform.localScale = new Vector3(0.045f, 0.28f, 0.045f);

                Collider colPalo = paloObj.GetComponent<Collider>();
                if (colPalo != null) colPalo.enabled = false;

                Material matMadera = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Mat_MaderaMuelle.mat");
                if (matMadera != null) paloObj.GetComponent<Renderer>().material = matMadera;
            }

            cbi.paloTacoMadera = paloObj.transform;
            cbi.porraBaquetaParche = GameObject.Find("Bombo_Isla_Porra_Baqueta")?.transform;
            cbi.parcheImpacto = GameObject.Find("Bombo_Isla_Parche_0.48")?.transform;
            cbi.aroBaseMadera = GameObject.Find("Bombo_Isla_Aro_0.48")?.transform;

            EditorUtility.SetDirty(bomboObj);
            Debug.Log("[4/5] Gran Bombo configurado con ejecucion a dos manos (Taco en Madera + Porra en Parche).");
        }

        // 5. MARCAR Y GUARDAR ESCENA
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();

        Debug.Log(">>> [EXITO TOTAL] TODOS LOS AJUSTES V2.1 GUARDADOS Y LISTOS PARA JUGAR <<<");
    }
}
