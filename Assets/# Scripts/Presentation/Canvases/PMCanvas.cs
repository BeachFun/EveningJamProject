using Infrastructure;
using Infrastructure.Abstactions;
using Zenject;
using R3;

public class PMCanvas : CanvasBase
{
    [Inject] private IGameService gameService;
    [Inject] private GlobalStateService stateService;
    [Inject] private UIService _uiService;


    private void Awake()
    {
        if (stateService is null || _uiService is null)
        {
            GlobalServicesInstaller.DiContainer.Inject(this); // TODO: заделать дыру
        }

        stateService.CurrentGameState
            .Subscribe(state => Show(state == GlobalGameState.Paused))
            .AddTo(this);
    }


    public void Resume()
    {
        gameService?.Resume();
    }

    public void RestartCurrentScene()
    {
        gameService?.Restart();
    }

    public void Exit()
    {
        gameService?.Exit();
    }
}
