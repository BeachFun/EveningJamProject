using Core;
using Infrastructure;
using UnityEngine;
using Zenject;
using R3;

namespace Gameplay
{
    public class GameoverManager : ManagerBase
    {
        // поля для настройки условий победы или поражения

        [Inject] private GameStateService gameStateService;

        private readonly ReactiveProperty<GameoverState> state = new();

        public ReadOnlyReactiveProperty<GameoverState> State => state.ToReadOnlyReactiveProperty();


        #region [Методы] Инициализация и запуск

        public override void Startup()
        {
            // Настройка реактивного слушания различных сервисов, чтобы выявить победу или поражение
        }

        #endregion


        public void Finish(GameoverState state)
        {
            this.state.Value = state;

            gameStateService.ChangeGameState(GameState.GameOver);
        }

        [ContextMenu("Выиграть - Сбежать")]
        public void Win() => Finish(GameoverState.Win);
        [ContextMenu("Проиграть - Люди зааметили")]
        public void LoseDetected() => Finish(GameoverState.LoseDetected);
        [ContextMenu("Проиграть - Зомби победил")]
        public void LoseHunger() => Finish(GameoverState.LoseHunger);
    }

    public enum GameoverState
    {
        None,
        Win,
        LoseHunger,
        LoseDetected
    }
}
