using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

public class RemoteGrab : MonoBehaviour
{
    private XRRayInteractor rayInteractor;
    private XRGrabInteractable grabbedObject;

    [Header("Input Action")]
    public InputActionProperty grabAction; // Asignar el botón del gatillo en el inspector

    void Start()
    {
        rayInteractor = GetComponent<XRRayInteractor>();
    }

    void Update()
    {
        if (rayInteractor == null || grabAction.action == null)
            return;

        bool isPressed = grabAction.action.ReadValue<float>() > 0.1f;

        if (isPressed && grabbedObject == null)
            TryGrab();
        else if (!isPressed && grabbedObject != null)
            Release();
    }

    void TryGrab()
    {
        if (rayInteractor.TryGetCurrent3DRaycastHit(out RaycastHit hit))
        {
            var interactable = hit.collider.GetComponent<XRGrabInteractable>();
            if (interactable != null)
            {
                grabbedObject = interactable;
                grabbedObject.transform.SetParent(transform);
                var rb = grabbedObject.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true;
            }
        }
    }

    void Release()
    {
        if (grabbedObject != null)
        {
            var rb = grabbedObject.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = false;
            grabbedObject.transform.SetParent(null);
            grabbedObject = null;
        }
    }
}
