using UnityEngine;
using UnityEditor;

public class BuildIslandAccess : Editor
{
    [MenuItem("Buenaventura/Construir Acceso Total Isla y Botes")]
    public static void Construir()
    {
        Debug.Log(">>> [INICIO] CONSTRUCCION COMPLETA DE ACCESOS, PUENTES Y EMBARCACIONES <<<");

        Material matMadera = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Mat_MaderaMuelle.mat");
        Material matLancha = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Mat_Lancha_Rapida.mat");
        Material matBarco = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Mat_Barco_Pesquero.mat");

        // =====================================================================================
        // 1. DESACTIVAR LIMITES INVISIBLES Y REUBICAR AL JUGADOR
        // =====================================================================================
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

            // Colocar al jugador en el muelle de madera frente al mar, la lancha y el puente escenico
            jugador.transform.position = new Vector3(41.5f, 0.55f, 24.0f);
            jugador.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            EditorUtility.SetDirty(jugador.transform);
            Debug.Log("[1/6] Jugador liberado de limites y posicionado en el muelle (38, 0.45, 24)");
        }

        // =====================================================================================
        // 2. CONSTRUIR PUENTE ESCENICO INTEGRAL (CONTINENTE -> ISLA -> MALOCA BOMBO)
        // =====================================================================================
        GameObject puenteExistente = GameObject.Find("Pasarela_Directa_Muelle_Isla");
        if (puenteExistente != null) DestroyImmediate(puenteExistente);

        GameObject puentePadre = new GameObject("Pasarela_Directa_Muelle_Isla");

        // FASE A: Puente sobre el agua (X=37 a X=76)
        // Rampa suave de transicion desde la plaza de concreto al muelle
        GameObject rampaPlaza = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rampaPlaza.name = "Rampa_Transicion_Plaza_Muelle";
        rampaPlaza.transform.SetParent(puentePadre.transform, false);
        rampaPlaza.transform.position = new Vector3(38.5f, 0.40f, 24.0f);
        rampaPlaza.transform.localScale = new Vector3(4.0f, 0.20f, 4.5f);
        if (matMadera != null) rampaPlaza.GetComponent<Renderer>().material = matMadera;

        float startX = 40.0f;
        float endX = 76.0f;
        float startZ = 24.0f;
        float endZ = 21.0f;
        float startY = 0.35f;
        float endY = 0.15f;

        int tramosMar = 16;
        for (int i = 0; i < tramosMar; i++)
        {
            float t = (float)i / (tramosMar - 1);
            float curX = Mathf.Lerp(startX, endX, t);
            float curY = Mathf.Lerp(startY, endY, t);
            float curZ = Mathf.Lerp(startZ, endZ, t);

            // Tablon ancho de madera
            GameObject tramo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tramo.name = string.Format("Pasarela_Mar_Tramo_{0}", i);
            tramo.transform.SetParent(puentePadre.transform, false);
            tramo.transform.position = new Vector3(curX, curY, curZ);
            tramo.transform.localScale = new Vector3(2.6f, 0.22f, 3.4f);
            if (matMadera != null) tramo.GetComponent<Renderer>().material = matMadera;

            // Barandas de seguridad a los costados
            CrearBaranda(puentePadre.transform, new Vector3(curX, curY + 0.48f, curZ + 1.6f), new Vector3(2.6f, 0.75f, 0.12f), matMadera);
            CrearBaranda(puentePadre.transform, new Vector3(curX, curY + 0.48f, curZ - 1.6f), new Vector3(2.6f, 0.75f, 0.12f), matMadera);

            // Pilares cilindricos al fondo marino
            if (i % 2 == 0)
            {
                GameObject pilarIzq = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pilarIzq.name = string.Format("Pilar_Izq_{0}", i);
                pilarIzq.transform.SetParent(puentePadre.transform, false);
                pilarIzq.transform.position = new Vector3(curX, -1.5f, curZ + 1.5f);
                pilarIzq.transform.localScale = new Vector3(0.3f, 2.0f, 0.3f);
                if (matMadera != null) pilarIzq.GetComponent<Renderer>().material = matMadera;

                GameObject pilarDer = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pilarDer.name = string.Format("Pilar_Der_{0}", i);
                pilarDer.transform.SetParent(puentePadre.transform, false);
                pilarDer.transform.position = new Vector3(curX, -1.5f, curZ - 1.5f);
                pilarDer.transform.localScale = new Vector3(0.3f, 2.0f, 0.3f);
                if (matMadera != null) pilarDer.GetComponent<Renderer>().material = matMadera;
            }
        }

