using UnityEngine;
using System.Collections;

public class SalpiconYubarta : MonoBehaviour
{
    ParticleSystem gotas;
    Material material;
    AudioSource choque,voz;
    Transform jugador;
    void Awake(){
        var objeto=new GameObject("Agua del impacto");
        objeto.transform.SetParent(transform,false);
        gotas=objeto.AddComponent<ParticleSystem>(); gotas.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=gotas.main; main.loop=false; main.playOnAwake=false; main.simulationSpace=ParticleSystemSimulationSpace.World;
        main.gravityModifier=1f; main.maxParticles=1600;
        var emision=gotas.emission; emision.enabled=false;
        var forma=gotas.shape; forma.enabled=false;
        main.scalingMode=ParticleSystemScalingMode.Local;
        var render=gotas.GetComponent<ParticleSystemRenderer>();
        render.renderMode=ParticleSystemRenderMode.Billboard;
        render.minParticleSize=0;render.maxParticleSize=.01f;
        material=new Material(Resources.Load<Shader>("BrumaGotas"));
        var colision=gotas.collision;colision.enabled=true;colision.type=ParticleSystemCollisionType.World;
        colision.mode=ParticleSystemCollisionMode.Collision3D;colision.quality=ParticleSystemCollisionQuality.Low;
        colision.lifetimeLoss=1f;
        render.sharedMaterial=material;render.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        choque=objeto.AddComponent<AudioSource>();voz=objeto.AddComponent<AudioSource>();
        foreach(var fuente in new[]{choque,voz}){fuente.playOnAwake=false;fuente.spatialBlend=.9f;fuente.minDistance=10f;fuente.maxDistance=120f;fuente.dopplerLevel=0;}
        choque.clip=Resources.Load<AudioClip>("ImpactoYubarta");voz.clip=Resources.Load<AudioClip>("CantoYubarta");
        var p=GameObject.Find("aTthan_Principal");if(p) jugador=p.transform;
    }
    public void Impactar(Vector3 punto){
        // El sonido queda en la superficie mientras la ballena continúa su inmersión.
        gotas.transform.SetParent(null,false);gotas.transform.localScale=Vector3.one;gotas.transform.position=punto;
        choque.pitch=Random.Range(.94f,1.04f);choque.Play();voz.volume=.48f;voz.PlayDelayed(.65f);
        gotas.Play();
        for(int i=0;i<800;i++){
            Vector2 dir=Random.insideUnitCircle.normalized; Vector3 radial=new Vector3(dir.x,0,dir.y);
            Emitir(punto+radial*Random.Range(.4f,2.8f),radial*Random.Range(1.7f,7f)+Vector3.up*Random.Range(3f,10f),Random.Range(.006f,.022f),2.3f);
        }
        if(jugador && OceanWaterAnimate.Canal){
            float distancia=Vector3.Distance(jugador.position,punto);
            if(distancia<44f && CercaDeOrilla(jugador.position,OceanWaterAnimate.Canal.Nivel)) StartCoroutine(Lluvia(distancia));
        }
    }
    static bool CercaDeOrilla(Vector3 sitio,float nivel){
        for(int i=0;i<8;i++){
            float angulo=i*Mathf.PI*.25f;
            var muestra=new Vector3(sitio.x+4.5f*Mathf.Cos(angulo),nivel+9f,sitio.z+4.5f*Mathf.Sin(angulo));
            if(!Physics.Raycast(muestra,Vector3.down,9f,~0,QueryTriggerInteraction.Ignore))return true;
        }
        return false;
    }
    IEnumerator Lluvia(float distancia){
        yield return new WaitForSeconds(.28f+distancia*.025f);
        for(int pulso=0;pulso<9 && jugador;pulso++){
            for(int i=0;i<18;i++){
                Vector2 disco=Random.insideUnitCircle*2.1f;
                Emitir(jugador.position+new Vector3(disco.x,Random.Range(2.4f,3.8f),disco.y),new Vector3(.3f,-3f,.2f),Random.Range(.003f,.009f),.56f);
            }
            yield return new WaitForSeconds(.065f);
        }
    }
    void Emitir(Vector3 p,Vector3 v,float radio,float vida){
        var e=new ParticleSystem.EmitParams {position=p,velocity=v,startSize=radio,startLifetime=vida};
        gotas.Emit(e,1);
    }
    void OnDestroy(){if(gotas) Destroy(gotas.gameObject);if(material)Destroy(material);}
}
