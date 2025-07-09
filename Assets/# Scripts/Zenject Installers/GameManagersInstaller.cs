using Gameplay;
using Zenject;

/// <summary>
/// Предназначен для регистрации игровых систем и их зависимостей в DI-контейнере
/// во время инициализации сцены игры
/// </summary>
public class GameManagersInstaller : MonoInstaller
{
    public static DiContainer DiContainer { get; private set; } // TODO: Заделать дыру

    public override void InstallBindings()
    {
        DiContainer = Container;

        // Managers
        Container.Bind<CheckpointManager>().FromNew().AsSingle().NonLazy();
        Container.Bind<GameoverManager>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<PlayerManager>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<TimeManager>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<MusicManager>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<ArcadeManager>().FromComponentInHierarchy().AsSingle().NonLazy();

        // Sensor System
        Container.Bind<SensorManager>().AsSingle().WithArguments<int>(3).NonLazy();
        Container.Bind<PowerSensor>().AsSingle().NonLazy();
        Container.Bind<AuditorySensor>().AsSingle().NonLazy();
        Container.Bind<ZombieSensor>().AsSingle().NonLazy();

        // Interaction System
        Container.Bind<Interactor>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<InteractionDetector>().FromComponentInHierarchy().AsSingle().NonLazy();
    }
}
