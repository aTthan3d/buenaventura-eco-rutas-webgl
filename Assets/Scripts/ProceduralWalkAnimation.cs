using UnityEngine;

public class ProceduralWalkAnimation : MonoBehaviour
{
    public float walkSpeed = 0f;
    private float timer = 0f;

    private Quaternion origLeftArm, origRightArm, origLeftLeg, origRightLeg;
    private Transform leftArm, rightArm, leftLeg, rightLeg;

    void Start()
    {
        // Búsqueda ultra-agresiva por palabras clave
        Transform[] allBones = GetComponentsInChildren<Transform>();
        foreach (Transform t in allBones)
        {
            string n = t.name.ToLower();
            
            // Buscar Brazos
            if (leftArm == null && (n.Contains("arm") || n.Contains("brazo") || n.Contains("shoulder")) && (n.Contains("l") || n.Contains("izq"))) leftArm = t;
            else if (rightArm == null && (n.Contains("arm") || n.Contains("brazo") || n.Contains("shoulder")) && (n.Contains("r") || n.Contains("der"))) rightArm = t;
            // Buscar Piernas
            else if (leftLeg == null && (n.Contains("leg") || n.Contains("pierna") || n.Contains("thigh")) && (n.Contains("l") || n.Contains("izq"))) leftLeg = t;
            else if (rightLeg == null && (n.Contains("leg") || n.Contains("pierna") || n.Contains("thigh")) && (n.Contains("r") || n.Contains("der"))) rightLeg = t;
        }

        if(leftArm) origLeftArm = leftArm.localRotation;
        if(rightArm) origRightArm = rightArm.localRotation;
        if(leftLeg) origLeftLeg = leftLeg.localRotation;
        if(rightLeg) origRightLeg = rightLeg.localRotation;
        
        Debug.Log($"[INTENTO FINAL] Brazos encontrados: Izq({leftArm?.name}) Der({rightArm?.name}) Piernas: Izq({leftLeg?.name}) Der({rightLeg?.name})");
    }

    void LateUpdate()
    {
        if (walkSpeed > 0.1f)
        {
            timer += Time.deltaTime * walkSpeed * 2f;
            float swing = Mathf.Sin(timer) * 50f; // Rotación exagerada (50 grados) para que sea súper visible

            // Rotamos agresivamente en el eje X (el estándar en Unity para balanceo)
            if (leftArm) leftArm.localRotation = origLeftArm * Quaternion.Euler(swing, 0, 0);
            if (rightArm) rightArm.localRotation = origRightArm * Quaternion.Euler(-swing, 0, 0);
            if (leftLeg) leftLeg.localRotation = origLeftLeg * Quaternion.Euler(-swing, 0, 0);
            if (rightLeg) rightLeg.localRotation = origRightLeg * Quaternion.Euler(swing, 0, 0);
        }
        else
        {
            if (leftArm) leftArm.localRotation = Quaternion.Lerp(leftArm.localRotation, origLeftArm, Time.deltaTime * 10f);
            if (rightArm) rightArm.localRotation = Quaternion.Lerp(rightArm.localRotation, origRightArm, Time.deltaTime * 10f);
            if (leftLeg) leftLeg.localRotation = Quaternion.Lerp(leftLeg.localRotation, origLeftLeg, Time.deltaTime * 10f);
            if (rightLeg) rightLeg.localRotation = Quaternion.Lerp(rightLeg.localRotation, origRightLeg, Time.deltaTime * 10f);
        }
    }
}
