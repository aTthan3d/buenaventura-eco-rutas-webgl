using UnityEngine;
using UnityEditor;

public class TuneAllMaterials : Editor
{
    [MenuItem("Buenaventura/Refinar Texturas y Colores PBR")]
    public static void Refinar()
    {
        string matPath = "Assets/Materials";
        Shader urpShader = Shader.Find("Universal Render Pipeline/Lit");
        if (urpShader == null) urpShader = Shader.Find("Standard");

        // 1. PISO DE LA PLAZOLETA (CEMENTO GRIS ADOQUINADO - NO BLANCO PLANO)
        Material matPlaza = AssetDatabase.LoadAssetAtPath<Material>(matPath + "/Mat_PisoConciertos_CementoGris.mat");
        if (matPlaza == null)
        {
            matPlaza = new Material(urpShader);
            matPlaza.name = "Mat_PisoConciertos_CementoGris";
            AssetDatabase.CreateAsset(matPlaza, matPath + "/Mat_PisoConciertos_CementoGris.mat");
        }
        matPlaza.SetColor("_BaseColor", new Color(0.68f, 0.68f, 0.70f));
        matPlaza.SetFloat("_Smoothness", 0.32f);

        // 2. BOLARDOS DE AMARRE (HIERRO FUNDIDO MARINO NEGRO/METÁLICO)
        Material matBolardo = AssetDatabase.LoadAssetAtPath<Material>(matPath + "/Mat_BolardoAmarre.mat");
        if (matBolardo == null)
        {
            matBolardo = new Material(urpShader);
            matBolardo.name = "Mat_BolardoAmarre";
            AssetDatabase.CreateAsset(matBolardo, matPath + "/Mat_BolardoAmarre.mat");
        }
        matBolardo.SetColor("_BaseColor", new Color(0.18f, 0.20f, 0.22f));
        matBolardo.SetFloat("_Metallic", 0.85f);
        matBolardo.SetFloat("_Smoothness", 0.65f);

        // 3. TERRENO ISLA Y PLAYA
        Material matIsla = AssetDatabase.LoadAssetAtPath<Material>(matPath + "/Mat_TerrenoIsla.mat");
        if (matIsla == null)
        {
            matIsla = new Material(urpShader);
            matIsla.name = "Mat_TerrenoIsla";
            AssetDatabase.CreateAsset(matIsla, matPath + "/Mat_TerrenoIsla.mat");
        }
        matIsla.SetColor("_BaseColor", new Color(0.20f, 0.44f, 0.18f));
        matIsla.SetFloat("_Smoothness", 0.20f);

        Material matPlaya = AssetDatabase.LoadAssetAtPath<Material>(matPath + "/Mat_ArenaPlaya.mat");
        if (matPlaya == null)
        {
            matPlaya = new Material(urpShader);
            matPlaya.name = "Mat_ArenaPlaya";
            AssetDatabase.CreateAsset(matPlaya, matPath + "/Mat_ArenaPlaya.mat");
        }
        matPlaya.SetColor("_BaseColor", new Color(0.78f, 0.70f, 0.52f));
        matPlaya.SetFloat("_Smoothness", 0.15f);

        // 4. PARQUEADERO / ASFALTO
        Material matAsfalto = AssetDatabase.LoadAssetAtPath<Material>(matPath + "/Mat_PisoParqueadero.mat");
        if (matAsfalto == null)
        {
            matAsfalto = new Material(urpShader);
            matAsfalto.name = "Mat_PisoParqueadero";
            AssetDatabase.CreateAsset(matAsfalto, matPath + "/Mat_PisoParqueadero.mat");
        }
        matAsfalto.SetColor("_BaseColor", new Color(0.24f, 0.25f, 0.27f));
        matAsfalto.SetFloat("_Smoothness", 0.25f);

        // 5. ASIGNAR A OBJETOS
        GameObject plazoletaObj = GameObject.Find("Plazoleta_CAN_v2");
        if (plazoletaObj != null)
        {
            Renderer[] rends = plazoletaObj.GetComponentsInChildren<Renderer>(true);
            foreach (var r in rends)
            {
                string n = r.gameObject.name.ToLower();
                if (n.Contains("bolardo"))
                {
                    r.sharedMaterial = matBolardo;
                }
                else if (n.Contains("explanada") || n.Contains("cemento"))
                {
                    r.sharedMaterial = matPlaza;
                }
                else if (n.Contains("isla_meseta") || n.Contains("tropical"))
                {
                    r.sharedMaterial = matIsla;
                }
                else if (n.Contains("playa") || n.Contains("arena"))
                {
                    r.sharedMaterial = matPlaya;
                }
                else if (n.Contains("garajes") || n.Contains("asfalto"))
                {
                    r.sharedMaterial = matAsfalto;
                }
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log(">> [PBR Tuning] ¡Texturas, colores PBR y acabados aplicados con éxito!");
    }
}
