using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public Animator animator;
    public KeyCode attackKey = KeyCode.K;
    public float cooldown = 0.6f;

    [Header("Hit")]
    public float damage = 10f;
    public float reach = 1.2f;
    public float hitRadius = 0.9f;
    public float hitDelay = 0.25f;

    private PlayerHealth health;
    private PlayerController controller;
    private float nextAttackTime;

    void Start()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        health = GetComponent<PlayerHealth>();
        controller = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (!Input.GetKeyDown(attackKey) || Time.time < nextAttackTime) return;
        if (health != null && health.IsDead) return;
        if (controller != null && !controller.ControlEnabled) return;

        nextAttackTime = Time.time + cooldown;
        AnimatorSafe.Trigger(animator, "Attack");
        StartCoroutine(HitAfterDelay());
    }

    IEnumerator HitAfterDelay()
    {
        yield return new WaitForSeconds(hitDelay);

        if (health != null && health.IsDead) yield break;
        if (controller != null && !controller.ControlEnabled) yield break;

        Vector3 center = transform.position + transform.forward * reach;
        Collider[] hits = Physics.OverlapSphere(center, hitRadius, ~0, QueryTriggerInteraction.Ignore);
        HashSet<IDamageable> alreadyHit = new HashSet<IDamageable>();

        foreach (Collider c in hits)
        {
            if (c.transform.IsChildOf(transform)) continue;

            IDamageable target = c.GetComponentInParent<IDamageable>();
            if (target != null && alreadyHit.Add(target))
                target.TakeDamage(damage, transform.position, gameObject);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + transform.forward * reach, hitRadius);
    }
}
