using UnityEngine;

public class MuelleEco : MonoBehaviour
{
    public Transform atraque;
    public static MuelleEco Cercano(Vector3 barco)
    {
        MuelleEco mejor=null;
        float limite=10f;
        foreach(var muelle in FindObjectsByType<MuelleEco>(FindObjectsSortMode.None)){
            if(!muelle.atraque) continue;
            float distancia=Vector3.ProjectOnPlane(barco-muelle.atraque.position,Vector3.up).magnitude;
            if(distancia<limite){mejor=muelle;limite=distancia;}
        }
        return mejor;
    }
}
