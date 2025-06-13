using R3;

namespace Game
{
    /// <summary>
    /// Сенсор в зависиомости от состояния позволяет видеть врагов через стены и пожирать врагов
    /// </summary>
    public class ZombieSensor : Sensor
    {
        public ZombieSensor()
        {
            data.IsLocked = new(false);
            data.Level = new(0);
            data.MaxLevel = new(2);
        }

        private ReactiveProperty<ZombieSensorState> state = new();

        public ReadOnlyReactiveProperty<ZombieSensorState> State => state.ToReadOnlyReactiveProperty();

        protected override void OnSensorStateUpdate()
        {
            if (data.IsLocked.CurrentValue)
            {
                state.Value = ZombieSensorState.Locked;
                return;
            }

            switch (data.Level.CurrentValue)
            {
                case 0: state.Value = ZombieSensorState.Disabled; break;
                case 1: state.Value = ZombieSensorState.Hunger; break;
                case 2: state.Value = ZombieSensorState.XRay; break;

                default: state.Value = ZombieSensorState.None; break;
            }
        }
    }

    public enum ZombieSensorState
    {
        None,
        Locked,
        Disabled,
        Hunger,
        XRay // + Hunger
    }
}
