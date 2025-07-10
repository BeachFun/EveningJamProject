namespace Gameplay
{
    /// <summary>
    /// Скилл зависемый от Sensor
    /// </summary>
    public abstract class SensorSkill : Skill
    {
        protected abstract void SensorStateUpdateHandler();
    }
}
