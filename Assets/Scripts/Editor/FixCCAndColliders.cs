#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class FixCCAndColliders : MonoBehaviour
{
    [MenuItem("Herramientas/7. Forzar Caída Extrema (Borrar Colisionadores Extra)")]
    public static void ForceFall()
    {
        GameObject player = GameObject.Find("aTthan_Principal");
        if (player != null)
        {
            // Borrar cualquier colisionador extra que pueda estar engañando al CharacterController
            Collider[] colliders = player.GetComponentsInChildren<Collider>();
            foreach (Collider c in colliders)
            {
                if (!(c is CharacterController))
                {
                    Debug.Log("Destruyendo colisionador extra que causaba flotación: " + c.name);
                    DestroyImmediate(c);
                }
            }

            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null) {
                // Hacer la cápsula pequeñita y delgada para asegurar que no toque nada a los lados
                cc.radius = 0.1f;
                cc.height = 1.0f; // Altura estándar
                cc.center = new Vector3(0, 0.5f, 0); // Centro estándar
                cc.skinWidth = 0.001f;
            }

            // Mover al jugador alto para verlo caer claramente
            player.transform.position = new Vector3(0, 5f, 25f);
            
            Debug.Log("¡Cápsula minimizada y colisionadores extra purgados! El jugador está a 5m de altura.");
        }
    }
}
#endif
