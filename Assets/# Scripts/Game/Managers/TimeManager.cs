using Core;
using Infrastructure;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;
using R3;

namespace Gameplay
{
    public class TimeManager : ManagerBase
    {
        [FormerlySerializedAs("_elapsedTime")]
        [SerializeField] private ReactiveProperty<float> elapsedTime = new();

        [Inject] private GameStateService gameStateService;

        public ReactiveProperty<float> ElapsedTime => elapsedTime;
        public bool IsPaused { get; private set; }


        #region [Методы] Инициализация и запуск

        public override void Startup()
        {
            gameStateService.CurrentGameState
                .Where(x => x == GameState.Paused)
                .Subscribe(x => Pause());

            gameStateService.CurrentGameState
                .Where(x => x == GameState.FreeRoam)
                .Subscribe(x => Resume());

            this.status.Value = LifecycleState.Started;
        }

        #endregion


        private void FixedUpdate()
        {
            if (!IsPaused)
            {
                elapsedTime.Value += Time.fixedDeltaTime;
            }
        }

        public void Pause()
        {
            IsPaused = true;
            Time.timeScale = 0f;
        }

        public void Resume()
        {
            IsPaused = false;
            Time.timeScale = 1f;
        }
    }
}
