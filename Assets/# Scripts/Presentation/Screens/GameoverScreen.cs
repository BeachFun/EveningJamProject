using Infrastructure;
using Infrastructure.Abstactions;
using Zenject;

public class GameoverScreen : ScreenBase
{
    [Inject] private IGameService gameService;

    protected override void Awake()
    {
        base.Awake();

        GlobalServicesInstaller.DiContainer.Inject(this); // TODO: заделать дыру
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
