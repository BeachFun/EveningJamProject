using Infrastructure;
using Gameplay;
using Gameplay.Abstaction;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using R3;
using TMPro;

namespace Presentation.Canvases
{
    /// <summary>
    /// Отвечает за отображение пользовательского интерфейса во время игры
    /// </summary>
    /// <remarks>
    /// Canvas активируется только при переходе в состояние <see cref="GlobalGameState.Gameplay"/>.
    /// Подписывается на изменения глобального состояния, взаимодействий и сенсоров.
    /// </remarks>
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
        [Inject] private Interactor interactor;
        [Inject] private SensorManager sensorManager;

        private void Awake()
        {
            gameStateService.CurrentGameState
                .Subscribe(state => Show(state == GlobalGameState.Gameplay))
                .AddTo(this);

            interactor.CurrentInteraction
                .Subscribe(InteractionUpdatedHandler)
                .AddTo(this);

            sensorManager.currentActiveSensor
                .Subscribe(ActiveSensorUpdatedHandler)
                .AddTo(this);
        }

        private void Start()
        {
            textInteractTip.gameObject.SetActive(false);
            ActiveSensorUpdatedHandler(sensorManager.currentActiveSensor.CurrentValue);
        }

        private void ActiveSensorUpdatedHandler(SensorType type)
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

        private void InteractionUpdatedHandler(IInteraction interaction)
        {
            textInteractTip.gameObject.SetActive(interaction != null);

            if (interaction != null)
                textInteractTip.text = $"<color=grey>E</color> - {interaction.Hint}";
        }
    }
}
