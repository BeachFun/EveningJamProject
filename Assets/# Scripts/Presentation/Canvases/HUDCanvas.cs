using Infrastructure;
using Zenject;
using R3;

public class HUDCanvas : CanvasBase
{
    [Inject] private GlobalStateService gameStateService;

    private void Awake()
    {
        gameStateService.CurrentGameState
            .Subscribe(state => Show(state == GlobalGameState.Gameplay))
            .AddTo(this);
    }
}