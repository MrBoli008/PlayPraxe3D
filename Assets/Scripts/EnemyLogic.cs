using UnityEngine;

public class EnemyLogic : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float speed = 3f;
    [SerializeField] private Transform[] patrolPoints;
    private int currentPoint = 0;
    [SerializeField] private float sightRange = 10f;
    [SerializeField] private float sightAngle = 60f;
    [SerializeField] private float forgetTime = 2f;
    private bool isFollowing = false;
    private float lastSeenTime = 0f;
    private Vector3 lastKnownPosition;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float hitCooldown = 1f;
    private float lastHitTime = 0f;
    private int direction = 1;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (CanSeePlayer())
        {
            isFollowing = true;
            lastSeenTime = Time.time;
            lastKnownPosition = target.position;
        }
        else
        {
            if (Time.time - lastSeenTime > forgetTime && isFollowing)
            {
                isFollowing = false;
                ReturnToPatrol();
            }
        }

        if (isFollowing)
        {
            MoveTo(lastKnownPosition);
            TryAttack();
        }
        else
            Patrol();
    }

    bool CanSeePlayer()
    {
        if (target == null) return false;

        Vector3 origin = transform.position + Vector3.up;
        Vector3 dirToPlayer = (target.position + Vector3.up) - origin;

        if (dirToPlayer.magnitude > sightRange) return false;

        Vector3 flatDir = new Vector3(dirToPlayer.x, 0, dirToPlayer.z);
        float angle = Vector3.Angle(transform.forward, flatDir);
        if (angle > sightAngle / 2f) return false;

        if (Physics.Raycast(origin, dirToPlayer.normalized, out RaycastHit hit,
            sightRange, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.transform == target || hit.transform.IsChildOf(target);
        }
        return false;
    }

    void TryAttack()
    {
        if (Time.time - lastHitTime < hitCooldown) return;

        Vector3 diff = target.position - transform.position;
        diff.y = 0;

        if (diff.magnitude <= attackRange)
        {
            HealthSystem health = target.GetComponent<HealthSystem>();
            if (health != null)
            {
                health.TakeDamage();
                lastHitTime = Time.time;
            }
        }
    }

    void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        Vector3 targetPos = patrolPoints[currentPoint].position;
        targetPos.y = rb.position.y;

        MoveTo(targetPos);

        if (Vector3.Distance(rb.position, targetPos) < 0.2f)
        {
            currentPoint += direction;

            if (currentPoint >= patrolPoints.Length)
            {
                direction = -1;
                currentPoint = patrolPoints.Length - 2;
            }
            else if (currentPoint < 0)
            {
                direction = 1;
                currentPoint = 1;
            }
        }
    }

    void MoveTo(Vector3 destination)
    {
        Vector3 dir = destination - rb.position;
        dir.y = 0;

        if (dir.magnitude < 0.1f)
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            return;
        }

        Vector3 velocity = dir.normalized * speed;
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
        rb.MoveRotation(Quaternion.LookRotation(dir));
    }

    void ReturnToPatrol()
    {
        if (patrolPoints.Length == 0) return;

        float minDistance = float.MaxValue;
        int nearestIndex = 0;

        for (int i = 0; i < patrolPoints.Length; i++)
        {
            float dist = Vector3.Distance(transform.position, patrolPoints[i].position);
            if (dist < minDistance)
            {
                minDistance = dist;
                nearestIndex = i;
            }
        }

        currentPoint = nearestIndex;
    }
}
