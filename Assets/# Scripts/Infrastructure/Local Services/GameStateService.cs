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


        #region [Методы] Инициализация и запуск

        public override void Startup()
        {
            gameState.Subscribe(OnGameStateChanged).AddTo(this);
            this.status.Value = LifecycleState.Started;
        }

        private void Start()
        {
            gameState.Value = GameState.FreeRoam; // TODO: временное решение
        }

        #endregion


        public void ChangeGameState(GameState state)
        {
            gameState.Value = state;
        }

        private void OnGameStateChanged(GameState state)
        {
            Debug.Log($"[{nameof(GameStateService)}] Game state changed to <b>{state}</b>");
        }

    }

    public enum GameState
    {
        None,
        FreeRoam,
        Dialogue,
        Cinematic
    }
}