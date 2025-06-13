using Zenject;

public class GameManagersInstaller : MonoInstaller
{
    public static DiContainer DiContainer;

    public override void InstallBindings()
    {
        DiContainer = Container;

        Container.Bind<CheckpointManager>().FromNew().AsSingle().NonLazy();
        Container.Bind<GameoverManager>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<PlayerManager>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<TimeManager>().FromComponentInHierarchy().AsSingle().NonLazy();
    }
}
