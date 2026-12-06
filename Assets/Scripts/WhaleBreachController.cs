using System.Collections;
using UnityEngine;

public class WhaleBreachController : MonoBehaviour
{
    [Header("Ubicacion y Profundidad del Fondo Marino")]
    public Vector3 posicionBaseAgua = new Vector3(68.5f, -24.0f, 32.0f);
    public float radioOrbitaX = 5.0f;        // Radio horizontal de nado sumergido
    public float radioOrbitaZ = 7.0f;        // Radio longitudinal de nado sumergido
    public float duracionCiclo = 24f;        // Segundos de cada ciclo completo

    // Propiedades de retrocompatibilidad con scripts existentes
    public Vector3 centroOrbita { get => posicionBaseAgua; set => posicionBaseAgua = value; }
    public float radioX { get => radioOrbitaX; set => radioOrbitaX = value; }
    public float radioZ { get => radioOrbitaZ; set => radioOrbitaZ = value; }
    public float radioDerivaAgua { get => radioOrbitaX; set => radioOrbitaX = value; }
    public float profundidadSumergida { get => profundidadFondo; set => profundidadFondo = value; }

    [Header("Parametros del Salto y Profundidad")]
    public float alturaBreachMax = 23.0f;     // Altura maxima del salto sobre el mar (Y = +23m)
    public float profundidadFondo = -24.0f;    // Fondo marino donde nada completamente sumergida (Y = -23m a -25m)
    public float avanceSaltoZ = 14.0f;        // Distancia longitudinal que recorre en el salto

    [Header("Efectos y Audio")]
    public Transform ondasTransform;
    private AudioSource audioFuente;
    private float tiempoCiclo = 0f;
    private bool splashActivadoEsteCiclo = false;

    private Renderer cuerpo;
    private Vector3 escalaOnda;
    private SalpiconYubarta salpicon;
    private float distanciaAnterior;
    private bool muestraAnterior;
    private Rigidbody rbWhale;
    private CapsuleCollider ccWhale;

    void Start()
    {
        cuerpo=GetComponentInChildren<Renderer>();
        ConfigurarFisicasColision();

        if (ondasTransform == null)
        {
            GameObject ondasObj = GameObject.Find("Ondas_Leves_Salto_Yubarta");
            if (ondasObj != null) ondasTransform = ondasObj.transform;
        }

        if (ondasTransform != null) { escalaOnda=ondasTransform.localScale; ondasTransform.gameObject.SetActive(false); }

        audioFuente = gameObject.GetComponent<AudioSource>();
        if (audioFuente == null) audioFuente = gameObject.AddComponent<AudioSource>();
        audioFuente.spatialBlend = 0.85f;
        audioFuente.minDistance = 10f;
        audioFuente.maxDistance = 180f;
        salpicon=gameObject.AddComponent<SalpiconYubarta>();
    }

    void ConfigurarFisicasColision()
    {
        ccWhale = GetComponent<CapsuleCollider>();
        if (ccWhale == null) ccWhale = gameObject.AddComponent<CapsuleCollider>();
        ccWhale.direction = 2; // Eje Z longitudinal
        ccWhale.radius = 0.40f;
        ccWhale.height = 2.0f;
        ccWhale.center = new Vector3(0f, 0.2f, 0f);

        rbWhale = GetComponent<Rigidbody>();
        if (rbWhale == null) rbWhale = gameObject.AddComponent<Rigidbody>();
        rbWhale.isKinematic = true;
        rbWhale.useGravity = false;
        rbWhale.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
    }

    void Update()
    {
        float ciclo=Mathf.Max(4f,duracionCiclo);
        tiempoCiclo+=Time.deltaTime;
        float fase=Mathf.Repeat(tiempoCiclo/ciclo,1f);
        float angulo=(fase-.5f)*Mathf.PI*2f;
        float f=Mathf.Clamp01((fase-.38f)/.24f);
        float seno=Mathf.Sin(Mathf.PI*f);
        float profundidad=profundidadFondo+.55f*Mathf.Sin(2f*angulo);
        // Una sola trayectoria cerrada mantiene la velocidad continua al volver al nado.
        Vector3 punto=new Vector3(posicionBaseAgua.x+radioOrbitaX*(Mathf.Cos(angulo)-.6f),
            profundidad+(alturaBreachMax-profundidad)*seno*seno,
            posicionBaseAgua.z+Mathf.Max(radioOrbitaZ,avanceSaltoZ*.73f)*Mathf.Sin(angulo));
        float dy=1.1f*Mathf.Cos(2f*angulo)*2f*Mathf.PI*(1f-seno*seno)
            +(alturaBreachMax-profundidad)*Mathf.PI/.24f*Mathf.Sin(2f*Mathf.PI*f);
        Vector3 rumbo=new Vector3(-radioOrbitaX*Mathf.Sin(angulo)*2f*Mathf.PI,dy,
            Mathf.Max(radioOrbitaZ,avanceSaltoZ*.73f)*Mathf.Cos(angulo)*2f*Mathf.PI);
        transform.SetPositionAndRotation(punto,Quaternion.LookRotation(rumbo,Vector3.up)
            *Quaternion.AngleAxis(26f*seno*seno-6f*Mathf.Sin(angulo),Vector3.forward));
        var mar=OceanWaterAnimate.Canal;
        // El primer borde visible del cuerpo marca la entrada, antes de sumergirse el pivote.
        var caja=cuerpo ? cuerpo.bounds : new Bounds(punto,Vector3.zero);
        Vector3 contacto=new Vector3(caja.center.x,caja.min.y,caja.center.z);
        float nivel=mar?mar.Altura(contacto,Time.time):0f;
        float distancia=contacto.y-nivel;
        if(fase<.38f) splashActivadoEsteCiclo=false;
        if(!splashActivadoEsteCiclo && f>.5f && muestraAnterior && distanciaAnterior>0f && distancia<=0f) {
            splashActivadoEsteCiclo=true; contacto.y=nivel;
            if(mar) mar.Impactar(contacto);
            if(ondasTransform) StartCoroutine(AnimarOndasSuperficie(contacto));
            salpicon.Impactar(contacto);
        }
        distanciaAnterior=distancia; muestraAnterior=true;
    }

    IEnumerator AnimarOndasSuperficie(Vector3 puntoImpacto)
    {
        if (ondasTransform == null) yield break;

        ondasTransform.gameObject.SetActive(true);
        ondasTransform.position = puntoImpacto;

        float edad=0f;
        while(edad<3.2f) {
            float radio=.45f+4.7f*edad;
            ondasTransform.localScale=escalaOnda*(radio/.22f);
            var mar=OceanWaterAnimate.Canal;
            puntoImpacto.y=(mar?mar.Altura(puntoImpacto,Time.time):0f)+.025f-.12f*Mathf.SmoothStep(0f,1f,edad/3.2f);
            ondasTransform.position=puntoImpacto;
            yield return null;
            edad+=Time.deltaTime;
        }
        ondasTransform.gameObject.SetActive(false);
    }

}
