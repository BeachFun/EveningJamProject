using Core;
using Infrastructure.Abstactions;
using UnityEngine.SceneManagement;
using Zenject;
using R3;

namespace Infrastructure
{
    public class GameplayService : ServiceBase, IGameService
    {
        [Inject] private GlobalStateService gameStateService;
        [Inject] private SceneService sceneService;
        [Inject] private InputService _inputService;


        #region [Методы] Инициализация и запуск

        public override void Startup()
        {
            _inputService.EscapeIsDown
                .Where(isDown => isDown)
                .Subscribe(x => SwitchGameState())
                .AddTo(this);

            this.status.Value = LifecycleState.Started;
        }

        #endregion


        public void Resume()
        {
            gameStateService.ChangeGameState(GlobalGameState.Gameplay);
        }

        public void Pause()
        {
            gameStateService.ChangeGameState(GlobalGameState.Paused);
        }

        public void Restart()
        {
            Scene currentScene = SceneManager.GetActiveScene();
            sceneService.GoToGameScene(currentScene.name);
        }

        public void Exit()
        {
            sceneService.GoToPreGame();
        }


        private void SwitchGameState()
        {
            if (gameStateService.CurrentGameState.CurrentValue == GlobalGameState.Gameplay)
            {
                Pause();
            }
            else if (gameStateService.CurrentGameState.CurrentValue == GlobalGameState.Paused)
            {
                Resume();
            }
        }
    }
}