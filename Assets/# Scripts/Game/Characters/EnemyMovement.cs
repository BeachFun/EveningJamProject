using UnityEngine;
using UnityEngine.AI;

namespace Gameplay
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyMovement : CharacterComponent
    {
        [Header("Patrol Settings")]
        [SerializeField] private MovementMode currentMode = MovementMode.Idle;
        [SerializeField] private Transform[] patrolPoints;

        private int currentPatrolIndex;
        private NavMeshAgent agent;
        private Transform chaseTarget;
        private MovementMode lastMode = MovementMode.Idle;

        public Transform Target
        {
            get => chaseTarget;
            set
            {
                chaseTarget = value;
                SetMovementMode(value is null
                    ? lastMode
                    : MovementMode.Chase);
            }
        }


        protected override void Awake()
        {
            base.Awake();

            agent = GetComponent<NavMeshAgent>();
        }

        private void Update()
        {
            if (ComponentState.CurrentValue != LifeState.Activated) return;

            switch (currentMode)
            {
                case MovementMode.Idle:
                    agent.isStopped = true;
                    break;

                case MovementMode.Patrol:
                    PatrolUpdate();
                    break;

                case MovementMode.Chase:
                    ChaseUpdate();
                    break;
            }
        }

        /// <summary>
        /// Патрулирование
        /// </summary>
        private void PatrolUpdate()
        {
            if (patrolPoints == null || patrolPoints.Length == 0) return;

            agent.isStopped = false;

            if (!agent.pathPending && agent.remainingDistance < 0.5f)
            {
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                agent.SetDestination(patrolPoints[currentPatrolIndex].position);
            }
        }

        /// <summary>
        /// Преследование
        /// </summary>
        private void ChaseUpdate()
        {
            if (chaseTarget == null)
            {
                SetMovementMode(MovementMode.Idle);
                return;
            }

            agent.isStopped = false;
            agent.SetDestination(chaseTarget.position);
        }

        /// <summary>
        /// Смена режима передвижения
        /// </summary>
        public void SetMovementMode(MovementMode mode)
        {
            if (currentMode == mode) return;

            lastMode = currentMode;
            currentMode = mode;

            switch (mode)
            {
                case MovementMode.Idle:
                    agent.isStopped = true;
                    break;
                case MovementMode.Patrol:
                    if (patrolPoints.Length > 0)
                        agent.SetDestination(patrolPoints[currentPatrolIndex].position);
                    break;
            }
        }

        public void ReturnToPatrol()
        {
            chaseTarget = null;
            SetMovementMode(patrolPoints.Length > 0 ? MovementMode.Patrol : MovementMode.Idle);
        }
    }

    public enum MovementMode
    {
        Idle,
        Patrol,
        Chase
    }
}
