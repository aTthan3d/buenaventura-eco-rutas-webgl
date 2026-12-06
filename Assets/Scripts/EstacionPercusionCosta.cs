using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(220)]
public sealed class EstacionPercusionCosta : MonoBehaviour
{
    public bool esGuasa;
    public Transform puesto, superficieIzquierda, superficieDerecha, sonaja;
    public static EstacionPercusionCosta EnUso {get; private set;}
    Transform persona;
    Animator anim;
    CharacterController cc;
    ThirdPersonMovement movimiento;
    Vector3 regreso, reposoSonaja;
    Quaternion orientacion, giroSonaja;
    Transform[] brazo=new Transform[2], codo=new Transform[2], mano=new Transform[2];
    Transform[] muslo=new Transform[2], rodilla=new Transform[2], pie=new Transform[2];
    Transform pelvis;
    AudioClip[] sonidos;
    AudioSource fuente;
    float[] pulso={-10,-10};
    bool Cerca => persona && (persona.position-puesto.position).sqrMagnitude<6.25f;
    void Start(){
        var p=GameObject.Find("aTthan_Principal");if(!p)return;
        persona=p.transform;anim=p.GetComponent<Animator>();cc=p.GetComponent<CharacterController>();movimiento=p.GetComponent<ThirdPersonMovement>();
        fuente=gameObject.AddComponent<AudioSource>();fuente.playOnAwake=false;fuente.spatialBlend=.85f;fuente.minDistance=3;
        sonidos=new[]{Sintetizar(0),Sintetizar(1)};
        if(sonaja){reposoSonaja=sonaja.localPosition;giroSonaja=sonaja.localRotation;}
        pelvis=Hueso("Hips");
        for(int i=0;i<2;i++){var lado=i==0?"Left":"Right";brazo[i]=Hueso(lado+"Arm");codo[i]=Hueso(lado+"ForeArm");mano[i]=Hueso(lado+"Hand");
            muslo[i]=Hueso(lado+"UpLeg");rodilla[i]=Hueso(lado+"Leg");pie[i]=Hueso(lado+"Foot");}
    }
    Transform Hueso(string nombre){
        foreach(var t in persona.GetComponentsInChildren<Transform>(true))if(t.name.Split(':')[t.name.Split(':').Length-1]==nombre)return t;
        return null;
    }
    AudioClip Sintetizar(int lado){
        const int hz=22050;var muestras=new float[esGuasa?6500:7900];var rng=new System.Random(924+lado);
        float anterior=0, filtro=0;
        for(int i=0;i<muestras.Length;i++){
            float t=i/(float)hz,n=(float)rng.NextDouble()*2-1;
            filtro=.7f*filtro+.3f*n;
            if(esGuasa){float envol=Mathf.Sin(Mathf.PI*i/muestras.Length);
                muestras[i]=(n-anterior)*.28f*envol*envol*(.35f+.65f*Mathf.Abs(Mathf.Sin(85*t)));}
            else{float f=lado==0?126:184;float ciclo=2*Mathf.PI*f*t;
                muestras[i]=(.53f*Mathf.Sin(ciclo)+.22f*Mathf.Sin(ciclo*1.58f))*Mathf.Exp(-t*16)+.23f*filtro*Mathf.Exp(-t*69);}
            anterior=n;
        }
        var clip=AudioClip.Create(esGuasa?"Semillas de guasá":lado==0?"Cununo macho":"Cununo hembra",muestras.Length,1,hz,false);clip.SetData(muestras,0);return clip;
    }
    void Update(){
        if(!persona)return;
        if(AtlasEcoRutas.Abierto || MenuSeleccionPersonaje.menuActivo || ControladorLanchaJugador.AlMando){if(EnUso==this)Salir();return;}
        var k=Keyboard.current;var m=Mouse.current;
        if(k!=null&&k.fKey.wasPressedThisFrame){
            if(EnUso==this){Salir();return;}
            if(!EnUso&&Cerca)Entrar();
        }
        if(EnUso!=this)return;
        if(k!=null&&k.digit1Key.wasPressedThisFrame || m!=null&&m.leftButton.wasPressedThisFrame)Tocar(0);
        if(!esGuasa&&(k!=null&&k.digit2Key.wasPressedThisFrame || m!=null&&m.rightButton.wasPressedThisFrame))Tocar(1);
    }
    public void Entrar(){
        if(EnUso || ControladorLanchaJugador.AlMando || !Cerca || !cc.enabled || !movimiento.enabled)return;
        EnUso=this;regreso=persona.position;orientacion=persona.rotation;
        movimiento.enabled=false;cc.enabled=false;anim.SetFloat("Speed",0);
        float alturaCadera=pelvis?pelvis.position.y-persona.position.y:.8f;
        persona.SetPositionAndRotation(puesto.position+(esGuasa?Vector3.zero:Vector3.up*(.51f-alturaCadera)),puesto.rotation);
        GolpePercusion.Zona(true,transform);
    }
    public void Tocar(int lado){
        if(EnUso!=this || lado<0 || lado>1)return;
        if(esGuasa)lado=0;pulso[lado]=Time.time;
        fuente.PlayOneShot(sonidos[lado],.85f);
        RelatoDelSabedor.Golpe(esGuasa?RelatoDelSabedor.Instrumento.Guasa:RelatoDelSabedor.Instrumento.Cununo,lado,transform);
    }
    static void Alcanzar(Transform a,Transform b,Transform c,Vector3 meta,Vector3 polo){
        if(!a||!b||!c)return;
        float l=Vector3.Distance(a.position,b.position),m=Vector3.Distance(b.position,c.position);
        Vector3 dir=(meta-a.position).normalized;if(l*m<.00001f||dir.sqrMagnitude<.8f)return;
        float d=Mathf.Clamp(Vector3.Distance(a.position,meta),Mathf.Abs(l-m)+.0001f,l+m-.0001f);
        float u=(l*l-m*m+d*d)/(2*d);
        Vector3 medio=a.position+dir*u+Vector3.ProjectOnPlane(polo,dir).normalized*Mathf.Sqrt(Mathf.Max(0,l*l-u*u));
        a.rotation=Quaternion.FromToRotation(b.position-a.position,medio-a.position)*a.rotation;
        b.rotation=Quaternion.FromToRotation(c.position-b.position,meta-b.position)*b.rotation;
    }
    void LateUpdate(){
        if(EnUso!=this)return;
        if(esGuasa){
            float t=Mathf.Clamp01((Time.time-pulso[0])/.29f);float balance=Mathf.Sin(t*Mathf.PI*2)*(1-t);
            float altura=brazo[0]?brazo[0].position.y-puesto.position.y-.12f:.8f;
            sonaja.position=puesto.TransformPoint(new Vector3(0,altura+.07f*balance,.25f+.06f*balance));
            sonaja.rotation=puesto.rotation*Quaternion.Euler(0,0,9+18*balance);
        }
        for(int i=0;i<2;i++){
            float signo=i==0?-1:1;
            if(!esGuasa)Alcanzar(muslo[i],rodilla[i],pie[i],puesto.TransformPoint(new Vector3(signo*.23f,.07f,.22f)),puesto.forward);
            float retirada=Mathf.Clamp01((Time.time-pulso[i])/.18f);
            Vector3 meta=esGuasa?sonaja.TransformPoint(new Vector3(signo*.13f,0,0)):
                (i==0?superficieIzquierda:superficieDerecha).position+Vector3.up*(.026f+.10f*Mathf.SmoothStep(0,1,retirada));
            Alcanzar(brazo[i],codo[i],mano[i],meta,-puesto.up+puesto.right*signo*.4f);
        }
    }
    public void Salir(){
        if(EnUso!=this)return;EnUso=null;GolpePercusion.Zona(false,transform);
        persona.SetPositionAndRotation(regreso,orientacion);cc.enabled=true;movimiento.ResetearVelocidadVertical();movimiento.enabled=true;
        if(sonaja){sonaja.localPosition=reposoSonaja;sonaja.localRotation=giroSonaja;}
    }
    void OnDisable(){if(EnUso==this)Salir();}
    void OnDestroy(){if(sonidos!=null)foreach(var clip in sonidos)Destroy(clip);}
    void OnGUI(){
        if(!Cerca&&EnUso!=this || AtlasEcoRutas.Abierto || MenuSeleccionPersonaje.menuActivo || ControladorLanchaJugador.AlMando)return;
        string msg=EnUso==this?(esGuasa?"Guasá   ·   1 / clic para sacudir   ·   F para dejarlo":"1 / clic izq.   Macho     ·     2 / clic der.   Hembra     ·     F para levantarse"):
            (esGuasa?"F   ·   Tomar el guasá":"F   ·   Sentarse ante los cununos");
        float w=Mathf.Min(Screen.width-16,520);GUI.Box(new Rect((Screen.width-w)*.5f,Screen.height-58,w,32),msg);
    }
}
