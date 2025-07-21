using UnityEngine;
using R3;

namespace Gameplay
{
    /// <summary>
    /// 
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class EnemyVision : CharacterComponent
    {
        [Header("Vision Settings")]
        [SerializeField] private float visionAngle = 60f;
        [SerializeField] private float visionDistance = 10f;
        [SerializeField] private string targetTag;
        [SerializeField] private LayerMask targetMask;
        [SerializeField] private LayerMask obstacleMask;
        [SerializeField] private Transform eyePosition;
        [Header("Debug")]
        [SerializeField] private Color visibleColor = Color.green;
        [SerializeField] private Color blockedColor = Color.yellow;
        [SerializeField] private Color coneColor = new Color(0, 1, 0, 0.15f);

        private ReactiveProperty<Transform> visibleTarget = new();

        public ReadOnlyReactiveProperty<Transform> VisibleTarget
            => visibleTarget.ToReadOnlyReactiveProperty();


        private void FixedUpdate()
        {
            if (ComponentState.CurrentValue != LifeState.Activated) return;

            ScanForTargets();
        }

        public void ScanForTargets()
        {
            Vector3 origin = eyePosition ? eyePosition.position : transform.position;
            Vector3 forward = transform.forward;

            Collider[] hits = Physics.OverlapSphere(origin, visionDistance, targetMask);

            foreach (var hit in hits)
            {
                Transform target = hit.transform;
                Vector3 toTarget = (target.position - origin).normalized;

                float angleToTarget = Vector3.Angle(forward, toTarget);
                if (angleToTarget > visionAngle * 0.5f)
                    continue;

                if (!Physics.Linecast(origin, target.position, obstacleMask) &&
                    target.CompareTag(targetTag) || string.IsNullOrEmpty(targetTag))
                {
                    visibleTarget.Value = target;
                    Debug.DrawLine(origin, target.position, visibleColor, 0.1f);
                }
                else
                {
                    Debug.DrawLine(origin, target.position, blockedColor, 0.1f);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (!enabled) return;

            Vector3 origin = eyePosition ? eyePosition.position : transform.position;
            Vector3 forward = transform.forward;

            Gizmos.color = coneColor;
            DrawVisionConeGizmo(origin, forward, visionAngle, visionDistance, 24);
        }

        private void DrawVisionConeGizmo(Vector3 origin, Vector3 forward, float angle, float distance, int segments)
        {
            Vector3 leftBound = Quaternion.Euler(0, -angle * 0.5f, 0) * forward;
            Vector3 rightBound = Quaternion.Euler(0, angle * 0.5f, 0) * forward;

            Gizmos.DrawLine(origin, origin + leftBound * distance);
            Gizmos.DrawLine(origin, origin + rightBound * distance);

            Vector3 previousPoint = origin + leftBound * distance;
            float step = angle / segments;

            for (int i = 1; i <= segments; i++)
            {
                Vector3 nextDir = Quaternion.Euler(0, -angle * 0.5f + step * i, 0) * forward;
                Vector3 nextPoint = origin + nextDir * distance;
                Gizmos.DrawLine(previousPoint, nextPoint);
                previousPoint = nextPoint;
            }
        }
    }
}
