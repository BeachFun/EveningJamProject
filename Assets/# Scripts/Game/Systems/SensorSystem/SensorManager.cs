using Zenject;

namespace Game
{
    public class SensorManager
    {
        public SensorManager(int skillPoints)
        {
            this.skillPoints = skillPoints;
        }

        private int skillPoints;

        [Inject] private ZombieSensor zombieSensor;
        [Inject] private AuditorySensor auditorySensor;
        [Inject] private PowerSensor powerSensor;


        public void Strengthen(SensorType type)
        {
            GetSensor(type).Strengthen();
        }

        public void Weaken(SensorType type)
        {
            GetSensor(type).Weaken();
        }

        public void ResetSensors()
        {
            zombieSensor?.Reset();
            auditorySensor?.Reset();
            powerSensor?.Reset();
        }

        public void SetActive(SensorType type, bool isActive)
        {
            GetSensor(type).SetActive(isActive);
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
