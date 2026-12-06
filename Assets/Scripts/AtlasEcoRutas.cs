using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(900)]
public class AtlasEcoRutas : MonoBehaviour
{
    public Transform can,marimba,isla;
    public Transform[] destinos;
    public Bounds tablero=new Bounds(new Vector3(44,10,25),new Vector3(130,40,96));
    public static bool Abierto {get;private set;}
    Camera cam;
    Vector3 posicionAnterior;
    Quaternion rotacionAnterior;
    bool ortogonal;
    float tamano,zoom=1;
    Color fondo;
    bool niebla;
    UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset urp;
    float distanciaSombras;
    CameraClearFlags limpieza;
    MenuSeleccionPersonaje menu;
    GUIStyle titulo,sub,rotulo,boton;
    readonly Color tinta=new Color(.06f,.14f,.14f,.96f), oro=new Color(.91f,.77f,.49f);
    void Start(){
        cam=GetComponent<Camera>();
        menu=FindFirstObjectByType<MenuSeleccionPersonaje>();
        Abrir();
    }
    public void Abrir(){
        if(Abierto) return;
        posicionAnterior=transform.position;rotacionAnterior=transform.rotation;
        ortogonal=cam.orthographic;tamano=cam.orthographicSize;fondo=cam.backgroundColor;limpieza=cam.clearFlags;
        niebla=RenderSettings.fog;RenderSettings.fog=false;
        urp=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
        if(urp){distanciaSombras=urp.shadowDistance;urp.shadowDistance=225;}
        Abierto=true;zoom=1;Encuadrar();
    }
    public void Explorar(){
        if(!Abierto)return;
        Abierto=false;RenderSettings.fog=niebla;if(urp)urp.shadowDistance=distanciaSombras;
        cam.orthographic=ortogonal;cam.orthographicSize=tamano;cam.clearFlags=limpieza;cam.backgroundColor=fondo;
        transform.SetPositionAndRotation(posicionAnterior,rotacionAnterior);
        if(menu && MenuSeleccionPersonaje.menuActivo)menu.IniciarJuego();
    }
    void Update(){
        var k=Keyboard.current;
        if(k!=null && k.tabKey.wasPressedThisFrame){if(Abierto) Explorar();else Abrir();return;}
        if(!Abierto)return;
        if(k!=null && (k.enterKey.wasPressedThisFrame||k.escapeKey.wasPressedThisFrame)){Explorar();return;}
        if(Mouse.current!=null)zoom=Mathf.Clamp(zoom*Mathf.Exp(-Mouse.current.scroll.ReadValue().y*.00065f),.7f,1.1f);
    }
    void LateUpdate(){if(Abierto)Encuadrar();}
    void Encuadrar(){
        var rot=Quaternion.Euler(35.3f,212f,0);
        // Project the board onto camera axes to retain the coastline on narrow screens.
        var e=tablero.extents;
        Vector3 right=rot*Vector3.right,up=rot*Vector3.up;
        float spanX=Mathf.Abs(right.x)*e.x+Mathf.Abs(right.z)*e.z;
        float spanY=Mathf.Abs(up.x)*e.x+Mathf.Abs(up.z)*e.z+8;
        float size=Mathf.Max(spanY,spanX/Mathf.Max(.3f,cam.aspect))*1.10f*zoom;
        cam.orthographic=true;cam.orthographicSize=size;cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color(.11f,.19f,.20f);
        transform.SetPositionAndRotation(tablero.center-rot*Vector3.forward*Mathf.Max(125,tablero.size.magnitude*.85f),rot);
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
    }
    void OnDestroy(){if(Abierto){RenderSettings.fog=niebla;if(urp)urp.shadowDistance=distanciaSombras;}Abierto=false;}
    void Estilos(){
        if(titulo!=null)return;
        titulo=new GUIStyle(GUI.skin.label){fontSize=26,fontStyle=FontStyle.Bold};
        titulo.normal.textColor=new Color(.97f,.94f,.84f);
        sub=new GUIStyle(GUI.skin.label){fontSize=13};sub.normal.textColor=oro;
        rotulo=new GUIStyle(sub){alignment=TextAnchor.MiddleCenter,fontSize=13,fontStyle=FontStyle.Bold};rotulo.normal.textColor=Color.white;
        boton=new GUIStyle(rotulo);boton.hover.textColor=oro;
    }
    static void Caja(Rect r, Color c){var prev=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=prev;}
    void Marca(Transform sitio,string nombre,float dy){
        if(!sitio)return;
        Vector3 p=cam.WorldToScreenPoint(sitio.position+Vector3.up*dy);
        if(p.z<0)return;
        float y=Screen.height-p.y;
        var r=new Rect(Mathf.Clamp(p.x-rotulo.CalcSize(new GUIContent(nombre)).x*.5f-9,4,Screen.width-155),y-28,rotulo.CalcSize(new GUIContent(nombre)).x+18,23);
        Caja(new Rect(p.x-1,y-5,2,8),oro);Caja(r,tinta);GUI.Label(r,nombre,rotulo);
    }
    void OnGUI(){
        Estilos();
        if(!Abierto){
            if(!MenuSeleccionPersonaje.menuActivo)GUI.Label(new Rect(16,12,195,28),"Tab   ·   Mapa aéreo",sub);
            return;
        }
        GUI.depth=-100;
        Caja(new Rect(18,16,242,68),tinta);Caja(new Rect(18,16,3,68),oro);
        GUI.Label(new Rect(32,19,222,37),"Buenaventura",titulo);
        GUI.Label(new Rect(34,56,205,22),"Eco-rutas del Pacífico",sub);
        Marca(can,"CAN · Mural",2);Marca(marimba,"Marimba de chonta",1);Marca(isla,"Isla del bombo",4);
        if(destinos!=null)foreach(var destino in destinos)if(destino)Marca(destino,destino.name,3f);
        var r=new Rect(Screen.width-198,Screen.height-58,178,38);Caja(r,tinta);Caja(new Rect(r.x,r.yMax-2,r.width,2),oro);
        if(GUI.Button(r,"Explorar   ·   Enter",boton))Explorar();
    }
}
