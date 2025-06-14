using Infrastructure;
using Zenject;

public class GameServicesInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<MouseLockService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<GameStateService>().FromComponentInHierarchy().AsSingle().NonLazy();
    }
}