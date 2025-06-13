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

        private ReactiveProperty<PowerSensorState> state = new();

        public ReadOnlyReactiveProperty<PowerSensorState> Sate => state.ToReadOnlyReactiveProperty();

        protected override void OnSensorStateUpdate()
        {
            if (data.IsLocked.CurrentValue)
            {
                state.Value = PowerSensorState.Locked;
                return;
            }

            switch (data.Level.CurrentValue)
            {
                case 0: state.Value = PowerSensorState.Weak; break;
                case 1: state.Value = PowerSensorState.Medium; break;
                case 2: state.Value = PowerSensorState.Strong; break;

                default: state.Value = PowerSensorState.None; break;
            }
        }
    }

    public enum PowerSensorState
    {
        None,
        Locked,
        Weak,
        Medium,
        Strong
    }
}
