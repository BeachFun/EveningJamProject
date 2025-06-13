using Core;
using Infrastructure;
using UnityEngine;
using UnityEngine.Events;
using Zenject;
using R3;
using Game;

[RequireComponent(typeof(FirstPersonController))]
public class Player : MonoBehaviour, IKillable
{
    [Header("Actions")]
    [SerializeField, Space] private UnityEvent onKilled;

    [Inject] private GlobalStateService gameStateService;
    [Inject] private PowerSensor powerSensor;

    [HideInInspector] public FirstPersonController fpsController;

    public UnityEvent OnKilled => onKilled;
    public FirstPersonController FpsController => fpsController;
    public PowerState PowerState => powerSensor.State.CurrentValue;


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

public enum PlayerPower
{

}
