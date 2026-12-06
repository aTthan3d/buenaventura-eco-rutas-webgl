#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class LiftMarimba : MonoBehaviour
{
    [MenuItem("Herramientas/13. Desenterrar Marimba")]
    public static void Lift()
    {
        GameObject marimba = GameObject.Find("Marimba de Chonta");
        if (marimba != null) {
            // El punto de origen de la marimba debe estar en el centro, por eso en Y=0 se hunde la mitad.
            // La subimos 1 metro hacia arriba.
            marimba.transform.position = new Vector3(marimba.transform.position.x, 1.2f, marimba.transform.position.z);
            Debug.Log("¡Marimba desenterrada!");
        }
    }
}
#endif
