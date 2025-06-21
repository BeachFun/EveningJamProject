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
                if (state == GameState.FreeRoam)
                    Cursor.lockState = CursorLockMode.Locked;
                else
                    Cursor.lockState = CursorLockMode.Confined;
            });
    }
}
