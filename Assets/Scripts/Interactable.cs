using UnityEngine;

/// <summary>
/// Base class for interactable objects in the scene.
/// Players can interact with these objects by pressing Primary Fire (Mouse0) when looking at them.
/// </summary>
public abstract class Interactable : MonoBehaviour
{
    [Header("Interaction Settings")]
    [Tooltip("Distance from player at which interaction is possible")]
    [SerializeField] protected float interactionRange = 3f;

    [Tooltip("Layer mask determining what is interactable (set in BasePlayerMovement)]")]
    [SerializeField] protected LayerMask interactableMask = 1;

    [Tooltip("Optional audio clip to play when interacting")]
    [SerializeField] protected AudioClip interactionSound;

    [Tooltip("Optional animation trigger parameter name")]
    [SerializeField] protected string animationTrigger = "";

    [Tooltip("Display text shown when player looks at the object")]
    [SerializeField] protected string interactionMessage = "Interact";

    // Cached reference to the player for interaction calls
    protected BasePlayerMovement player;

    /// <summary>
    /// Called when the player interacts with this object (e.g., via Primary Fire / Mouse0).
    /// </summary>
    /// <param player="">The player who initiated the interaction.</param>
    public virtual void Interact(BasePlayerMovement player)
    {
        this.player = player;

        // Play interaction sound if assigned
        if (interactionSound != null)
        {
            AudioSource.PlayClipAtPoint(interactionSound, Camera.main.transform.position);
        }

        // Trigger animation if specified
        if (!string.IsNullOrEmpty(animationTrigger))
        {
            // Try to get an Animator component and set the trigger
            var animator = GetComponent<Animator>();
            if (animator != null)
            {
                animator.SetTrigger(animationTrigger);
            }
        }

        // Call the abstract implementation
        InternalInteract(player);
    }

    /// <summary>
    /// Returns the interaction message to display to the player (e.g., "Open Door", "Pick Up").
    /// </summary>
    public virtual string GetInteractionMessage()
    {
        return interactionMessage;
    }

    /// <summary>
    /// Derived classes should override this method to implement specific interaction logic.
    /// </summary>
    /// <param player="">The player who is interacting.</param>
    protected abstract void InternalInteract(BasePlayerMovement player);

    /// <summary>
    /// Optional: Called when the player stops looking at / exits the interaction range.
    /// Useful for hiding UI or resetting states.
    /// </summary>
    protected virtual void OnExitInteraction()
    {
        // Default does nothing; override in derived classes if needed.
    }

    /// <summary>
    /// Optional: Draws a gizmo wire sphere in the Editor to show the interaction range.
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        if (transform == null) return;
        Gizmos.color = new Color(0f, 0.6f, 1f, 0.3f);
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
        Gizmos.DrawWireSphere(Vector3.zero, interactionRange);
        Gizmos.matrix = Matrix4x4.identity;
    }
}