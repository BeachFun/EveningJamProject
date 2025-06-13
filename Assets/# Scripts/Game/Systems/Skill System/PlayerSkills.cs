using Zenject;
using Game;
using UnityEngine;

public class PlayerSkills : MonoBehaviour
{
    [Inject] private ZombieSensor zombieSensor;
    [Inject] private AuditorySensor auditorySensor;
    [Inject] private PowerSensor powerSensor;


}
