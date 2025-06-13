using Game;
using UnityEngine;
using Zenject;
using R3;
using System.Linq;

/// <summary>
/// Показывает Outlines у всех врагов при изменении состояния ZombieSensor
/// </summary>
public class XRaySkill : SensorSkill
{
    [Inject] private ZombieSensor sensor;

    private Enemy[] enemies;

    private void Awake()
    {
        sensor.State
            .Subscribe(x => OnSensorStateUpdate())
            .AddTo(this);
    }

    public override void Activate()
    {
        base.Activate();

        enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        enemies
            .Where(x => x != null)
            .ToList()
            .ForEach(x => x.ShowOutline(true));
    }

    public override void Deactivate()
    {
        base.Deactivate();

        enemies
            .Where(x => x != null)
            .ToList()
            .ForEach(x => x.ShowOutline(false));
    }

    protected override void OnSensorStateUpdate()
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
