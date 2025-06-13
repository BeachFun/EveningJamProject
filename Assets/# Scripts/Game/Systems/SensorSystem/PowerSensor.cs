using R3;

namespace Game
{
    public class PowerSensor : Sensor
    {
        public PowerSensor()
        {
            data.IsLocked = new(false);
            data.Level = new(0);
            data.MaxLevel = new(2);
        }

        private ReactiveProperty<PowerState> state = new();

        public ReadOnlyReactiveProperty<PowerState> State => state.ToReadOnlyReactiveProperty();

        protected override void OnSensorStateUpdate()
        {
            if (data.IsLocked.CurrentValue)
            {
                state.Value = PowerState.Locked;
                return;
            }

            switch (data.Level.CurrentValue)
            {
                case 0: state.Value = PowerState.Weak; break;
                case 1: state.Value = PowerState.Medium; break;
                case 2: state.Value = PowerState.Strong; break;

                default: state.Value = PowerState.None; break;
            }
        }
    }

    public enum PowerState
    {
        None,
        Locked,
        Weak,
        Medium,
        Strong
    }
}
