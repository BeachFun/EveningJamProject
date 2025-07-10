using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Gameplay
{
    public class DoubleStateINteraction : Interaction
    {
        [FormerlySerializedAs("_firstStateHint")]
        [SerializeField] private string firstStateHint;
        [FormerlySerializedAs("_secondStateHint")]
        [SerializeField] private string secondStateHint;
        [Header("Actions")]
        [SerializeField] private UnityEvent OnFirstStateInteract;
        [SerializeField] private UnityEvent OnSecondStateInteract;
        [SerializeField] private State CurrentState;

        public override string Hint => CurrentState switch
        {
            State.First => firstStateHint,
            State.Second => secondStateHint,
            _ => "null"
        };

        public override void Interact()
        {
            if (CurrentState == State.First)
            {
                OnFirstStateInteract.Invoke();
                CurrentState = State.Second;
            }
            else if (CurrentState == State.Second)
            {
                OnSecondStateInteract.Invoke();
                CurrentState = State.First;
            }
            base.Interact();
        }

        private enum State
        {
            First,
            Second
        }
    }
}
