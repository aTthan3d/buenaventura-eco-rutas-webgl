using UnityEngine;
using UnityEditor;

public class SetPlayerPier : Editor
{
    [MenuItem("Buenaventura/Ubicar Jugador en Muelle")]
    public static void Ubicar()
    {
        GameObject p = GameObject.Find("aTthan_Principal");
        if (p != null)
        {
            p.transform.position = new Vector3(38.0f, 0.5f, 24.0f);
            p.transform.rotation = Quaternion.Euler(0f, 90f, 0f); // Mirando al mar y la lancha
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
            UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
            Debug.Log("Jugador ubicado al inicio del embarcadero frente a la lancha y puente!");
        }
    }
}
