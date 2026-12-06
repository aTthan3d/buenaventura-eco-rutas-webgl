using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(180)]
public class PosturaMusical : MonoBehaviour
{
    struct Nota {public Vector3 punto; public Action golpe;}
    readonly Queue<Nota> notas=new Queue<Nota>();
    public Transform EstacionActual {get;private set;}
    Vector3 centro, eje, exterior, destino, blanco;
    bool bombo, caminando, colocada;
    float reloj, bloqueo, giro;
    Animator anim; CharacterController motor; Transform cintura;
    public static PosturaMusical Del(Transform t){
        var p=t.GetComponent<PosturaMusical>();return p?p:t.gameObject.AddComponent<PosturaMusical>();
    }
    void Awake(){
        anim=GetComponent<Animator>();motor=GetComponent<CharacterController>();
        if(anim && anim.isHuman) cintura=anim.GetBoneTransform(HumanBodyBones.Spine);
    }
    public void Solicitar(Transform estacion,Vector3 centroInstrumento,Vector3 ejeBarras,Vector3 punto,Vector3 cara,Action golpe){
        if(estacion!=EstacionActual){
            Limpiar(); EstacionActual=estacion;centro=centroInstrumento;eje=ejeBarras.normalized;bombo=cara.sqrMagnitude>.5f;
            exterior=bombo?cara:Vector3.Cross(Vector3.up,eje).normalized;
            if(!bombo && Vector3.Dot(transform.position-centro,exterior)<0) exterior=-exterior;
        }
        notas.Enqueue(new Nota{punto=punto,golpe=golpe});
    }
    public bool FijaAlTocar => bombo && EstacionActual && (notas.Count>0 || bloqueo>0);
    void Limpiar(){notas.Clear();EstacionActual=null;colocada=false;caminando=false;bloqueo=0;giro=0;}
    void Update(){
        if(!EstacionActual) return;
        if(EstacionActual!=GolpePercusion.Estacion || MenuSeleccionPersonaje.menuActivo){Limpiar();return;}
        bloqueo-=Time.deltaTime;
        if(bloqueo>0 || notas.Count==0) return;
        var nota=notas.Peek(); blanco=nota.punto;
        if(!caminando){
            float actual=colocada?Vector3.Dot(transform.position-centro,eje):0f;
            float lateral=Vector3.Dot(blanco-centro,eje);
            // Se conserva la postura para las notas alcanzables. Sólo se da un paso para cambiar de registro.
            float registro=bombo?0f:Mathf.Clamp(actual,lateral-.31f,lateral+.31f);
            destino=bombo?centro:centro+exterior*.68f+eje*registro;
            caminando=true;reloj=0;
        }
        var delta=Vector3.ProjectOnPlane(destino-transform.position,Vector3.up);
        if(bombo && transform.position.x<centro.x-.26f && transform.position.z<centro.z+.18f){
            // Rodear la caja por el extremo más cercano antes de entrar al puesto lateral.
            var paso=transform.position.z<centro.z-1.3f
                ? new Vector3(centro.x+.36f,transform.position.y,centro.z-2.15f)
                : new Vector3(transform.position.x-.01f,transform.position.y,centro.z+.35f);
            delta=paso-transform.position;
        }
        var frente=Quaternion.LookRotation(-exterior);
        if(delta.magnitude>.045f && reloj<1.6f && motor && motor.enabled){
            var previo=transform.position; motor.Move(Vector3.ClampMagnitude(delta,2.65f*Time.deltaTime));
            reloj+=Time.deltaTime;
            if(Vector3.Distance(previo,transform.position)>.002f){
                if(anim) anim.SetFloat("Speed",.75f);
                transform.rotation=Quaternion.RotateTowards(transform.rotation,frente,480f*Time.deltaTime);
                return;
            }
        }
        if(bombo && Vector3.ProjectOnPlane(centro-transform.position,Vector3.up).magnitude>.14f){
            if(reloj>=1.6f){Limpiar();return;}
            reloj+=Time.deltaTime;return;
        }
        transform.rotation=frente;colocada=true;caminando=false;bloqueo=.27f;
        if(anim) anim.SetFloat("Speed",0f);
        notas.Dequeue().golpe();
    }
    void LateUpdate(){
        if(!cintura || !EstacionActual) return;
        float deseado=0;
        if(bloqueo>0){
            Vector3 mira=Vector3.ProjectOnPlane(blanco-cintura.position,Vector3.up);
            deseado=Mathf.Clamp(Vector3.SignedAngle(transform.forward,mira,Vector3.up),-48f,48f);
        }
        giro=Mathf.MoveTowards(giro,deseado,Time.deltaTime*620f);
        cintura.rotation=Quaternion.AngleAxis(giro,Vector3.up)*cintura.rotation;
    }
}
