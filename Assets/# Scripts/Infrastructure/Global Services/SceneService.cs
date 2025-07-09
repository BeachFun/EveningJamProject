using Core;
using Infrastructure.Abstactions;
using UnityEngine.SceneManagement;
using Zenject;

namespace Infrastructure
{
    /// <summary>
    /// Сервис перехода между сценами глобальных состояний
    /// <see cref="GlobalGameState.Gameplay"/> и <see cref="GlobalGameState.PreGame"/>
    /// </summary>
    public class SceneService : ServiceBase
    {
        [Inject] private GlobalStateService globalStateService;
        [Inject] private ISceneLoader sceneLoader;

        private string currentGameScene;


        #region [Методы] Инициализация и запуск

        public override void Startup()
        {
            sceneLoader.LoadSceneAsync(new()
            {
                SceneName = "GUI",
                Mode = LoadSceneMode.Additive
            });

            this.status.Value = LifecycleState.Started;
        }

        #endregion


        /// <summary>
        /// Переход в предигровую сцену (главное меню)
        /// </summary>
        public void GoToPreGame()
        {
            sceneLoader.UnloadSceneAsync(currentGameScene);

            sceneLoader.LoadSceneAsync(new()
            {
                SceneName = "PreGame",
                Mode = LoadSceneMode.Additive
            });

            currentGameScene = null;
        }

        /// <summary>
        /// Загрузка игры или определенного уровня
        /// </summary>
        public void GoToGameScene(string sceneName)
        {
            sceneLoader.UnloadSceneAsync("PreGame");
            sceneLoader.UnloadSceneAsync(sceneName);
            sceneLoader.LoadSceneAsync(new()
            {
                SceneName = sceneName,
                Mode = LoadSceneMode.Additive,
                IsShowLoadingScreen = true,
                RequireUserConfirmation = true
            });

            currentGameScene = sceneName;
        }
    }
}
