using Infrastructure.Abstactions;
using UnityEngine;
using R3;
using Zenject;
using Cysharp.Threading.Tasks;

/// <summary>
/// Менеджер управления отображением загрузки на сцене Loading
/// </summary>
public class LoadingSceneCanvas : CanvasBase
{
    [Header("Bindings")]
    [SerializeField] private LoadingScreen screen;

    [Inject] private ISceneLoader sceneLoader;

    private void Awake()
    {
        sceneLoader.State
            .Where(x => x == SceneLoaderState.VisibleLoading)
            .Subscribe(x => screen.Show(true))
            .AddTo(this);

        sceneLoader.State
            .Where(x => x == SceneLoaderState.Idle)
            .Subscribe(x => screen.Show(false))
            .AddTo(this);

        sceneLoader.State
            .Where(x => x == SceneLoaderState.AwaitingConfirmation)
            .Subscribe(x => ConfirmShow())
            .AddTo(this);

        sceneLoader.Progress
            .Subscribe(screen.UpdateData)
            .AddTo(this);
    }

    private void ConfirmShow()
    {
        screen.ShowConfirmLabel(true);
        WaitForAnyKey(sceneLoader).Forget();
    }

    public static async UniTaskVoid WaitForAnyKey(ISceneLoader loader)
    {
        await UniTask.WaitUntil(() => Input.anyKeyDown);
        loader.ConfirmActivation().Forget();
    }
}