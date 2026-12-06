using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public sealed class EncuentroPinal : MonoBehaviour {
    public enum Etapa { Recorrido, Concierto, Ritmos, Creditos }
    public Transform[] estaciones;
    public AudioClip marimba,bombo,cununo,guasa,conjunto;
    [TextArea] public string creditos="Eco-rutas del Pacífico · Buenaventura\nProyecto de Ingeniería I (TIC) · UNAD\n\nReferencia cultural\nMinisterio de Cultura de Colombia y UNESCO";
    public Etapa Estado {get;private set;}
    public int Completos => completados.Count;
    static EncuentroPinal instancia;
    readonly HashSet<RelatoDelSabedor.Instrumento> completados=new HashSet<RelatoDelSabedor.Instrumento>();
    readonly AudioSource[] llamadas=new AudioSource[4];
    readonly Dictionary<AudioSource,bool> silencio=new Dictionary<AudioSource,bool>();
    readonly List<Behaviour> controles=new List<Behaviour>();
    AudioSource musica;
    Transform jugador;
    AudioSource ambiente;
    float volumenAmbiente;
    static float ultimoGolpe=-20;
    public static void AlTocar(){ultimoGolpe=Time.unscaledTime;}
    Camera cam;
    double fin;
    float marca;
    bool cerca;
    string aviso;
    public static void Completar(RelatoDelSabedor.Instrumento cual){
        if(!instancia || !instancia.completados.Add(cual))return;
        instancia.aviso=instancia.Completos==4?"Ya conoces las cuatro voces. Regresa al Puente del Piñal.":"Frase completada   ·   "+instancia.Completos+" de 4";
        instancia.marca=Time.unscaledTime;
    }
    void Awake(){instancia=this;ultimoGolpe=-20;}
    void Start(){
        jugador=GameObject.Find("aTthan_Principal").transform;cam=Camera.main;
        var mar=estaciones[0].GetComponent<ControladorMarimbaCultural>();
        ambiente=mar.musicaAmbiente?mar.musicaAmbiente:mar.GetComponent<AudioSource>();if(ambiente)volumenAmbiente=ambiente.volume;
        var clips=new[]{marimba,bombo,cununo,guasa};
        for(int i=0;i<llamadas.Length;i++){var s=estaciones[i].gameObject.AddComponent<AudioSource>();s.clip=clips[i];s.playOnAwake=false;s.loop=true;s.volume=0;s.spatialBlend=.25f;s.minDistance=8;s.maxDistance=36;s.dopplerLevel=0;llamadas[i]=s;s.Play();}
        musica=gameObject.AddComponent<AudioSource>();musica.clip=conjunto;musica.playOnAwake=false;
    }
    void Update(){
        if(Estado==Etapa.Recorrido){
            bool jugando=!AtlasEcoRutas.Abierto&&!MenuSeleccionPersonaje.menuActivo;
            float cercania=0;
            for(int i=0;i<llamadas.Length;i++){
                float d=Vector3.Distance(jugador.position,estaciones[i].position);
                float proximidad=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(3,30,d));cercania=Mathf.Max(cercania,proximidad);
                bool escucharManos=GolpePercusion.Estacion==estaciones[i] && (Time.unscaledTime-ultimoGolpe<2 || RelatoDelSabedor.Reproduciendo);
                float v=jugando&&!escucharManos?.52f*proximidad:0;
                llamadas[i].volume=Mathf.MoveTowards(llamadas[i].volume,v,Time.deltaTime*1.8f);
            }
            if(ambiente)ambiente.volume=Mathf.MoveTowards(ambiente.volume,volumenAmbiente*(1-(jugando?.84f*cercania:0)),Time.deltaTime);
            cerca=Vector3.Distance(jugador.position,transform.position)<5;
            if(jugando&&cerca&&Completos==4&&!ControladorLanchaJugador.AlMando&&!EstacionPercusionCosta.EnUso)Comenzar();
        }else if(Estado==Etapa.Concierto && AudioSettings.dspTime>=fin)MostrarRitmos();
        else if(Estado==Etapa.Ritmos && (Time.unscaledTime-marca>18 || (Keyboard.current!=null&&Keyboard.current.enterKey.wasPressedThisFrame)))Estado=Etapa.Creditos;
    }
    void Bloquear(Behaviour b){if(b&&b.enabled){b.enabled=false;controles.Add(b);}}
    void Comenzar(){
        Estado=Etapa.Concierto;foreach(var s in FindObjectsByType<AudioSource>(FindObjectsSortMode.None)){
            if(s==musica)continue;silencio[s]=s.mute;s.mute=true;
        }
        var anim=jugador.GetComponent<Animator>();if(anim)anim.SetFloat("Speed",0);
        Bloquear(jugador.GetComponent<ThirdPersonMovement>());Bloquear(cam.GetComponent<ThirdPersonCamera>());Bloquear(cam.GetComponent<AtlasEcoRutas>());
        Bloquear(FindFirstObjectByType<MenuSeleccionPersonaje>());
        // Reservar un puesto entre el público para mantener las cuatro piezas a la vista.
        var publico=transform.TransformPoint(new Vector3(-3.7f,0,-2.3f));
        if(Physics.Raycast(publico+Vector3.up*2,Vector3.down,out var piso,4,~0,QueryTriggerInteraction.Ignore)){
            var cc=jugador.GetComponent<CharacterController>();cc.enabled=false;
            jugador.SetPositionAndRotation(piso.point+Vector3.up*.03f,Quaternion.LookRotation(Vector3.ProjectOnPlane(transform.position-publico,Vector3.up)));
            cc.enabled=true;
        }
        cam.useOcclusionCulling=false;Encuadrar();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
        double inicio=AudioSettings.dspTime+.1;musica.PlayScheduled(inicio);fin=inicio+musica.clip.length;
    }
    void Encuadrar(){
        cam.transform.position=transform.TransformPoint(new Vector3(-1.4f,3.2f,-6.9f));
        cam.transform.LookAt(transform.position+Vector3.up*.67f);
    }
    void LateUpdate(){if(Estado==Etapa.Concierto)Encuadrar();}
    void MostrarRitmos(){musica.Stop();Estado=Etapa.Ritmos;marca=Time.unscaledTime;}
    GUIStyle Texto(int size,Color color,bool negrita=false){
        var s=new GUIStyle(GUI.skin.label){fontSize=size,wordWrap=true,alignment=TextAnchor.MiddleLeft,fontStyle=negrita?FontStyle.Bold:FontStyle.Normal};s.normal.textColor=color;return s;
    }
    void OnGUI(){
        if(!jugador)return;
        float w=Screen.width,h=Screen.height;
        if(Estado==Etapa.Recorrido){
            if(AtlasEcoRutas.Abierto||MenuSeleccionPersonaje.menuActivo)return;
            string mensaje=cerca&&Completos<4?"Puente del Piñal   ·   Completa las cuatro frases ("+Completos+"/4)":
                (aviso!=null&&(Time.unscaledTime-marca<5||Completos==4)?aviso:null);
            if(mensaje!=null)GUI.Box(new Rect(10,h-92,Mathf.Min(480,w-20),28),mensaje);
            return;
        }
        GUI.depth=-150;
        if(Estado==Etapa.Concierto){GUI.Box(new Rect(12,h-60,Mathf.Min(330,w-24),40),"Puente del Piñal   ·   El conjunto");return;}
        Color old=GUI.color;GUI.color=new Color(.035f,.13f,.14f);GUI.DrawTexture(new Rect(0,0,w,h),Texture2D.whiteTexture);GUI.color=old;
        float factor=Mathf.Min(w/760f,h/450f);var anterior=GUI.matrix;
        GUI.matrix=Matrix4x4.TRS(new Vector3((w-760*factor)/2,(h-450*factor)/2),Quaternion.identity,new Vector3(factor,factor,1));
        bool final=Estado==Etapa.Creditos;
        GUI.Label(new Rect(40,36,680,42),"BUENAVENTURA   /   ECO-RUTAS DEL PACÍFICO",Texto(17,new Color(1,.8f,.47f),true));
        GUI.Label(new Rect(40,84,680,60),final?"Créditos":"Cuando los instrumentos se encuentran",Texto(32,Color.white,true));
        string cuerpo=final?creditos:"En el Pacífico sur colombiano, una fiesta de comunidad o el final de una minga pueden celebrarse con currulaos y jugas al son de la marimba. En otras ocasiones, el bunde reúne las voces y los tambores para acompañar una devoción.\n\n¿Reconociste las semillas del guasá entre los golpes del bombo y los cununos? Al escuchar el conjunto, cada instrumento conserva su voz.";
        GUI.Label(new Rect(40,153,680,200),cuerpo,Texto(22,Color.white));
        if(final){GUI.Label(new Rect(40,370,200,48),"Fin del recorrido",Texto(22,new Color(1,.8f,.47f),true));
            if(GUI.Button(new Rect(483,368,230,48),"Volver al inicio"))SceneManager.LoadScene(gameObject.scene.buildIndex);}
        else if(GUI.Button(new Rect(483,368,230,48),"Ver créditos   ·   Enter"))Estado=Etapa.Creditos;
        GUI.matrix=anterior;
    }
    void OnDestroy(){foreach(var par in silencio)if(par.Key)par.Key.mute=par.Value;foreach(var b in controles)if(b)b.enabled=true;if(instancia==this)instancia=null;}
}
