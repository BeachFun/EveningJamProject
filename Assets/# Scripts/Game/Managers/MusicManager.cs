using UnityEngine;
using R3;
using Core;
using Zenject;
using Infrastructure;

public class MusicManager : ManagerBase
{
    [Header("Bindings")]
    [SerializeField] private AudioSource audioSource;

    [Inject] private GameStateService stateService;

    public override void Startup()
    {
        stateService.CurrentGameState
            .Where(state => state == GameState.Paused)
            .Subscribe(x => audioSource.mute = true)
            .AddTo(this);

        stateService.CurrentGameState
            .Where(state => state != GameState.Paused)
            .Subscribe(x => audioSource.mute = false)
            .AddTo(this);
    }
}