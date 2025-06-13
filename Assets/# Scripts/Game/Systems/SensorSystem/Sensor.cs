namespace Game
{
    public abstract class Sensor
    {
        protected readonly SensorData data = new();

        public SensorData Data => data;


        /// <summary>
        /// Усилить сенсор
        /// </summary>
        public void Strengthen()
        {
            if (data.Level.CurrentValue >= data.MaxLevel.CurrentValue) return;
            data.Level.Value++;

            OnSensorStateUpdate();
        }

        /// <summary>
        /// Ослабить сенсор
        /// </summary>
        public void Weaken()
        {
            if (data.Level.CurrentValue <= 0) return;
            data.Level.Value--;

            OnSensorStateUpdate();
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
