using UnityEngine;
using UnityEngine.InputSystem;

public class GrabAndThrowScript : MonoBehaviour
{
    [SerializeField] private Transform holdPoint;
    [SerializeField] private float throwForce = 8f;
    [SerializeField] private float throwUp = 0.3f;
    [SerializeField] private float grabRange = 1.5f;

    private GameObject nearbyObject;
    private GameObject heldObject;

    public void Interact(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (heldObject == null)
        {
            PickUp();
        }
        else
        {
            Throw();
        }
    }

    void PickUp()
    {
        if (nearbyObject == null)
            nearbyObject = FindNearestBall();

        if (nearbyObject == null)
            return;

        heldObject = nearbyObject;
        nearbyObject = null;

        Rigidbody rb = heldObject.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        Collider col = heldObject.GetComponent<Collider>();

        if (col != null)
            col.enabled = false;

        heldObject.transform.SetParent(holdPoint);
        heldObject.transform.localPosition = Vector3.zero;
        heldObject.transform.localRotation = Quaternion.identity;
    }

    void Throw()
    {
        heldObject.transform.SetParent(null);

        Rigidbody rb = heldObject.GetComponent<Rigidbody>();

        Collider col = heldObject.GetComponent<Collider>();

        if (col != null)
            col.enabled = true;

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.AddForce(
                (transform.forward + Vector3.up * throwUp).normalized * throwForce,
                ForceMode.Impulse
            );
        }

        heldObject = null;
    }

    GameObject FindNearestBall()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position + Vector3.up, grabRange);
        GameObject nearest = null;
        float best = float.MaxValue;

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Ball"))
                continue;

            float distance = Vector3.Distance(transform.position, hit.transform.position);
            if (distance < best)
            {
                best = distance;
                nearest = hit.gameObject;
            }
        }

        return nearest;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
            nearbyObject = other.gameObject;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == nearbyObject)
            nearbyObject = null;
    }
}