        // FASE B: Sendero de Madera en la Isla hacia la Maloca del Gran Bombo (X=76 a X=90.5)
        float islaStartX = 76.0f;
        float islaEndX = 90.5f;
        float islaStartZ = 21.0f;
        float islaEndZ = 20.87f;
        float islaStartY = 0.15f;
        float islaEndY = -0.30f; // Conecta a ras con la tarima del bombo (-0.42)

        int tramosIsla = 8;
        for (int j = 0; j < tramosIsla; j++)
        {
            float t = (float)j / (tramosIsla - 1);
            float curX = Mathf.Lerp(islaStartX, islaEndX, t);
            float curY = Mathf.Lerp(islaStartY, islaEndY, t);
            float curZ = Mathf.Lerp(islaStartZ, islaEndZ, t);

            GameObject tramoIsla = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tramoIsla.name = string.Format("Sendero_Isla_Tramo_{0}", j);
            tramoIsla.transform.SetParent(puentePadre.transform, false);
            tramoIsla.transform.position = new Vector3(curX, curY, curZ);
            tramoIsla.transform.localScale = new Vector3(2.2f, 0.22f, 3.4f);
            if (matMadera != null) tramoIsla.GetComponent<Renderer>().material = matMadera;
        }

        Debug.Log("[2/6] Puente y sendero peatonal completo construido (X=40 a X=90.5 hasta la Maloca)");

        // =====================================================================================
        // 3. REUBICAR Y CONECTAR LANCHAS RAPIDAS (CONTINENTE E ISLA)
        // =====================================================================================
        // Lancha Continente: al costado del muelle
        GameObject lanchaContinente = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (lanchaContinente != null)
        {
            lanchaContinente.transform.position = new Vector3(44.2f, 0.08f, 24.0f);
            lanchaContinente.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

            ControladorLanchaJugador ctrl = lanchaContinente.GetComponent<ControladorLanchaJugador>();
            if (ctrl == null) ctrl = lanchaContinente.AddComponent<ControladorLanchaJugador>();
            ctrl.distanciaInteraccion = 6.0f;
            ctrl.esLanchaDeRetorno = false;

            BoxCollider col = lanchaContinente.GetComponent<BoxCollider>();
            if (col == null) col = lanchaContinente.AddComponent<BoxCollider>();
            col.size = new Vector3(3.2f, 1.6f, 6.5f);
            col.center = new Vector3(0f, 0.5f, 0f);

            BoatBobbing bob = lanchaContinente.GetComponent<BoatBobbing>();
            if (bob == null) bob = lanchaContinente.AddComponent<BoatBobbing>();
            bob.amplitudAltura = 0.08f;
            bob.velocidadAltura = 1.4f;

            // Plataforma de embarque directo desde el muelle a la lancha
            GameObject escalonLancha = GameObject.CreatePrimitive(PrimitiveType.Cube);
            escalonLancha.name = "Plataforma_Embarque_Lancha_Continente";
            escalonLancha.transform.SetParent(puentePadre.transform, false);
            escalonLancha.transform.position = new Vector3(42.6f, 0.24f, 24.0f);
            escalonLancha.transform.localScale = new Vector3(1.8f, 0.2f, 2.5f);
            if (matMadera != null) escalonLancha.GetComponent<Renderer>().material = matMadera;

            Debug.Log("[3/6] Lancha Rapida Continente atracada en muelle (44.2, 0.08, 24) con plataforma de embarque");
        }

