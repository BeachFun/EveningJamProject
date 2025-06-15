using Infrastructure;
using R3;
using UnityEngine;
using Zenject;

public class MouseLockService : MonoBehaviour
{
    [Inject] private GameStateService gameStateService;

    private void Awake()
    {
        gameStateService.CurrentGameState
            .Subscribe(state =>
            {
                if (state == GameState.SensorAdaptive ||
                    state == GameState.Paused ||
                    state == GameState.GameOver)
                    Cursor.lockState = CursorLockMode.Confined;
                else
                    Cursor.lockState = CursorLockMode.Locked;
            });
    }
}
