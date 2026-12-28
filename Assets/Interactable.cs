using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public string interactionMessage = "Interact";

    public virtual void Interact(PlayerMovement player)
    {
        // Override this method in derived classes
    }

    public virtual string GetInteractionMessage()
    {
        return interactionMessage;
    }
}