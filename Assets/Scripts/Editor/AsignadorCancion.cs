using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public class AsignadorCancion
{
    static AsignadorCancion()
    {
        EditorApplication.delayCall += AsignarClip;
    }

    public static void AsignarClip()
    {
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Rumba Marimbera.mp3");
        if (clip == null) return;

        GameObject marimba = GameObject.Find("Marimba de Chonta");
        if (marimba == null) marimba = GameObject.Find("Marimba");
        if (marimba != null)
        {
            AudioSource src = marimba.GetComponent<AudioSource>();
            if (src == null) src = marimba.AddComponent<AudioSource>();

            src.clip = clip;
            src.playOnAwake = true;
            src.loop = true;
            src.spatialBlend = 1.0f; // 3D
            src.minDistance = 4.0f;
            src.maxDistance = 32.0f;
            src.volume = 0.85f;

            EditorUtility.SetDirty(marimba);
            AssetDatabase.SaveAssets();
            Debug.Log(">> [Buenaventura] 'Rumba Marimbera.mp3' vinculada a la Marimba de Chonta con exito.");
        }
    }
}
