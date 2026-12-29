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
    public float minPatrolDelay = 1f;
    public float maxPatrolDelay = 3f;

    [Header("Damage Settings")]
    public float damageRadius = 1.5f;
    public float damageCooldown = 1f;

    [Header("Impairment Detection")]
    public float blindPlayerVolumeMultiplier = 2f;
    public float mutePlayerVolumeMultiplier = 1.5f;
    public float deafPlayerVolumeMultiplier = 0.7f;

    private UnityEngine.AI.NavMeshAgent agent;
    private Transform player;
    private BasePlayerMovement playerScript;
    private MonsterDetection detection;
    private int currentPatrolIndex = 0;
    private float nextPatrolTime;
    private Vector3 lastPatrolPoint;
    private float lastDamageTime;

    void Start()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        player = FindObjectOfType<BasePlayerMovement>().transform;
        playerScript = FindObjectOfType<BasePlayerMovement>();
        detection = GetComponent<MonsterDetection>();
        nextPatrolTime = Time.time + Random.Range(minPatrolDelay, maxPatrolDelay);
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

        CheckForDamage();
    }

    float CalculatePlayerSoundVolume()
    {
        if (playerScript == null) return 0f;

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > hearingRadius) return 0f;

        float volume = 1f - (distance / hearingRadius);

        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            volume *= 1.5f;

        if (playerScript is BlindPlayer)
        {
            volume *= blindPlayerVolumeMultiplier;
        }
        else if (playerScript is MutePlayer)
        {
            volume *= mutePlayerVolumeMultiplier;
        }
        else if (playerScript is DeafPlayer)
        {
            volume *= deafPlayerVolumeMultiplier;
        }

        return volume;
    }

    void ChasePlayer(float volume)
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
                playerScript.TakeThirdDamage();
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

    bool IsCurrentlyPatrolling()
    {
        return agent.speed == patrolSpeed && patrolPoints.Length > 0;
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
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hearingRadius);
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, damageRadius);
    }
}