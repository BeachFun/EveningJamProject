using Infrastructure.Abstactions;
using Gameplay;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using R3;

namespace Presentation.Screens
{
    /// <summary>
    /// Отвечает за отображение пользовательского интерфейса экрана проигрыша
    /// </summary>
    /// <remarks>
    /// Является самостоятельным и включается при изменении состояния игры
    /// на <see cref="GameState.LoseHunger"/> или <see cref="GameState.LoseDetected"/>.
    /// Зависит от <see cref="IGameService"/> и <see cref="GameoverManager"/>
    /// </remarks>
    public class GameoverScreen : ScreenBase
    {
        [Header("References")]
        [SerializeField] private Sprite zombieLosePoster;
        [SerializeField] private Sprite zombieFoundPoster;
        [Header("Bindings")]
        [SerializeField] private Image background;

        [Inject] private IGameService gameService;
        [Inject] private GameoverManager gameoverManager;

        protected override void Awake()
        {
            base.Awake();

            GameServicesInstaller.DiContainer.Inject(this); // TODO: заделать дыру

            gameoverManager.State
                .Subscribe(state =>
                {
                    if (state == GameoverState.LoseHunger)
                    {
                        background.sprite = zombieLosePoster;
                        Show(true);
                    }
                    if (state == GameoverState.LoseDetected)
                    {
                        background.sprite = zombieFoundPoster;
                        Show(true);
                    }
                })
                .AddTo(this);
        }

        public void Restart()
        {
            gameService?.Restart();
        }

        public void Exit()
        {
            gameService?.Exit();
        }
    }
}
