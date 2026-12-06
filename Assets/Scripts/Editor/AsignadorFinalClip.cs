using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public class AsignadorFinalClip
{
    static AsignadorFinalClip()
    {
        EditorApplication.delayCall += Forzar;
    }

    [MenuItem("Buenaventura/Vincular Musica Ahora")]
    public static void Forzar()
    {
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Rumba Marimbera.mp3");
        GameObject marimba = GameObject.Find("Marimba de Chonta");
        if (marimba != null && clip != null)
        {
            AudioSource src = marimba.GetComponent<AudioSource>();
            if (src == null) src = marimba.AddComponent<AudioSource>();
            src.clip = clip;
            src.playOnAwake = true;
            src.loop = true;
            src.spatialBlend = 1.0f;
            src.minDistance = 4f;
            src.maxDistance = 35f;
            src.volume = 0.85f;
            EditorUtility.SetDirty(src);
            EditorUtility.SetDirty(marimba);
            AssetDatabase.SaveAssets();
            Debug.Log(">> [Buenaventura] ¡CLIP RUMBA MARIMBERA CONECTADO EXITOSAMENTE!");
        }
    }
}
