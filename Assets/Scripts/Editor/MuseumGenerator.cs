#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class MuseumGenerator : MonoBehaviour
{
    [MenuItem("Herramientas/Generar Museo y Marimba")]
    public static void Generate()
    {
        GameObject museumRoot = new GameObject("Escenario Museo URP");
        
        // CORRECCIÓN: Usar shader de URP en lugar de Standard
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if(urpLit == null) urpLit = Shader.Find("Standard"); // fallback
        
        Material wallMat = new Material(urpLit);
        wallMat.color = new Color(0.15f, 0.15f, 0.18f); 
        
        Material floorMat = new Material(urpLit);
        floorMat.color = new Color(0.05f, 0.05f, 0.05f);
        
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Piso Pasillo";
        floor.transform.position = new Vector3(0, 0, 15);
        floor.transform.localScale = new Vector3(1.5f, 1, 4); 
        floor.GetComponent<Renderer>().material = floorMat;
        floor.transform.parent = museumRoot.transform;

        GameObject wallL = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wallL.name = "Pared Izquierda";
        wallL.transform.position = new Vector3(-7.5f, 4, 15);
        wallL.transform.localScale = new Vector3(1, 8, 40);
        wallL.GetComponent<Renderer>().material = wallMat;
        wallL.transform.parent = museumRoot.transform;
        
        GameObject wallR = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wallR.name = "Pared Derecha";
        wallR.transform.position = new Vector3(7.5f, 4, 15);
        wallR.transform.localScale = new Vector3(1, 8, 40);
        wallR.GetComponent<Renderer>().material = wallMat;
        wallR.transform.parent = museumRoot.transform;

        GameObject marimbaRoot = new GameObject("Marimba de Chonta");
        marimbaRoot.transform.position = new Vector3(0, 1, 28);
        marimbaRoot.transform.parent = museumRoot.transform;

        GameObject baseObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseObj.name = "Base Marimba";
        baseObj.transform.position = new Vector3(0, 0.5f, 28);
        baseObj.transform.localScale = new Vector3(4, 1, 1.5f);
        baseObj.transform.parent = marimbaRoot.transform;

        Material woodMat = new Material(urpLit);
        woodMat.color = new Color(0.45f, 0.25f, 0.1f); 

        float[] frequencies = { 261.63f, 293.66f, 329.63f, 349.23f, 392.00f, 440.00f, 493.88f, 523.25f }; 
        
        for(int i=0; i<8; i++)
        {
            GameObject key = GameObject.CreatePrimitive(PrimitiveType.Cube);
            key.name = "Tecla_" + (i+1);
            float xPos = -1.4f + (i * 0.4f);
            float keyLength = 1.3f - (i * 0.05f);
            key.transform.position = new Vector3(xPos, 1.1f, 28);
            key.transform.localScale = new Vector3(0.35f, 0.1f, keyLength);
            key.GetComponent<Renderer>().material = woodMat;
            key.transform.parent = marimbaRoot.transform;

            MarimbaKey script = key.AddComponent<MarimbaKey>();
            script.frequency = frequencies[i];
            
            Rigidbody rb = key.AddComponent<Rigidbody>();
            rb.isKinematic = true; 
        }

        GameObject lightObj = new GameObject("Luz Focal");
        Light spotlight = lightObj.AddComponent<Light>();
        spotlight.type = LightType.Spot;
        spotlight.range = 40;
        spotlight.spotAngle = 50;
        spotlight.intensity = 500;
        lightObj.transform.position = new Vector3(0, 6, 23);
        lightObj.transform.LookAt(marimbaRoot.transform);
        lightObj.transform.parent = museumRoot.transform;

        Debug.Log("¡Escenario del Museo URP generado!");
    }
}
#endif
