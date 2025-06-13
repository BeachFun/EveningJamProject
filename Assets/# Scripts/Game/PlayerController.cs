using Core;
using Infrastructure;
using UnityEngine;
using UnityEngine.Events;
using Zenject;
using R3;

[RequireComponent(typeof(FirstPersonController))]
public class PlayerController : MonoBehaviour, IKillable
{
    [Header("Settings")]
    //[SerializeField] private ;
    [Header("Actions")]
    [SerializeField, Space] private UnityEvent onKilled;

    [HideInInspector] public FirstPersonController fpsController;

    [Inject] private GlobalStateService gameStateService;

    public UnityEvent OnKilled => onKilled;


    private void Awake()
    {
        fpsController = gameObject.GetComponent<FirstPersonController>();
    }

    private void Start()
    {
        gameStateService.CurrentGameState
            .Subscribe(state => fpsController.enabled = state == GlobalGameState.Gameplay)
            .AddTo(this);
    }

    public void Kill()
    {
        OnKilled.Invoke();
    }
}
