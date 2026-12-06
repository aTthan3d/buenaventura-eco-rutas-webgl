using System;
using UnityEngine;

// Se ejecuta después del Animator para conservar el contacto en el fotograma que reproduce el sonido.
[DefaultExecutionOrder(300)]
public class GolpePercusion : MonoBehaviour
{
    Transform mano, antebrazo, brazo, jugador;
    PosturaMusical posturaMusical;
    Vector3 agarre, objetivo, normal, direccion;
    Quaternion reposo;
    float largo, radio, tiempo;
    bool activo;
    Action alContacto;
    public static bool EnZona => estaciones > 0;
    private static int estaciones;
    public static Transform Estacion { get; private set; }
    public static void Zona(bool entrar, Transform instrumento) {
        estaciones=Mathf.Max(0,estaciones+(entrar?1:-1));
        if(entrar) Estacion=instrumento;
        else if(Estacion==instrumento) Estacion=null;
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() { estaciones=0; Estacion=null; }

    public static void Tocar(GameObject taco, Transform interprete, Vector3 punto, Vector3 superficie,
        float longitud, float radioCabeza, Action contacto)
    {
        if(!taco || !taco.activeInHierarchy || !interprete) return;
        var golpe=taco.GetComponent<GolpePercusion>();
        if(!golpe) golpe=taco.AddComponent<GolpePercusion>();
        golpe.Iniciar(interprete,punto,superficie,longitud,radioCabeza,contacto);
    }

    void Iniciar(Transform interprete,Vector3 punto,Vector3 superficie,float longitud,float radioCabeza,Action contacto)
    {
        if(!mano) {
            mano=transform.parent; antebrazo=mano.parent; brazo=antebrazo.parent;
            agarre=transform.localPosition; reposo=transform.localRotation;
        }
        // Se puede rearticular durante el rebote. Un clic durante la bajada conserva su turno.
        if(activo) {
            pendientes.Enqueue(()=>Iniciar(interprete,punto,superficie,longitud,radioCabeza,contacto));
            return;
        }
        jugador=interprete;
        posturaMusical=jugador.GetComponent<PosturaMusical>();
        objetivo=punto; normal=superficie.normalized; largo=longitud; radio=radioCabeza;
        direccion=jugador.forward; tiempo=0; activo=true; alContacto=contacto;
    }

    readonly System.Collections.Generic.Queue<Action> pendientes=new System.Collections.Generic.Queue<Action>();
    void LateUpdate()
    {
        if(!activo) return;
        if(MenuSeleccionPersonaje.menuActivo) { OnDisable(); return; }
        float dt=Time.deltaTime;
        if(!posturaMusical || posturaMusical.EstacionActual!=Estacion) { OnDisable(); return; }
        float antes=tiempo; tiempo+=dt;
        const float impacto=.105f, fin=.26f;
        bool toca=antes<impacto && tiempo>=impacto;
        float fase=toca?impacto:Mathf.Min(tiempo,fin);
        float altura=fase<.045f ? Mathf.Lerp(.10f,.19f,Mathf.SmoothStep(0,1,fase/.045f))
            : fase<=impacto ? .19f*(1-Mathf.Pow((fase-.045f)/.060f,2))
            : .15f*Mathf.Sin((fase-impacto)/(fin-impacto)*Mathf.PI*.75f);
        Vector3 punta=objetivo+normal*(radio+altura);
        Vector3 eje=(direccion*.82f-normal*.34f+Vector3.up*(altura*2f)).normalized;
        Vector3 muneca=punta-eje*largo;
        // Dos articulaciones mantienen el codo flexionado mientras la mano sigue la baqueta.
        Vector3 hombro=brazo.position;
        float a=Vector3.Distance(hombro,antebrazo.position), b=Vector3.Distance(antebrazo.position,mano.position);
        // El mango también puede pivotar: elige un ángulo que la cadena brazo/antebrazo alcance.
        Vector3 haciaPunta=punta-hombro;
        float distanciaPunta=haciaPunta.magnitude;
        if(distanciaPunta>.001f && largo>.001f) {
            float alcance=Mathf.Max(.001f,a+b-.005f);
            float coseno=(distanciaPunta*distanciaPunta+largo*largo-alcance*alcance)/(2f*distanciaPunta*largo);
            float angulo=Mathf.Acos(Mathf.Clamp(coseno,-1f,1f));
            eje=Vector3.RotateTowards(haciaPunta/distanciaPunta,eje,angulo,0f);
            muneca=punta-eje*largo;
        }
        Vector3 linea=(muneca-hombro).normalized;
        if(a>.001f && b>.001f && linea.sqrMagnitude>.5f) {
            float d=Mathf.Clamp(Vector3.Distance(hombro,muneca),Mathf.Abs(a-b)+.0001f,a+b-.0001f);
            Vector3 polo=Vector3.ProjectOnPlane(-Vector3.up+jugador.right*(mano.name.Contains("Right")?.35f:-.35f),linea).normalized;
            float along=(a*a+d*d-b*b)/(2*d);
            Vector3 codo=hombro+linea*along+polo*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
            brazo.rotation=Quaternion.FromToRotation(antebrazo.position-hombro,codo-hombro)*brazo.rotation;
            antebrazo.rotation=Quaternion.FromToRotation(mano.position-antebrazo.position,muneca-antebrazo.position)*antebrazo.rotation;
        }
        Vector3 origen=mano.TransformPoint(agarre);
        Quaternion baseRot=mano.rotation*reposo;
        float peso=fase<.045f?Mathf.SmoothStep(0,1,fase/.045f):1f-Mathf.SmoothStep(0,1,(fase-.16f)/.10f);
        transform.SetPositionAndRotation(Vector3.Lerp(origen,muneca,peso),Quaternion.Slerp(baseRot,Quaternion.FromToRotation(Vector3.up,eje),peso));
        if(toca) alContacto?.Invoke();
        if(tiempo>=fin && !toca) {
            Restaurar();
            if(pendientes.Count>0) pendientes.Dequeue().Invoke();
        }
    }
    void Restaurar() {
        if(mano) { transform.localPosition=agarre; transform.localRotation=reposo; }
        activo=false; alContacto=null;
    }
    void OnDisable() { Restaurar(); pendientes.Clear(); }
}
