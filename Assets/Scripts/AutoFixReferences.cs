using UnityEngine;

[ExecuteAlways]
public class AutoFixReferences : MonoBehaviour
{
    void OnValidate()
    {
        Fix();
    }

    void Reset()
    {
        Fix();
    }

    [ContextMenu("Reparar Referencias Ahora")]
    public void Fix()
    {
        ThirdPersonMovement mov = GetComponent<ThirdPersonMovement>();
        if (mov != null)
        {
            if (mov.controller == null) mov.controller = GetComponent<CharacterController>();
            if (mov.animator == null) mov.animator = GetComponent<Animator>();
            if (mov.cameraTransform == null && Camera.main != null) mov.cameraTransform = Camera.main.transform;
        }

        // Apagar el cubo blanco
        Transform c = transform.Find("Cube");
        if (c != null) c.gameObject.SetActive(false);
        Transform camIn = transform.Find("Camera");
        if (camIn != null) camIn.gameObject.SetActive(false);
        Transform luzIn = transform.Find("Light");
        if (luzIn != null) luzIn.gameObject.SetActive(false);
    }
}
