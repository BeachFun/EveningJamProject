using Infrastructure;
using Infrastructure.Abstactions;
using Zenject;

/// <summary>
/// Предназначен для регистрации локальных/игровых сервисов и их зависимостей в DI-контейнере
/// во время инициализации сцены игры
/// </summary>
public class GameServicesInstaller : MonoInstaller
{
    public static DiContainer DiContainer { get; private set; } // TODO: Заделать дыру

    public override void InstallBindings()
    {
        DiContainer = Container;

        Container.Bind<MouseLockService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<GameStateService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<IGameService>().To<GameplayService>().FromComponentInHierarchy().AsSingle().NonLazy();
    }
}