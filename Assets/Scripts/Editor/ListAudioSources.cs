using UnityEngine;
using UnityEditor;

public class ListAudioSources : Editor
{
    [MenuItem("Buenaventura/Listar Fuentes de Audio")]
    public static void Listar()
    {
        var srcs = Resources.FindObjectsOfTypeAll<AudioSource>();
        foreach (var s in srcs)
        {
            if (s.gameObject.scene.name != null)
            {
                Debug.Log(string.Format("AudioSource en '{0}' (clip: {1}): spatialBlend={2}, minD={3}, maxD={4}, vol={5}, rolloff={6}",
                    s.gameObject.name,
                    (s.clip != null ? s.clip.name : "null"),
                    s.spatialBlend,
                    s.minDistance,
                    s.maxDistance,
                    s.volume,
                    s.rolloffMode));
            }
        }
    }
}
