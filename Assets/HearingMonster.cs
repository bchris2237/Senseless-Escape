using UnityEngine;

[RequireComponent(typeof(UnityEngine.AI.NavMeshAgent))]
public class HearingMonster : MonoBehaviour
{
    [Header("Detection Settings")]
    public float hearingRadius = 15f;
    public LayerMask noiseLayer;
    public float detectInterval = 0.5f;

    [Header("Movement")]
    public float patrolSpeed = 3.5f;
    public float chaseSpeed = 6f;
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
        float soundVolume = CalculatePlayerSoundVolume();

        if (soundVolume > 0.1f && !IsCurrentlyPatrolling())
        {
            ChasePlayer(soundVolume);
        }
        else
        {
            Patrol();
        }
    }

    float CalculatePlayerSoundVolume()
    {
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > hearingRadius) return 0f;

        float volume = 1f - (distance / hearingRadius);

        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            volume *= 1.5f;

        return volume;
    }

    void ChasePlayer(float volume)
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
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hearingRadius);
    }
}