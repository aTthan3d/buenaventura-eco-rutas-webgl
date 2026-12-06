using UnityEngine;
using UnityEditor;

public class DiagnosticarJugadorConexion : Editor
{
    [MenuItem("Buenaventura/Diagnosticar Jugador Conexion")]
    public static void Diagnosticar()
    {
        GameObject jugador = GameObject.Find("aTthan_Principal");
        if (jugador == null)
        {
            Debug.LogError("No se encontro aTthan_Principal en la escena!");
            return;
        }

        Debug.Log("=== DIAGNOSTICO DE CONEXION JUGADOR ===");
        Debug.Log("Posicion: " + jugador.transform.position);
        Debug.Log("Activo en jerarquia: " + jugador.activeInHierarchy);

        CharacterController cc = jugador.GetComponent<CharacterController>();
        if (cc != null)
        {
            Debug.Log($"CharacterController: enabled={cc.enabled}, isGrounded={cc.isGrounded}, radius={cc.radius}, height={cc.height}, center={cc.center}, stepOffset={cc.stepOffset}");
        }
        else
        {
            Debug.LogError("NO TIENE CharacterController!");
        }

        ThirdPersonMovement mov = jugador.GetComponent<ThirdPersonMovement>();
        if (mov != null)
        {
            Debug.Log($"ThirdPersonMovement: enabled={mov.enabled}, controller={(mov.controller != null ? mov.controller.name : "NULL")}, cameraTransform={(mov.cameraTransform != null ? mov.cameraTransform.name : "NULL")}, animator={(mov.animator != null ? mov.animator.name : "NULL")}");
        }
        else
        {
            Debug.LogError("NO TIENE ThirdPersonMovement!");
        }

        // Chequear MenuSeleccionPersonaje
        GameObject menuObj = GameObject.Find("Menu_Seleccion_Personaje");
        if (menuObj != null)
        {
            Debug.Log($"MenuSeleccionPersonaje: menuActivo={MenuSeleccionPersonaje.menuActivo}");
        }

        // Chequear Camara
        Camera cam = Camera.main;
        if (cam != null)
        {
            ThirdPersonCamera tpc = cam.GetComponent<ThirdPersonCamera>();
            Debug.Log($"Camera.main: enabled={cam.enabled}, ThirdPersonCamera: enabled={tpc?.enabled}, target={(tpc?.target != null ? tpc.target.name : "NULL")}");
        }
    }
}
