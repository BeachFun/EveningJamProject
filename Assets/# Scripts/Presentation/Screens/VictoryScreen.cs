using Infrastructure.Abstactions;
using Gameplay;
using Zenject;
using R3;

namespace Presentation.Screens
{
    /// <summary>
    /// Отвечает за отображение пользовательского интерфейса экрана выигрыша
    /// </summary>
    /// <remarks>
    /// Является самостоятельным и включается при изменении состояния игры
    /// на <see cref="GameState.Win"/>.
    /// Зависит от <see cref="IGameService"/> и <see cref="GameoverManager"/>
    /// </remarks>
    public class VictoryScreen : ScreenBase
    {
        [Inject] private IGameService gameService;
        [Inject] private GameoverManager gameoverManager;

        protected override void Awake()
        {
            base.Awake();

            GameServicesInstaller.DiContainer.Inject(this); // TODO: заделать дыру

            gameoverManager.State
                .Subscribe(state =>
                {
                    if (state == GameoverState.Win) Show(true);
                })
                .AddTo(this);
        }

        public void Exit()
        {
            gameService?.Exit();
        }
    }
}
