using Core.Gameplay;
using UnityEngine;
using R3;

namespace Gameplay
{
    public abstract class CharacterComponent : MonoBehaviour, IActivatable, IDeactivable
    {
        public ReactiveProperty<LifeState> ComponentState { get; private set; } = new();

        protected virtual void Awake()
        {
            Activate();
        }

        public void Activate()
        {
            ComponentState.Value = LifeState.Activated;
        }

        public void Deactivate()
        {
            ComponentState.Value = LifeState.Deactivated;
        }
    }

    public enum LifeState
    {
        None,
        Activated,
        Deactivated
    }
}
