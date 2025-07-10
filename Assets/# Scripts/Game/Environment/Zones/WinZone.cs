using Zenject;

namespace Gameplay
{
    public class WinZone : TriggerZone
    {
        [Inject] private GameoverManager gameoverManager;

        private void Awake()
        {
            GameManagersInstaller.DiContainer.Inject(this);

            actionOnEnter.AddListener(Win);
        }

        private void OnDestroy()
        {
            actionOnEnter.RemoveListener(Win);
        }

        private void Win()
        {
            gameoverManager.Finish(GameoverState.Win);
        }
    }
}
