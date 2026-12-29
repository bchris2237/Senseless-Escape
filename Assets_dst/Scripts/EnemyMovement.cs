using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Moves this object through a list of destinations, in order.
/// </summary>
public class EnemyMovement : MonoBehaviour
{
    public enum PathMode { Once, Loop, PingPong }

    [Header("Path (visited top to bottom)")]
    [SerializeField] private List<Transform> waypoints = new List<Transform>();
    [SerializeField] private PathMode mode = PathMode.Once;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float speed = 5f;
    [SerializeField, Min(0f)] private float waitAtWaypoint = 0f;
    [SerializeField, Min(0.001f)] private float arriveDistance = 0.05f;

    [Header("Rotation")]
    [Tooltip("Turn to face the direction of travel (3D). Leave off for 2D.")]
    [SerializeField] private bool faceDirection = false;
    [SerializeField, Min(0f)] private float turnSpeed = 360f; // degrees per second

    [Header("Events")]
    public UnityEvent<int> onWaypointReached = new UnityEvent<int>();
    public UnityEvent onPathCompleted = new UnityEvent();

    private int index;          // waypoint we're heading to
    private int direction = 1;  // used by PingPong
    private float waitTimer;

    public int CurrentIndex => index;
    public bool IsFinished => index >= waypoints.Count;

    private void Update()
    {
        if (IsFinished) return;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        Transform target = waypoints[index];

        // Skip empty slots or destroyed objects
        if (target == null)
        {
            Advance();
            return;
        }

        if (faceDirection) RotateToward(target.position);

        transform.position = Vector3.MoveTowards(
            transform.position, target.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) <= arriveDistance)
        {
            int reached = index;
            waitTimer = waitAtWaypoint;
            Advance();

            onWaypointReached.Invoke(reached);
            if (IsFinished) onPathCompleted.Invoke();
        }
    }

    private void Advance()
    {
        int count = waypoints.Count;

        if (mode == PathMode.Once || count < 2)
        {
            index++;
        }
        else if (mode == PathMode.Loop)
        {
            index = (index + 1) % count;
        }
        else // PingPong
        {
            if (index + direction < 0 || index + direction >= count)
                direction = -direction;
            index += direction;
        }
    }

    private void RotateToward(Vector3 targetPosition)
    {
        Vector3 toTarget = targetPosition - transform.position;
        if (toTarget.sqrMagnitude < 0.0001f) return;

        Quaternion look = Quaternion.LookRotation(toTarget);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, look, turnSpeed * Time.deltaTime);
    }

    // ---- Public API for changing the path from other scripts ----

    public void AddWaypoint(Transform point) => waypoints.Add(point);

    public void RemoveWaypoint(Transform point)
    {
        int removed = waypoints.IndexOf(point);
        if (removed < 0) return;

        waypoints.RemoveAt(removed);
        if (removed < index) index--;

        // In looping modes, never leave the index past the end
        if (mode != PathMode.Once && index >= waypoints.Count)
            index = 0;
    }

    public void SetPath(IEnumerable<Transform> newPath)
    {
        waypoints = new List<Transform>(newPath);
        Restart();
    }

    public void Restart()
    {
        index = 0;
        direction = 1;
        waitTimer = 0f;
    }

    // Draws the path in the Scene view while the object is selected
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Transform previous = null;

        foreach (Transform point in waypoints)
        {
            if (point == null) continue;

            Gizmos.DrawWireSphere(point.position, 0.25f);
            if (previous != null) Gizmos.DrawLine(previous.position, point.position);
            previous = point;
        }

        if (mode == PathMode.Loop && previous != null)
        {
            Transform first = waypoints.Find(p => p != null);
            Gizmos.DrawLine(previous.position, first.position);
        }
    }
}