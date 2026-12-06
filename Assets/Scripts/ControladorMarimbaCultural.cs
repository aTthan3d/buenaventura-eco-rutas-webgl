// =========================================================================================
// PROYECTO: Plazoleta CAN Buenaventura - Experiencia Cultural 3D
// SCRIPT: ControladorMarimbaCultural.cs
// PROPOSITO: Administrar la experiencia cultural integral con la Marimba de Chonta:
//            1. Detectar proximidad del personaje 'aTthan'.
//            2. Equipar automaticamente los "tacos" (baquetas de caucho) en sus manos al acercarse.
//            3. Desplegar interfaz interactiva y permitir tocar las notas del instrumento a eleccion
//               mediante teclado (teclas 1 a 8), clic de raton o teclas de interaccion.
//            4. Ejecutar animacion de golpe, balanceo cinemático del taco y sintesis acustica 3D.
//            5. Ocultar los tacos y reanudar la musica ambiental al alejarse de la tarima.
// =========================================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControladorMarimbaCultural : MonoBehaviour
{
    // -------------------------------------------------------------------------------------
    // PARAMETROS DE AUDIO AMBIENTAL
    // -------------------------------------------------------------------------------------
    [Header("Audio 3D Ambiental")]
    public AudioSource musicaAmbiente;         // Pista folclorica general de fondo
    public float volumenOriginal = 1.0f;       // Volumen base de la pista

    // -------------------------------------------------------------------------------------
    // DISTANCIAS DE INTERACCION
    // -------------------------------------------------------------------------------------
    [Header("Distancias de Proximidad")]
    public float distanciaSilenciar = 3.8f;    // Distancia en metros para equipar tacos y activar marimba
    public float distanciaReanudar = 5.5f;     // Distancia para desequipar tacos y reanudar musica

    // -------------------------------------------------------------------------------------
    // TECLAS DE LA MARIMBA (NOTAS AFINADAS)
    // -------------------------------------------------------------------------------------
    [Header("Coleccion de Teclas (Notas)")]
    public MarimbaKey[] teclas;                // Arreglo de las 8 tablas de chonta interactivas

    // -------------------------------------------------------------------------------------
    // TACOS DE LA MARIMBA (BAQUETAS / MAZOS)
    // -------------------------------------------------------------------------------------
    [Header("Tacos del Personaje")]
    public GameObject tacoDerecho;             // Taco sostenido en la mano derecha
    public GameObject tacoIzquierdo;           // Taco sostenido en la mano izquierda

    // Variables internas de control
    private Transform playerTransform;         // Referencia al Transform del jugador
    private ThirdPersonMovement playerMovement;// Referencia al script de locomocion
    private bool estaCerca = false;            // Bandera de estado cerca de la marimba
    private bool estaSilenciada = false;        // Bandera de pausa del tema ambiental
    private int alternadorTacos = 0;           // Alterna golpe entre mano derecha e izquierda

    // Nombres y frecuencias de las 8 notas tradicionales (Escala Diatonica/Pentatonica de Chonta)
    private readonly string[] nombresNotas = { "DO", "RE", "MI", "FA", "SOL", "LA", "SI", "DO'" };
    private readonly float[] frecuenciasNotas = { 261.63f, 293.66f, 329.63f, 349.23f, 392.00f, 440.00f, 493.88f, 523.25f };

    void Start()
    {
        BuscarJugador();
        ConfigurarAudioAmbiente();
        ConstruirTeclasSiNoExisten();
        foreach(var tecla in FindObjectsByType<MarimbaKey>(FindObjectsSortMode.None))
            if(tecla.instrumento==this) superficies.Add(tecla);
        ConstruirTacosSiNoExisten();
    }

    void BuscarJugador()
    {
        GameObject p = GameObject.Find("aTthan_Principal");
        if (p == null) p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            playerTransform = p.transform;
            playerMovement = p.GetComponent<ThirdPersonMovement>();
        }
    }

    void ConfigurarAudioAmbiente()
    {
        if (musicaAmbiente == null)
        {
            musicaAmbiente = GetComponent<AudioSource>();
        }
        if (musicaAmbiente != null)
        {
            volumenOriginal = musicaAmbiente.volume;
        }
    }

    // -------------------------------------------------------------------------------------
    // CREACION PROCEDIMENTAL DE LAS 8 TABLAS DE CHONTA SOBRE LA MARIMBA FISICA
    // -------------------------------------------------------------------------------------
    void ConstruirTeclasSiNoExisten()
    {
        // Las barras importadas del escenario son hermanas del controlador, no hijas.
        var barras = new List<MeshRenderer>();
        foreach(var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            if(r.name.StartsWith("Tecla_Chonta_") && Vector3.Distance(r.bounds.center,transform.position)<3.2f) barras.Add(r);
        if(barras.Count>=8) {
            barras.Sort((a,b)=>string.CompareOrdinal(a.name,b.name));
            teclas=new MarimbaKey[8];
            for(int j=0;j<barras.Count;j++) {
                var r=barras[j];
                if(!r.GetComponent<Collider>()) r.gameObject.AddComponent<BoxCollider>();
                var k=r.GetComponent<MarimbaKey>();
                if(!k) k=r.gameObject.AddComponent<MarimbaKey>();
                int nota=j%7; string nombre=j==7?nombresNotas[7]:nombresNotas[nota];
                k.AsignarNota(j,nombre,frecuenciasNotas[nota]*Mathf.Pow(2,j/7));
                k.instrumento=this;
                if(j<8) teclas[j]=k;
            }
            return;
        }
        // 1. Buscar si ya existen teclas asignadas
        teclas = GetComponentsInChildren<MarimbaKey>(true);
        if (teclas != null && teclas.Length >= 8)
        {
            for (int i = 0; i < 8; i++)
            {
                teclas[i].instrumento=this;
                teclas[i].AsignarNota(i, nombresNotas[i], frecuenciasNotas[i]);
            }
            return;
        }

        // Si habia un contenedor previo, removerlo para evitar acumulacion
        Transform contenedorPrevio = transform.Find("Teclas_Chonta_Interactivas");
        if (contenedorPrevio != null)
        {
            Destroy(contenedorPrevio.gameObject);
        }

        // 2. Crear contenedor con transformacion limpia en el espacio de mundo
        // IMPORTANTE: Se usa SetParent(transform, true) para que Unity calcule las coordenadas
        // relativas y NO herede la escala 100 ni la rotacion -90 del modelo FBX importado.
        GameObject contObj = new GameObject("Teclas_Chonta_Interactivas");
        float altTeclas = transform.position.y + 0.55f;
        contObj.transform.position = new Vector3(transform.position.x, altTeclas, transform.position.z);
        contObj.transform.rotation = Quaternion.identity;
        contObj.transform.localScale = Vector3.one;
        contObj.transform.SetParent(transform, true);
        Transform contenedor = contObj.transform;

        // Crear material base para la madera de chonta
        Material matChonta = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        matChonta.name = "Mat_Chonta_Interactiva";
        matChonta.color = new Color(0.38f, 0.22f, 0.10f); // Cafe madera calido profundo

        teclas = new MarimbaKey[8];
        float anchoTotal = 1.35f;
        float pasoX = anchoTotal / 7.0f;

        for (int i = 0; i < 8; i++)
        {
            string nombre = $"Tecla_{i + 1}_{nombresNotas[i]}";
            
            // Crear prisma rectangular para la tabla de chonta
            GameObject objTecla = GameObject.CreatePrimitive(PrimitiveType.Cube);
            objTecla.name = nombre;

            // Posicion horizontal exacta sobre la superficie del teclado de la marimba (1.82m altura)
            float posX = -anchoTotal * 0.5f + (i * pasoX);
            objTecla.transform.position = new Vector3(transform.position.x + posX, altTeclas, transform.position.z);
            objTecla.transform.rotation = Quaternion.identity;
            var modelo=GetComponent<MeshFilter>();
            if(modelo && modelo.sharedMesh) {
                var colModelo=GetComponent<MeshCollider>();
                if(!colModelo) { colModelo=gameObject.AddComponent<MeshCollider>(); colModelo.sharedMesh=modelo.sharedMesh; }
                var origen=objTecla.transform.position+Vector3.up*2f;
                if(colModelo.Raycast(new Ray(origen,Vector3.down),out var cara,4f))
                    objTecla.transform.position=cara.point+Vector3.up*.012f;
            }

            // Dimensiones proporcionales reales: ancho ~15cm, largo decreciente de graves a agudos (42cm a 30cm), grosor 3.2cm
            float largoZ = Mathf.Lerp(0.42f, 0.30f, i / 7.0f);
            objTecla.transform.localScale = new Vector3(pasoX * 0.78f, 0.032f, largoZ);

            // Emparentar preservando transformacion del mundo
            objTecla.transform.SetParent(contenedor, true);

            // Configurar collider como Trigger
            BoxCollider box = objTecla.GetComponent<BoxCollider>();
            if (box != null) box.isTrigger = true;

            // Asignar material
            MeshRenderer rend = objTecla.GetComponent<MeshRenderer>();
            if (rend != null) rend.material = matChonta;

            // Configurar el componente MarimbaKey
            MarimbaKey key = objTecla.GetComponent<MarimbaKey>();
            if (key == null) key = objTecla.AddComponent<MarimbaKey>();

            key.instrumento=this;
            key.AsignarNota(i, nombresNotas[i], frecuenciasNotas[i]);

            teclas[i] = key;
        }

        Debug.Log(">> [Marimba Cultural] 8 Tablas de Chonta interactivas ubicadas y afinadas con exito sobre la tarima!");
    }

    // -------------------------------------------------------------------------------------
    // CREACION DE LOS TACOS (BAQUETAS DE MADERA Y CAUCHO) EN LAS MANOS DEL PERSONAJE
    // -------------------------------------------------------------------------------------
    void ConstruirTacosSiNoExisten()
    {
        if (playerTransform == null) BuscarJugador();
        if (playerTransform == null) return;

        Transform manoDer = BuscarHueso(playerTransform, "RightHand");
        Transform manoIzq = BuscarHueso(playerTransform, "LeftHand");

        if (manoDer != null && tacoDerecho == null)
        {
            tacoDerecho = CrearObjetoTaco("Taco_Marimba_Der", manoDer, true);
        }

        if (manoIzq != null && tacoIzquierdo == null)
        {
            tacoIzquierdo = CrearObjetoTaco("Taco_Marimba_Izq", manoIzq, false);
        }

        // Por defecto inician ocultos hasta que el jugador se acerque
        if (tacoDerecho != null) tacoDerecho.SetActive(false);
        if (tacoIzquierdo != null) tacoIzquierdo.SetActive(false);
    }

    Transform BuscarHueso(Transform raiz, string nombreBuscado)
    {
        Transform[] todos = raiz.GetComponentsInChildren<Transform>(true);
        foreach (var t in todos)
        {
            if (t.name.ToLower().Contains(nombreBuscado.ToLower())) return t;
        }
        return null;
    }

    GameObject CrearObjetoTaco(string nombre, Transform manoPadre, bool esDerecha)
    {
        // Verificar si ya existe como hijo
        Transform existente = manoPadre.Find(nombre);
        if (existente != null) return existente.gameObject;

        GameObject tacoRoot = new GameObject(nombre);
        tacoRoot.transform.SetParent(manoPadre, false);

        // Posicion y orientacion natural del taco saliendo de la mano hacia adelante/abajo
        tacoRoot.transform.localPosition = new Vector3(esDerecha ? 0.05f : -0.05f, 0.08f, 0.06f);
        tacoRoot.transform.localRotation = Quaternion.Euler(-25f, esDerecha ? 10f : -10f, 0f); // Orientado hacia arriba listo para tocar

        // 1. Palo de madera (mango del taco): cilindro delgado
        GameObject mango = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        mango.name = "Mango_Madera";
        mango.transform.SetParent(tacoRoot.transform, false);
        mango.transform.localScale = new Vector3(0.018f, 0.18f, 0.018f); // 36cm de largo
        mango.transform.localPosition = new Vector3(0f, 0.18f, 0f);
        Collider colMango = mango.GetComponent<Collider>();
        if (colMango != null) Destroy(colMango);

        Material matMango = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        matMango.color = new Color(0.65f, 0.42f, 0.20f); // Tono madera clara
        mango.GetComponent<MeshRenderer>().material = matMango;

        // 2. Bola de caucho (cabeza del taco): esfera en la punta
        GameObject cabeza = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cabeza.name = "Cabeza_Caucho";
        cabeza.transform.SetParent(tacoRoot.transform, false);
        cabeza.transform.localScale = new Vector3(0.065f, 0.065f, 0.065f);
        cabeza.transform.localPosition = new Vector3(0f, 0.36f, 0f); // En la punta del mango
        Collider colCabeza = cabeza.GetComponent<Collider>();
        if (colCabeza != null) Destroy(colCabeza);

        Material matCabeza = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        matCabeza.color = new Color(0.12f, 0.12f, 0.14f); // Caucho negro natural
        matCabeza.SetFloat("_Smoothness", 0.15f);
        cabeza.GetComponent<MeshRenderer>().material = matCabeza;

        return tacoRoot;
    }

    // -------------------------------------------------------------------------------------
    // ACTUALIZACION POR FRAME: MONITOREO DE DISTANCIA Y ENTRADAS DE USUARIO
    // -------------------------------------------------------------------------------------
    void Update()
    {
        if (playerTransform == null)
        {
            BuscarJugador();
            if (playerTransform == null) return;
        }

        float distancia = Vector3.Distance(transform.position, playerTransform.position);

        // 1. Transicion al ingresar al area de la marimba
        if (distancia <= distanciaSilenciar)
        {
            if (!estaCerca)
            {
                estaCerca = true;
                GolpePercusion.Zona(true,transform);
                ActivarTacos(true); // APARECEN LOS TACOS EN LAS MANOS
            }

            if (!estaSilenciada)
            {
                estaSilenciada = true;
                if (musicaAmbiente != null) musicaAmbiente.Pause();
                Debug.Log(">> [Marimba Cultural] Jugador junto a la marimba: Tacos equipados!");
            }

            // Procesar seleccion de notas musicales a eleccion
            if(!MenuSeleccionPersonaje.menuActivo) ProcesarEntradasNotas();
        }
        // 2. Transicion al alejarse de la marimba
        else if (distancia > distanciaReanudar)
        {
            if (estaCerca)
            {
                estaCerca = false;
                GolpePercusion.Zona(false,transform);
                ActivarTacos(false); // DESAPARECEN LOS TACOS
            }

            if (estaSilenciada)
            {
                estaSilenciada = false;
                if (musicaAmbiente != null) musicaAmbiente.UnPause();
                Debug.Log(">> [Marimba Cultural] Jugador alejado: Tacos guardados y musica reanudada.");
            }
        }
    }

    // Activa o desactiva la visibilidad de los tacos en ambas manos
    void ActivarTacos(bool activar)
    {
        if (tacoDerecho == null || tacoIzquierdo == null)
        {
            ConstruirTacosSiNoExisten();
        }

        if (tacoDerecho != null) tacoDerecho.SetActive(activar);
        if (tacoIzquierdo != null) tacoIzquierdo.SetActive(activar);
    }

    // -------------------------------------------------------------------------------------
    // SELECCION DE NOTAS A ELECCION (TECLAS 1 A 8, RATON O INTERACCION GENERAL)
    // -------------------------------------------------------------------------------------
    void ProcesarEntradasNotas()
    {
        // A) Deteccion con el New Input System (Teclas numericas 1 al 8)
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame || Keyboard.current.numpad1Key.wasPressedThisFrame) { TocarNotaAEleccion(0); return; }
            if (Keyboard.current.digit2Key.wasPressedThisFrame || Keyboard.current.numpad2Key.wasPressedThisFrame) { TocarNotaAEleccion(1); return; }
            if (Keyboard.current.digit3Key.wasPressedThisFrame || Keyboard.current.numpad3Key.wasPressedThisFrame) { TocarNotaAEleccion(2); return; }
            if (Keyboard.current.digit4Key.wasPressedThisFrame || Keyboard.current.numpad4Key.wasPressedThisFrame) { TocarNotaAEleccion(3); return; }
            if (Keyboard.current.digit5Key.wasPressedThisFrame || Keyboard.current.numpad5Key.wasPressedThisFrame) { TocarNotaAEleccion(4); return; }
            if (Keyboard.current.digit6Key.wasPressedThisFrame || Keyboard.current.numpad6Key.wasPressedThisFrame) { TocarNotaAEleccion(5); return; }
            if (Keyboard.current.digit7Key.wasPressedThisFrame || Keyboard.current.numpad7Key.wasPressedThisFrame) { TocarNotaAEleccion(6); return; }
            if (Keyboard.current.digit8Key.wasPressedThisFrame || Keyboard.current.numpad8Key.wasPressedThisFrame) { TocarNotaAEleccion(7); return; }

            // Teclas de interaccion rapida (E o Espacio para continuar melodia tradicional)
            if (Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                TocarNotaSecuencial();
                return;
            }
        }

        // B) Soporte adicional para Clic de raton en pantalla
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Lanzar raycast para verificar si hizo clic directo sobre una tecla de chonta
            Ray ray = Camera.main != null ? (Cursor.lockState==CursorLockMode.Locked ? Camera.main.ViewportPointToRay(new Vector3(.5f,.5f,0)) : Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue())) : new Ray();
            Vector2 cursor=Mouse.current.position.ReadValue();
            float panel=Mathf.Min(780f,Screen.width-40f);
            if(Cursor.lockState!=CursorLockMode.Locked &&
                new Rect((Screen.width-panel)*.5f,25f,panel,105f).Contains(cursor)) return;
            float menor=30f;
            MarimbaKey elegida=null;
            foreach(var barra in superficies) {
                var col=barra.GetComponent<Collider>();
                if(col && col.Raycast(ray,out var hit,menor)) { menor=hit.distance; elegida=barra; }
            }
            if(elegida) TocarBarra(elegida);
        }
    }

    // Metodo principal para golpear y tocar la nota deseada
    public void TocarNotaAEleccion(int indice)
    {
        if (teclas == null || teclas.Length == 0) return;
        if (indice < 0 || indice >= teclas.Length) return;

        TocarBarra(teclas[indice]);
    }

    public void TocarBarra(MarimbaKey tecla)
    {
        if(!estaCerca || !tecla || MenuSeleccionPersonaje.menuActivo) return;
        var caja=tecla.meshRenderer.bounds;
        // Tocar el tercio cercano de la barra permite alcanzar la madera desde el borde de la tarima.
        Vector3 lado=Vector3.ProjectOnPlane(playerTransform.position-caja.center,Vector3.up).normalized;
        Vector3 punto=new Vector3(caja.center.x+lado.x*caja.extents.x*.78f,caja.max.y,
            caja.center.z+lado.z*caja.extents.z*.78f);
        var postura=PosturaMusical.Del(playerTransform);
        Vector3 centro=Vector3.zero;
        foreach(var barra in superficies) centro+=barra.meshRenderer.bounds.center;
        centro/=Mathf.Max(1,superficies.Count);
        // La hilera puede estar rotada en la escena.
        Vector3 eje=(teclas[7].meshRenderer.bounds.center-teclas[0].meshRenderer.bounds.center).normalized;
        postura.Solicitar(transform,centro,eje,punto,Vector3.zero,()=>{
            float lateral=Vector3.Dot(punto-playerTransform.position,playerTransform.right);
            bool derecha=Mathf.Abs(lateral)<.10f?(manoAlterna++&1)==0:lateral>0;
            GolpePercusion.Tocar(derecha?tacoDerecho:tacoIzquierdo,playerTransform,punto,Vector3.up,.36f,.0325f,tecla.Hit);
        });
    }

    private int manoAlterna;
    readonly List<MarimbaKey> superficies = new List<MarimbaKey>();
    void OnDisable() {
        if(!estaCerca) return;
        estaCerca=false; GolpePercusion.Zona(false,transform); ActivarTacos(false);
        if(estaSilenciada && musicaAmbiente) musicaAmbiente.UnPause();
        estaSilenciada=false;
    }

    void TocarNotaSecuencial()
    {
        if (teclas == null || teclas.Length == 0) return;
        TocarNotaAEleccion(alternadorTacos % teclas.Length);
        alternadorTacos++;
    }

    void OnGUI()
    {
        if(AtlasEcoRutas.Abierto) return;
        // Solo mostrar la interfaz cuando el jugador este frente a la marimba
        if (!estaCerca) return;

        int screenW = Screen.width;
        int screenH = Screen.height;

        // Contenedor principal en la parte inferior de la pantalla
        float panelW = Mathf.Min(780f, screenW - 40f);
        float panelH = 105f;
        float panelX = (screenW - panelW) * 0.5f;
        float panelY = screenH - panelH - 25f;

        // Fondo estilizado tipo madera de chonta con bordes redondeados
        GUI.Box(new Rect(panelX, panelY, panelW, panelH), "");

        // Titulo de la marimba
        GUIStyle tituloStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 15,
            fontStyle = FontStyle.Bold
        };
        tituloStyle.normal.textColor = new Color(1.0f, 0.85f, 0.35f); // Dorado brillante
        GUI.Label(new Rect(panelX, panelY + 6f, panelW, 22f), "🎶 MARIMBA DE CHONTA - PACIFICO COLOMBIANO", tituloStyle);

        // Subtitulo explicativo
        GUIStyle subStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 11,
            fontStyle = FontStyle.Normal
        };
        subStyle.normal.textColor = new Color(0.92f, 0.92f, 0.92f);
        GUI.Label(new Rect(panelX, panelY + 28f, panelW, 18f), "Toca con los tacos: Presiona teclas [1 al 8] en tu teclado o haz Clic en cada nota", subStyle);

        // 8 Botones interactivos para cada una de las notas
        int totalNotas = 8;
        float margenBtns = 8f;
        float btnW = (panelW - (margenBtns * (totalNotas + 1))) / totalNotas;
        float btnH = 42f;
        float btnY = panelY + 50f;

        GUIStyle btnStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 12,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };

        for (int i = 0; i < totalNotas; i++)
        {
            float btnX = panelX + margenBtns + (i * (btnW + margenBtns));
            string etiqueta = $"{i + 1}\n{nombresNotas[i]}";

            // Si el usuario hace clic sobre el boton con el raton, golpear esa nota especifica
            if (GUI.Button(new Rect(btnX, btnY, btnW, btnH), etiqueta, btnStyle))
            {
                TocarNotaAEleccion(i);
            }
        }
    }
}
