using Core;
using Infrastructure.Abstactions;
using UnityEngine.SceneManagement;
using Zenject;
using R3;

namespace Infrastructure
{
    public class GameplayService : ServiceBase, IGameService
    {
        [Inject] private GameStateService gameStateService;
        [Inject] private SceneService sceneService;
        [Inject] private InputService _inputService;

        private GameState stateBeforePause = GameState.FreeRoam;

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
            gameStateService.ChangeGameState(stateBeforePause);
        }

        public void Pause()
        {
            stateBeforePause = gameStateService.CurrentGameState.CurrentValue;
            gameStateService.ChangeGameState(GameState.Paused);
        }

        public void Restart()
        {
            sceneService.GoToGameScene("Game");
        }

        public void Exit()
        {
            sceneService.GoToPreGame();
        }


        private void SwitchGameState()
        {
            if (gameStateService.CurrentGameState.CurrentValue == GameState.Paused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
}