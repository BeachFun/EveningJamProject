using Infrastructure;
using UnityEngine;
using UnityEngine.Events;
using Zenject;
using R3;

public class GlobalStateTrigger : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GlobalGameState gameState;

    [Header("Actions")]
    [SerializeField] private UnityEvent onAppear;
    [SerializeField] private UnityEvent onDisappear;

    [Inject] private GlobalStateService gameStateService;

    private void Awake()
    {
        gameStateService.CurrentGameState
            .Where(state => state == gameState)
            .Subscribe(x => onAppear.Invoke())
            .AddTo(this);

        gameStateService.CurrentGameState
            .Where(state => state != gameState)
            .Subscribe(x => onDisappear.Invoke())
            .AddTo(this);
    }
}
