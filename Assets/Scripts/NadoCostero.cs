using UnityEngine;
public sealed class NadoCostero:MonoBehaviour{
    public Vector2 radios=new Vector2(2,1);
    public float velocidad=.35f,fase;
    public Transform[] aletas;
    public bool tortuga;
    Vector3 centro;
    Quaternion[] baseAleta;
    void Start(){centro=transform.position;baseAleta=new Quaternion[aletas.Length];for(int i=0;i<aletas.Length;i++)baseAleta[i]=aletas[i].localRotation;}
    void Update(){float t=Time.time*velocidad+fase;
        var pos=centro+new Vector3(radios.x*Mathf.Cos(t),.16f*Mathf.Sin(2*t),radios.y*Mathf.Sin(t));
        var rumbo=new Vector3(-radios.x*Mathf.Sin(t),.32f*Mathf.Cos(2*t),radios.y*Mathf.Cos(t));
        transform.SetPositionAndRotation(pos,Quaternion.LookRotation(rumbo));
        for(int i=0;i<aletas.Length;i++){float a=Mathf.Sin(Time.time*(tortuga?2.1f:6f)+fase)*19;
            aletas[i].localRotation=baseAleta[i]*Quaternion.Euler(0,tortuga?0:a,tortuga?(i==0?a:-a):0);}
    }
}
