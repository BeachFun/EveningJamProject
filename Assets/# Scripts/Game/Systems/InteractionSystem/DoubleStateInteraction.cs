using UnityEngine;
using UnityEngine.Events;

public class DoubleStateINteraction : Interaction
{
    [Header("Settings")]
    [SerializeField] private string _firstStateHint;
    [SerializeField] private string _secondStateHint;
    
    [Header("Actions")]
    [SerializeField] private UnityEvent OnFirstStateInteract;
    [SerializeField] private UnityEvent OnSecondStateInteract;


    [SerializeField] private State CurrentState;

    public override string Hint => CurrentState switch
        {
            State.First => _firstStateHint,
            State.Second => _secondStateHint,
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