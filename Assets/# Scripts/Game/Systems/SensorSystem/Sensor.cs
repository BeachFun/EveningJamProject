namespace Gameplay
{
    public abstract class Sensor
    {
        protected readonly SensorData data = new();

        public SensorData Data => data;


        /// <summary>
        /// Усилить сенсор
        /// </summary>
        public bool Strengthen()
        {
            if (data.Level.CurrentValue >= data.MaxLevel.CurrentValue) return false;
            data.Level.Value++;

            OnSensorStateUpdate();

            return true;
        }

        /// <summary>
        /// Ослабить сенсор
        /// </summary>
        public bool Weaken()
        {
            if (data.Level.CurrentValue <= 0) return false;
            data.Level.Value--;

            OnSensorStateUpdate();
            return true;
        }

        /// <summary>
        /// Сбрасывает уровень сенсора на 0
        /// </summary>
        public void Reset()
        {
            data.Level.Value = 0;

            OnSensorStateUpdate();
        }

        /// <summary>
        /// Включить/Отключить сенсор
        /// </summary>
        public void SetActive(bool isActive)
        {
            data.IsLocked.Value = !isActive;

            OnSensorStateUpdate();
        }


        /// <summary>
        /// Настройка сенсора после изменения состояния сенсора
        /// </summary>
        protected abstract void OnSensorStateUpdate();
    }
}
