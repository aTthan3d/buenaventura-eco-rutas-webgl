using UnityEngine;

public class FondoDelCanal : MonoBehaviour
{
    Mesh malla;
    Material material;
    Texture2D grava;

    public static void Crear(Transform canal, Bounds caja)
    {
        var lecho=new GameObject("Lecho sumergido del canal");
        lecho.transform.position=new Vector3(caja.min.x,caja.max.y,caja.min.z);
        lecho.transform.SetParent(canal,true);
        lecho.AddComponent<FondoDelCanal>().Construir(caja.size);
    }

    void Construir(Vector3 ancho)
    {
        const int nx=40,nz=52;
        var puntos=new Vector3[(nx+1)*(nz+1)];
        var uv=new Vector2[puntos.Length];
        var indices=new int[nx*nz*6];
        int k=0;
        for(int z=0;z<=nz;z++)
        for(int x=0;x<=nx;x++){
            int i=z*(nx+1)+x;
            float px=ancho.x*x/nx, pz=ancho.z*z/nz;
            float orilla=Mathf.Min(Mathf.Min(px,ancho.x-px),Mathf.Min(pz,ancho.z-pz));
            float banco=Mathf.SmoothStep(0,1,Mathf.Clamp01(orilla/11f));
            float relieve=Mathf.PerlinNoise(px*.11f,pz*.11f)-.5f;
            puntos[i]=new Vector3(px,-Mathf.Lerp(2.5f,34f,banco)+relieve*.85f,pz);
            uv[i]=new Vector2(px,pz)*.22f;
            if(x==nx || z==nz) continue;
            indices[k++]=i;indices[k++]=i+nx+1;indices[k++]=i+1;
            indices[k++]=i+1;indices[k++]=i+nx+1;indices[k++]=i+nx+2;
        }
        malla=new Mesh{name="Bancos y lecho del canal",vertices=puntos,uv=uv,triangles=indices};
        malla.RecalculateNormals();
        grava=new Texture2D(128,128,TextureFormat.RGB24,true){name="Arena y grava sumergidas",wrapMode=TextureWrapMode.Repeat};
        var arena=new Color(.48f,.46f,.34f);var limo=new Color(.25f,.30f,.24f);
        var pixels=new Color32[128*128];
        for(int y=0;y<128;y++)for(int x=0;x<128;x++){
            float u=2*Mathf.PI*x/128f,v=2*Mathf.PI*y/128f;
            float veta=.50f+.20f*Mathf.Sin(3*u+2*v+.8f*Mathf.Sin(v))+.14f*Mathf.Cos(5*v-2*u)+.10f*Mathf.Sin(37*u+43*v);
            pixels[y*128+x]=Color.Lerp(limo,arena,veta);
        }
        grava.SetPixels32(pixels);grava.Apply(true,true);
        material=new Material(Resources.Load<Shader>("SuperficieDiorama"));
        var agua=transform.parent.GetComponent<Renderer>().bounds;
        material.SetFloat("_LimitarAlCanal",1);
        material.SetFloat("_Nivel",transform.position.y);
        material.SetVector("_Bordes",new Vector4(agua.min.x,agua.min.z,agua.max.x,agua.max.z));
        material.SetTexture("_BaseMap",grava);
        gameObject.AddComponent<MeshFilter>().sharedMesh=malla;
        var r=gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=material;
        r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    void OnDestroy(){if(malla)Destroy(malla);if(material)Destroy(material);if(grava)Destroy(grava);}
}
