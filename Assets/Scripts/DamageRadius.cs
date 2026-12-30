using System.Collections.Generic;
using UnityEngine;

public class DamageRadius : MonoBehaviour
{
    [SerializeField, Min(0f)] private float radius = 3f;
    [SerializeField] private LayerMask targetLayers = ~0; // everything

    [Header("Damage")]
    [Tooltip("On: remove all health at once. Off: drain it over time.")]
    [SerializeField] private bool removeAllHealth = true;
    [SerializeField, Min(0f)] private float damagePerSecond = 10f;

    // Stops an object with several colliders being damaged more than once
    private readonly HashSet<Health> damagedThisFrame = new HashSet<Health>();

    private void Update()
    {
        damagedThisFrame.Clear();
        Health myHealth = GetComponentInParent<Health>();

        foreach (Collider hit in Physics.OverlapSphere(transform.position, radius, targetLayers))
        {
            Health health = hit.GetComponentInParent<Health>();
            
            if (health == null || health == myHealth) continue;
            if (!damagedThisFrame.Add(health)) continue;

            float damage = removeAllHealth
                ? health.health
                : damagePerSecond * Time.deltaTime;

            health.TakeDamage(damage);
        }
    }

    // Shows the radius in the Scene view while the object is selected
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