        // Lancha Retorno: en el embarcadero de la isla
        GameObject lanchaRetorno = GameObject.Find("Lancha_Rapida_Retorno_Isla");
        if (lanchaRetorno != null)
        {
            lanchaRetorno.transform.position = new Vector3(75.5f, 0.08f, 18.0f);
            lanchaRetorno.transform.rotation = Quaternion.Euler(0f, 270f, 0f);

            ControladorLanchaJugador ctrlRet = lanchaRetorno.GetComponent<ControladorLanchaJugador>();
            if (ctrlRet == null) ctrlRet = lanchaRetorno.AddComponent<ControladorLanchaJugador>();
            ctrlRet.distanciaInteraccion = 6.0f;
            ctrlRet.esLanchaDeRetorno = true;

            BoxCollider colRet = lanchaRetorno.GetComponent<BoxCollider>();
            if (colRet == null) colRet = lanchaRetorno.AddComponent<BoxCollider>();
            colRet.size = new Vector3(3.2f, 1.6f, 6.5f);
            colRet.center = new Vector3(0f, 0.5f, 0f);

            BoatBobbing bobRet = lanchaRetorno.GetComponent<BoatBobbing>();
            if (bobRet == null) bobRet = lanchaRetorno.AddComponent<BoatBobbing>();
            bobRet.amplitudAltura = 0.08f;
            bobRet.velocidadAltura = 1.5f;

            Debug.Log("[3/6] Lancha Retorno ubicada en la Isla (75.5, 0.08, 18)");
        }

        // =====================================================================================
        // 4. ACCESO A LOS BARCOS PESQUEROS (RAMPAS Y CUBIERTAS TRANSITABLES)
        // =====================================================================================
        // Barco Tradicional 1
        GameObject barco1 = GameObject.Find("Barco_Pesquero_Tradicional_1");
        if (barco1 != null)
        {
            barco1.transform.position = new Vector3(36.0f, 0.1f, 32.5f);
            barco1.transform.rotation = Quaternion.Euler(0f, 65f, 0f);

            BoatBobbing bobB1 = barco1.GetComponent<BoatBobbing>();
            if (bobB1 == null) bobB1 = barco1.AddComponent<BoatBobbing>();
            bobB1.amplitudAltura = 0.07f;
            bobB1.velocidadAltura = 1.2f;

            // Rampa desde el muelle principal a la cubierta del barco 1
            GameObject rampaBarco1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rampaBarco1.name = "Rampa_Acceso_Barco_1";
            rampaBarco1.transform.SetParent(puentePadre.transform, false);
            rampaBarco1.transform.position = new Vector3(36.0f, 0.32f, 28.5f);
            rampaBarco1.transform.localScale = new Vector3(1.8f, 0.22f, 5.0f);
            if (matMadera != null) rampaBarco1.GetComponent<Renderer>().material = matMadera;

            // Cubierta plana transitable para caminar encima del barco
            GameObject cubiertaB1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cubiertaB1.name = "Cubierta_Transitable_Barco_1";
            cubiertaB1.transform.SetParent(barco1.transform, false);
            cubiertaB1.transform.localPosition = new Vector3(0f, 25f, 0f);
            cubiertaB1.transform.localScale = new Vector3(150f, 10f, 400f);
            cubiertaB1.GetComponent<Renderer>().enabled = false; // Colisionador invisible sobre la cubierta

            Debug.Log("[4/6] Barco Tradicional 1 conectado con rampa y cubierta transitable");
        }

