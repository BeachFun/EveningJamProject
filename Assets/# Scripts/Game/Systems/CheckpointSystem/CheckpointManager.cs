using R3;

namespace Gameplay
{
    public class CheckpointManager
    {
        private ReactiveProperty<Checkpoint> currentCheckpoint;

        public ReactiveProperty<Checkpoint> CurrentCheckpoint => currentCheckpoint;

        public void SwapCheckpoint(Checkpoint point)
        {
            currentCheckpoint.Value = point;
        }
    }
}
