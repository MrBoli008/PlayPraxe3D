using System.Collections;
using UnityEngine;

public class CabbageGrabber : MonoBehaviour
{
    public Transform holdPoint;
    public Transform aimDirection;
    public Animator animator;
    public string cabbageTag = "Cabbage";
    public float grabRange = 2.5f;

    [Header("Throw")]
    public float throwForce = 10f;
    public float upwardAmount = 0.3f;
    public Vector3 directionOffset;
    public float ignorePlayerTime = 0.5f;

    [Header("Keys")]
    public KeyCode grabKey = KeyCode.G;
    public KeyCode throwKey = KeyCode.T;

    public bool IsHolding => held != null;

    private Rigidbody held;
    private Collider[] heldColliders;
    private PlayerHealth health;
    private PlayerController controller;

    void Start()
    {
        health = GetComponent<PlayerHealth>();
        controller = GetComponent<PlayerController>();
        if (holdPoint == null) holdPoint = transform;
    }

    void Update()
    {
        if (held == null) heldColliders = null;

        if (health != null && health.IsDead) return;
        if (controller != null && !controller.ControlEnabled) return;

        if (Input.GetKeyDown(grabKey) && held == null)
            TryGrab();
        else if (Input.GetKeyDown(throwKey) && held != null)
            Throw();
    }

    bool IsGrabbable(Collider c)
    {
        if (c.attachedRigidbody == null) return false;
        if (c.transform.IsChildOf(transform)) return false;
        return c.CompareTag(cabbageTag)
            || c.attachedRigidbody.CompareTag(cabbageTag)
            || c.attachedRigidbody.GetComponent<Throwable>() != null;
    }

    void TryGrab()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, grabRange);
        Collider closest = null;
        float best = float.MaxValue;

        foreach (Collider c in hits)
        {
            if (!IsGrabbable(c)) continue;
            float d = Vector3.Distance(transform.position, c.transform.position);
            if (d < best) { best = d; closest = c; }
        }

        if (closest == null) return;

        held = closest.attachedRigidbody;
        heldColliders = held.GetComponentsInChildren<Collider>();

        Throwable throwable = held.GetComponent<Throwable>();
        if (throwable != null) throwable.Disarm();

        held.isKinematic = true;
        foreach (Collider c in heldColliders) c.enabled = false;
        held.transform.SetParent(holdPoint);
        held.transform.localPosition = Vector3.zero;
        held.transform.localRotation = Quaternion.identity;

        AnimatorSafe.Trigger(animator, "Grab");
    }

    Rigidbody Release()
    {
        Rigidbody released = held;
        Collider[] releasedColliders = heldColliders;
        held = null;
        heldColliders = null;

        if (released == null) return null;

        released.transform.SetParent(null);
        released.isKinematic = false;

        if (releasedColliders != null)
        {
            Collider[] playerColliders = GetComponentsInChildren<Collider>();
            foreach (Collider c in releasedColliders)
            {
                if (c == null) continue;
                c.enabled = true;
                SetIgnore(c, playerColliders, true);
            }
            StartCoroutine(RestoreCollision(releasedColliders, playerColliders));
        }

        return released;
    }

    void Throw()
    {
        Rigidbody thrown = Release();
        if (thrown == null) return;

        Transform aim = aimDirection != null ? aimDirection : transform;
        Vector3 dir = Quaternion.Euler(directionOffset) * aim.forward;
        dir = (dir + Vector3.up * upwardAmount).normalized;

        thrown.AddForce(dir * throwForce, ForceMode.Impulse);

        Throwable throwable = thrown.GetComponent<Throwable>();
        if (throwable == null) throwable = thrown.gameObject.AddComponent<Throwable>();
        throwable.Launch(gameObject);

        AnimatorSafe.Trigger(animator, "Throw");
    }

    public void Drop()
    {
        Release();
    }

    IEnumerator RestoreCollision(Collider[] itemColliders, Collider[] playerColliders)
    {
        yield return new WaitForSeconds(ignorePlayerTime);

        while (Overlaps(itemColliders, playerColliders))
            yield return null;

        foreach (Collider c in itemColliders)
        {
            if (c != null && c.enabled && c.gameObject.activeInHierarchy)
                SetIgnore(c, playerColliders, false);
        }
    }

    static bool Overlaps(Collider[] itemColliders, Collider[] playerColliders)
    {
        foreach (Collider a in itemColliders)
        {
            if (a == null || !a.enabled || !a.gameObject.activeInHierarchy) continue;

            foreach (Collider b in playerColliders)
            {
                if (b == null || b == a || !b.enabled || !b.gameObject.activeInHierarchy) continue;
                if (a.bounds.Intersects(b.bounds)) return true;
            }
        }
        return false;
    }

    void SetIgnore(Collider item, Collider[] others, bool ignore)
    {
        foreach (Collider c in others)
        {
            if (c != null && c != item && c.enabled && c.gameObject.activeInHierarchy)
                Physics.IgnoreCollision(item, c, ignore);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, grabRange);
    }
}
