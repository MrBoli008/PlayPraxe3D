using UnityEngine;

public class Throwable : MonoBehaviour
{
    public float damage = 15f;
    public float minImpactSpeed = 3f;
    public float armedTime = 3f;

    private GameObject thrower;
    private float armedUntil;

    public void Launch(GameObject thrownBy)
    {
        thrower = thrownBy;
        armedUntil = Time.time + armedTime;
    }

    public void Disarm()
    {
        armedUntil = 0f;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (Time.time > armedUntil) return;
        if (collision.relativeVelocity.magnitude < minImpactSpeed) return;
        if (thrower != null && collision.transform.IsChildOf(thrower.transform)) return;

        IDamageable target = collision.collider.GetComponentInParent<IDamageable>();
        if (target == null) return;

        target.TakeDamage(damage, transform.position, thrower);
        armedUntil = 0f;
    }
}
