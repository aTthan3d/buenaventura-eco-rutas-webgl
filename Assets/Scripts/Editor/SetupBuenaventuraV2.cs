using UnityEngine;
using UnityEditor;

public class SetupBuenaventuraV2 : Editor
{
    [MenuItem("Buenaventura/Aplicar Configuracion Final V2")]
    public static void AplicarConfiguracion()
    {
        Debug.Log(">>> [INICIO] APLICANDO CONFIGURACION FINAL V2 SEGUN REQUERIMIENTOS DEL USUARIO <<<");

        // 1. ELIMINAR EL PUENTE DIRECTO SI EXISTIERA (El usuario quiere navegar en lancha a la isla)
        GameObject puenteDirecto = GameObject.Find("Pasarela_Directa_Muelle_Isla");
        if (puenteDirecto != null)
        {
            DestroyImmediate(puenteDirecto);
            Debug.Log("[1/6] Pasarela_Directa_Muelle_Isla eliminada. El acceso a la isla es exclusivamente por mar en lancha.");
        }

        // 2. CONFIGURAR LA BALLENA YUBARTA (CANAL DE AGUA LIBRE, COLISION FISICA Y NADO SUAVE)
        GameObject ballena = GameObject.Find("Ballena_Yubarta_Colosal");
        if (ballena != null)
        {
            WhaleBreachController wbc = ballena.GetComponent<WhaleBreachController>();
            if (wbc == null) wbc = ballena.AddComponent<WhaleBreachController>();

            // Coordenadas calibradas estrictamente en el canal maritimo abierto (X=51.5 a 72.5)
            // La isla esta en X >= 78.9, por lo que NUNCA toca la isla
            wbc.centroOrbita = new Vector3(62.0f, -1.6f, 22.0f);
            wbc.radioX = 10.5f;
            wbc.radioZ = 16.0f;
            wbc.alturaBreachMax = 1.75f;
            wbc.profundidadSumergida = -2.6f;
            wbc.duracionCiclo = 18f;

            // Asegurar colision fisica solida contra la lancha usando CapsuleCollider / BoxCollider
            MeshCollider mc = ballena.GetComponent<MeshCollider>();
            if (mc != null) mc.convex = false; // Dejar mesh collider estandar

            CapsuleCollider ccWhale = ballena.GetComponent<CapsuleCollider>();
            if (ccWhale == null) ccWhale = ballena.AddComponent<CapsuleCollider>();
            ccWhale.direction = 2; // Z-axis
            ccWhale.radius = 0.28f;
            ccWhale.height = 1.6f;
            ccWhale.center = new Vector3(0f, 0.2f, 0f);

            EditorUtility.SetDirty(ballena);
            Debug.Log("[2/6] Ballena Yubarta configurada: nado suave en agua abierta y colision activa.");
        }

        // 3. CONFIGURAR LANCHA RAPIDA DEL CONTINENTE (Fisicas, POV 360, Estilo Personaje y Colisiones)
        GameObject lancha = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (lancha != null)
        {
            ControladorLanchaJugador ctrl = lancha.GetComponent<ControladorLanchaJugador>();
            if (ctrl == null) ctrl = lancha.AddComponent<ControladorLanchaJugador>();
            ctrl.velocidadMaxima = 14f;
            ctrl.aceleracion = 8f;
            ctrl.velocidadGiro = 4.5f;
            ctrl.distanciaInteraccion = 6.0f;
            ctrl.mouseSensitivity = 0.12f;
            ctrl.esLanchaDeRetorno = false;

            // Rigidbody para colision fisica contra muelle y ballena
            Rigidbody rb = lancha.GetComponent<Rigidbody>();
            if (rb == null) rb = lancha.AddComponent<Rigidbody>();
            rb.mass = 1200f;
            rb.linearDamping = 1.2f;
            rb.angularDamping = 2.0f;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.isKinematic = true; // Empieza quieta

            BoxCollider col = lancha.GetComponent<BoxCollider>();
            if (col == null) col = lancha.AddComponent<BoxCollider>();
            col.size = new Vector3(3.2f, 1.4f, 6.2f);
            col.center = new Vector3(0f, 0.4f, 0f);

            // Bobbing suave de marea solo cuando no esta en uso
            BoatBobbing bob = lancha.GetComponent<BoatBobbing>();
            if (bob == null) bob = lancha.AddComponent<BoatBobbing>();
            bob.amplitudAltura = 0.06f;
            bob.velocidadAltura = 1.3f;
            bob.estaEnUso = false;

            EditorUtility.SetDirty(lancha);
            Debug.Log("[3/6] Lancha Rapida Continente configurada con Rigidbody, colisiones y POV 360.");
        }

        // 4. CONFIGURAR LANCHA DE RETORNO EN LA ISLA
        GameObject lanchaRetorno = GameObject.Find("Lancha_Rapida_Retorno_Isla");
        if (lanchaRetorno != null)
        {
            ControladorLanchaJugador ctrlRet = lanchaRetorno.GetComponent<ControladorLanchaJugador>();
            if (ctrlRet == null) ctrlRet = lanchaRetorno.AddComponent<ControladorLanchaJugador>();
            ctrlRet.distanciaInteraccion = 6.0f;
            ctrlRet.esLanchaDeRetorno = true;

            Rigidbody rbRet = lanchaRetorno.GetComponent<Rigidbody>();
            if (rbRet == null) rbRet = lanchaRetorno.AddComponent<Rigidbody>();
            rbRet.mass = 1200f;
            rbRet.useGravity = false;
            rbRet.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            rbRet.collisionDetectionMode = CollisionDetectionMode.Continuous;
            rbRet.isKinematic = true;

            BoxCollider colRet = lanchaRetorno.GetComponent<BoxCollider>();
            if (colRet == null) colRet = lanchaRetorno.AddComponent<BoxCollider>();
            colRet.size = new Vector3(3.2f, 1.4f, 6.2f);

            BoatBobbing bobRet = lanchaRetorno.GetComponent<BoatBobbing>();
            if (bobRet == null) bobRet = lanchaRetorno.AddComponent<BoatBobbing>();
            bobRet.amplitudAltura = 0.06f;
            bobRet.velocidadAltura = 1.4f;

            EditorUtility.SetDirty(lanchaRetorno);
            Debug.Log("[4/6] Lancha Rapida Retorno en la Isla configurada.");
        }

        // 5. BOBBING Y BALANCEO NATURAL EN TODOS LOS BOTES PESQUEROS EN EL AGUA
        string[] barcosEnAgua = new string[] {
            "Barco_Pesquero_Tradicional_1",
            "Barco_Pesquero_Tradicional_2",
            "Barco_Pesquero_Comercial_1",
            "Barco_Pesquero_Comercial_2",
            "Lancha_Artesanal_1_Motor",
            "Lancha_Artesanal_1_Motor.001",
            "Lancha_Artesanal_2_Motor",
            "Lancha_Artesanal_2_Motor.001"
        };
        foreach (var nb in barcosEnAgua)
        {
            GameObject bo = GameObject.Find(nb);
            if (bo != null)
            {
                BoatBobbing bb = bo.GetComponent<BoatBobbing>();
                if (bb == null) bb = bo.AddComponent<BoatBobbing>();
                bb.amplitudAltura = Random.Range(0.05f, 0.08f);
                bb.velocidadAltura = Random.Range(1.1f, 1.5f);
                bb.amplitudBalanceoRoll = Random.Range(1.8f, 2.6f);
                bb.amplitudCabeceoPitch = Random.Range(1.0f, 1.8f);

                // Asegurar colisionador en cada barco
                Collider col = bo.GetComponent<Collider>();
                if (col == null)
                {
                    MeshCollider mc = bo.AddComponent<MeshCollider>();
                    mc.convex = false;
                }
                EditorUtility.SetDirty(bo);
            }
        }
        Debug.Log("[5/6] Vaiven suave (BoatBobbing) y colisionadores verificados en toda la flota marina.");

        // 6. LIBERACION DEL JUGADOR Y GUARDADO DE ESCENA
        GameObject jugador = GameObject.Find("aTthan_Principal");
        if (jugador != null)
        {
            LimitesEscenario limites = jugador.GetComponent<LimitesEscenario>();
            if (limites != null)
            {
                limites.usarCajaLimites = false;
                limites.tamanoLimites = new Vector3(600f, 150f, 600f);
                EditorUtility.SetDirty(limites);
            }

            CharacterController cc = jugador.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.stepOffset = 0.45f;
                cc.slopeLimit = 50f;
                EditorUtility.SetDirty(cc);
            }
            EditorUtility.SetDirty(jugador);
        }

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();

        Debug.Log(">>> [FINALIZADO] CONFIGURACION COMPLETA V2 APLICADA CON EXITO <<<");
    }
}
