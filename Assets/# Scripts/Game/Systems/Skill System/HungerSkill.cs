using UnityEngine;
using Zenject;
using R3;

namespace Gameplay
{
    /// <summary>
    /// Позволяет игроку пожирать врагов
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class HungerSkill : SensorSkill
    {
        [Inject] private ZombieSensor sensor;
        [Inject] private GameoverManager gameoverManager;


        private void Awake()
        {
            GameManagersInstaller.DiContainer.Inject(this); // TODO: заделать дыру
        }

        private void Start()
        {
            sensor.State
                .Subscribe(x => SensorStateUpdateHandler())
                .AddTo(this);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!IsActive) return;

            if (other.CompareTag("Enemy"))
            {
                gameoverManager.Finish(GameoverState.LoseHunger);
            }
        }

        protected override void SensorStateUpdateHandler()
        {
            switch (sensor.State.CurrentValue)
            {
                case ZombieSensorState.XRay:
                case ZombieSensorState.Hunger:
                    Activate();
                    break;

                default: Deactivate(); break;
            }
        }
    }
}
