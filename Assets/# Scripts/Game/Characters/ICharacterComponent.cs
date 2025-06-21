using Core;
using UnityEngine;
using R3;

public abstract class ICharacterComponent : MonoBehaviour, IActivatable, IDeactivable
{
    public ReactiveProperty<ComponentState> ComponentState { get; private set; } = new();

    public virtual void Activate()
    {
        ComponentState.Value = global::ComponentState.Activate;
    }

    public virtual void Deactivate()
    {
        ComponentState.Value = global::ComponentState.Deactivate;
    }
}

public enum ComponentState
{
    None,
    Activate,
    Deactivate
}
