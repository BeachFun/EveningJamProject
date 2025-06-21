using UnityEngine;
using Zenject;

[RequireComponent(typeof(Enemy))]
public class EnemyVision : CharacterComponent
{
    [Header("Vision Settings")]
    [SerializeField] private float _viewDistance = 10f;
    [SerializeField][Range(0, 180)] private float _viewAngle = 90f;
    [SerializeField] private LayerMask _obstacleMask;
    [SerializeField] private int _rayCount = 50; // Количество лучей для плавного конуса
    [SerializeField] private Color _idleColor = new Color(0, 1, 1, 0.2f);
    [SerializeField] private Color _detectedColor = new Color(1, 0, 0, 0.3f);

    private Transform _player;
    private bool _playerDetected;
    [Inject] private GameoverManager gameoverManager;

    protected override void Awake()
    {
        base.Awake();

        _player = GameObject.FindGameObjectWithTag("Player")?.transform;

        GameManagersInstaller.DiContainer.Inject(this);
    }

    private void FixedUpdate()
    {
        if (ComponentState.CurrentValue != LifeState.Activated) return;

        _playerDetected = CanSeePlayer();

        if (_playerDetected) gameoverManager.Finish(GameoverState.LoseDetected);
    }

    public bool CanSeePlayer()
    {
        if (true/*_player == null*/) return false;

        Vector3 dirToPlayer = (_player.position - transform.position).normalized;
        float dstToPlayer = Vector3.Distance(transform.position, _player.position);
        float angleToPlayer = Vector3.Angle(transform.forward, dirToPlayer);

        return dstToPlayer <= _viewDistance &&
               angleToPlayer <= _viewAngle / 2f &&
               !Physics.Raycast(transform.position, dirToPlayer, dstToPlayer, _obstacleMask);
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        // Рисуем главный луч направления взгляда
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, transform.forward * _viewDistance);

        // Рисуем конус видимости с плавными границами
        DrawVisionCone();

        // Если игрок обнаружен - рисуем линию к нему
        if (_playerDetected)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, _player.position);
        }
    }

    private void DrawVisionCone()
    {
        float halfAngle = _viewAngle / 2f;
        Vector3 forward = transform.forward * _viewDistance;
        Vector3 startPoint = transform.position;

        Gizmos.color = _playerDetected ? _detectedColor : _idleColor;

        // Рисуем сектор через треугольники
        Vector3 prevPoint = startPoint + Quaternion.Euler(0, -halfAngle, 0) * forward;
        for (int i = 1; i <= _rayCount; i++)
        {
            float angle = Mathf.Lerp(-halfAngle, halfAngle, i / (float)_rayCount);
            Vector3 nextPoint = startPoint + Quaternion.Euler(0, angle, 0) * forward;

            Gizmos.DrawLine(startPoint, nextPoint);
            Gizmos.DrawLine(startPoint, prevPoint);
            Gizmos.DrawLine(prevPoint, nextPoint);

            prevPoint = nextPoint;
        }
    }
}
