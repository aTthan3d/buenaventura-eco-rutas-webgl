using UnityEngine;
using UnityEditor;

public class DiagnosticarLanchaYEscena : Editor
{
    [MenuItem("Buenaventura/Diagnosticar Lancha y Escena")]
    public static void Diagnosticar()
    {
        Debug.Log("=== DIAGNOSTICO DE LANCHA, MALLAS Y MATERIALES ===");

        // 1. Inspeccionar Plazoleta_CAN_v2.fbx
        var subAssets = AssetDatabase.LoadAllAssetsAtPath("Assets/Plazoleta_CAN_v2.fbx");
        Debug.Log($"Total sub-assets en Plazoleta_CAN_v2.fbx: {subAssets.Length}");
        foreach (var a in subAssets)
        {
            if (a is Material mat)
            {
                Debug.Log($"[FBX Material] {mat.name}");
            }
            else if (a is Mesh mesh && (mesh.name.ToLower().Contains("lancha") || mesh.name.ToLower().Contains("bote")))
            {
                Debug.Log($"[FBX Mesh] {mesh.name} - Vertices: {mesh.vertexCount}, Bounds: {mesh.bounds}");
            }
        }

        // 2. Inspeccionar GameObject en escena
        GameObject lancha = GameObject.Find("Lancha_Rapida_Jugador_Continente");
        if (lancha != null)
        {
            Debug.Log($"Lancha raiz pos: {lancha.transform.position}, rot: {lancha.transform.eulerAngles}");
            Transform visual = lancha.transform.Find("Lancha_Visual_Modelo");
            if (visual != null)
            {
                MeshRenderer mr = visual.GetComponent<MeshRenderer>();
                MeshFilter mf = visual.GetComponent<MeshFilter>();
                Debug.Log($"Lancha_Visual_Modelo: pos={visual.localPosition}, rot={visual.localEulerAngles}, scale={visual.localScale}");
                if (mf != null && mf.sharedMesh != null)
                {
                    Debug.Log($"Mesh: {mf.sharedMesh.name}, bounds={mf.sharedMesh.bounds}");
                }
                if (mr != null)
                {
                    Debug.Log($"Renderer: enabled={mr.enabled}, isVisible={mr.isVisible}, mat={mr.sharedMaterial?.name}");
                }
            }
            else
            {
                Debug.LogWarning("NO tiene hijo Lancha_Visual_Modelo!");
            }
        }

        // 3. Inspeccionar Ballena
        GameObject ballena = GameObject.Find("Ballena_Yubarta_Salto");
        if (ballena != null)
        {
            WhaleBreachController wbc = ballena.GetComponent<WhaleBreachController>();
            Debug.Log($"Ballena encontrada. WBC: posBase={wbc?.posicionBaseAgua}, prof={wbc?.profundidadSumergida}, alturaMax={wbc?.alturaBreachMax}");
        }

        // 4. Inspeccionar AudioSources de Musica
        AudioSource[] audios = GameObject.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        Debug.Log($"Total AudioSources en escena: {audios.Length}");
        foreach (var a in audios)
        {
            if (a.clip != null && a.isPlaying || a.playOnAwake)
            {
                Debug.Log($"AudioSource en '{a.gameObject.name}': clip={a.clip.name}, blend3D={a.spatialBlend}, rolloff={a.rolloffMode}, min={a.minDistance}, max={a.maxDistance}, vol={a.volume}");
            }
        }
    }
}
