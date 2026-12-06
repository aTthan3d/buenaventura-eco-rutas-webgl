using UnityEngine;

public class OceanWaterAnimate : MonoBehaviour
{
    public float velocidadX = 0.02f;
    public float velocidadY = 0.035f;
    public static OceanWaterAnimate Canal { get; private set; }
    public float Nivel { get; private set; }
    public float UltimoImpacto { get; private set; } = float.NegativeInfinity;
    private Vector3 impacto;
    private Material agua;
    private MeshFilter filtro;
    private Mesh original, superficie;
    private Vector3[] reposo, vertices, baseLocal;
    private int cantidadSuperior;
    private Vector3 verticalLocal;

    void Start()
    {
        var renderizador = GetComponent<Renderer>();
        if (!renderizador || !renderizador.sharedMaterial) return;
        agua = renderizador.material;
        if (!name.StartsWith("Oceano_Pacifico_Canal")) return;
        filtro = GetComponent<MeshFilter>();
        if (!filtro || !filtro.sharedMesh) return;
        Canal = this;
        original = filtro.sharedMesh;
        var caja = renderizador.bounds;
        Nivel = caja.max.y;
        var shaderCanal = Resources.Load<Shader>("AguaDelCanal");
        if (shaderCanal && shaderCanal.isSupported) {
            Color tono = agua.GetColor("_BaseColor");
            agua.shader = shaderCanal;
            agua.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            agua.SetColor("_BaseColor",tono);
            FondoDelCanal.Crear(transform,caja);
        }
        // El canal importado es una caja de ocho esquinas. Conservar su fondo y sus orillas.
        int nx = Mathf.Clamp(Mathf.CeilToInt(caja.size.x / 0.85f), 4, 128);
        int nz = Mathf.Clamp(Mathf.CeilToInt(caja.size.z / 0.85f), 4, 128);
        int ancho = nx + 1;
        cantidadSuperior = ancho * (nz + 1);
        int borde = 2 * (nx + nz);
        reposo = new Vector3[cantidadSuperior + borde];
        vertices = new Vector3[reposo.Length];
        var uv = new Vector2[reposo.Length];
        var indices = new System.Collections.Generic.List<int>(6 * (nx * nz + borde));
        for (int z = 0; z <= nz; z++)
        for (int x = 0; x <= nx; x++) {
            int i = z * ancho + x;
            uv[i] = new Vector2((float)x / nx, (float)z / nz);
            reposo[i] = new Vector3(Mathf.Lerp(caja.min.x,caja.max.x,uv[i].x),Nivel,Mathf.Lerp(caja.min.z,caja.max.z,uv[i].y));
            if (x < nx && z < nz) indices.AddRange(new[]{i,i+ancho,i+1,i+1,i+ancho,i+ancho+1});
        }
        var perimetro = new System.Collections.Generic.List<int>(borde);
        for (int x=0;x<nx;x++) perimetro.Add(x);
        for (int z=0;z<nz;z++) perimetro.Add(z*ancho+nx);
        for (int x=nx;x>0;x--) perimetro.Add(nz*ancho+x);
        for (int z=nz;z>0;z--) perimetro.Add(z*ancho);
        for (int j=0;j<borde;j++) {
            int a=perimetro[j], k=(j+1)%borde, b=perimetro[k], c=cantidadSuperior+j, d=cantidadSuperior+k;
            reposo[c]=reposo[a]; reposo[c].y=caja.min.y; uv[c]=uv[a];
            indices.AddRange(new[]{a,b,c,b,d,c});
        }
        for(int i=0;i<vertices.Length;i++) vertices[i]=transform.InverseTransformPoint(reposo[i]);
        baseLocal=(Vector3[])vertices.Clone();
        verticalLocal=transform.InverseTransformVector(Vector3.up);
        superficie=new Mesh { name="Oleaje del canal" };
        superficie.MarkDynamic(); superficie.vertices=vertices; superficie.uv=uv;
        superficie.SetTriangles(indices,0); superficie.RecalculateNormals(); superficie.RecalculateTangents();
        filtro.sharedMesh=superficie;
    }

    public void Impactar(Vector3 punto)
    {
        impacto=punto;
        UltimoImpacto=Time.time;
    }

    public float OndaImpacto(Vector3 punto, float tiempo)
    {
        float edad=tiempo-UltimoImpacto;
        if (edad<0f || edad>6f) return 0f;
        float distancia=new Vector2(punto.x-impacto.x,punto.z-impacto.z).magnitude;
        float frente=distancia-4.7f*edad;
        return 0.47f*Mathf.Cos(frente*2.2f)*Mathf.Exp(-frente*frente*0.20f-edad*0.46f)*Mathf.Clamp01(edad*8f);
    }

    public float Altura(Vector3 p,float t)
    {
        return Nivel+0.065f*Mathf.Sin(p.x*.31f+p.z*.16f-t*1.5f)
            +0.035f*Mathf.Sin(p.z*.54f-p.x*.13f-t*1.95f)+OndaImpacto(p,t);
    }

    void Update()
    {
        if (!agua) return;
        float t=Time.time;
        if(agua.HasProperty("_BaseMap")) agua.SetTextureOffset("_BaseMap",new Vector2(t*velocidadX,t*velocidadY));
        if(agua.HasProperty("_BumpMap")) agua.SetTextureOffset("_BumpMap",new Vector2(-t*velocidadY*.7f,t*velocidadX*1.25f));
        if(!superficie) return;
        for(int i=0;i<cantidadSuperior;i++)
            vertices[i]=baseLocal[i]+verticalLocal*(Altura(reposo[i],t)-Nivel);
        superficie.vertices=vertices; superficie.RecalculateNormals();
    }

    void OnDestroy()
    {
        if(Canal==this) Canal=null;
        if(filtro && superficie) filtro.sharedMesh=original;
        if(superficie) Destroy(superficie);
        if(agua) Destroy(agua);
    }
}
