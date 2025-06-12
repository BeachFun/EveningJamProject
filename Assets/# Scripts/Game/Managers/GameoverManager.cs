using Core;
using Infrastructure;
using R3;
using Zenject;

public class GameoverManager : ManagerBase
{
    // поля для настройки условий победы или поражения

    [Inject] private UIService uiService;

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