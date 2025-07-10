using Core.Gameplay;
using UnityEngine;
using Zenject;

namespace Gameplay
{
    public class GameoverTrigger : MonoBehaviour, IActivatable
    {
        [Header("Settings")]
        [SerializeField] private GameoverState state;

        [Inject] private GameoverManager gameoverManager;

        private void Awake()
        {
            GameManagersInstaller.DiContainer.Inject(this);
        }

        public void Activate()
        {
            if (gameObject.activeSelf)
                gameoverManager.Finish(state);
        }
    }
}
