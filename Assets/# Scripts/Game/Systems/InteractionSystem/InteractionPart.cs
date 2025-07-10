using Gameplay.Abstaction;
using UnityEngine;

namespace Gameplay
{
    public class InteractionPart : MonoBehaviour, IInteraction
    {
        [SerializeField] private Interaction baseInteraction;

        public string Hint => baseInteraction?.Hint;
        public bool IsDeactivated
        {
            get => baseInteraction.IsDeactivated;
            set => baseInteraction.IsDeactivated = value;
        }

        public void SetHighlight(bool state)
        {
            baseInteraction.SetHighlight(state);
        }

        public void Interact()
        {
            baseInteraction.Interact();
        }
    }
}
