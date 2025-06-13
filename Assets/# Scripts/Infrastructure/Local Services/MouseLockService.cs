using Infrastructure;
using R3;
using UnityEngine;
using Zenject;

public class MouseLockService : MonoBehaviour
{
    [Inject] private GlobalStateService stateService;

    private void Awake()
    {
        stateService.CurrentGameState
            .Subscribe(state =>
            {
                if (state == GlobalGameState.Gameplay)
                    Cursor.lockState = CursorLockMode.Locked;
                else
                    Cursor.lockState = CursorLockMode.Confined;
            });
    }
}
