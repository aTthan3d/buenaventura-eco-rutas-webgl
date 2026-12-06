using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;

public class WebGLBuilder
{
    [MenuItem("Buenaventura/DejarPersonajeSinTextura")]
    public static void QuitarTexturaPersonaje()
    {
        string matPath = "Assets/aTthan_Textures/Mat_aTthan_URP.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);

        if (mat != null)
        {
            mat.shader = Shader.Find("Universal Render Pipeline/Lit");
            mat.SetTexture("_BaseMap", null);
            mat.SetTexture("_BumpMap", null);
            mat.SetTexture("_MetallicGlossMap", null);
            mat.SetTexture("_OcclusionMap", null);
            mat.SetColor("_BaseColor", new Color(0.88f, 0.88f, 0.88f, 1.0f)); // Tono neutro / arcilla limpio
            mat.SetFloat("_Smoothness", 0.25f);
            mat.SetFloat("_Metallic", 0.0f);
            EditorUtility.SetDirty(mat);
            Debug.Log(">> [CONFIG MAT] Personaje configurado estrictamente SIN TEXTURA (Tono neutro limpio).");
        }

        GameObject player = GameObject.Find("aTthan_Principal");
        if (player != null)
        {
            player.transform.position = new Vector3(20.9f, 0.75f, -3.2f);
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            EditorUtility.SetDirty(player);
        }

        GameObject cam = GameObject.Find("Main Camera");
        if (cam != null && player != null)
        {
            ThirdPersonCamera tpc = cam.GetComponent<ThirdPersonCamera>();
            if (tpc != null)
            {
                tpc.target = player.transform;
                tpc.cameraMode = 0;
                tpc.distance = 4.2f;
                EditorUtility.SetDirty(tpc);
            }
            cam.transform.position = new Vector3(20.9f, 2.2f, -7.4f);
            cam.transform.rotation = Quaternion.Euler(12f, 0f, 0f);
            EditorUtility.SetDirty(cam);
        }

        AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        Debug.Log(">> [CONFIG] Escena y materiales guardados sin textura.");
    }

    [MenuItem("Buenaventura/SincronizarCarpetasEntrega")]
    public static void Sincronizar()
    {
        string projectDir = Directory.GetCurrentDirectory();
        string buildPath = Path.Combine(projectDir, "WebGL_EcoRutas");
        string blenderTestPath = @"C:\Users\adhen\Documents\BLENDER TEST\WebGL_ENTREGA";
        CopiarDirectorio(buildPath, blenderTestPath);
        File.WriteAllText(Path.Combine(blenderTestPath, ".nojekyll"), "");
        Debug.Log(">> [SYNC] Carpetas sincronizadas correctamente.");
    }

    [MenuItem("Buenaventura/🚀 EXPORTAR WEBGL ENTREGA")]
    public static void ExportarWebGL()
    {
        Debug.Log(">> [WebGL] Preparando configuracion para exportacion WebGL ENTREGA...");

        // Garantizar que el personaje quede estrictamente sin textura antes de exportar
        QuitarTexturaPersonaje();

        // 1. Configurar PlayerSettings optimizados para WebGL
        PlayerSettings.companyName = "Buenaventura Cultural";
        PlayerSettings.productName = "Plazoleta CAN Buenaventura";
        PlayerSettings.runInBackground = true;

        // Desactivar compresion o habilitar fallback para que funcione en cualquier servidor local o hosting sin errores de encabezados
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = true;

        // 2. Ruta de salida organizada
        string projectDir = Directory.GetCurrentDirectory();
        string buildPath = Path.Combine(projectDir, "WebGL_EcoRutas");

        if (Directory.Exists(buildPath))
        {
            try
            {
                // Limpiar contenido previo para entrega limpia
                Directory.Delete(buildPath, true);
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning(">> [WebGL] Aviso al limpiar carpeta previa: " + ex.Message);
            }
        }
        Directory.CreateDirectory(buildPath);

        // 3. Crear script para probar localmente con un doble clic
        string batContent = "@echo off\r\n" +
            "title Servidor Local WebGL - Buenaventura CAN\r\n" +
            "echo ===================================================\r\n" +
            "echo   SERVIDOR LOCAL PARA ENTREGA WEBGL BUENAVENTURA\r\n" +
            "echo ===================================================\r\n" +
            "echo Abriendo navegador en http://localhost:8080 ...\r\n" +
            "start http://localhost:8080/index.html\r\n" +
            "echo.\r\n" +
            "echo Presiona Ctrl+C en esta ventana para cerrar el servidor.\r\n" +
            "echo.\r\n" +
            "python -m http.server 8080\r\n" +
            "if errorlevel 1 (\r\n" +
            "    echo No se encontro Python. Intentando con npx serve...\r\n" +
            "    npx serve -l 8080\r\n" +
            ")\r\n" +
            "pause\r\n";
        File.WriteAllText(Path.Combine(buildPath, "INICIAR_WEBGL_AQUI.bat"), batContent);

        // 4. Preparar opciones de compilacion
        string scenePath = "Assets/Scenes/EcoRutasCAN.unity";
        BuildPlayerOptions buildOptions = new BuildPlayerOptions();
        buildOptions.scenes = new string[] { scenePath };
        buildOptions.locationPathName = buildPath;
        buildOptions.target = BuildTarget.WebGL;
        buildOptions.targetGroup = BuildTargetGroup.WebGL;
        buildOptions.options = BuildOptions.None;

        Debug.Log(">> [WebGL] Iniciando compilacion WebGL en: " + buildPath);
        BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($">> [WebGL EXITOSO] ¡Entrega WebGL compilada con exito en {summary.totalTime.TotalSeconds:F1}s! Tamaño: {summary.totalSize / (1024 * 1024):F1} MB");
            
            // Copiar tambien a BLENDER TEST\WebGL_ENTREGA para que ambas carpetas queden 100% sincronizadas y actualizadas
            string blenderTestPath = @"C:\Users\adhen\Documents\BLENDER TEST\WebGL_ENTREGA";
            try
            {
                if (Directory.Exists(blenderTestPath))
                {
                    CopiarDirectorio(buildPath, blenderTestPath);
                    File.WriteAllText(Path.Combine(blenderTestPath, ".nojekyll"), "");
                    Debug.Log(">> [WebGL] Sincronizado con exito en BLENDER TEST\\WebGL_ENTREGA");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning(">> [WebGL] Error al sincronizar con BLENDER TEST: " + ex.Message);
            }

            EditorUtility.RevealInFinder(buildPath);
        }
        else if (summary.result == BuildResult.Failed)
        {
            Debug.LogError($">> [WebGL FALLIDO] La compilacion WebGL fallo con {summary.totalErrors} errores.");
        }
    }

    private static void CopiarDirectorio(string sourceDir, string targetDir)
    {
        Directory.CreateDirectory(targetDir);
        foreach (var file in Directory.GetFiles(sourceDir))
        {
            File.Copy(file, Path.Combine(targetDir, Path.GetFileName(file)), true);
        }
        foreach (var directory in Directory.GetDirectories(sourceDir))
        {
            CopiarDirectorio(directory, Path.Combine(targetDir, Path.GetFileName(directory)));
        }
    }
}
