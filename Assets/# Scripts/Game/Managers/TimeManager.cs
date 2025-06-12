using UnityEngine;
using R3;
using Core;
using Zenject;
using Infrastructure;

public class TimeManager : ManagerBase
{
    [SerializeField] private ReactiveProperty<float> _elapsedTime = new();

    [Inject] private GlobalStateService globalStateService;

    public ReactiveProperty<float> ElapsedTime => _elapsedTime;
    public bool IsPaused { get; private set; }


    #region [Методы] Инициализация и запуск

    public override void Startup()
    {
        globalStateService.CurrentGameState
            .Where(x => x == GlobalGameState.Paused)
            .Subscribe(x => Pause());

        globalStateService.CurrentGameState
            .Where(x => x == GlobalGameState.Gameplay)
            .Subscribe (x => Resume());

        this.status.Value = LifecycleState.Started;
    }

    #endregion


    private void FixedUpdate()
    {
        if (!IsPaused)
        {
            _elapsedTime.Value += Time.fixedDeltaTime;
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