        // Barco Tradicional 2
        GameObject barco2 = GameObject.Find("Barco_Pesquero_Tradicional_2");
        if (barco2 != null)
        {
            // Acercar el barco 2 al costado sur del muelle
            barco2.transform.position = new Vector3(36.0f, 0.1f, 15.5f);
            barco2.transform.rotation = Quaternion.Euler(0f, 115f, 0f);

            BoatBobbing bobB2 = barco2.GetComponent<BoatBobbing>();
            if (bobB2 == null) bobB2 = barco2.AddComponent<BoatBobbing>();
            bobB2.amplitudAltura = 0.07f;
            bobB2.velocidadAltura = 1.3f;

            // Rampa al barco 2
            GameObject rampaBarco2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rampaBarco2.name = "Rampa_Acceso_Barco_2";
            rampaBarco2.transform.SetParent(puentePadre.transform, false);
            rampaBarco2.transform.position = new Vector3(36.0f, 0.32f, 19.5f);
            rampaBarco2.transform.localScale = new Vector3(1.8f, 0.22f, 5.0f);
            if (matMadera != null) rampaBarco2.GetComponent<Renderer>().material = matMadera;

            GameObject cubiertaB2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cubiertaB2.name = "Cubierta_Transitable_Barco_2";
            cubiertaB2.transform.SetParent(barco2.transform, false);
            cubiertaB2.transform.localPosition = new Vector3(0f, 25f, 0f);
            cubiertaB2.transform.localScale = new Vector3(150f, 10f, 400f);
            cubiertaB2.GetComponent<Renderer>().enabled = false;

            Debug.Log("[4/6] Barco Tradicional 2 conectado con rampa y cubierta transitable");
        }

        // =====================================================================================
        // 5. BOBBING Y ANIMACIONES EN TODAS LAS EMBARCACIONES DE LA BAHIA
        // =====================================================================================
        string[] otrosBarcos = new string[] {
            "Barco_Pesquero_Comercial_1",
            "Barco_Pesquero_Comercial_2",
            "Lancha_Artesanal_1_Motor",
            "Lancha_Artesanal_1_Motor.001",
            "Lancha_Artesanal_2_Motor",
            "Lancha_Artesanal_2_Motor.001"
        };
        foreach (var nb in otrosBarcos)
        {
            GameObject bo = GameObject.Find(nb);
            if (bo != null)
            {
                BoatBobbing bb = bo.GetComponent<BoatBobbing>();
                if (bb == null) bb = bo.AddComponent<BoatBobbing>();
                bb.amplitudAltura = Random.Range(0.05f, 0.09f);
                bb.velocidadAltura = Random.Range(1.1f, 1.6f);
            }
        }
        Debug.Log("[5/6] Animacion de vaiven maritimo (BoatBobbing) sincronizada en toda la flota");

        // =====================================================================================
        // 6. SUELO DE SEGURIDAD MARITIMO (EVITAR CAIDAS AL VACIO)
        // =====================================================================================
        GameObject sueloAgua = GameObject.Find("Plano_Soporte_Agua_Segura");
        if (sueloAgua == null)
        {
            sueloAgua = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sueloAgua.name = "Plano_Soporte_Agua_Segura";
        }
        sueloAgua.transform.position = new Vector3(60f, -0.45f, 25f);
        sueloAgua.transform.localScale = new Vector3(140f, 0.4f, 140f);
        sueloAgua.GetComponent<Renderer>().enabled = false; // Colisionador invisible al nivel del agua

        // Guardar escena
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();

        Debug.Log(">>> [EXITO TOTAL] ACCESOS, PUENTE CONTINUO, LANCHAS Y BOTES 100% OPERATIVOS <<<");
    }

    private static void CrearBaranda(Transform padre, Vector3 pos, Vector3 escala, Material mat)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.name = "Baranda_Seguridad";
        b.transform.SetParent(padre, false);
        b.transform.position = pos;
        b.transform.localScale = escala;
        if (mat != null) b.GetComponent<Renderer>().material = mat;
    }
}
