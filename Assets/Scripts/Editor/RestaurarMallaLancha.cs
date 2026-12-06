using UnityEngine;
using UnityEditor;

public class RestaurarMallaLancha : Editor
{
    [MenuItem("Buenaventura/Restaurar Malla Lancha Visible")]
    public static void Restaurar()
    {
        Debug.Log(">>> [INICIO] CARGANDO MALLA DE LA LANCHA DESDE Assets/Plazoleta_CAN_v2.fbx <<<");

        // 1. Cargar la malla original de 109,491 vertices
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
            Debug.LogError("No se encontro la malla 'Lancha_Rapida_Jugador_Continente' en el FBX.");
            return;
        }

        Debug.Log(string.Format("Malla encontrada con exito: '{0}' (Vertices: {1})", lanchaMesh.name, lanchaMesh.vertexCount));

        // 2. Cargar material
        Material matLancha = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Mat_Lancha_Rapida.mat");
        if (matLancha == null)
        {
            matLancha = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            matLancha.name = "Mat_Lancha_Rapida";
            matLancha.color = new Color(0.95f, 0.95f, 0.98f);
            AssetDatabase.CreateAsset(matLancha, "Assets/Materials/Mat_Lancha_Rapida.mat");
        }

        // 3. Buscar o crear el hijo visual bajo la raiz Lancha_Rapida_Jugador_Continente
        GameObject raizLancha = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (raizLancha == null)
        {
            Debug.LogError("No se encontro la raiz 'Lancha_Rapida_Jugador_Continente'.");
            return;
        }

        Transform hijoVisual = raizLancha.transform.Find("Lancha_Visual_Modelo");
        if (hijoVisual == null)
        {
            GameObject nuevoHijo = new GameObject("Lancha_Visual_Modelo");
            hijoVisual = nuevoHijo.transform;
            hijoVisual.SetParent(raizLancha.transform, false);
        }

        // 4. Posicionar, rotar y escalar exactamente
        hijoVisual.localPosition = new Vector3(0f, 0f, -2.34f);
        hijoVisual.localRotation = Quaternion.Euler(-90f, -90f, 0f);
        hijoVisual.localScale = Vector3.one;

        // 5. Asignar MeshFilter y MeshRenderer
        MeshFilter mf = hijoVisual.GetComponent<MeshFilter>();
        if (mf == null) mf = hijoVisual.gameObject.AddComponent<MeshFilter>();
        mf.sharedMesh = lanchaMesh;

        MeshRenderer mr = hijoVisual.GetComponent<MeshRenderer>();
        if (mr == null) mr = hijoVisual.gameObject.AddComponent<MeshRenderer>();
        mr.sharedMaterial = matLancha;
        mr.enabled = true;

        EditorUtility.SetDirty(hijoVisual.gameObject);
        EditorUtility.SetDirty(raizLancha);

        // Guardar la escena
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();

        Debug.Log(">>> [EXITO TOTAL] MALLA DE LA LANCHA ASIGNADA Y 100% VISIBLE EN LA ESCENA <<<");
    }
}
