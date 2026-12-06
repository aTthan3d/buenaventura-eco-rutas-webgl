using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public class ReparadorAutomaticoEscena
{
    static ReparadorAutomaticoEscena()
    {
        EditorApplication.delayCall += EjecutarReparacion;
    }

    [MenuItem("Buenaventura/⚡ REPARAR AHORA MISMO")]
    public static void EjecutarReparacion()
    {
        GameObject player = GameObject.Find("aTthan_Principal");
        if (player == null) player = GameObject.Find("aTthanMaximo T");
        if (player == null) return;

        // 1. Ocultar cubo blanco, camara y luz que tapan la vista
        Transform c = player.transform.Find("Cube");
        if (c != null) c.gameObject.SetActive(false);
        Transform camIn = player.transform.Find("Camera");
        if (camIn != null) camIn.gameObject.SetActive(false);
        Transform luzIn = player.transform.Find("Light");
        if (luzIn != null) luzIn.gameObject.SetActive(false);

        // 2. Conectar CharacterController y Animator
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc == null) cc = player.AddComponent<CharacterController>();
        cc.center = new Vector3(0, 0.95f, 0);
        cc.radius = 0.35f;
        cc.height = 1.9f;

        Animator anim = player.GetComponent<Animator>();
        if (anim == null) anim = player.AddComponent<Animator>();
        RuntimeAnimatorController rac = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animaciones/aTthanMixamoFinal.controller");
        if (rac != null) anim.runtimeAnimatorController = rac;

        ThirdPersonMovement mov = player.GetComponent<ThirdPersonMovement>();
        if (mov == null) mov = player.AddComponent<ThirdPersonMovement>();
        mov.controller = cc;
        mov.animator = anim;

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mov.cameraTransform = mainCam.transform;
            ThirdPersonCamera tpc = mainCam.GetComponent<ThirdPersonCamera>();
            if (tpc == null) tpc = mainCam.gameObject.AddComponent<ThirdPersonCamera>();
            tpc.target = player.transform;
            tpc.distance = 4.5f;
            tpc.cameraMode = 0;
            EditorUtility.SetDirty(mainCam);
        }

        // 3. Audio 3D de Rumba Rumbera en la Marimba
        GameObject marimba = GameObject.Find("Marimba de Chonta");
        if (marimba == null) marimba = GameObject.Find("Marimba");
        if (marimba != null)
        {
            AudioSource aSrc = marimba.GetComponent<AudioSource>();
            if (aSrc == null) aSrc = marimba.AddComponent<AudioSource>();

            string[] guids = AssetDatabase.FindAssets("rumba", new[] { "Assets" });
            foreach (var guid in guids)
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                if (p.EndsWith(".mp3") || p.EndsWith(".wav") || p.EndsWith(".ogg"))
                {
                    aSrc.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(p);
                    break;
                }
            }
            aSrc.playOnAwake = true;
            aSrc.loop = true;
            aSrc.spatialBlend = 1.0f;
            aSrc.minDistance = 3f;
            aSrc.maxDistance = 30f;
            aSrc.volume = 0.85f;
            EditorUtility.SetDirty(marimba);
        }

        EditorUtility.SetDirty(player);
        AssetDatabase.SaveAssets();
        Debug.Log(">> [Buenaventura] ¡Escena, movimientos, camara y audio 3D reparados al 100%!");
    }
}
