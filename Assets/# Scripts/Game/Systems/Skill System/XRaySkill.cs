using System.Linq;
using UnityEngine;
using Zenject;
using R3;

namespace Gameplay
{
    /// <summary>
    /// Показывает Outlines у всех врагов при изменении состояния ZombieSensor
    /// </summary>
    public class XRaySkill : SensorSkill
    {
        [Inject] private ZombieSensor sensor;

        private Enemy[] enemies;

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

        public override void Activate()
        {
            base.Activate();

            enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

            if (enemies is null) return;

            enemies
                .Where(x => x != null)
                .ToList()
                .ForEach(x => x.ShowOutline(true));
        }

        public override void Deactivate()
        {
            base.Deactivate();

            if (enemies is null) return;

            enemies
                .Where(x => x != null)
                .ToList()
                .ForEach(x => x.ShowOutline(false));
        }

        protected override void SensorStateUpdateHandler()
        {
            switch (sensor.State.CurrentValue)
            {
                case ZombieSensorState.XRay:
                    Activate();
                    break;

                default: Deactivate(); break;
            }
        }
    }
}
