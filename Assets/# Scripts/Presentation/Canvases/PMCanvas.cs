using Infrastructure;
using Infrastructure.Abstactions;
using Zenject;
using R3;

public class PMCanvas : CanvasBase
{
    [Inject] private IGameService gameService;
    [Inject] private GameStateService stateService;
    [Inject] private UIService _uiService;


    private void Awake()
    {
        stateService.CurrentGameState
            .Subscribe(state => Show(state == GameState.Paused))
            .AddTo(this);
    }

    private void Start()
    {
        Show(stateService.CurrentGameState.CurrentValue == GameState.Paused);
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
