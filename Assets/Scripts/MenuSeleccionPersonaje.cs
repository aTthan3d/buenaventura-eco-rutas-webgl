using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Menu inicial de inicio y seleccion de personaje para Buenaventura: Palafitos de la Vida.
/// - Paleta cromatica oficial:
///   * Madera de Chonta Profunda (#4A2E18)
///   * Verde Selva Pluvial (#1E4D2B)
///   * Ocre Ancestral (#D49B35)
///   * Azul Oceano (#1A5B66)
///   * Pergamino de Carta (#F5EBD7)
/// - Muestra 2 jugadores:
///   1. aTthan - El Caminante del Pacifico (Seleccionado / Habilitado con icono de taco de marimba / sombrero)
///   2. Cantadora del Manglar (Bloqueada / Deshabilitada - Proximamente)
/// - Boton grande de PLAY para entrar al juego.
/// </summary>
public class MenuSeleccionPersonaje : MonoBehaviour
{
    [Header("Estado del Menu")]
    public static bool menuActivo = true;
    public int personajeSeleccionado = 0; // 0 = aTthan

    // Colores Oficiales
    private readonly Color colChonta = new Color(0.29f, 0.18f, 0.09f, 0.95f);      // #4A2E18
    private readonly Color colSelva = new Color(0.12f, 0.30f, 0.17f, 0.92f);       // #1E4D2B
    private readonly Color colOcre = new Color(0.83f, 0.61f, 0.21f, 1.0f);        // #D49B35
    private readonly Color colOceano = new Color(0.10f, 0.36f, 0.40f, 0.95f);     // #1A5B66
    private readonly Color colPergamino = new Color(0.96f, 0.92f, 0.84f, 1.0f);   // #F5EBD7
    private readonly Color colBloqueado = new Color(0.22f, 0.24f, 0.25f, 0.85f);

    private Texture2D texFondo;
    private Texture2D texCardActiva;
    private Texture2D texCardInactiva;
    private Texture2D texBotonPlay;

    void Awake()
    {
        CrearTexturas();
    }

