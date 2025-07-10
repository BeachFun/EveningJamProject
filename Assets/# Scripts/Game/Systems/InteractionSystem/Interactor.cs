using Infrastructure;
using Gameplay.Abstaction;
using UnityEngine;
using Zenject;
using R3;

namespace Gameplay
{
    public class Interactor : MonoBehaviour
    {
        [Inject] private InputService inputService;
        [Inject] private GlobalStateService globalStateService;
        [Inject] private GameStateService gameStateService;

        private ReactiveProperty<IInteraction> currentInteraction = new();

        public ReadOnlyReactiveProperty<IInteraction> CurrentInteraction
            => currentInteraction.ToReadOnlyReactiveProperty();


        private void Awake()
        {
            inputService.Interact += Interact;
        }

        private void OnDestroy()
        {
            inputService.Interact -= Interact;
        }

        public void ChangeInteraction(IInteraction newInteraction)
        {
            if (currentInteraction.CurrentValue == newInteraction) return;

            if (currentInteraction.CurrentValue != null)
            {
                currentInteraction.CurrentValue.SetHighlight(false);
            }

            currentInteraction.Value = newInteraction;

            if (currentInteraction.CurrentValue != null)
            {
                currentInteraction.CurrentValue.SetHighlight(true);
            }
        }

        private void Interact()
        {
            if (currentInteraction != null &&
                globalStateService.CurrentGameState.CurrentValue == GlobalGameState.Gameplay &&
                gameStateService.CurrentGameState.CurrentValue == GameState.FreeRoam)
            {
                currentInteraction.CurrentValue.Interact();
                currentInteraction.Value = null;
            }
        }
    }
}
