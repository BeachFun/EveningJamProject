using Game;
using Zenject;

public class PowerInteraction : Interaction
{
    [Inject] private PowerSensor powerSensor;

    public override void Interact()
    {
        if (powerSensor.State.CurrentValue == PowerState.Strong)
        {
            base.Interact();
        }
    }
}