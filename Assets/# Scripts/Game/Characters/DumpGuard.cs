using System.Collections;
using UnityEngine;

public class DumpGuard : Enemy
{
    [SerializeField] private Vector3 _startPosition;
    [SerializeField] private Vector3[] _walkPositions;
    [SerializeField] private Vector3 _restPosition;
    private int targetPositionIndex;
    private int positiveMovement = 1;
    private Coroutine _walkingRoutine;
    [SerializeField] private State _currentState;
    public State CurrentState
    {
        get { return _currentState; }
        set
        {
            _currentState = value;
            if (_currentState == State.Walking)
            {
                Debug.Log("start walking");
                _walkingRoutine = StartCoroutine(WalkingRoutine());
            }
            else if (_currentState == State.Resting) Resting();
        }
    }

    void Start()
    {
        transform.position = _startPosition;
        CurrentState = _currentState;
    }

    public void Resting() {
        StopMoving();
        StopCoroutine(_walkingRoutine);
        transform.position = _restPosition;
    }
    private IEnumerator WalkingRoutine()
    {
        while (true)
        {
            if (IsTargetReached)
            {
                if (positiveMovement == 1)
                {
                    if (targetPositionIndex == _walkPositions.Length)
                    {
                        targetPositionIndex = _walkPositions.Length - 2;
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
                MoveTo(_walkPositions[targetPositionIndex]);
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