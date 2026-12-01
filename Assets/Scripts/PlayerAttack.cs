using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public Animator animator;
    public KeyCode attackKey = KeyCode.K;
    public float cooldown = 0.6f;   // stops the animation being spammed

    private float nextAttackTime;

    void Start()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(attackKey) && Time.time >= nextAttackTime)
        {
            animator.SetTrigger("Attack");
            nextAttackTime = Time.time + cooldown;
        }
    }
}