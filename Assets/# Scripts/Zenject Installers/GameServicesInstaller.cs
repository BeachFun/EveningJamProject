using Infrastructure;
using Infrastructure.Abstactions;
using Zenject;

public class GameServicesInstaller : MonoInstaller
{
    public static DiContainer DiContainer { get; private set; }

    public override void InstallBindings()
    {
        DiContainer = Container;

        Container.Bind<MouseLockService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<GameStateService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<IGameService>().To<GameplayService>().FromComponentInHierarchy().AsSingle().NonLazy();
    }
}