using Infrastructure.Abstactions;
using R3;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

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

        GlobalServicesInstaller.DiContainer.Inject(this); // TODO: заделать дыру
    }

    private void Start()
    {
        gameoverManager.State
            .Subscribe(state =>
            {
                if (state == GameoverState.LoseHunger)
                {
                    background.sprite = zombieLosePoster;
                    Show(false);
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
