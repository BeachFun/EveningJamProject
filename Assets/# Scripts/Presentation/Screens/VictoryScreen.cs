using Infrastructure.Abstactions;
using Zenject;

public class VictoryScreen : ScreenBase
{
    [Inject] private IGameService gameService;

    protected override void Awake()
    {
        base.Awake();

        GameManagersInstaller.DiContainer.Inject(this);
    }

    public void Exit()
    {
        gameService?.Exit();
    }
}