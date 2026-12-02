using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class VeteranAI : MonoBehaviour, IDamageable
{
    public enum VeteranKind { Abusive, Screaming }

    public VeteranKind kind = VeteranKind.Abusive;

    [Header("Senses")]
    public float detectionRadius = 12f;
    public float loseRadius = 18f;

    [Header("Movement")]
    public float walkSpeed = 1.5f;
    public float chaseSpeed = 4.5f;
    public float wanderRadius = 10f;
    public float minWait = 1f;
    public float maxWait = 4f;

    [Header("Abusive: hit")]
    public float attackRange = 1.6f;
    public float attackDamage = 20f;
    public float attackWindup = 0.35f;
    public float attackCooldown = 1.5f;

    [Header("Screaming: scream")]
    public float screamRange = 5f;
    public float screamDamage = 5f;
    public float screamStun = 2.5f;
    public float screamWindup = 0.4f;
    public float screamCooldown = 6f;

    [Header("Getting hit")]
    public float stunOnHit = 2.5f;

    public bool IsStunned => Time.time < stunnedUntil;

    private NavMeshAgent agent;
    private Animator animator;
    private bool chasing;
    private bool acting;
    private bool celebrating;
    private float stunnedUntil;
    private float nextActionTime;
    private float waitTimer;
    private Vector3 wanderTarget;
    private bool hasWanderTarget;
    private Vector3 lastPosition;
    private float wanderDeadline;

    float ActionRange => kind == VeteranKind.Abusive ? attackRange : screamRange;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();

        if (GetComponentInChildren<Collider>() == null)
        {
            CapsuleCollider capsule = gameObject.AddComponent<CapsuleCollider>();
            capsule.height = 1.8f;
            capsule.radius = 0.35f;
            capsule.center = new Vector3(0f, 0.9f, 0f);
        }

        agent = GetComponent<NavMeshAgent>();
        if (agent == null) agent = gameObject.AddComponent<NavMeshAgent>();
        agent.stoppingDistance = 0.2f;
        lastPosition = transform.position;
    }

    void OnDisable()
    {
        acting = false;
    }

    static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }

    void Update()
    {
        PlayerHealth player = PlayerHealth.Instance;

        if (player == null || player.IsDead || GameManager.IsOver)
        {
            Stop();
            if (player != null && player.IsDead && !celebrating)
            {
                celebrating = true;
                AnimatorSafe.Bool(animator, "Twerk", true);
            }
            UpdateAnimatorSpeed();
            return;
        }

        if (IsStunned || acting)
        {
            Stop();
            if (acting) Face(player.transform.position);
            UpdateAnimatorSpeed();
            return;
        }

        float distance = FlatDistance(transform.position, player.transform.position);
        if (!chasing && distance <= detectionRadius) chasing = true;
        else if (chasing && distance > loseRadius) chasing = false;

        if (chasing) Chase(player, distance);
        else Wander();

        UpdateAnimatorSpeed();
    }

    void Chase(PlayerHealth player, float distance)
    {
        hasWanderTarget = false;

        if (distance <= ActionRange)
        {
            Stop();
            Face(player.transform.position);
            if (Time.time >= nextActionTime)
                StartCoroutine(kind == VeteranKind.Abusive ? Attack(player) : Scream(player));
        }
        else
        {
            MoveTo(player.transform.position, chaseSpeed);
        }
    }

    IEnumerator Attack(PlayerHealth player)
    {
        acting = true;
        nextActionTime = Time.time + attackCooldown;
        AnimatorSafe.Trigger(animator, "Hit");

        yield return new WaitForSeconds(attackWindup);

        if (player != null && FlatDistance(transform.position, player.transform.position) <= attackRange * 1.3f)
            player.TakeDamage(attackDamage, transform.position, gameObject);

        yield return new WaitForSeconds(0.3f);
        acting = false;
    }

    IEnumerator Scream(PlayerHealth player)
    {
        acting = true;
        nextActionTime = Time.time + screamCooldown;
        AnimatorSafe.Trigger(animator, "Scream");

        yield return new WaitForSeconds(screamWindup);

        if (player != null && FlatDistance(transform.position, player.transform.position) <= screamRange * 1.2f)
        {
            player.TakeDamage(screamDamage, transform.position, gameObject, false);
            player.Stun(screamStun);
        }

        yield return new WaitForSeconds(1f);
        acting = false;
    }

    public void TakeDamage(float amount, Vector3 hitOrigin, GameObject source)
    {
        StopAllCoroutines();
        acting = false;
        chasing = true;
        stunnedUntil = Time.time + stunOnHit;
        nextActionTime = Mathf.Max(nextActionTime, stunnedUntil + 0.5f);
        AnimatorSafe.Trigger(animator, "Stunned");
    }

    void Wander()
    {
        if (hasWanderTarget)
        {
            Vector3 toTarget = wanderTarget - transform.position;
            toTarget.y = 0f;
            if (toTarget.magnitude > 0.6f && Time.time < wanderDeadline)
            {
                MoveTo(wanderTarget, walkSpeed);
                return;
            }
            hasWanderTarget = false;
            waitTimer = Random.Range(minWait, maxWait);
        }

        Stop();
        waitTimer -= Time.deltaTime;
        if (waitTimer > 0f) return;

        Vector3 randomPoint = transform.position + Random.insideUnitSphere * wanderRadius;
        randomPoint.y = transform.position.y;
        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
            randomPoint = hit.position;
        else if (agent.isOnNavMesh)
        {
            waitTimer = minWait;
            return;
        }

        wanderTarget = randomPoint;
        hasWanderTarget = true;
        wanderDeadline = Time.time + 2f + wanderRadius / Mathf.Max(0.1f, walkSpeed);
    }

    void MoveTo(Vector3 target, float speed)
    {
        if (agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.speed = speed;
            agent.SetDestination(target);
            return;
        }

        Vector3 direction = target - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;

        Vector3 next = transform.position + direction.normalized * speed * Time.deltaTime;
        Terrain terrain = Terrain.activeTerrain;
        if (terrain != null) next.y = terrain.SampleHeight(next) + terrain.transform.position.y;

        transform.position = next;
        Face(target);
    }

    void Stop()
    {
        if (agent.isOnNavMesh && !agent.isStopped)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    void Face(Vector3 target)
    {
        Vector3 direction = target - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;

        Quaternion look = Quaternion.LookRotation(direction, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, 10f * Time.deltaTime);
    }

    void UpdateAnimatorSpeed()
    {
        float moved = (transform.position - lastPosition).magnitude;
        lastPosition = transform.position;
        float speed = Time.deltaTime > 0f ? moved / Time.deltaTime : 0f;
        AnimatorSafe.Float(animator, "Speed", chaseSpeed > 0f ? speed / chaseSpeed : 0f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, ActionRange);
    }
}
