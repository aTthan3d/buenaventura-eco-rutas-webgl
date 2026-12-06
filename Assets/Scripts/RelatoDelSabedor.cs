using UnityEngine;
using UnityEngine.Video;
using UnityEngine.InputSystem;
using System.Collections.Generic;

// Una secuencia por estación. Los golpes llegan desde el contacto con el instrumento.
public sealed class RelatoDelSabedor : MonoBehaviour
{
    public enum Instrumento { Marimba, Bombo, Cununo, Guasa }
    static RelatoDelSabedor activo; public static bool Reproduciendo => activo && activo.abierto;
    readonly HashSet<Instrumento> vistos = new HashSet<Instrumento>();
    static readonly string[] titulos = {"Marimba de chonta","Bombo","Cununo","Guasá"};
    static readonly int[][] frases = {new[]{0,1,2},new[]{1,0,1},new[]{0,1,0},new[]{0,0,0}};
    static readonly string[] guias = {"1 · 2 · 3","parche · madera · parche","izquierda · derecha · izquierda","tres sacudidas"};
    VideoPlayer video;
    Transform estacion;
    Instrumento instrumento;
    int pasos;
    bool abierto, terminado;
    string error;
    void Awake(){
        activo=this;
        video=gameObject.AddComponent<VideoPlayer>();
        video.playOnAwake=false; video.renderMode=VideoRenderMode.APIOnly;
        video.audioOutputMode=VideoAudioOutputMode.Direct;
        video.loopPointReached+=Fin; video.errorReceived+=Fallo;
    }
    public static void Golpe(Instrumento tipo,int nota,Transform zona){
        if(!zona)return;
        if(!activo)new GameObject("Encuentro con el sabedor").AddComponent<RelatoDelSabedor>();
        EncuentroPinal.AlTocar(); activo.Registrar(tipo,nota,zona);
    }
    void Registrar(Instrumento tipo,int nota,Transform zona){
        if(zona!=estacion || tipo!=instrumento){Cerrar();estacion=zona;instrumento=tipo;pasos=0;}
        if(abierto || vistos.Contains(tipo))return;
        var frase=frases[(int)tipo];
        if(nota==frase[pasos])pasos++;
        else pasos=nota==frase[0]?1:0;
        if(pasos==frase.Length){pasos=0;EncuentroPinal.Completar(tipo);Abrir();}
    }
    void Abrir(){
        error=null;terminado=false;abierto=true;
        video.url=Application.streamingAssetsPath+"/Relatos/"+instrumento+".mp4";
        video.Play();
    }
    void Fin(VideoPlayer v){terminado=true;vistos.Add(instrumento);}
    void Fallo(VideoPlayer v,string mensaje){error="No se pudo abrir el relato.";Debug.LogWarning(mensaje);}
    void Cerrar(){if(video)video.Stop();abierto=false;terminado=false;error=null;}
    void Update(){
        if(!estacion)return;
        if(AtlasEcoRutas.Abierto || MenuSeleccionPersonaje.menuActivo || GolpePercusion.Estacion!=estacion){
            Cerrar();estacion=null;pasos=0;return;
        }
        var k=Keyboard.current;
        if(k!=null && k.vKey.wasPressedThisFrame){
            if(abierto){if(error==null)vistos.Add(instrumento);Cerrar();}
            else if(vistos.Contains(instrumento))Abrir();
        }
    }
    void OnGUI(){
        if(!estacion||AtlasEcoRutas.Abierto||MenuSeleccionPersonaje.menuActivo)return;
        GUI.depth=-90;
        float w=Mathf.Min(Screen.width-20,Mathf.Min(660,Screen.height*.85f));
        float x=(Screen.width-w)*.5f;
        if(!abierto){
            string guia=vistos.Contains(instrumento)?"V · Volver a ver al sabedor":"Frase del sabedor   "+guias[(int)instrumento]+"   ("+pasos+"/3)";
            GUI.Box(new Rect(x,10,w,28),guia);return;
        }
        float h=w*672/1024;
        GUI.Box(new Rect(x,8,w,h+35),"");
        if(video.texture)GUI.DrawTexture(new Rect(x,8,w,h),video.texture,ScaleMode.ScaleToFit);
        else GUI.Label(new Rect(x+14,22,w-28,30),error??"Abriendo el relato…");
        GUI.Label(new Rect(x+8,h+12,w*.45f,24),titulos[(int)instrumento]);
        if(terminado && GUI.Button(new Rect(x+w-158,h+10,72,26),"Repetir")){Cerrar();Abrir();}
        if(GUI.Button(new Rect(x+w-80,h+10,76,26),"Cerrar · V")){if(error==null)vistos.Add(instrumento);Cerrar();}
    }
    void OnDestroy(){if(activo==this)activo=null;}
}
