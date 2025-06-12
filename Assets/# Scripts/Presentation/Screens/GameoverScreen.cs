using Infrastructure;
using Infrastructure.Abstactions;
using Zenject;

public class GameoverScreen : ScreenBase
{
    [Inject] private IGameService gameService;

    protected override void Awake()
    {
        base.Awake();

        GameManagersInstaller.DiContainer.Inject(this);
    }

    public void Restart()
    {
        gameService?.Restart();
    }

    public void Exit()
    {
        gameService?.Exit();
    }
}
