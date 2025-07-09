using Infrastructure.Abstactions;
using Presentation.Screens;
using UnityEngine;
using Zenject;
using Cysharp.Threading.Tasks;
using R3;

namespace Presentation.Canvases
{
    /// <summary>
    /// Отвечает за отображение пользовательского интерфейса во время загрузки сцен
    /// </summary>
    /// <remarks>
    /// Canvas активируется только при изменении состояния <see cref="ISceneLoader"/> 
    /// на <see cref="SceneLoaderState.VisibleLoading"/>.
    /// Подписывается на изменения состояния загрузчика сцен.
    /// </remarks>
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
}
