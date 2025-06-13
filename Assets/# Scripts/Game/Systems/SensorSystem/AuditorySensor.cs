using R3;

namespace Game
{
    public class AuditorySensor : Sensor
    {
        public AuditorySensor()
        {
            data.IsLocked = new(false);
            data.Level = new(0);
            data.MaxLevel = new(2);
        }

        private ReactiveProperty<AuditorySensorState> state = new();

        public ReadOnlyReactiveProperty<AuditorySensorState> State => state.ToReadOnlyReactiveProperty();

        protected override void OnSensorStateUpdate()
        {
            if (data.IsLocked.CurrentValue)
            {
                state.Value = AuditorySensorState.Locked;
                return;
            }

            switch (data.Level.CurrentValue)
            {
                case 0: state.Value = AuditorySensorState.Disabled; break;
                case 1: state.Value = AuditorySensorState.Deaf; break;
                case 2: state.Value = AuditorySensorState.Heared; break;

                default: state.Value = AuditorySensorState.None; break;
            }
        }
    }

    public enum AuditorySensorState
    {
        None,
        Locked,
        Disabled,
        Deaf,
        Heared
    }
}
