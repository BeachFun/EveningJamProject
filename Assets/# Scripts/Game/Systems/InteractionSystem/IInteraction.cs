public interface IInteraction
{
    public abstract string Hint { get; }
    public bool IsDeactivated { get; }
    public void SetHighlight(bool state);
    public void Interact();
}