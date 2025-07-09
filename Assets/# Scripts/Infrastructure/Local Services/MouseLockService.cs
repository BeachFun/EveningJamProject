using Infrastructure;
using UnityEngine;
using R3;
using Zenject;

/// <summary>
/// Локальный сервис, управляющий видимостью сцены
/// </summary>
public class MouseLockService : MonoBehaviour
{
    [Inject] private GameStateService gameStateService;

    private void Awake()
    {
        gameStateService.CurrentGameState
            .Subscribe(state =>
            {
                if (state == GameState.FreeRoam)
                    Cursor.lockState = CursorLockMode.Locked;
                else
                    Cursor.lockState = CursorLockMode.Confined;
            })
            .AddTo(this);
    }
}
