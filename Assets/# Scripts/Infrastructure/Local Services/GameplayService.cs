using Core;
using Infrastructure.Abstactions;
using Zenject;
using R3;

namespace Infrastructure
{
    /// <summary>
    /// Локальный сервис для управления состоянием игры во время игры
    /// </summary>
    public class GameplayService : ServiceBase, IGameService
    {
        [Inject] private GameStateService gameStateService;
        [Inject] private SceneService sceneService;
        [Inject] private InputService _inputService;

        private GameState stateBeforePause = GameState.FreeRoam;
        private GameState stateBeforeSensors = GameState.FreeRoam;


        #region [Методы] Инициализация и запуск

        public override void Startup()
        {
            _inputService.EscapeIsDown
                .Where(isDown => isDown)
                .Subscribe(x => SwitchGameState())
                .AddTo(this);

            _inputService.Sensors += SwitchSensorState;

            this.status.Value = LifecycleState.Started;
        }

        private void OnDestroy()
        {
            _inputService.Sensors -= SwitchSensorState;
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

        private void SwitchSensorState()
        {
            if (gameStateService.CurrentGameState.CurrentValue == GameState.SensorAdaptive)
            {
                gameStateService.ChangeGameState(stateBeforeSensors);
            }
            else
            {
                stateBeforeSensors = gameStateService.CurrentGameState.CurrentValue;
                gameStateService.ChangeGameState(GameState.SensorAdaptive);
            }
        }
    }
}
