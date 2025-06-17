using UnityEngine;
using UnityEngine.Events;

public class SingleStateInteraction : Interaction
{
    [Header("Settings")]
    [SerializeField] private string _hint;


    [Header("Actions")]
    [SerializeField] private UnityEvent OnInteract;
    
    public override string Hint => _hint;

    public override void Interact()
    {
        OnInteract.Invoke();
        base.Interact();
    }

}