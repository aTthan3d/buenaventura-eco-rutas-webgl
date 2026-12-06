using UnityEngine;
using UnityEditor;

public class ArreglarLanchaVolcada : Editor
{
    [MenuItem("Buenaventura/Corregir Rotacion Lancha")]
    public static void Corregir()
    {
        Debug.Log(">>> [INICIO] DESEMPAQUETANDO PREFAB Y CORRIGIENDO ROTACION DE LA LANCHA <<<");

        // 1. Desempaquetar el prefab Plazoleta_CAN_v2 si es necesario para permitir reparentar
        GameObject rootPlaza = GameObject.Find("Plazoleta_CAN_v2");
        if (rootPlaza != null && PrefabUtility.IsPartOfAnyPrefab(rootPlaza))
        {
            PrefabUtility.UnpackPrefabInstance(rootPlaza, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            Debug.Log("[1/4] Plazoleta_CAN_v2 desempaquetada con exito.");
        }

        GameObject lanchaExistente = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (lanchaExistente == null)
        {
            lanchaExistente = GameObject.Find("Lancha_Visual_Modelo");
        }

        if (lanchaExistente == null)
        {
            Debug.LogError("No se encontro el objeto de la lancha.");
            return;
        }

        Vector3 posMundo = lanchaExistente.transform.position;
        if (posMundo.y < -3f || posMundo.y > 5f || Vector3.Distance(posMundo, new Vector3(80.17f, -1.06f, 67.54f)) > 80f)
        {
            posMundo = new Vector3(80.17f, -1.06f, 67.54f);
        }

        // Obtener la malla y materiales
        MeshFilter mf = lanchaExistente.GetComponent<MeshFilter>();
        MeshRenderer mr = lanchaExistente.GetComponent<MeshRenderer>();
        Mesh mesh = mf != null ? mf.sharedMesh : null;
        Material[] mats = mr != null ? mr.sharedMaterials : null;

        // Limpiar la lancha vieja de componentes no deseados
        DestroyImmediate(lanchaExistente);

        // 2. Crear el objeto contenedor raíz limpio (sin padres rotados, rotacion Y estandar)
        GameObject raizLancha = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (raizLancha != null) DestroyImmediate(raizLancha);

        raizLancha = new GameObject("Lancha_Rapida_Jugador_Continente");
        raizLancha.transform.position = posMundo;
        raizLancha.transform.rotation = Quaternion.Euler(0f, 205f, 0f);

        // 3. Crear el hijo visual con la rotacion exacta Euler(-90, -90, 0)
        GameObject hijoVisual = new GameObject("Lancha_Visual_Modelo");
        hijoVisual.transform.SetParent(raizLancha.transform, false);
        hijoVisual.transform.localPosition = new Vector3(0f, 0f, -2.34f); // Centrado de proa a popa
        hijoVisual.transform.localRotation = Quaternion.Euler(-90f, -90f, 0f);
        hijoVisual.transform.localScale = Vector3.one;

        MeshFilter nuevoMF = hijoVisual.AddComponent<MeshFilter>();
        nuevoMF.sharedMesh = mesh;

        MeshRenderer nuevoMR = hijoVisual.AddComponent<MeshRenderer>();
        if (mats != null && mats.Length > 0)
        {
            nuevoMR.sharedMaterials = mats;
        }
        else
        {
            Material matLancha = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Mat_Lancha_Rapida.mat");
            if (matLancha != null) nuevoMR.material = matLancha;
        }

        // 4. Configurar Rigidbody blindado contra cualquier vuelco o inclinacion
        Rigidbody rb = raizLancha.AddComponent<Rigidbody>();
        rb.mass = 1600f;
        rb.linearDamping = 1.2f;
        rb.angularDamping = 2.0f;
        rb.useGravity = false;
        // BLOQUEAR Y VERTICAL Y ROTACIONES EN X Y Z -> TOTALMENTE HORIZONTAL SIEMPRE
        rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.isKinematic = true;

        // 5. Configurar BoxCollider exacto (2.6 ancho, 1.4 alto, 6.4 largo)
        BoxCollider box = raizLancha.AddComponent<BoxCollider>();
        box.size = new Vector3(2.6f, 1.4f, 6.4f);
        box.center = new Vector3(0f, 0.5f, 0f);

        // 6. Configurar BoatBobbing con vaiven suave
        BoatBobbing bob = raizLancha.AddComponent<BoatBobbing>();
        bob.amplitudAltura = 0.07f;
        bob.velocidadAltura = 1.3f;
        bob.amplitudBalanceoRoll = 2.0f;
        bob.amplitudCabeceoPitch = 1.2f;
        bob.estaEnUso = false;

        // 7. Configurar ControladorLanchaJugador
        ControladorLanchaJugador ctrl = raizLancha.AddComponent<ControladorLanchaJugador>();
        ctrl.velocidadMaxima = 14f;
        ctrl.aceleracion = 8f;
        ctrl.velocidadGiro = 4.5f;
        ctrl.distanciaInteraccion = 5.8f;
        ctrl.mouseSensitivity = 0.12f;

        // 8. Crear Punto POV en primera persona
        GameObject povObj = new GameObject("PuntoVistaPOV");
        povObj.transform.SetParent(raizLancha.transform, false);
        povObj.transform.localPosition = new Vector3(0f, 1.35f, 0.4f);
        povObj.transform.localRotation = Quaternion.identity;

        // Marcar y guardar escena
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();

        Debug.Log(">>> [EXITO TOTAL] LANCHA 100% RECONSTRUIDA, HORIZONTAL Y ESTABLE. NUNCA MAS SE VOLTEARA <<<");
    }
}
