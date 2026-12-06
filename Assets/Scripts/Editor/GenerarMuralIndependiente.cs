using UnityEngine;
using UnityEditor;

public class GenerarMuralIndependiente
{
    [MenuItem("Buenaventura/2. Crear Cuadro del Mural en la Escena")]
    public static void CrearMural()
    {
        // 1. Buscar textura
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/mural_buenaventura.jpg");
        if (tex == null)
        {
            Debug.LogError("No se encontro la imagen Assets/mural_buenaventura.jpg");
            return;
        }

        // 2. Crear o cargar Material URP Lit
        string matPath = "Assets/Mat_Mural_Buenaventura.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, matPath);
        }

        mat.mainTexture = tex;
        mat.color = Color.white;
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.2f);
        EditorUtility.SetDirty(mat);

        // 3. Crear el GameObject si ya existe o crear uno nuevo
        GameObject muralObj = GameObject.Find("Mural_Buenaventura_Independiente");
        if (muralObj != null)
        {
            GameObject.DestroyImmediate(muralObj);
        }

        muralObj = new GameObject("Mural_Buenaventura_Independiente");

        // Marco Exterior (Azul)
        GameObject marco = GameObject.CreatePrimitive(PrimitiveType.Cube);
        marco.name = "Marco_Azul";
        marco.transform.SetParent(muralObj.transform);
        marco.transform.localPosition = Vector3.zero;
        marco.transform.localScale = new Vector3(8.8f, 21.0f, 0.3f);

        string marcoMatPath = "Assets/Mat_MarcoAzul.mat";
        Material marcoMat = AssetDatabase.LoadAssetAtPath<Material>(marcoMatPath);
        if (marcoMat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            marcoMat = new Material(shader);
            AssetDatabase.CreateAsset(marcoMat, marcoMatPath);
        }
        marcoMat.color = new Color(0.02f, 0.22f, 0.7f);
        marco.GetComponent<Renderer>().sharedMaterial = marcoMat;

        // Lienzo / Plano del Mural
        GameObject lienzo = GameObject.CreatePrimitive(PrimitiveType.Quad);
        lienzo.name = "Lienzo_Mural";
        lienzo.transform.SetParent(muralObj.transform);
        lienzo.transform.localPosition = new Vector3(0f, 0f, -0.16f); // Ligeramente adelante del marco
        lienzo.transform.localScale = new Vector3(8.4f, 20.4f, 1.0f);
        lienzo.transform.localRotation = Quaternion.Euler(0, 180, 0); // Orientado hacia el frente

        lienzo.GetComponent<Renderer>().sharedMaterial = mat;

        // Colocarlo en la escena cerca de la cámara / plaza para que sea fácil moverlo
        muralObj.transform.position = new Vector3(0, 15f, 0);

        Selection.activeGameObject = muralObj;
        EditorGUIUtility.PingObject(muralObj);

        Debug.Log(">> ¡Mural de Buenaventura creado! Ahora puedes moverlo y rotarlo exactamente donde quieras en la fachada.");
    }
}
