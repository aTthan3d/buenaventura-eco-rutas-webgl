using UnityEngine;
using UnityEditor;

public class EncontrarMatrizLancha : Editor
{
    [MenuItem("Buenaventura/Encontrar Rotacion Exacta")]
    public static void Encontrar()
    {
        float[] angs = new float[] { 0, 90, 180, 270, -90, -180, -270 };
        foreach (float rx in angs)
        {
            foreach (float ry in angs)
            {
                foreach (float rz in angs)
                {
                    Quaternion q = Quaternion.Euler(rx, ry, rz);
                    Vector3 upMapeado = q * Vector3.forward; // raw Z es UP
                    Vector3 fwdMapeado = q * Vector3.right;  // raw X es PROA

                    if (Vector3.Distance(upMapeado, Vector3.up) < 0.05f &&
                        Vector3.Distance(fwdMapeado, Vector3.forward) < 0.05f)
                    {
                        Debug.Log($">> ROTACION PERFECTA ENCONTRADA: Euler({rx}, {ry}, {rz}) !!");
                    }
                }
            }
        }
    }
}
