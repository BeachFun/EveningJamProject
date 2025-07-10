using Core.Gameplay;
using Infrastructure;
using UnityEngine;
using UnityEngine.Events;
using Zenject;
using R3;

namespace Gameplay
{
    [RequireComponent(typeof(FirstPersonController))]
    public class Player : MonoBehaviour, IKillable
    {
        [Header("Actions")]
        [SerializeField, Space] private UnityEvent onKilled;

        [Inject] private PowerSensor powerSensor;
        [Inject] private GlobalStateService globalStateService;

        [HideInInspector] public FirstPersonController fpsController;

        public UnityEvent OnKilled => onKilled;
        public FirstPersonController FpsController => fpsController;
        public PowerState PowerState => powerSensor.State.CurrentValue;


        private void Awake()
        {
            fpsController = gameObject.GetComponent<FirstPersonController>();
        }

        private void Start()
        {
            GameStateService.Instance.CurrentGameState
                .Subscribe(state => fpsController.enabled = state == GameState.FreeRoam)
                .AddTo(this);
        }

        public void Kill()
        {
            OnKilled.Invoke();
        }
    }

    public enum PlayerPower
    {

    }
}