using Infrastructure.Abstactions;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using R3;
using Cysharp.Threading.Tasks;

namespace Infrastructure
{
    /// <summary>
    /// Предназначен для ассинхронной загрузки/выгрузки сцен с возможностью индикации загрузки
    /// </summary>
    public class SceneLoader : ISceneLoader
    {
        [Inject] private GlobalStateService stateService;

        private readonly ReactiveProperty<SceneLoaderState> state = new();
        private readonly ReactiveProperty<float> progress = new();

        private AsyncOperation currentLoadOp;
        private bool requireConfirmation;

        public ReadOnlyReactiveProperty<SceneLoaderState> State => state.ToReadOnlyReactiveProperty();
        public ReadOnlyReactiveProperty<float> Progress => progress.ToReadOnlyReactiveProperty();


        public async UniTask UnloadSceneAsync(string sceneName)
        {
            // TODO: Можно улучшить, чтобы был экран выгрузки сцены, если сцена нагруженная
            if (string.IsNullOrEmpty(sceneName)) return;

            try
            {
                await SceneManager.UnloadSceneAsync(sceneName);
            }
            catch { }
        }

        public async UniTask LoadSceneAsync(SceneLoadData data)
        {
            requireConfirmation = data.IsShowLoadingScreen 
                ? data.RequireUserConfirmation
                : false;

            // Загрузка экрана загрузки
            if (data.IsShowLoadingScreen)
            {
                state.Value = SceneLoaderState.VisibleLoading;
                await SceneManager.LoadSceneAsync("Loading", LoadSceneMode.Additive);
                await UniTask.Yield(PlayerLoopTiming.PostLateUpdate);
            }
            else
            {
                state.Value = SceneLoaderState.BackgroundLoading;
            }

            // Основная загрузка сцены
            currentLoadOp = SceneManager.LoadSceneAsync(data.SceneName, data.Mode);
            currentLoadOp.allowSceneActivation = false;

            // Обновление прогресса
            while (currentLoadOp.progress < 0.9f)
            {
                progress.Value = currentLoadOp.progress;
                await UniTask.Yield();
            }
            progress.Value = 1f;

            // Обработка подтверждения, ожидать ли подтверждения или отключиться
            if (!requireConfirmation)
            {
                currentLoadOp.allowSceneActivation = true;

                await currentLoadOp;
                if (data.IsShowLoadingScreen)
                    await SceneManager.UnloadSceneAsync("Loading");

                state.Value = SceneLoaderState.Idle;
                progress.Value = 0f;
            }
            else
            {
                state.Value = SceneLoaderState.AwaitingConfirmation;
            }
        }

        public async UniTask ConfirmActivation()
        {
            if (!requireConfirmation || currentLoadOp == null)
                return;

            currentLoadOp.allowSceneActivation = true;

            await currentLoadOp;
            await SceneManager.UnloadSceneAsync("Loading");

            state.Value = SceneLoaderState.Idle;
            progress.Value = 0f;
        }
    }

    public struct SceneLoadData
    {
        public string SceneName { get; set; }
        public LoadSceneMode Mode { get; set; }
        /// <summary>
        /// Нужно ли показывать экран загружки
        /// </summary>
        public bool IsShowLoadingScreen { get; set; }
        /// <summary>
        /// Нужно ли подтвержение пользователя (Нажмите любую клавишу, чтобы продолжить)
        /// </summary>
        public bool RequireUserConfirmation { get; set; }
    }
}
