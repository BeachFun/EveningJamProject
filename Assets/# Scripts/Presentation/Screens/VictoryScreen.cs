using Infrastructure.Abstactions;
using Zenject;
using R3;

public class VictoryScreen : ScreenBase
{
    [Inject] private IGameService gameService;
    [Inject] private GameoverManager gameoverManager;

    protected override void Awake()
    {
        base.Awake();

        GameServicesInstaller.DiContainer.Inject(this); // TODO: заделать дыру
    }

    private void Start()
    {
        gameoverManager.State
            .Subscribe(state =>
            {
                if (state == GameoverState.Win)
                {
                    Show(true);
                }
            })
            .AddTo(this);
    }

    public void Exit()
    {
        gameService?.Exit();
    }
}