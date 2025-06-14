using Infrastructure.Abstactions;
using Zenject;

public class VictoryScreen : ScreenBase
{
    [Inject] private IGameService gameService;

    protected override void Awake()
    {
        base.Awake();

        GlobalServicesInstaller.DiContainer.Inject(this); // TODO: заделать дыру
    }

    public void Exit()
    {
        gameService?.Exit();
    }
}