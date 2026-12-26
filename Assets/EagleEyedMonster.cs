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
    public float minPatrolDelay = 1f;
    public float maxPatrolDelay = 3f;

    [Header("Damage Settings")]
    public float damageRadius = 1.5f;
    public int damagePerHit = 33;
    public float damageCooldown = 1f;

    private UnityEngine.AI.NavMeshAgent agent;
    private Transform player;
    private PlayerMovement playerScript;
    private int currentPatrolIndex = 0;
    private float nextPatrolTime;
    private Vector3 lastPatrolPoint;
    private float lastDamageTime;

    void Start()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        player = FindObjectOfType<PlayerMovement>().transform;
        playerScript = FindObjectOfType<PlayerMovement>();
        nextPatrolTime = Time.time + Random.Range(minPatrolDelay, maxPatrolDelay);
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

        CheckForDamage();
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

    void CheckForDamage()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= damageRadius && Time.time - lastDamageTime >= damageCooldown)
        {
            if (playerScript != null && playerScript.currentHealth > 0)
            {
                playerScript.TakeDamage(damagePerHit);
                lastDamageTime = Time.time;
            }
        }
    }

    void Patrol()
    {
        agent.speed = patrolSpeed;

        if (patrolPoints.Length == 0) return;

        if (Vector3.Distance(transform.position, lastPatrolPoint) < 1.5f && Time.time >= nextPatrolTime)
        {
            int newIndex;
            do
            {
                newIndex = Random.Range(0, patrolPoints.Length);
            } while (patrolPoints.Length > 1 && newIndex == currentPatrolIndex);

            currentPatrolIndex = newIndex;
            lastPatrolPoint = patrolPoints[currentPatrolIndex];
            nextPatrolTime = Time.time + Random.Range(minPatrolDelay, maxPatrolDelay);
        }

        agent.SetDestination(patrolPoints[currentPatrolIndex]);
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;

        int newIndex = Random.Range(0, patrolPoints.Length);
        currentPatrolIndex = newIndex;
        lastPatrolPoint = patrolPoints[currentPatrolIndex];
        nextPatrolTime = Time.time + Random.Range(minPatrolDelay, maxPatrolDelay);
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

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, damageRadius);
    }
}