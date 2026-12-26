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

    private UnityEngine.AI.NavMeshAgent agent;
    private Transform player;
    private int currentPatrolIndex = 0;
    private bool hasVoiceTrigger = false;

    void Start()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        player = FindObjectOfType<PlayerMovement>().transform;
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
        Gizmos.color = Color.purple;
        Gizmos.DrawWireSphere(transform.position, visionRadius);

        if (Application.isPlaying)
        {
            Vector3 forward = transform.forward * visionRadius;
            Gizmos.color = Color.magenta;
            Gizmos.DrawRay(transform.position + Vector3.up * 1.6f, forward);
        }
    }
}