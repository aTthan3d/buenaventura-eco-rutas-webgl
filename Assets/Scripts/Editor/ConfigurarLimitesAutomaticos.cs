using UnityEngine;
using UnityEditor;

public class ConfigurarLimitesAutomaticos
{
    [MenuItem("Buenaventura/3. Activar Limites de Escenario y Anti-Caidas")]
    public static void AplicarLimites()
    {
        // 1. Buscar al jugador
        GameObject player = GameObject.Find("aTthanMaximo T");
        if (player == null) player = GameObject.Find("Player");
        if (player == null)
        {
            CharacterController cc = Object.FindFirstObjectByType<CharacterController>();
            if (cc != null) player = cc.gameObject;
        }

        if (player == null)
        {
            Debug.LogError("No se encontro al jugador en la escena.");
            return;
        }

        // 2. Agregar componente LimitesEscenario
        LimitesEscenario limites = player.GetComponent<LimitesEscenario>();
        if (limites == null)
        {
            limites = player.AddComponent<LimitesEscenario>();
        }

        limites.centroLimites = new Vector3(0f, 5f, -14f);
        limites.tamanoLimites = new Vector3(44f, 30f, 34f);
        limites.puntoRespawn = player.transform.position; // Donde este parado actualmente
        limites.alturaMinimaMuerte = -3.5f;

        // 3. Crear Paredes Invisibles perimetrales (Muros de colision) en la escena
        GameObject contenedorLimites = GameObject.Find("Limites_Invisibles_Plazoleta");
        if (contenedorLimites != null)
        {
            GameObject.DestroyImmediate(contenedorLimites);
        }

        contenedorLimites = new GameObject("Limites_Invisibles_Plazoleta");

        // 4 Muros invisibles alrededor de la plazoleta
        CrearMuroInvisible(contenedorLimites.transform, "Muro_Oeste", new Vector3(-21f, 5f, -14f), new Vector3(1f, 20f, 34f));
        CrearMuroInvisible(contenedorLimites.transform, "Muro_Este", new Vector3(21f, 5f, -14f), new Vector3(1f, 20f, 34f));
        CrearMuroInvisible(contenedorLimites.transform, "Muro_Sur", new Vector3(0f, 5f, -30f), new Vector3(44f, 20f, 1f));
        CrearMuroInvisible(contenedorLimites.transform, "Muro_Norte_Fondo", new Vector3(0f, 5f, 2f), new Vector3(44f, 20f, 1f));

        EditorUtility.SetDirty(player);
        Debug.Log(">> ¡Limites invisibles y sistema anti-caidas activados con exito!");
    }

    private static void CrearMuroInvisible(Transform parent, string nombre, Vector3 posicion, Vector3 escala)
    {
        GameObject muro = new GameObject(nombre);
        muro.transform.SetParent(parent);
        muro.transform.position = posicion;
        BoxCollider box = muro.AddComponent<BoxCollider>();
        box.size = escala;
    }
}
