#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.Collections.Generic;

public class SetupUltimate : MonoBehaviour
{
    [MenuItem("Herramientas/4. CREAR PERSONAJE DEFINITIVO (Mixamo T con Piel)")]
    public static void SpawnUltimate()
    {
        // 1. Limpiar escena
        GameObject[] roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        List<GameObject> toDelete = new List<GameObject>();
        foreach (GameObject go in roots) { if (go.name.Contains("aTthan")) toDelete.Add(go); }
        foreach (GameObject go in toDelete) { DestroyImmediate(go); }

        // 2. Traer el modelo aTthanMaximo T.fbx (EL QUE SÍ TIENE PIEL DE MIXAMO)
        string modelPath = "Assets/aTthanMaximo T.fbx";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (prefab == null) {
            Debug.LogError("No se encuentra " + modelPath);
            return;
        }
        
        // Asegurar que sea Humanoid y escala 100
        ModelImporter importer = AssetImporter.GetAtPath(modelPath) as ModelImporter;
        if (importer != null) {
            importer.animationType = ModelImporterAnimationType.Human;
            if (importer.globalScale < 10f) importer.globalScale = 100f; // Fix de escala
            importer.SaveAndReimport();
        }

        GameObject mainPlayer = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        mainPlayer.name = "aTthan_Principal";
        mainPlayer.transform.position = new Vector3(0, 3f, 25f);
        
        // 3. Físicas
        CharacterController cc = mainPlayer.AddComponent<CharacterController>();
        cc.center = new Vector3(0, 0.9f, 0);
        cc.radius = 0.3f;
        cc.height = 1.8f;

        // 4. Animador Controller
        Animator anim = mainPlayer.GetComponent<Animator>();
        if (anim == null) anim = mainPlayer.AddComponent<Animator>();
        anim.applyRootMotion = false;
        
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(modelPath);
        foreach(Object o in assets) { if(o is Avatar) { anim.avatar = o as Avatar; break; } }

        string animPath = "Assets/Animaciones/aTthanMixamoFinal.controller";
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(animPath);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);

        AnimationClip walkClip = GetClip("Assets/aTthanMaximo@Swagger Walk 4unity.fbx");
        AnimationClip idleClip = GetClip(modelPath); // La pose T perfecta de Mixamo
        
        var root = controller.layers[0].stateMachine;
        var idleState = root.AddState("Idle"); idleState.motion = idleClip;
        var walkState = root.AddState("Walk"); walkState.motion = walkClip;
        
        var idleToWalk = idleState.AddTransition(walkState);
        idleToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        idleToWalk.duration = 0.1f;
        var walkToIdle = walkState.AddTransition(idleState);
        walkToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        walkToIdle.duration = 0.1f;

        anim.runtimeAnimatorController = controller;
        anim.enabled = true;

        // 5. Controles y Cámara
        ThirdPersonMovement mov = mainPlayer.AddComponent<ThirdPersonMovement>();
        Camera cam = Camera.main;
        if (cam == null) cam = GameObject.FindObjectOfType<Camera>();
        if (cam != null) {
            mov.cameraTransform = cam.transform;
            ThirdPersonCamera tpc = cam.gameObject.GetComponent<ThirdPersonCamera>();
            if (tpc == null) tpc = cam.gameObject.AddComponent<ThirdPersonCamera>();
            tpc.target = mainPlayer.transform;
        }

        Debug.Log("¡Personaje Definitivo Creado!");
    }

    private static AnimationClip GetClip(string path)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
        foreach (Object asset in assets) {
            if (asset is AnimationClip && !asset.name.StartsWith("__preview__")) return asset as AnimationClip;
        }
        return null;
    }
}
#endif
