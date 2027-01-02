using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public float health;
    public bool destroyOnDeath = false;

    private void Awake()
    {
        health = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (health <= 0f) return; // already dead

        health = Mathf.Max(health - amount, 0f);

        if (health == 0f)
            Die();
    }

    private void Die()
    {
        // Players keep their own death flow (lives, respawn, game over)
        BasePlayerMovement player = GetComponentInParent<BasePlayerMovement>();
        if (player != null)
        {
            player.HandleDeath();
            return;
        }

        // Turn off every other script on this object
        foreach (MonoBehaviour script in GetComponents<MonoBehaviour>())
        {
            if (script != this) script.enabled = false;
        }

        // Stop physics movement too, if the object has a Rigidbody
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null) body.constraints = RigidbodyConstraints.FreezeAll;

        if (destroyOnDeath)
            Destroy(gameObject);
    }
}