using Zenject;
using Infrastructure;
using Infrastructure.Abstactions;

public class GlobalServicesInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        // Low Level
        Container.Bind<ISceneLoader>().To<SceneLoader>().FromNew().AsSingle().NonLazy();

        // High Level
        Container.Bind<SceneService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<InputService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<SettingService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<UIService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<AudioService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<GlobalStateService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<IGameService>().To<GameplayService>().FromComponentInHierarchy().AsSingle().NonLazy();
    }
}