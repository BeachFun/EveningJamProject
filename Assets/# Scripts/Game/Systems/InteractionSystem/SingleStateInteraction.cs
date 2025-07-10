using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Gameplay
{
    public class SingleStateInteraction : Interaction
    {
        [FormerlySerializedAs("_hint")]
        [SerializeField] private string hint;
        [Header("Actions")]
        [SerializeField] private UnityEvent OnInteract;

        public override string Hint => hint;

        public override void Interact()
        {
            OnInteract.Invoke();
            base.Interact();
        }
    }
}
