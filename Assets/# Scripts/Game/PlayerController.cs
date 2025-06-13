using Core;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(FirstPersonController))]
public class PlayerController : MonoBehaviour, IKillable
{
    [Header("Settings")]
    [SerializeField, Space] private UnityEvent _onKilled;

    [HideInInspector] public FirstPersonController _fpsController;

    public UnityEvent OnKilled => _onKilled;


    private void Awake()
    {
        _fpsController = gameObject.GetComponent<FirstPersonController>();
    }

    public void Kill()
    {
        OnKilled.Invoke();
    }
}
