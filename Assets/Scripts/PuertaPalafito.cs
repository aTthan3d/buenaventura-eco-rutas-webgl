using UnityEngine;
public sealed class PuertaPalafito : MonoBehaviour
{
    Transform jugador;
    float angulo;
    Collider hoja;
    void Start(){var p=GameObject.Find("aTthan_Principal");if(p)jugador=p.transform;hoja=GetComponentInChildren<Collider>();}
    void Update(){
        if(!jugador)return;
        var d=jugador.position-transform.position;
        float distancia=d.x*d.x+d.z*d.z;
        float meta=distancia<6.25f&&Mathf.Abs(d.y)<2.4f?96:0;
        angulo=Mathf.MoveTowards(angulo,meta,Time.deltaTime*205);
        transform.localRotation=Quaternion.Euler(0,angulo,0);
        if(hoja)hoja.enabled=angulo<82f;
    }
}
