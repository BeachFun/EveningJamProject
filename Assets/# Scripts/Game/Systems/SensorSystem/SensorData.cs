using R3;

namespace Gameplay
{
    public class SensorData
    {
        public ReactiveProperty<bool> IsLocked;
        public ReactiveProperty<int> Level;
        public ReactiveProperty<int> MaxLevel;
    }
}
