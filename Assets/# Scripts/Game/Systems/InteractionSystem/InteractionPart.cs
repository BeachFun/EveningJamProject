using UnityEngine;
public class InteractionPart : MonoBehaviour, IInteraction
{
    public Interaction baseInteraction;

    public string Hint => baseInteraction?.Hint;

    public bool IsDeactivated => baseInteraction.IsDeactivated;

    public void SetHighlight(bool state)
    {
        baseInteraction.SetHighlight(state);
    }

    public void Interact()
    {
        baseInteraction.Interact();
    }
}