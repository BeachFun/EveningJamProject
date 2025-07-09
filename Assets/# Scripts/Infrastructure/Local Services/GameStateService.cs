using Core;
using UnityEngine;
using R3;
using VInspector;

namespace Infrastructure
{
    public class GameStateService : ServiceBase
    {
        [ShowInInspector]
        private readonly ReactiveProperty<GameState> gameState = new();

        public ReadOnlyReactiveProperty<GameState> CurrentGameState => gameState.ToReadOnlyReactiveProperty();

        public static GameStateService Instance { get; private set; } // TODO: Заделать дыру


        #region [Методы] Инициализация и запуск

        public override void Startup()
        {
            gameState.Subscribe(GameStateChangedHandler).AddTo(this);
            this.status.Value = LifecycleState.Started;

            Instance = this;
        }

        private void Start()
        {
            gameState.Value = GameState.FreeRoam; // TODO: временное решение
        }

        private void OnDestroy()
        {
            Instance = null;
        }

        #endregion


        public void ChangeGameState(GameState state)
        {
            gameState.Value = state;
        }

        private void GameStateChangedHandler(GameState state)
        {
            Debug.Log($"[{nameof(GameStateService)}] Game state changed to <b>{state}</b>");
        }
    }

    /// <summary>
    /// Перечисление игровых состояний
    /// </summary>
    /// <remarks>
    /// Для введения нового состояния в игру, следует добавлять состояния в перечисления для
    /// реализации дальнейшей логики
    /// </remarks>
    public enum GameState
    {
        None,
        FreeRoam,
        SensorAdaptive,
        Arcade,
        Paused,
        Dialogue,
        Cinematic,
        GameOver
    }
}