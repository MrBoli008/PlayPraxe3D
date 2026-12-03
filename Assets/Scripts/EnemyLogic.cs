using System.Collections.Generic;
using UnityEngine;

public class EnemyLogic : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float speed = 3f;
    [SerializeField] private Transform[] patrolPoints;
    private int currentPoint = 0;
    [SerializeField] private float sightRange = 10f;
    [SerializeField] private float sightAngle = 60f;
    [SerializeField] private float hearRange = 3f;
    [SerializeField] private float avoidDistance = 1.5f;
    [SerializeField] private float avoidRadius = 0.5f;
    [SerializeField] private float forgetTime = 2f;
    private bool isFollowing = false;
    private float lastSeenTime = 0f;
    private Vector3 lastKnownPosition;
    [SerializeField] private float hitCooldown = 1f;
    private float lastHitTime = 0f;
    private int direction = 1;
    private Rigidbody rb;
    [SerializeField] private float trailStep = 0.5f;
    private List<Vector3> trail = new List<Vector3>();
    private bool isReturning = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (CanSeePlayer())
        {
            isFollowing = true;
            isReturning = false;
            lastSeenTime = Time.time;
            lastKnownPosition = target.position;
        }
        else
        {
            if (Time.time - lastSeenTime > forgetTime && isFollowing)
            {
                isFollowing = false;
                isReturning = trail.Count > 0;
                if (!isReturning)
                    ReturnToPatrol();
            }
        }

        if (isFollowing)
        {
            RememberPath();
            MoveTo(lastKnownPosition);
        }
        else if (isReturning)
        {
            WalkBack();
        }
        else
        {
            Patrol();
        }
    }

    void RememberPath()
    {
        if (trail.Count == 0 || Vector3.Distance(trail[trail.Count - 1], rb.position) > trailStep)
            trail.Add(rb.position);
    }

    void WalkBack()
    {
        Vector3 point = trail[trail.Count - 1];
        point.y = rb.position.y;

        if (Vector3.Distance(rb.position, point) < 0.3f)
        {
            trail.RemoveAt(trail.Count - 1);

            if (trail.Count == 0)
            {
                isReturning = false;
                ReturnToPatrol();
            }
            return;
        }

        MoveTo(point);
    }

    bool CanSeePlayer()
    {
        if (target == null) return false;

        Vector3 playerChest = target.position + Vector3.up;
        Vector3 dirToPlayer = playerChest - transform.position;

        float distance = dirToPlayer.magnitude;
        if (distance > sightRange) return false;
        if (distance < hearRange) return true;

        Vector3 flatDir = dirToPlayer;
        flatDir.y = 0;
        float angle = Vector3.Angle(transform.forward, flatDir);
        if (angle > sightAngle / 2f) return false;

        if (Physics.Raycast(transform.position, dirToPlayer.normalized, out RaycastHit hit, sightRange))
        {
            return hit.transform == target || hit.transform.IsChildOf(target);
        }
        return false;
    }

    void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        Vector3 targetPos = patrolPoints[currentPoint].position;
        targetPos.y = rb.position.y;

        MoveTo(targetPos);

        if (Vector3.Distance(rb.position, targetPos) < 0.1f)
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
        destination.y = rb.position.y;

        Vector3 dir = (destination - rb.position);
        dir.y = 0;

        if (dir.magnitude < 0.1f)
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            return;
        }

        Vector3 moveDir = AvoidObstacles(dir.normalized);
        Vector3 velocity = moveDir * speed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;

        Quaternion targetRot = Quaternion.LookRotation(moveDir);
        rb.MoveRotation(Quaternion.Euler(0, targetRot.eulerAngles.y, 0));
    }

    Vector3 AvoidObstacles(Vector3 wanted)
    {
        if (!IsBlocked(wanted))
            return wanted;

        float[] angles = { 30f, -30f, 60f, -60f, 90f, -90f, 135f, -135f };
        foreach (float angle in angles)
        {
            Vector3 tryDir = Quaternion.Euler(0, angle, 0) * wanted;
            if (!IsBlocked(tryDir))
                return tryDir;
        }

        return wanted;
    }

    bool IsBlocked(Vector3 dir)
    {
        RaycastHit[] hits = Physics.SphereCastAll(rb.position, avoidRadius, dir, avoidDistance, ~0, QueryTriggerInteraction.Ignore);

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
                continue;
            if (target != null && (hit.transform == target || hit.transform.IsChildOf(target)))
                continue;
            if (hit.collider is TerrainCollider)
                continue;
            if (hit.distance == 0f)
                continue;

            return true;
        }

        return false;
    }

    void OnTriggerStay(Collider other)
    {
        HitPlayer(other.gameObject);
    }

    void OnCollisionStay(Collision collision)
    {
        HitPlayer(collision.gameObject);
    }

    void HitPlayer(GameObject other)
    {
        if (!other.CompareTag("Player")) return;

        if (Time.time - lastHitTime < hitCooldown) return;

        HealthBarSystem health = other.GetComponentInParent<HealthBarSystem>();

        if (health != null)
        {
            health.TakeDamage();
            lastHitTime = Time.time;
        }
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

