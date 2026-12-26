using System.Collections;
using UnityEngine;

[RequireComponent(typeof(UnityEngine.AI.NavMeshAgent))]
public class SilentMonster : MonoBehaviour
{
    [Header("Detection Settings")]
    public float visionRadius = 10f;
    public float voiceDetectionDelay = 1f;
    public LayerMask walkableLayers;

    [Header("Movement")]
    public float patrolSpeed = 2.5f;
    public float chaseSpeed = 7f;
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
    private bool hasVoiceTrigger = false;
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
        if (hasVoiceTrigger || IsPlayerInVisionCone())
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }

        CheckForDamage();
    }

    bool IsPlayerInVisionCone()
    {
        Vector3 directionToPlayer = player.position - transform.position;
        float distance = directionToPlayer.magnitude;

        if (distance > visionRadius) return false;

        float angle = Vector3.Angle(transform.forward, directionToPlayer);
        if (angle > 45f) return false;

        Ray ray = new Ray(transform.position + Vector3.up * 1.6f, directionToPlayer.normalized);
        if (Physics.Raycast(ray, distance, walkableLayers))
        {
            return false;
        }

        return true;
    }

    void OnPlayerAttemptVoice()
    {
        StartCoroutine(VoiceTriggerRoutine());
    }

    IEnumerator VoiceTriggerRoutine()
    {
        hasVoiceTrigger = true;
        yield return new WaitForSeconds(voiceDetectionDelay);
        hasVoiceTrigger = false;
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
        Gizmos.color = Color.purple;
        Gizmos.DrawWireSphere(transform.position, visionRadius);

        if (Application.isPlaying)
        {
            Vector3 forward = transform.forward * visionRadius;
            Gizmos.color = Color.magenta;
            Gizmos.DrawRay(transform.position + Vector3.up * 1.6f, forward);
        }

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, damageRadius);
    }
}