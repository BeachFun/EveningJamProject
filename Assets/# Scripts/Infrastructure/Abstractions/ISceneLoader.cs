using Cysharp.Threading.Tasks;
using R3;

namespace Infrastructure.Abstactions
{
    public interface ISceneLoader
    {
        ReadOnlyReactiveProperty<SceneLoaderState> State { get; }
        ReadOnlyReactiveProperty<float> Progress { get; }

        /// <summary>
        /// Запускает выгрузку сцены.
        /// </summary>
        public UniTask UnloadSceneAsync(string sceneName);
        /// <summary>
        /// Запускает загрузку сцены. Если requireUserConfirmation = true — ждёт вызова ConfirmActivation().
        /// </summary>
        public UniTask LoadSceneAsync(SceneLoadData data);
        /// <summary>
        /// Подтверждает завершение загрузки и активирует сцену.
        /// </summary>
        public UniTask ConfirmActivation();
    }

    /// <summary>
    /// Состояние загрузчика сцен
    /// </summary>
    public enum SceneLoaderState
    {
        /// <summary>
        /// Бездействие 
        /// </summary>
        Idle,
        /// <summary>
        /// Фоновая загрузка
        /// </summary>
        BackgroundLoading,
        /// <summary>
        /// Видимая загрузка
        /// </summary>
        VisibleLoading,
        /// <summary>
        /// Ожидает подтверждения
        /// </summary>
        AwaitingConfirmation
    }
}
