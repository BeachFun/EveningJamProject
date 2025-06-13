using R3;

namespace Game
{
    public class SensorData
    {
        public ReactiveProperty<bool> IsLocked;
        public ReactiveProperty<int> Level;
        public ReactiveProperty<int> MaxLevel;
    }
}
