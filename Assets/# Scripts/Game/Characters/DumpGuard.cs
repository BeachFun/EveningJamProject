using System.Collections;
using UnityEngine;

namespace Gameplay
{
    public class DumpGuard : Enemy
    {
        [SerializeField] private Vector3 startPosition;
        [SerializeField] private Vector3[] walkPositions;
        [SerializeField] private Vector3 restPosition;
        [SerializeField] private State currentState;

        private int targetPositionIndex;
        private int positiveMovement = 1;
        private Coroutine _walkingRoutine;

        public State CurrentState
        {
            get => currentState;
            set
            {
                currentState = value;
                if (currentState == State.Walking)
                {
                    Debug.Log("start walking");
                    _walkingRoutine = StartCoroutine(WalkingRoutine());
                }
                else if (currentState == State.Resting) Resting();
            }
        }


        private void Start()
        {
            transform.position = startPosition;
            CurrentState = currentState;
        }

        public void Resting()
        {
            StopMoving();
            StopCoroutine(_walkingRoutine);
            transform.position = restPosition;
        }

        private IEnumerator WalkingRoutine()
        {
            while (true)
            {
                if (IsTargetReached)
                {
                    if (positiveMovement == 1)
                    {
                        if (targetPositionIndex == walkPositions.Length)
                        {
                            targetPositionIndex = walkPositions.Length - 2;
                            positiveMovement = -1;
                        }
                    }
                    else
                    {
                        if (targetPositionIndex == -1)
                        {
                            targetPositionIndex = 1;
                            positiveMovement = 1;
                        }
                    }
                    MoveTo(walkPositions[targetPositionIndex]);
                    if (positiveMovement == 1) targetPositionIndex++;
                    else targetPositionIndex--;
                }
                yield return new WaitForSeconds(1f);
            }
        }
        public enum State
        {
            Walking,
            Resting
        }
    }
}
