using UnityEngine;
using UnityEngine.AI;

public class RatRoamer : MonoBehaviour
{
    public float roamRadius = 15f;
    public float chaseRange = 8f;
    public float roamSpeed = 3.5f;
    public float chaseSpeed = 5.5f;

    [Tooltip("Match this to your boss's requiredCollectibles")]
    public int bossWakeupCollectibles = 10;

    private Transform playerTransform;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        PickNewRoamPoint();
    }

    void Update()
    {
        // Despawn the roamer as soon as the big boss wakes up
        if (Collectible.totalCollected >= bossWakeupCollectibles)
        {
            Destroy(gameObject);
            return;
        }

        if (playerTransform == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= chaseRange)
        {
            // Chase the duck if it gets too close
            agent.speed = chaseSpeed;
            agent.SetDestination(playerTransform.position);
        }
        else
        {
            // Patrol random points on the NavMesh
            agent.speed = roamSpeed;
            if (!agent.pathPending && agent.remainingDistance <= 0.5f)
            {
                PickNewRoamPoint();
            }
        }
    }

    void PickNewRoamPoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * roamRadius;
        randomDirection += transform.position;

        if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, roamRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}