using UnityEngine;

public class MonsterDetection : MonoBehaviour
{
    [Header("Detection Settings")]
    public float hearingRadius = 15f;
    public float visionRadius = 10f;
    public float visionAngle = 120f;
    public LayerMask playerLayer = 1;
    public LayerMask soundLayer = 2;

    [Header("Blind Player Specific")]
    public float blindVisionAngle = 60f;
    public float blindVisionDistance = 5f;

    [Header("Deaf Player Specific")]
    public float deafFootstepModifier = 0.4f;
    public float deafAudioModifier = 0.3f;

    public Transform player;
    public BasePlayerMovement playerScript;

    void Start()
    {
        player = FindObjectOfType<BasePlayerMovement>().transform;
        playerScript = FindObjectOfType<BasePlayerMovement>();
    }

    public bool CanDetectPlayer()
    {
        if (playerScript == null) return false;

        float distance = Vector3.Distance(transform.position, player.position);

        if (playerScript is BlindPlayer)
        {
            return CanDetectBlindPlayer(distance);
        }
        else if (playerScript is DeafPlayer)
        {
            return CanDetectDeafPlayer(distance);
        }
        else
        {
            return CanDetectNormalPlayer(distance);
        }
    }

    bool CanDetectNormalPlayer(float distance)
    {
        Vector3 directionToPlayer = player.position - transform.position;
        float angle = Vector3.Angle(transform.forward, directionToPlayer);

        if (angle > visionAngle / 2f) return false;
        if (distance > visionRadius) return false;

        Ray ray = new Ray(transform.position + Vector3.up * 1.6f, directionToPlayer);
        if (!Physics.Raycast(ray, distance))
        {
            return true;
        }
        return false;
    }

    bool CanDetectBlindPlayer(float distance)
    {
        Vector3 directionToPlayer = player.position - transform.position;
        float angle = Vector3.Angle(transform.forward, directionToPlayer);

        if (angle > blindVisionAngle / 2f) return false;
        if (distance > blindVisionDistance) return false;

        Ray ray = new Ray(transform.position + Vector3.up * 1.6f, directionToPlayer);
        if (!Physics.Raycast(ray, distance))
        {
            return true;
        }
        return false;
    }

    bool CanDetectDeafPlayer(float distance)
    {
        if (playerScript is DeafPlayer deafPlayer)
        {
            float modifiedDistance = distance / deafFootstepModifier;

            Vector3 directionToPlayer = player.position - transform.position;
            float angle = Vector3.Angle(transform.forward, directionToPlayer);

            if (angle > visionAngle / 2f) return false;
            if (modifiedDistance > visionRadius * deafAudioModifier) return false;

            Ray ray = new Ray(transform.position + Vector3.up * 1.6f, directionToPlayer);
            if (!Physics.Raycast(ray, modifiedDistance))
            {
                return true;
            }
        }
        return false;
    }

    public void ReactToSound(Vector3 soundPosition)
    {
        float distance = Vector3.Distance(transform.position, soundPosition);
        if (distance < hearingRadius)
        {
            Vector3 direction = (soundPosition - transform.position).normalized;
            Vector3 chaseDestination = soundPosition;

            UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agent != null)
            {
                agent.SetDestination(chaseDestination);
            }
        }
    }

    public void ChasePlayer()
    {
        if (player != null)
        {
            UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agent != null)
            {
                agent.SetDestination(player.position);
            }
        }
    }

    public bool IsPlayerInBlindCone()
    {
        if (playerScript is BlindPlayer blindPlayer)
        {
            Vector3 directionToPlayer = (player.position - transform.position).normalized;
            return blindPlayer.IsInVisionCone(directionToPlayer);
        }
        return true;
    }
}