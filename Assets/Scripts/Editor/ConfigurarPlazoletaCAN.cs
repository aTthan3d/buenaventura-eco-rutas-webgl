using UnityEngine;
using UnityEditor;

public class ConfigurarPlazoletaCAN
{
    [MenuItem("Buenaventura/1. Instanciar Escenario CAN y Posicionar Marimba")]
    public static void InstanciarPlazoleta()
    {
        // 1. Cargar el modelo FBX
        GameObject fbxPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Plazoleta_CAN_Buenaventura.fbx");
        if (fbxPrefab == null)
        {
            Debug.LogError("No se encontro Assets/Plazoleta_CAN_Buenaventura.fbx");
            return;
        }

        // Buscar si ya existe en la escena para no duplicar
        GameObject existente = GameObject.Find("Plazoleta_CAN_Buenaventura");
        if (existente != null)
        {
            GameObject.DestroyImmediate(existente);
        }

        GameObject escenario = (GameObject)PrefabUtility.InstantiatePrefab(fbxPrefab);
        escenario.name = "Plazoleta_CAN_Buenaventura";
        escenario.transform.position = Vector3.zero;
        escenario.transform.rotation = Quaternion.identity;

        // Añadir MeshColliders a los pisos y tarimas para que el personaje camine encima
        MeshCollider[] colliders = escenario.GetComponentsInChildren<MeshCollider>();
        foreach (var col in colliders)
        {
            // Asegurar que colisiones existan
        }
        
        // Agregar MeshCollider a todos los MeshRenderers del escenario si no los tienen
        MeshRenderer[] renderers = escenario.GetComponentsInChildren<MeshRenderer>();
        foreach (var rend in renderers)
        {
            if (rend.gameObject.GetComponent<Collider>() == null)
            {
                rend.gameObject.AddComponent<MeshCollider>();
            }
        }

        // 2. Configurar Material del Mural
        Texture2D texMural = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/mural_buenaventura.jpg");
        if (texMural != null)
        {
            Transform planoMural = escenario.transform.Find("01_Edificio_CAN_CAD/Plano_Mural_Buenaventura");
            if (planoMural == null)
            {
                // Buscar recursivamente
                foreach (Transform t in escenario.GetComponentsInChildren<Transform>())
                {
                    if (t.name.Contains("Plano_Mural"))
                    {
                        planoMural = t;
                        break;
                    }
                }
            }

            if (planoMural != null)
            {
                Renderer mr = planoMural.GetComponent<Renderer>();
                if (mr != null)
                {
                    // Buscar o crear material URP Lit
                    string matPath = "Assets/Mat_Mural_URP.mat";
                    Material matMural = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                    if (matMural == null)
                    {
                        Shader urpShader = Shader.Find("Universal Render Pipeline/Lit");
                        if (urpShader == null) urpShader = Shader.Find("Standard");
                        matMural = new Material(urpShader);
                        AssetDatabase.CreateAsset(matMural, matPath);
                    }
                    matMural.mainTexture = texMural;
                    mr.sharedMaterial = matMural;
                }
            }
        }

        // 3. Posicionar la Marimba y el Personaje sobre la Tarima Cultural
        // La tarima está en X = -11, Y = 0.35, Z = -12 (en coordenadas Blender son X=-11, Y=-12, Z=0.35)
        Vector3 posTarima = new Vector3(-11f, 0.7f, -12f);

        GameObject marimba = GameObject.Find("Marimba");
        if (marimba == null) marimba = GameObject.FindWithTag("Marimba");
        if (marimba == null)
        {
            // Buscar cualquier objeto que contenga Marimba
            foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (go.name.ToLower().Contains("marimba") && go.transform.parent == null)
                {
                    marimba = go;
                    break;
                }
            }
        }

        if (marimba != null)
        {
            marimba.transform.position = posTarima + new Vector3(0, 0.2f, 1.2f);
            marimba.transform.rotation = Quaternion.Euler(0, 180, 0); // Mirando hacia el jugador y la plazoleta
            Debug.Log(">> Marimba ubicada sobre la tarima de la Plazoleta CAN.");
        }

        // Posicionar el Personaje (aTthanMaximo o Player)
        GameObject player = GameObject.Find("aTthanMaximo T");
        if (player == null) player = GameObject.Find("Player");
        if (player == null)
        {
            CharacterController cc = Object.FindFirstObjectByType<CharacterController>();
            if (cc != null) player = cc.gameObject;
        }

        if (player != null)
        {
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            player.transform.position = posTarima + new Vector3(0, 0.2f, 0.0f);
            player.transform.rotation = Quaternion.identity;

            if (cc != null) cc.enabled = true;
            Debug.Log(">> Personaje posicionado frente a la marimba en la Plazoleta CAN.");
        }

        // Ocultar o desactivar el piso viejo de pruebas si existía
        GameObject pisoViejo = GameObject.Find("Plane");
        if (pisoViejo == null) pisoViejo = GameObject.Find("Floor");
        if (pisoViejo != null) pisoViejo.SetActive(false);

        EditorUtility.SetDirty(escenario);
        Debug.Log(">> ¡Escenario Plazoleta CAN instalado exitosamente en Unity!");
    }
}
