using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public static PlayerHealth Instance { get; private set; }

    public float maxHealth = 100f;
    public float invulnerableTime = 0.8f;
    public float knockbackForce = 6f;
    public float knockbackUp = 2.5f;
    public float knockbackLock = 0.4f;

    public float Health { get; private set; }
    public bool IsDead { get; private set; }
    public bool IsStunned => Time.time < stunnedUntil;

    public event Action<float, float> HealthChanged;
    public event Action Died;

    private PlayerController controller;
    private CabbageGrabber grabber;
    private Animator animator;
    private float invulnerableUntil;
    private float stunnedUntil;

    void Awake()
    {
        Instance = this;
        Health = maxHealth;
        controller = GetComponent<PlayerController>();
        animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        if (controller == null) controller = GetComponent<PlayerController>();
        grabber = GetComponent<CabbageGrabber>();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void TakeDamage(float amount, Vector3 hitOrigin, GameObject source)
    {
        TakeDamage(amount, hitOrigin, source, true);
    }

    public void TakeDamage(float amount, Vector3 hitOrigin, GameObject source, bool knockback)
    {
        if (IsDead || amount <= 0f || Time.time < invulnerableUntil) return;

        Health = Mathf.Max(0f, Health - amount);
        invulnerableUntil = Time.time + invulnerableTime;
        HealthChanged?.Invoke(Health, maxHealth);

        if (knockback && controller != null)
        {
            Vector3 away = transform.position - hitOrigin;
            away.y = 0f;
            away = away.sqrMagnitude > 0.001f ? away.normalized : -transform.forward;
            controller.ApplyKnockback(away * knockbackForce + Vector3.up * knockbackUp, knockbackLock);
        }

        if (Health <= 0f) Die();
        else AnimatorSafe.Trigger(animator, "Hurt");
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;
        Health = Mathf.Min(maxHealth, Health + amount);
        HealthChanged?.Invoke(Health, maxHealth);
    }

    public void Stun(float seconds)
    {
        if (IsDead || seconds <= 0f) return;

        stunnedUntil = Mathf.Max(stunnedUntil, Time.time + seconds);
        if (controller != null) controller.ApplyKnockback(Vector3.zero, seconds);
        if (grabber != null) grabber.Drop();
        AnimatorSafe.Trigger(animator, "Burpee");
    }

    void Die()
    {
        IsDead = true;
        if (controller != null) controller.SetControlEnabled(false);
        if (grabber != null) grabber.Drop();
        AnimatorSafe.Trigger(animator, "Die");
        Died?.Invoke();
    }
}