    void Start()
    {
        menuActivo = true;
        AsegurarComponentesActivos();

        // Cursor libre para interactuar con la pantalla de inicio
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void AsegurarComponentesActivos()
    {
        if(ControladorLanchaJugador.AlMando || EstacionPercusionCosta.EnUso)return;
        GameObject jugadorObj = GameObject.Find("aTthan_Principal");
        if (jugadorObj != null)
        {
            var mov = jugadorObj.GetComponent<ThirdPersonMovement>();
            if (mov != null) mov.enabled = true;

            var cc = jugadorObj.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = true;
        }

        if (Camera.main != null)
        {
            var tpc = Camera.main.GetComponent<ThirdPersonCamera>();
            if (tpc != null)
            {
                tpc.enabled = true;
                if (jugadorObj != null) tpc.target = jugadorObj.transform;
            }
        }
    }

    void Update()
    {
        if (AtlasEcoRutas.Abierto) return;
        if (menuActivo)
        {
            // Atajos directos de teclado para dar Play al instante
            bool darPlay = false;
            Keyboard kb = Keyboard.current;
            if (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
            {
                darPlay = true;
            }
            try
            {
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
                {
                    darPlay = true;
                }
            }
            catch {}

            if (darPlay)
            {
                IniciarJuego();
            }
        }
        else
        {
            // Opcional: volver al menu de seleccion con tecla [M]
            bool abrirMenu = false;
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.mKey.wasPressedThisFrame) abrirMenu = true;
            try { if (Input.GetKeyDown(KeyCode.M)) abrirMenu = true; } catch {}

            if (abrirMenu)
            {
                menuActivo = true;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }

    public void IniciarJuego()
    {
        menuActivo = false;
        AsegurarComponentesActivos();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log(">> [Menu Buenaventura] ¡Viaje iniciado con exito con aTthan! Controles y camara conectados al 100%.");
    }

    void CrearTexturas()
    {
        texFondo = CrearTexturaColor(new Color(0.03f, 0.05f, 0.08f, 0.88f));
        texCardActiva = CrearTexturaColor(colSelva);
        texCardInactiva = CrearTexturaColor(colBloqueado);
        texBotonPlay = CrearTexturaColor(colOcre);
    }

    Texture2D CrearTexturaColor(Color col)
    {
        Texture2D t = new Texture2D(2, 2);
        Color[] pixels = new Color[4] { col, col, col, col };
        t.SetPixels(pixels);
        t.Apply();
        return t;
    }

    void OnGUI()
    {
        if (AtlasEcoRutas.Abierto) return;
        if (!menuActivo) return;

        float screenW = Screen.width;
        float screenH = Screen.height;

        // 1. Telon de Fondo Oscuro Elegante
        GUI.DrawTexture(new Rect(0, 0, screenW, screenH), texFondo);

        // Estilos
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Clamp(Mathf.RoundToInt(screenH * 0.045f), 22, 36),
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        titleStyle.normal.textColor = colOcre;

        GUIStyle subTitleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Clamp(Mathf.RoundToInt(screenH * 0.024f), 13, 18),
            alignment = TextAnchor.MiddleCenter
        };
        subTitleStyle.normal.textColor = colPergamino;

        GUIStyle cardHeaderStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Clamp(Mathf.RoundToInt(screenH * 0.028f), 15, 22),
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        cardHeaderStyle.normal.textColor = colPergamino;

        GUIStyle cardBodyStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Clamp(Mathf.RoundToInt(screenH * 0.021f), 12, 15),
            alignment = TextAnchor.UpperLeft,
            wordWrap = true
        };
        cardBodyStyle.normal.textColor = new Color(0.9f, 0.9f, 0.9f);

        GUIStyle badgeActive = new GUIStyle(GUI.skin.box)
        {
            fontSize = Mathf.Clamp(Mathf.RoundToInt(screenH * 0.022f), 12, 16),
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        badgeActive.normal.textColor = Color.white;

        GUIStyle btnPlayStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = Mathf.Clamp(Mathf.RoundToInt(screenH * 0.032f), 18, 24),
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            clipping = TextClipping.Overflow
        };
        btnPlayStyle.normal.textColor = Color.white;
        btnPlayStyle.hover.textColor = colOcre;

        // 2. Cabecera Principal del Juego
        float topY = screenH * 0.08f;
        GUI.Label(new Rect(0, topY, screenW, 45), "BUENAVENTURA: PALAFITOS DE LA VIDA", titleStyle);
        GUI.Label(new Rect(0, topY + 45, screenW, 25), "Experiencia Cultural y de Navegacion 3D", subTitleStyle);

        // 3. Panel Central de Seleccion (2 Jugadores)
        float panelW = Mathf.Min(820, screenW * 0.88f);
        float panelH = Mathf.Min(450, screenH * 0.65f);
        float startX = (screenW - panelW) * 0.5f;
        float startY = topY + 80;

        float cardW = (panelW - 40) * 0.5f;
        float cardH = panelH - 220;
        float cardY = startY + 105;

        // ========================================================
        // TARJETA 1: aTthan (Seleccionado / Habilitado)
        // ========================================================
        Rect rectCard1 = new Rect(startX + 10, cardY, cardW, cardH);
        GUI.DrawTexture(rectCard1, texCardActiva);
        GUI.Box(rectCard1, GUIContent.none);

        GUI.Label(new Rect(rectCard1.x + 10, rectCard1.y + 15, cardW - 20, 30), "🪵 aTthan - El Caminante", cardHeaderStyle);
        GUI.Label(new Rect(rectCard1.x + 10, rectCard1.y + 48, cardW - 20, 24), "Icono: Taco de Marimba & Sombrero de Paja", subTitleStyle);

        string descAtthan = @"• Explorador del Pacifico Colombiano
• Interprete de Marimba de Chonta y Bombo
• Navegante de Lancha Rapida hacia la Isla";
        GUI.Label(new Rect(rectCard1.x + 20, rectCard1.y + 85, cardW - 40, 110), descAtthan, cardBodyStyle);

        // Badge Seleccionado
        GUI.color = colOcre;
        GUI.Box(new Rect(rectCard1.x + 25, rectCard1.y + cardH - 50, cardW - 50, 36), "✓ SELECCIONADO", badgeActive);
        GUI.color = Color.white;

        // ========================================================
        // TARJETA 2: Cantadora del Manglar (Bloqueada / Deshabilitada)
        // ========================================================
        Rect rectCard2 = new Rect(startX + cardW + 30, cardY, cardW, cardH);
        GUI.DrawTexture(rectCard2, texCardInactiva);
        GUI.Box(rectCard2, GUIContent.none);

        GUIStyle disabledHeader = new GUIStyle(cardHeaderStyle);
        disabledHeader.normal.textColor = new Color(0.7f, 0.7f, 0.7f);
        GUI.Label(new Rect(rectCard2.x + 10, rectCard2.y + 15, cardW - 20, 30), "🔒 Cantadora del Manglar", disabledHeader);
        GUI.Label(new Rect(rectCard2.x + 10, rectCard2.y + 48, cardW - 20, 24), "Icono: Guasa & Turbante Tradicional", subTitleStyle);

        string descBloqueado = @"• Maestra de Cantos Tradicionales y Alabaos
• Habilidad Especial de Ritmo Resonante
• Desbloqueable en la Version 2.1
• [Actualmente Bloqueado]";
        GUI.Label(new Rect(rectCard2.x + 20, rectCard2.y + 85, cardW - 40, 110), descBloqueado, cardBodyStyle);

        // Badge Deshabilitado
        GUI.color = new Color(0.5f, 0.5f, 0.5f, 0.7f);
        GUI.Box(new Rect(rectCard2.x + 25, rectCard2.y + cardH - 50, cardW - 50, 36), "BLOQUEADO (Proximamente)", badgeActive);
        GUI.color = Color.white;

        // ========================================================
        // BOTON DE INICIAR / PLAY
        // ========================================================
        float btnW = Mathf.Min(480, panelW * 0.8f);
        float btnH = 54;
        float btnX = startX + (panelW - btnW) * 0.5f;
        float btnY = startY + panelH - 75;

        GUI.color = colSelva;
        if (GUI.Button(new Rect(btnX, btnY, btnW, btnH), "▶ JUGAR AHORA (PLAY)", btnPlayStyle))
        {
            IniciarJuego();
        }
        GUI.color = Color.white;

        GUI.Label(new Rect(startX, btnY + 58, panelW, 20), "Presiona [ENTER] o [ESPACIO] para jugar de inmediato", subTitleStyle);
    }
}
