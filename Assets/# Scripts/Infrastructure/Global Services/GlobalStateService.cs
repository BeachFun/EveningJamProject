using Core;
using UnityEngine;
using R3;
using VInspector;

namespace Infrastructure
{
    /// <summary>
    /// Сервис, предназначенный для изменния глобального состояния
    /// </summary>
    /// <remarks>
    /// На изменения значения можно подписаться
    /// </remarks>
    public class GlobalStateService : ServiceBase
    {
        [ShowInInspector]
        private readonly ReactiveProperty<GlobalGameState> _gameState = new();

        public ReadOnlyReactiveProperty<GlobalGameState> CurrentGameState => _gameState.ToReadOnlyReactiveProperty();


        #region [Методы] Инициализация и запуск

        public override void Startup()
        {
            _gameState.Subscribe(OnGameStateChanged).AddTo(this);
            this.status.Value = LifecycleState.Started;
        }

        #endregion


        public void ChangeGameState(GlobalGameState state)
        {
            _gameState.Value = state;
        }

        private void OnGameStateChanged(GlobalGameState state)
        {
            Debug.Log($"[{nameof(GlobalStateService)}] Global state changed to <b>{state}</b>");
        }
    }

    public enum GlobalGameState
    {
        None,
        Bootstrap,
        PreGame, // main menu
        Loading,
        Gameplay
    }
}
