using UnityEngine;
using UnityEditor;

public class OrganizadorProyectoBuenaventura
{
    [MenuItem("Buenaventura/ORGANIZAR TODO EN UN BOTON")]
    public static void OrganizarTodo()
    {
        Debug.Log(">> [Buenaventura] Iniciando organizacion integral del proyecto...");

        GameObject player = GameObject.Find("aTthan_Principal");
        if (player == null) player = GameObject.Find("aTthanMaximo T");
        if (player == null)
        {
            string fbxPath = "Assets/aTthanMaximo T.fbx";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath) == null)
            {
                string[] guids = AssetDatabase.FindAssets("aTthanMaximo t:Model");
                if (guids.Length > 0) fbxPath = AssetDatabase.GUIDToAssetPath(guids[0]);
            }
            GameObject fbxPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (fbxPrefab != null)
            {
                player = (GameObject)Object.Instantiate(fbxPrefab);
                player.name = "aTthan_Principal";
                player.transform.position = new Vector3(22f, 0.3f, 22.3f);
                Undo.RegisterCreatedObjectUndo(player, "Instantiate aTthan_Principal");
                Debug.Log(">> [Buenaventura] Personaje recreado desde el modelo original!");
            }
        }
        if (player == null)
        {
            Debug.LogError(">> No se encontro el GameObject del jugador (aTthan_Principal).");
            return;
        }

        // Eliminar cubo blanco, camara y luz sobrantes de Blender
        string[] molestos = new string[] { "Cube", "Camera", "Light" };
        foreach (string m in molestos)
        {
            Transform t = player.transform.Find(m);
            if (t != null)
            {
                Object.DestroyImmediate(t.gameObject);
            }
        }

        // CharacterController adaptado a la estatura del personaje Chibi (~1.3m)
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc == null) cc = player.AddComponent<CharacterController>();
        cc.center = new Vector3(0f, 0.65f, 0f);
        cc.radius = 0.35f;
        cc.height = 1.3f;
        cc.skinWidth = 0.02f;
        cc.minMoveDistance = 0.001f;

        // Animator y Controller
        Animator anim = player.GetComponent<Animator>();
        if (anim == null) anim = player.AddComponent<Animator>();
        anim.applyRootMotion = false; // DESACTIVAR Root Motion para que CharacterController controle la posicion sin enterrarse
        
        // Avatar Humanoid a escala real
        Avatar avatar = AssetDatabase.LoadAssetAtPath<Avatar>("Assets/aTthanMaximo T.fbx");
        if (avatar != null && avatar.isValid && avatar.isHuman)
        {
            anim.avatar = avatar;
        }

        // Corregir caminata en el Animator Controller (reemplazar Swagger Walk por Walking normal Humanoid)
        var animController = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>("Assets/Animaciones/aTthanMixamoFinal.controller");
        if (animController != null)
        {
            AnimationClip walkClip = null;
            foreach (var sub in AssetDatabase.LoadAllAssetsAtPath("Assets/Animaciones/aTthan Walking.fbx"))
            {
                if (sub is AnimationClip c && !c.name.StartsWith("__preview__")) { walkClip = c; break; }
            }
            AnimationClip runClip = null;
            foreach (var sub in AssetDatabase.LoadAllAssetsAtPath("Assets/Correr.fbx"))
            {
                if (sub is AnimationClip c && !c.name.StartsWith("__preview__")) { runClip = c; break; }
            }

            bool controllerDirty = false;
            foreach (var layer in animController.layers)
            {
                foreach (var childState in layer.stateMachine.states)
                {
                    if (childState.state.name == "Walk" && walkClip != null)
                    {
                        childState.state.motion = walkClip;
                        controllerDirty = true;
                        Debug.Log(">> [Buenaventura] Estado 'Walk' asignado con: " + walkClip.name + " (isHumanMotion=" + walkClip.isHumanMotion + ")");
                    }
                    if (childState.state.name == "Correr" && runClip != null)
                    {
                        childState.state.motion = runClip;
                        controllerDirty = true;
                        Debug.Log(">> [Buenaventura] Estado 'Correr' asignado con: " + runClip.name + " (isHumanMotion=" + runClip.isHumanMotion + ")");
                    }
                }
            }
            if (controllerDirty)
            {
                EditorUtility.SetDirty(animController);
                AssetDatabase.SaveAssets();
            }
            anim.runtimeAnimatorController = animController;
        }

        // Material y Texturas Completas (Piel, Ropa, Sombrero)
        Mesh meshFbx = null;
        GameObject fbxObj = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/aTthanMaximo T.fbx");
        if (fbxObj != null)
        {
            var fbxSmr = fbxObj.GetComponentInChildren<SkinnedMeshRenderer>(true);
            if (fbxSmr != null) meshFbx = fbxSmr.sharedMesh;
        }
        if (meshFbx == null)
        {
            foreach (var sub in AssetDatabase.LoadAllAssetsAtPath("Assets/aTthanMaximo T.fbx"))
            {
                if (sub is Mesh m) { meshFbx = m; break; }
            }
        }

        Material charMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/aTthan_Textures/Mat_aTthan_URP.mat");
        if (charMat != null)
        {
            // Limpiar mapas de ruido (Normal y Metallic viejos) que pixelan y manchan la textura de cerca
            charMat.DisableKeyword("_NORMALMAP");
            charMat.DisableKeyword("_METALLICSPECGLOSSMAP");
            charMat.SetTexture("_BumpMap", null);
            charMat.SetTexture("_MetallicGlossMap", null);
            charMat.SetFloat("_Metallic", 0.0f);
            charMat.SetFloat("_Smoothness", 0.15f);
            
            // Activar Render Face: Both (Doble cara) para cerrar fracturas y huecos en cuello/hombros
            charMat.SetFloat("_Cull", 0.0f); // 0 = Both (Off), 2 = Back
            charMat.doubleSidedGI = true;

            // Asignar BaseMap si esta vacio
            if (charMat.GetTexture("_BaseMap") == null)
            {
                string[] texGuids = AssetDatabase.FindAssets("t:Texture2D", new string[] { "Assets/aTthan_Textures" });
                Texture2D bestTex = null;
                foreach (var g in texGuids)
                {
                    string p = AssetDatabase.GUIDToAssetPath(g);
                    if (p.EndsWith("texture_diffuse.png") || p.EndsWith("shaded.png") || p.EndsWith("diffuse.png"))
                    {
                        bestTex = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
                        break;
                    }
                    if (bestTex == null && !p.Contains("normal") && !p.Contains("metallic") && !p.Contains("roughness") && !p.Contains("pbr"))
                    {
                        bestTex = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
                    }
                }
                if (bestTex != null)
                {
                    charMat.SetTexture("_BaseMap", bestTex);
                    Debug.Log(">> [Buenaventura] Textura re-conectada a BaseMap: " + bestTex.name);
                }
            }

            // Optimizar nitidez maxima del BaseMap (eliminar pixelado)
            Texture baseTex = charMat.GetTexture("_BaseMap");
            if (baseTex != null)
            {
                string texPath = AssetDatabase.GetAssetPath(baseTex);
                TextureImporter ti = AssetImporter.GetAtPath(texPath) as TextureImporter;
                if (ti != null)
                {
                    ti.filterMode = FilterMode.Bilinear;
                    ti.anisoLevel = 16;
                    ti.maxTextureSize = 4096;
                    ti.textureCompression = TextureImporterCompression.Uncompressed;
                    ti.SaveAndReimport();
                    Debug.Log(">> [Buenaventura] Textura optimizada a maxima resolucion (4096, nitida, sin pixelado)!");
                }
            }
            EditorUtility.SetDirty(charMat);
        }

        SkinnedMeshRenderer[] smrs = player.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        foreach (var smr in smrs)
        {
            if (smr.sharedMesh == null && meshFbx != null)
            {
                smr.sharedMesh = meshFbx;
                Debug.Log(">> [Buenaventura] Malla 3D recuperada con exito!");
            }
            // Calidad máxima de deformación de 4 huesos para evitar desgarros y fracturas en articulaciones
            smr.quality = SkinQuality.Bone4;
            smr.updateWhenOffscreen = true;

            if (charMat != null)
            {
                Material[] mats = new Material[Mathf.Max(1, smr.sharedMaterials.Length)];
                for (int i = 0; i < mats.Length; i++) mats[i] = charMat;
                smr.sharedMaterials = mats;
            }
            EditorUtility.SetDirty(smr);
        }

        // ThirdPersonMovement
        ThirdPersonMovement mov = player.GetComponent<ThirdPersonMovement>();
        if (mov == null) mov = player.AddComponent<ThirdPersonMovement>();
        mov.controller = cc;
        mov.animator = anim;
        mov.velocidadFija = 3.5f;
        mov.maxStamina = 25.0f;

        // Limites de Escenario (ampliados para cubrir toda la Plazoleta CAN sin trabarlo)
        LimitesEscenario limites = player.GetComponent<LimitesEscenario>();
        if (limites == null) limites = player.AddComponent<LimitesEscenario>();
        limites.usarCajaLimites = true;
        limites.centroLimites = new Vector3(0f, 5f, 5f);
        limites.tamanoLimites = new Vector3(80f, 30f, 80f);
        limites.puntoRespawn = new Vector3(0f, 1.5f, 15f);
        limites.alturaMinimaMuerte = -5f;

        // ==========================================
        // 2. ORGANIZAR CAMARA PRINCIPAL
        // ==========================================
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mov.cameraTransform = mainCam.transform;
            ThirdPersonCamera tpc = mainCam.GetComponent<ThirdPersonCamera>();
            if (tpc == null) tpc = mainCam.gameObject.AddComponent<ThirdPersonCamera>();
            tpc.target = player.transform;
            tpc.distance = 5.0f;
            tpc.cameraMode = 0;
            EditorUtility.SetDirty(mainCam.gameObject);
        }

        // ==========================================
        // 3. REEMPLAZAR MARIMBA POR "MARIMBA 3D" Y CONFIGURAR AUDIO 3D
        // ==========================================
        // Ubicación en la tarima cultural
        Vector3 marimbaPos = new Vector3(20.55f, 0.82f, -1.42f);
        GameObject tarima = GameObject.Find("Tarima_Marimba_Cultural");
        if (tarima != null)
        {
            marimbaPos = new Vector3(tarima.transform.position.x, tarima.transform.position.y + 0.45f, tarima.transform.position.z);
        }

        // Eliminar marimbas y bases placeholder obsoletas
        GameObject oldMarimbaChonta = GameObject.Find("Marimba de Chonta");
        if (oldMarimbaChonta != null && oldMarimbaChonta.name != "Marimba_Cultural_3D")
        {
            Object.DestroyImmediate(oldMarimbaChonta);
        }
        GameObject oldBase = GameObject.Find("Base Marimba");
        if (oldBase != null)
        {
            Object.DestroyImmediate(oldBase);
        }

        // Cargar e instanciar el nuevo modelo 3D (Assets/MARIMBA_DE_CHONTA_3D)
        GameObject marimbaObj = GameObject.Find("Marimba_Cultural_3D");
        if (marimbaObj == null)
        {
            string[] possiblePaths = new string[] {
                "Assets/MARIMBA_DE_CHONTA_3D/base_basic_pbr.fbx",
                "Assets/MARIMBA_DE_CHONTA_3D/base.fbx",
                "Assets/MARIMBA_DE_CHONTA_3D/base_basic_shaded.fbx"
            };
            GameObject fbxMarimba = null;
            foreach (var p in possiblePaths)
            {
                fbxMarimba = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (fbxMarimba != null) break;
            }

            if (fbxMarimba != null)
            {
                marimbaObj = (GameObject)PrefabUtility.InstantiatePrefab(fbxMarimba);
                marimbaObj.name = "Marimba_Cultural_3D";
                marimbaObj.transform.position = marimbaPos;
                marimbaObj.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
                Undo.RegisterCreatedObjectUndo(marimbaObj, "Instantiate Marimba 3D");
            }
        }
        else
        {
            marimbaObj.transform.position = marimbaPos;
            marimbaObj.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        }

        if (marimbaObj != null)
        {
            // Material PBR para la Marimba 3D
            string matPath = "Assets/MARIMBA_DE_CHONTA_3D/Mat_Marimba_PBR.mat";
            Material marimbaMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (marimbaMat == null)
            {
                marimbaMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(marimbaMat, matPath);
            }
            Texture2D diffuseTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/MARIMBA_DE_CHONTA_3D/texture_diffuse.png");
            if (diffuseTex != null) marimbaMat.SetTexture("_BaseMap", diffuseTex);
            Texture2D normalTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/MARIMBA_DE_CHONTA_3D/texture_normal.png");
            if (normalTex != null)
            {
                marimbaMat.SetTexture("_BumpMap", normalTex);
                marimbaMat.EnableKeyword("_NORMALMAP");
            }
            marimbaMat.SetFloat("_Smoothness", 0.2f);
            EditorUtility.SetDirty(marimbaMat);

            foreach (var mr in marimbaObj.GetComponentsInChildren<MeshRenderer>(true))
            {
                mr.sharedMaterial = marimbaMat;
            }

            // Collider para evitar atravesar la estructura de la marimba (ajustado a escala local 100)
            BoxCollider mCol = marimbaObj.GetComponent<BoxCollider>();
            if (mCol == null) mCol = marimbaObj.AddComponent<BoxCollider>();
            mCol.center = new Vector3(0f, 0f, 0.00613f);
            mCol.size = new Vector3(0.022f, 0.010f, 0.014f);

            // AudioSource 3D justo en la marimba (suena fuertisimo cerca, tenue a lo lejos)
            AudioSource audioSrc = marimbaObj.GetComponent<AudioSource>();
            if (audioSrc == null) audioSrc = marimbaObj.AddComponent<AudioSource>();

            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Rumba Marimbera.mp3");
            if (clip != null) audioSrc.clip = clip;

            audioSrc.playOnAwake = true;
            audioSrc.loop = true;
            audioSrc.spatialBlend = 1.0f; // 100% Espacial 3D
            audioSrc.rolloffMode = AudioRolloffMode.Linear;
            audioSrc.minDistance = 2.5f;  // A menos de 2.5m suena al 100% de volumen
            audioSrc.maxDistance = 60.0f; // Se desvanece suavemente al alejarse a lo largo de la plazoleta
            audioSrc.dopplerLevel = 0.0f;
            audioSrc.volume = 1.0f;

            // Controlador de interaccion: silenciar al acercarse mucho y permitir tocar con las manos
            ControladorMarimbaCultural cmc = marimbaObj.GetComponent<ControladorMarimbaCultural>();
            if (cmc == null) cmc = marimbaObj.AddComponent<ControladorMarimbaCultural>();
            cmc.musicaAmbiente = audioSrc;
            cmc.distanciaSilenciar = 2.5f;
            cmc.distanciaReanudar = 4.0f;

            // Limpiar MarimbaKey del root para no interferir con la musica ambiental
            MarimbaKey rootKey = marimbaObj.GetComponent<MarimbaKey>();
            if (rootKey != null) Object.DestroyImmediate(rootKey);

            // Asignar MarimbaKey en teclas hijas para notas interactivas al golpear
            MeshRenderer[] childRends = marimbaObj.GetComponentsInChildren<MeshRenderer>(true);
            float baseFreq = 261.63f; // Do central (C4)
            for (int i = 0; i < childRends.Length; i++)
            {
                var r = childRends[i];
                if (r.gameObject == marimbaObj) continue;
                if (r.GetComponent<Collider>() == null)
                {
                    r.gameObject.AddComponent<BoxCollider>();
                }
                MarimbaKey key = r.GetComponent<MarimbaKey>();
                if (key == null) key = r.gameObject.AddComponent<MarimbaKey>();
                key.frequency = baseFreq * Mathf.Pow(1.059463f, i % 15);
            }

            EditorUtility.SetDirty(marimbaObj);
            Debug.Log(">> [Buenaventura] Nuevo modelo MARIMBA 3D instalado en tarima con Audio 3D corregido!");
        }

        // ==========================================
        // 4. CONFIGURAR FISICA Y CONTACTO EN VEHICULOS (AUTOS) SIN ANIMACIONES
        // ==========================================
        GameObject[] allObjects = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        System.Collections.Generic.List<GameObject> carList = new System.Collections.Generic.List<GameObject>();
        foreach (var obj in allObjects)
        {
            if (obj == null) continue;
            string lowerName = obj.name.ToLower();
            if ((lowerName.StartsWith("sedan") || lowerName.StartsWith("hatchback") || lowerName.Contains("rickshaw")) && obj.transform.parent == null)
            {
                carList.Add(obj);
            }
        }

        foreach (var car in carList)
        {
            // Desvincular de prefab para evitar que Unity revierta animaciones del FBX original
            if (PrefabUtility.IsPartOfPrefabInstance(car))
            {
                PrefabUtility.UnpackPrefabInstance(car, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            }

            // Aplicar fijacion definitiva y reseteo de partes ensambladas
            CarFixRuntime.FixCar(car);

            if (car.GetComponent<CarFixRuntime>() == null)
            {
                car.AddComponent<CarFixRuntime>();
            }

            // Reparar shaders rosados (Standard -> URP Lit)
            Shader urpLitShader = Shader.Find("Universal Render Pipeline/Lit");
            foreach (var r in car.GetComponentsInChildren<Renderer>())
            {
                if (r.sharedMaterials != null)
                {
                    foreach (var mat in r.sharedMaterials)
                    {
                        if (mat != null && (mat.shader == null || mat.shader.name == "Standard" || mat.shader.name.Contains("Error") || mat.shader.name.Contains("InternalErrorShader")))
                        {
                            if (urpLitShader != null) mat.shader = urpLitShader;
                        }
                    }
                }
            }

            EditorUtility.SetDirty(car);
            Debug.Log(">> [Buenaventura] Auto asegurado sin animacion y con colision solida: " + car.name);
        }

        EditorUtility.SetDirty(player);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(player.scene);
        AssetDatabase.SaveAssets();

        Debug.Log(">> [BUENAVENTURA COMPLETADO] Movimientos activados, animaciones conectadas, limites ampliados y musica 3D configurada con exito!");
    }
}
