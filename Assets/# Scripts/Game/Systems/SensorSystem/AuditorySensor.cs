using R3;

namespace Gameplay
{
    public class AuditorySensor : Sensor
    {
        public AuditorySensor()
        {
            data.IsLocked = new(false);
            data.Level = new(0);
            data.MaxLevel = new(1);
        }

        private ReactiveProperty<AuditorySensorState> state = new();

        public ReactiveProperty<AuditorySensorState> State => state;

        protected override void SensorStateUpdateHandler()
        {
            if (data.IsLocked.CurrentValue)
            {
                state.Value = AuditorySensorState.Locked;
                return;
            }

            switch (data.Level.CurrentValue)
            {
                case 0: state.Value = AuditorySensorState.Disabled; break;
                case 1: state.Value = AuditorySensorState.Heared; break;

                default: state.Value = AuditorySensorState.None; break;
            }
        }
    }

    public enum AuditorySensorState
    {
        None,
        Locked,
        Disabled,
        Heared
    }
}
