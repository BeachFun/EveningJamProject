using Gameplay;
using Infrastructure;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using R3;
using TMPro;

namespace Presentation.Screens
{
    /// <summary>
    /// Отвечает за отображение пользовательского интерфейса экрана выбора сенсоров
    /// </summary>
    /// Является самостоятельным и включается при изменении состояния игры
    /// на <see cref="GameState.SensorAdaptive"/>.
    /// Зависит от <see cref="GameStateService"/>, <see cref="SensorManager"/> и от изменений состояний сенсоров
    /// <see cref="ZombieSensor"/>, <see cref="AuditorySensor"/> и <see cref="PowerSensor"/>
    /// </remarks>
    public class SensorScreen : ScreenBase
    {
        [Header("Settings")]
        [SerializeField] private Color inactiveColor = Color.white;
        [SerializeField] private Color activeColor = Color.green;
        [Header("Bindings")]
        [SerializeField] private TMP_Text textCenterHint;
        [SerializeField] private Image zombieBtn;
        [SerializeField] private Image auditoryBtn;
        [SerializeField] private Image powerBtn;

        [Inject] private GameStateService gameStateService;
        [Inject] private SensorManager sensorManager;
        [Inject] private ZombieSensor zombieSensor;
        [Inject] private AuditorySensor auditorySensor;
        [Inject] private PowerSensor powerSensor;

        protected override void Awake()
        {
            base.Awake();

            zombieSensor.State
                .Subscribe(state => UpdateColor(zombieBtn, state == ZombieSensorState.XRay))
                .AddTo(this);

            auditorySensor.State
                .Subscribe(state => UpdateColor(auditoryBtn, state == AuditorySensorState.Heared))
                .AddTo(this);

            powerSensor.State
                .Subscribe(state => UpdateColor(powerBtn, state == PowerState.Strong))
                .AddTo(this);

            sensorManager.currentActiveSensor
                .Subscribe(sensor =>
                {
                    if (sensor == SensorType.None)
                        textCenterHint.text = "Выберите сенсор";
                    else
                        textCenterHint.text = "Сбросить";
                })
                .AddTo(this);

            gameStateService.CurrentGameState
                .Subscribe(state => Show(state == GameState.SensorAdaptive))
                .AddTo(this);
        }

        public void ResetSensors()
        {
            sensorManager?.ResetSensors();
            CloseScreen();
        }

        public void CloseScreen()
        {
            Show(false);
            gameStateService.ChangeGameState(GameState.FreeRoam);
        }

        public void ActivateZombieSensor()
        {
            sensorManager?.ResetSensors();
            sensorManager?.Activate(SensorType.ZombieSensor);
            CloseScreen();
        }

        public void ActivateAuditorySensor()
        {
            sensorManager?.ResetSensors();
            sensorManager?.Activate(SensorType.AuditorySensor);
            CloseScreen();
        }

        public void ActivatePowerSensor()
        {
            sensorManager?.ResetSensors();
            sensorManager?.Activate(SensorType.PowerSensor);
            CloseScreen();
        }

        private void UpdateColor(Image image, bool isActive)
        {
            if (isActive)
                image.color = activeColor;
            else
                image.color = inactiveColor;
        }
    }
}
