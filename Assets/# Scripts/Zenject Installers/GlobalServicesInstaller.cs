using Zenject;
using Infrastructure;
using Infrastructure.Abstactions;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Предназначен для регистрации глобальных сервисов и их зависимостей в DI-контейнере
/// при запуске игры
/// </summary>
public class GlobalServicesInstaller : MonoInstaller
{
    [SerializeField] private AudioMixer mixer;

    public static DiContainer DiContainer { get; private set; } // TODO: Заделать дыру

    public override void InstallBindings()
    {
        DiContainer = Container;

        Container.Bind<AudioMixer>().FromInstance(mixer).AsSingle().NonLazy();

        // Low Level
        Container.Bind<ISceneLoader>().To<SceneLoader>().FromNew().AsSingle().NonLazy();

        // High Level
        Container.Bind<SceneService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<InputService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<SettingService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<UIService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<AudioService>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<GlobalStateService>().FromComponentInHierarchy().AsSingle().NonLazy();
    }
}