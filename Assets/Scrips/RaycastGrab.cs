using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastGrab : MonoBehaviour
{
    [Header("Raycast Settings")]
    public float rayDistance = 5f;
    public LayerMask interactableLayer;

    [Header("Grab Settings")]
    public Transform hand; // tu mano o el punto al que se acercará el objeto
    public float pullSpeed = 20f;
    public KeyCode grabKey = KeyCode.E; // tecla o botón para atraer

    private Rigidbody grabbedObject;

    void Update()
    {
        // Lanzar el raycast
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, rayDistance, interactableLayer))
        {
            // Si presionas la tecla y el objeto tiene Rigidbody
            if (Input.GetKeyDown(grabKey) && hit.rigidbody != null)
            {
                grabbedObject = hit.rigidbody;
            }
        }

        // Si estás agarrando un objeto
        if (grabbedObject != null)
        {
            // Mientras mantienes la tecla, atraer hacia la mano
            if (Input.GetKey(grabKey))
            {
                Vector3 direction = (hand.position - grabbedObject.position);
                grabbedObject.velocity = direction * pullSpeed;
            }

            // Soltar el objeto al soltar la tecla
            if (Input.GetKeyUp(grabKey))
            {
                grabbedObject.velocity = Vector3.zero;
                grabbedObject = null;
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, transform.forward * rayDistance);
    }
}
