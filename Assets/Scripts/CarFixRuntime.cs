// =========================================================================================
// PROYECTO: Plazoleta CAN Buenaventura - Experiencia Cultural 3D
// SCRIPT: CarFixRuntime.cs
// PROPOSITO: Solucion automatica al desensamble fisico de modelos 3D complejos en Play mode.
//            Elimina colisionadores y cuerpos rigidos duplicados de las piezas hijas
//            (puertas, ruedas, ventanas) y unifica la colision en la raiz en modo cinematico.
// =========================================================================================

using UnityEngine;

public class CarFixRuntime : MonoBehaviour
{
    // Se ejecuta al nacer la instancia si el script esta directamente sobre el vehiculo
    void Awake()
    {
        FixCar(gameObject);                   // Ejecutar la limpieza y proteccion fisica
    }

    // Gancho de inicializacion automatica de Unity que se ejecuta inmediatamente despues de cargar cualquier escena
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void OnAfterSceneLoad()
    {
        // Obtener todos los objetos principales ubicados en la raiz de la escena activa
        GameObject[] roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (var r in roots)
        {
            if (r == null) continue;           // Saltar objetos nulos
            string lower = r.name.ToLower();   // Convertir el nombre a minusculas para comparacion segura
            
            // Si el nombre del objeto corresponde a un automovil o mototaxi
            if (lower.StartsWith("sedan") || lower.StartsWith("hatchback") || lower.Contains("rickshaw"))
            {
                FixCar(r);                     // Blindar el vehiculo contra desensamble
            }
        }
    }

    // Metodo estatico que aplica el blindaje fisico integral sobre un vehiculo
    public static void FixCar(GameObject car)
    {
        if (car == null) return;

        // 1. ELIMINAR colisionadores de TODOS los objetos hijos
        // Esto evita que PhysX intente separar partes encimadas forzando la expulsion de piezas
        foreach (var childCol in car.GetComponentsInChildren<Collider>(true))
        {
            if (childCol.gameObject != car)    // Solo destruir si pertenece a una pieza hija
            {
                if (Application.isPlaying) Destroy(childCol);
                else DestroyImmediate(childCol);
            }
        }

        // 2. ELIMINAR Rigidbodies secundarios de los hijos
        foreach (var childRb in car.GetComponentsInChildren<Rigidbody>(true))
        {
            if (childRb.gameObject != car)
            {
                if (Application.isPlaying) Destroy(childRb);
                else DestroyImmediate(childRb);
            }
        }

        // 3. ELIMINAR scripts repetidos de contacto en los hijos
        foreach (var childContact in car.GetComponentsInChildren<CarContact>(true))
        {
            if (childContact.gameObject != car)
            {
                if (Application.isPlaying) Destroy(childContact);
                else DestroyImmediate(childContact);
            }
        }

        // 4. ELIMINAR componentes Animator y Animation del modelo para evitar animaciones no deseadas
        foreach (var childAnim in car.GetComponentsInChildren<Animator>(true))
        {
            if (Application.isPlaying) Destroy(childAnim);
            else DestroyImmediate(childAnim);
        }
        foreach (var childLegacy in car.GetComponentsInChildren<Animation>(true))
        {
            if (Application.isPlaying) Destroy(childLegacy);
            else DestroyImmediate(childLegacy);
        }

        // 5. PRESERVAR la posicion y escala local original de las piezas
        // No forzar localPosition a zero para no aplastar ni enterrar la carroceria o chasis en el suelo
        // (especialmente en mototaxis/rickshaws donde las partes tienen offsets reales respecto a la raiz)

        // 6. CONFIGURAR un unico BoxCollider solido en el objeto raiz del vehiculo
        BoxCollider box = car.GetComponent<BoxCollider>();
        if (box == null) box = car.AddComponent<BoxCollider>(); // Agregar si no existia
        box.isTrigger = false;                 // Colision solida fisica (bloquea el paso)
        box.enabled = true;                    // Asegurar que este habilitado

        // Calibrar dimensiones universales del vehiculo si la caja esta vacia
        if (box.size.magnitude < 0.1f)
        {
            box.center = new Vector3(0f, 0.75f, 0f);
            box.size = new Vector3(1.8f, 1.5f, 4.2f);
        }

        // 7. CONFIGURAR el Rigidbody de la raiz como CINEMATICO
        // isKinematic = true garantiza que nunca se caiga por gravedad ni salga volando
        Rigidbody rb = car.GetComponent<Rigidbody>();
        if (rb == null) rb = car.AddComponent<Rigidbody>();
        rb.isKinematic = true;                 // Bloqueo de simulacion fisica incontrolada
        rb.useGravity = false;                 // No aplicar gravedad
        rb.interpolation = RigidbodyInterpolation.None;

        // 8. ASIGNAR el componente CarContact para reaccionar a impactos con el personaje
        CarContact contact = car.GetComponent<CarContact>();
        if (contact == null) car.AddComponent<CarContact>();

        Debug.Log(">> [CarFixRuntime] Vehiculo blindado y unificado con exito: " + car.name);
    }
}
