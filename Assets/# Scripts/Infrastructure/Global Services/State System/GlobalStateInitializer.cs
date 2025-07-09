using Infrastructure;
using UnityEngine;
using Zenject;

public class GlobalStateInitializer : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GlobalGameState gameState;

    [Inject] private GlobalStateService gameStateService;

    private void Awake()
    {
        gameStateService?.ChangeGameState(gameState);
    }
}
