namespace Gameplay.Abstaction
{
    public interface IInteraction
    {
        public abstract string Hint { get; }
        public bool IsDeactivated { get; set; }
        public void SetHighlight(bool state);
        public void Interact();
    }
}
