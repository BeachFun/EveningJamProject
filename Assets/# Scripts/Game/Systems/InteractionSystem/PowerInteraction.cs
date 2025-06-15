using Game;
using Zenject;

public class PowerInteraction : Interaction
{
    [Inject] private PowerSensor powerSensor;

    private void Awake()
    {
        GameManagersInstaller.DiContainer.Inject(this);
    }

    public override void Interact()
    {
        if (powerSensor.State.CurrentValue == PowerState.Strong)
        {
            base.Interact();
        }
    }
}