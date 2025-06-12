using Infrastructure;
using Infrastructure.Abstactions;
using UnityEngine;
using Zenject;
using R3;

public class PauseMenuControllerUI : MonoBehaviour
{
    [Inject] private IGameService gameService;
    [Inject] private GlobalStateService stateService;
    [Inject] private GameoverManager _gameoverManager;
    [Inject] private UIService _uiService;

    private bool _lock;

    private void Awake()
    {
        if (stateService is null || _uiService is null)
        {
            GameManagersInstaller.DiContainer.Inject(this);
        }

        stateService.CurrentGameState
            .Subscribe(OnGameStateChangedHandler)
            .AddTo(this);

        _gameoverManager.State
            .Where(x => x != GameoverState.None)
            .Subscribe((x) =>
            {
                _lock = true;
                Hide();
            })
            .AddTo(this);
    }


    public void Show()
    {
        this.gameObject.SetActive(true);
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }


    public void Resume()
    {
        gameService?.Resume();
    }

    public void RestartCurrentScene()
    {
        gameService?.Restart();
    }

    public void Exit()
    {
        gameService?.Exit();
    }


    private void OnGameStateChangedHandler(GlobalGameState state)
    {
        if (_lock) return;

        if (state == GlobalGameState.Paused)
        {
            Show();
        }
        else
        {
            Hide();
        }
    }
}
