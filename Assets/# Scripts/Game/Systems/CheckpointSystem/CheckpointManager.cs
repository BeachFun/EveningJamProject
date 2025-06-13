using UnityEngine;
using R3;

public class CheckpointManager
{
    private ReactiveProperty<Checkpoint> _currentCheckpoint;

    public ReactiveProperty<Checkpoint> CurrentCheckpoint => _currentCheckpoint;


    public void SwapCheckpoint(Checkpoint point)
    {
        _currentCheckpoint.Value = point;
    }
}
