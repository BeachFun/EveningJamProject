using Infrastructure;
using Zenject;
using R3;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Game;

public class HUDCanvas : CanvasBase
{
    [Header("Binding")]
    [SerializeField] private TMP_Text textInteractTip;
    [SerializeField] private TMP_Text textSensorTip;
    [SerializeField] private Image imageCurrentSensor;
    [Header("Resources")]
    [SerializeField] private Sprite zombieSprite;
    [SerializeField] private Sprite auditorySprite;
    [SerializeField] private Sprite powerSprite;

    [Inject] private GlobalStateService gameStateService;
    [Inject] private Interactor Interactor;
    [Inject] private SensorManager sensorManager;

    private void Awake()
    {
        gameStateService.CurrentGameState
            .Subscribe(state => Show(state == GlobalGameState.Gameplay))
            .AddTo(this);

        Interactor.CurrentInteraction
            .Subscribe(OnInteractionUpdated)
            .AddTo(this);

        sensorManager.currentActiveSensor
            .Subscribe(OnActiveSensorUpdated)
            .AddTo(this);
    }

    private void Start()
    {
        textInteractTip.gameObject.SetActive(false);
        OnActiveSensorUpdated(sensorManager.currentActiveSensor.CurrentValue);
    }

    private void OnActiveSensorUpdated(SensorType type)
    {
        textSensorTip.gameObject.SetActive(type == SensorType.None);
        imageCurrentSensor.gameObject.SetActive(type != SensorType.None);

        imageCurrentSensor.sprite = type switch
        {
            SensorType.PowerSensor => powerSprite,
            SensorType.ZombieSensor => zombieSprite,
            SensorType.AuditorySensor => auditorySprite,
            _ => null
        };
    }

    private void OnInteractionUpdated(IInteraction interaction)
    {
        textInteractTip.gameObject.SetActive(interaction != null);

        if (interaction != null)
            textInteractTip.text = $"<color=grey>E</color> - {interaction.Hint}";
    }
}