using UnityEngine;
using UnityEngine.AI;

public class CatWander : MonoBehaviour
{
    public float wanderRadius = 15f;
    public float minWait = 1f;
    public float maxWait = 4f;
    public float animState = 0f; // 0 = walk, try 1 for run

    private NavMeshAgent agent;
    private Animator animator;
    private float waitTimer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        PickNewDestination();
    }

    void Update()
    {
        if (animator != null && agent.speed > 0f)
        {
            animator.SetFloat("Vert", agent.velocity.magnitude / agent.speed);
            animator.SetFloat("State", animState);
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
                PickNewDestination();
        }
    }

    void PickNewDestination()
    {
        Vector3 randomPoint = transform.position + Random.insideUnitSphere * wanderRadius;
        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
            agent.SetDestination(hit.position);

        waitTimer = Random.Range(minWait, maxWait);
    }
}