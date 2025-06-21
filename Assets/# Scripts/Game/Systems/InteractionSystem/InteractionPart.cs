using UnityEngine;
public class InteractionPart : MonoBehaviour, IInteraction
{
    public Interaction baseInteraction;

    public string Hint => baseInteraction?.Hint;

    public bool IsDeactivated { get => baseInteraction.IsDeactivated; set => baseInteraction.IsDeactivated = value; }

    public void SetHighlight(bool state)
    {
        baseInteraction.SetHighlight(state);
    }

    public void Interact()
    {
        baseInteraction.Interact();
    }
}