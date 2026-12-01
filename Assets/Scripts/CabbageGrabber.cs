using System.Collections;
using UnityEngine;

public class CabbageGrabber : MonoBehaviour
{
    public Transform holdPoint;
    public Transform aimDirection;   // optional: drag your camera here
    public Animator animator;        // optional: leave empty if you have no animations
    public string cabbageTag = "Cabbage";
    public float grabRange = 2.5f;

    [Header("Throw")]
    public float throwForce = 10f;
    public float upwardAmount = 0.3f;   // 0 = flat, 1 = steep arc
    public Vector3 directionOffset;     // fine-tune the aim, in degrees
    public float ignorePlayerTime = 0.5f; // seconds the cabbage ignores the player after a throw

    private Rigidbody held;
    private Collider heldCollider;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G) && held == null)
            TryGrab();
        else if (Input.GetKeyDown(KeyCode.T) && held != null)
            Throw();
    }

    void TryGrab()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, grabRange);
        Collider closest = null;
        float best = float.MaxValue;

        foreach (Collider c in hits)
        {
            if (!c.CompareTag(cabbageTag)) continue;
            float d = Vector3.Distance(transform.position, c.transform.position);
            if (d < best) { best = d; closest = c; }
        }

        if (closest == null) return;

        Rigidbody rb = closest.attachedRigidbody;
        if (rb == null) return;

        held = rb;
        heldCollider = closest;

        held.isKinematic = true;
        heldCollider.enabled = false;
        held.transform.SetParent(holdPoint);
        held.transform.localPosition = Vector3.zero;
        held.transform.localRotation = Quaternion.identity;

        if (animator != null) animator.SetTrigger("Grab");
    }

    void Throw()
    {
        Rigidbody thrown = held;
        Collider thrownCollider = heldCollider;

        thrown.transform.SetParent(null);
        thrownCollider.enabled = true;
        thrown.isKinematic = false;

        // Ignore every collider on the player so the cabbage doesn't hit it
        Collider[] playerColliders = GetComponentsInChildren<Collider>();
        SetIgnore(thrownCollider, playerColliders, true);
        StartCoroutine(RestoreCollision(thrownCollider, playerColliders));

        Transform aim = aimDirection != null ? aimDirection : transform;
        Vector3 dir = Quaternion.Euler(directionOffset) * aim.forward;
        dir = (dir + Vector3.up * upwardAmount).normalized;

        thrown.AddForce(dir * throwForce, ForceMode.Impulse);

        if (animator != null) animator.SetTrigger("Throw");

        held = null;
        heldCollider = null;
    }

    IEnumerator RestoreCollision(Collider cabbage, Collider[] playerColliders)
    {
        yield return new WaitForSeconds(ignorePlayerTime);
        if (cabbage != null)
            SetIgnore(cabbage, playerColliders, false);
    }

    void SetIgnore(Collider cabbage, Collider[] others, bool ignore)
    {
        foreach (Collider c in others)
        {
            if (c != null && c != cabbage)
                Physics.IgnoreCollision(cabbage, c, ignore);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, grabRange);
    }
}