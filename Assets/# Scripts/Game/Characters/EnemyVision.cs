using UnityEngine;
using Zenject;

namespace Gameplay
{
    [RequireComponent(typeof(Enemy))]
    public class EnemyVision : CharacterComponent
    {
        [Header("Vision Settings")]
        [SerializeField] private float viewDistance = 10f;
        [SerializeField][Range(0, 180)] private float viewAngle = 90f;
        [SerializeField] private LayerMask obstacleMask;
        [Tooltip("Количество лучей для плавного конуса")]
        [SerializeField] private int rayCount = 50;
        [SerializeField] private Color idleColor = new Color(0, 1, 1, 0.2f);
        [SerializeField] private Color detectedColor = new Color(1, 0, 0, 0.3f);

        [Inject] private GameoverManager gameoverManager;

        private Transform player;
        private bool playerDetected;


        protected override void Awake()
        {
            base.Awake();

            GameManagersInstaller.DiContainer.Inject(this); // TODO: Заделать дыру
        }

        private void FixedUpdate()
        {
            if (ComponentState.CurrentValue != LifeState.Activated) return;

            playerDetected = CanSeePlayer();

            if (playerDetected) gameoverManager.Finish(GameoverState.LoseDetected);
        }

        public bool CanSeePlayer()
        {
            if (player == null) return false;

            Vector3 dirToPlayer = (player.position - transform.position).normalized;
            float dstToPlayer = Vector3.Distance(transform.position, player.position);
            float angleToPlayer = Vector3.Angle(transform.forward, dirToPlayer);

            return dstToPlayer <= viewDistance &&
                   angleToPlayer <= viewAngle / 2f &&
                   !Physics.Raycast(transform.position, dirToPlayer, dstToPlayer, obstacleMask);
        }

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying) return;

            Gizmos.color = Color.blue;
            Gizmos.DrawRay(transform.position, transform.forward * viewDistance);

            DrawVisionCone();

            if (playerDetected)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, player.position);
            }
        }

        private void DrawVisionCone()
        {
            float halfAngle = viewAngle / 2f;
            Vector3 forward = transform.forward * viewDistance;
            Vector3 startPoint = transform.position;

            Gizmos.color = playerDetected ? detectedColor : idleColor;

            // Рисование сектора через треугольники
            Vector3 prevPoint = startPoint + Quaternion.Euler(0, -halfAngle, 0) * forward;
            for (int i = 1; i <= rayCount; i++)
            {
                float angle = Mathf.Lerp(-halfAngle, halfAngle, i / (float)rayCount);
                Vector3 nextPoint = startPoint + Quaternion.Euler(0, angle, 0) * forward;

                Gizmos.DrawLine(startPoint, nextPoint);
                Gizmos.DrawLine(startPoint, prevPoint);
                Gizmos.DrawLine(prevPoint, nextPoint);

                prevPoint = nextPoint;
            }
        }
    }
}
