using Zenject;

namespace Gameplay
{
    public class PowerInteraction : SingleStateInteraction
    {
        [Inject] private PowerSensor powerSensor;

        private void Awake()
        {
            GameManagersInstaller.DiContainer.Inject(this); // TODO: Заделать дыру
        }

        public override void Interact()
        {
            if (powerSensor.State.CurrentValue == PowerState.Strong)
            {
                base.Interact();
            }
        }
    }
}
