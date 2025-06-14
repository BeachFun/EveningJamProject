using Infrastructure;
using Zenject;
using R3;
using UnityEngine;
using TMPro;

public class HUDCanvas : CanvasBase
{
    [Header("Binding")]
    [SerializeField] private TMP_Text textInteractTip;

    [Inject] private GlobalStateService gameStateService;
    [Inject] private Interactor Interactor;

    private void Awake()
    {
        gameStateService.CurrentGameState
            .Subscribe(state => Show(state == GlobalGameState.Gameplay))
            .AddTo(this);

        Interactor.CurrentInteraction
            .Subscribe(x => textInteractTip.gameObject.SetActive(x != null))
            .AddTo(this);
    }

    private void Start()
    {
        textInteractTip.gameObject.SetActive(false);
    }
}