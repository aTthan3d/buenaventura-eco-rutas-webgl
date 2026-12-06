#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class PlayerSetup : MonoBehaviour
{
    [MenuItem("Herramientas/Reemplazar por aTthanMaximo T (El Definitivo)")]
    public static void ReplaceWithWalking()
    {
        // Encontrar al viejo
        GameObject oldPlayer = GameObject.Find("LordaTthan2BONESCLEAR");
        if (oldPlayer == null) oldPlayer = GameObject.Find("aTthan2");

        Vector3 pos = oldPlayer != null ? oldPlayer.transform.position : new Vector3(0,0,0);
        
        // Cargar el modelo que ya camina
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/aTthanMaximo T.fbx");
        if (prefab == null) {
            Debug.LogError("No se encontró aTthan Walking.fbx en Assets/Animaciones.");
            return;
        }

        GameObject newPlayer = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        newPlayer.name = "aTthan_Principal";
        newPlayer.transform.position = pos;

        // Eliminar el viejo
        if (oldPlayer != null && oldPlayer != newPlayer) {
            DestroyImmediate(oldPlayer);
        }

        // Aplicar los scripts
        if (newPlayer.GetComponent<CharacterController>() == null) newPlayer.AddComponent<CharacterController>();
        if (newPlayer.GetComponent<ThirdPersonMovement>() == null) newPlayer.AddComponent<ThirdPersonMovement>();

        // Aplicar el Animator Controller que creamos antes
        Animator anim = newPlayer.GetComponent<Animator>();
        if (anim == null) anim = newPlayer.AddComponent<Animator>();
        
        UnityEditor.Animations.AnimatorController controller = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Animaciones/aTthanController.controller");
        anim.runtimeAnimatorController = controller;
        anim.enabled = true;

        Camera cam = Camera.main;
        if (cam != null)
        {
            ThirdPersonCamera tpc = cam.gameObject.GetComponent<ThirdPersonCamera>();
            if (tpc == null) tpc = cam.gameObject.AddComponent<ThirdPersonCamera>();
            tpc.target = newPlayer.transform;
        }

        Debug.Log("¡Personaje reemplazado por la versión Walking y configurado con controles!");
    }
}
#endif

