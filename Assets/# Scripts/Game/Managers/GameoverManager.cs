using Core;
using Infrastructure;
using R3;
using Zenject;

public class GameoverManager : ManagerBase
{
    // поля для настройки условий победы или поражения

    [Inject] private UIService uiService;
    [Inject] private GlobalStateService gameStateService;

    private readonly ReactiveProperty<GameoverState> state = new();

    public ReadOnlyReactiveProperty<GameoverState> State => state.ToReadOnlyReactiveProperty();


    #region [Методы] Инициализация и запуск

    public override void Startup()
    {
        // Настройка реактивного слушания различных сервисов, чтобы выявить победу или поражение
    }

    #endregion


    public void Finish(bool isWin)
    {
        state.Value = isWin
            ? GameoverState.Win
            : GameoverState.Lose;

        gameStateService.ChangeGameState(GlobalGameState.GameOver);

        if (isWin)
            uiService?.OpenCanvas("VictoryScreen");
        else
            uiService?.OpenCanvas("GameoverScreen");
    }
}

public enum GameoverState
{
    None,
    Win,
    Lose
}
