using Zenject;
using R3;

namespace Gameplay
{
    public class SensorManager
    {
        // TODO: Доработать

        public SensorManager(int skillPoints)
        {
            this.skillPoints = skillPoints;
        }

        [Inject] private ZombieSensor zombieSensor;
        [Inject] private AuditorySensor auditorySensor;
        [Inject] private PowerSensor powerSensor;

        private int skillPoints;

        public ReactiveProperty<SensorType> currentActiveSensor = new();

        public void ResetSensors()
        {
            zombieSensor?.Reset();
            auditorySensor?.Reset();
            powerSensor?.Reset();

            currentActiveSensor.Value = SensorType.None;
        }

        public void Activate(SensorType type)
        {
            // Sensor sensor = GetSensor(type);

            // Если уже активирован навык, то повторно активировать другой навык не получится
            // if (currentActiveSensor.CurrentValue != SensorType.None) return;

            switch (type)
            {
                case SensorType.AuditorySensor:
                    auditorySensor.State.Value = AuditorySensorState.Heared;
                    // (sensor as AuditorySensor).State.Value = AuditorySensorState.Heared;
                    break;
                case SensorType.PowerSensor:
                    powerSensor.State.Value = PowerState.Strong;
                    // (sensor as PowerSensor).State.Value = PowerState.Strong;
                    break;
                case SensorType.ZombieSensor:
                    zombieSensor.State.Value = ZombieSensorState.XRay;
                    // (sensor as ZombieSensor).State.Value = ZombieSensorState.XRay;
                    break;
            }
            currentActiveSensor.Value = type;
        }

        private Sensor GetSensor(SensorType type)
        {
            return type switch
            {
                SensorType.PowerSensor => powerSensor,
                SensorType.ZombieSensor => zombieSensor,
                SensorType.AuditorySensor => auditorySensor,
                _ => null
            };
        }
    }

    public enum SensorType
    {
        None,
        ZombieSensor,
        AuditorySensor,
        PowerSensor
    }
}
