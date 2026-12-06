#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class AnimationSetup : MonoBehaviour
{
    [MenuItem("Herramientas/Configurar Animaciones Mixamo")]
    public static void Setup()
    {
        string path = "Assets/Animaciones/aTthanController.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (controller == null) {
            controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        } else {
            // Limpiar si ya existe
            controller.layers[0].stateMachine.states = new ChildAnimatorState[0];
            controller.parameters = new AnimatorControllerParameter[0];
        }

        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("PlayMarimba", AnimatorControllerParameterType.Trigger);

        AnimationClip walkClip = GetClip("Assets/Animaciones/aTthan Walking.fbx");
        AnimationClip pushClip = GetClip("Assets/Animaciones/aTthan Button Pushing.fbx");
        AnimationClip idleClip = GetClip("Assets/Animaciones/AtTHAN Push Stop.fbx"); 
        
        if (idleClip == null) idleClip = walkClip; // fallback

        var root = controller.layers[0].stateMachine;
        
        var idleState = root.AddState("Idle");
        idleState.motion = idleClip;

        var walkState = root.AddState("Walk");
        walkState.motion = walkClip;
        
        var pushState = root.AddState("PushMarimba");
        pushState.motion = pushClip;

        var idleToWalk = idleState.AddTransition(walkState);
        idleToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        idleToWalk.duration = 0.15f;

        var walkToIdle = walkState.AddTransition(idleState);
        walkToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        walkToIdle.duration = 0.15f;

        var anyToPush = root.AddAnyStateTransition(pushState);
        anyToPush.AddCondition(AnimatorConditionMode.If, 0, "PlayMarimba");
        anyToPush.duration = 0.1f;

        var pushToIdle = pushState.AddTransition(idleState);
        pushToIdle.hasExitTime = true;
        pushToIdle.exitTime = 0.85f;
        pushToIdle.duration = 0.2f;

        GameObject player = GameObject.Find("LordaTthan2BONESCLEAR");
        if (player == null) player = GameObject.Find("aTthan2");
        
        if (player != null)
        {
            Animator anim = player.GetComponent<Animator>();
            if (anim == null) anim = player.AddComponent<Animator>();
            anim.runtimeAnimatorController = controller;
            anim.enabled = true; // ¡Encender el animator real!
            
            // Quitar el procedural viejo
            var proc = player.GetComponent("ProceduralWalkAnimation");
            if (proc != null) DestroyImmediate(proc);
        }

        Debug.Log("¡Animaciones Mixamo configuradas con éxito!");
    }

    private static AnimationClip GetClip(string path)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
        foreach (Object asset in assets)
        {
            if (asset is AnimationClip && !asset.name.StartsWith("__preview__"))
            {
                return asset as AnimationClip;
            }
        }
        return null;
    }
}
#endif
