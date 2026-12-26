using UnityEngine;

[RequireComponent(typeof(UnityEngine.AI.NavMeshAgent))]
public class EagleEyedMonster : MonoBehaviour
{
    [Header("Vision Settings")]
    public float visionRadius = 20f;
    public float visionAngle = 120f;

    [Header("Hiding Spots")]
    public LayerMask hidingSpotMask;
    public float hidingDetectionRadius = 1.5f;

    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 8f;
    public Vector3[] patrolPoints;

    private UnityEngine.AI.NavMeshAgent agent;
    private Transform player;
    private int currentPatrolIndex = 0;

    void Start()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        player = FindObjectOfType<PlayerMovement>().transform;
        if (patrolPoints.Length > 0)
            GoToNextPatrolPoint();
    }

    void Update()
    {
        if (IsPlayerVisible() && !IsPlayerHiding())
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

    bool IsPlayerVisible()
    {
        Vector3 directionToPlayer = player.position - transform.position;
        float distance = directionToPlayer.magnitude;

        if (distance > visionRadius) return false;

        float angle = Vector3.Angle(transform.forward, directionToPlayer);
        if (angle > visionAngle / 2f) return false;

        Vector3 eyeHeight = Vector3.up * 1.6f;
        Ray ray = new Ray(transform.position + eyeHeight, directionToPlayer.normalized);
        if (Physics.Raycast(ray, distance, Physics.AllLayers, QueryTriggerInteraction.Ignore))
        {
            return true;
        }

        return false;
    }

    bool IsPlayerHiding()
    {
        foreach (GameObject hidingSpot in GameObject.FindObjectsOfType<GameObject>())
        {
            if (((1 << hidingSpot.layer) & hidingSpotMask) != 0)
            {
                float distToSpot = Vector3.Distance(player.position, hidingSpot.transform.position);
                if (distToSpot < hidingDetectionRadius)
                {
                    return true;
                }
            }
        }
        return false;
    }

    void ChasePlayer()
    {
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);
    }

    void Patrol()
    {
        agent.speed = patrolSpeed;

        if (patrolPoints.Length == 0) return;

        if (!IsCurrentlyPatrolling() && Vector3.Distance(transform.position, patrolPoints[currentPatrolIndex]) < 2f)
        {
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
        }

        agent.SetDestination(patrolPoints[currentPatrolIndex]);
    }

    bool IsCurrentlyPatrolling()
    {
        return agent.speed == patrolSpeed && patrolPoints.Length > 0;
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length > 0)
            agent.SetDestination(patrolPoints[currentPatrolIndex]);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRadius);

        if (Application.isPlaying)
        {
            Gizmos.color = Color.green;
            Vector3 forward = transform.forward * visionRadius;
            Gizmos.DrawRay(transform.position + Vector3.up * 1.6f, forward);

            Gizmos.color = Color.red;
            Vector3 left = Quaternion.Euler(0, -visionAngle / 2f, 0) * forward;
            Vector3 right = Quaternion.Euler(0, visionAngle / 2f, 0) * forward;
            Gizmos.DrawRay(transform.position + Vector3.up * 1.6f, left);
            Gizmos.DrawRay(transform.position + Vector3.up * 1.6f, right);
        }
    }
}