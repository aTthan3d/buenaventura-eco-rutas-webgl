using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class ConfigurarMenuInicial : Editor
{
    [MenuItem("Buenaventura/Configurar Menu Seleccion Personaje")]
    public static void Configurar()
    {
        GameObject canvasMenu = GameObject.Find("Menu_Seleccion_Personaje");
        if (canvasMenu == null)
        {
            canvasMenu = new GameObject("Menu_Seleccion_Personaje");
        }

        MenuSeleccionPersonaje menu = canvasMenu.GetComponent<MenuSeleccionPersonaje>();
        if (menu == null) menu = canvasMenu.AddComponent<MenuSeleccionPersonaje>();
        MenuSeleccionPersonaje.menuActivo = true;

        EditorUtility.SetDirty(canvasMenu);

        var scene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log(">> [EXITO] Menu de Seleccion de Personaje configurado y guardado en SampleScene_v2.");
    }
}
