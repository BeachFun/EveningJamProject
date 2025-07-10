using Infrastructure;
using UnityEngine;
using Zenject;
using R3;

namespace Gameplay
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private Animator _animator;
        //[SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private float _moveSpeed = 3f;
        [SerializeField] private float _stoppingDistance = 0.2f;
        [SerializeField] private float _rotationSpeed = 10f;
        [SerializeField] private float currentSpeed;

        [Inject] private GameStateService gameStateService;

        //private static readonly int IsWalking = Animator.StringToHash("IsWalking");
        private bool isMoving;
        private bool isTargetReached = true;
        private Vector3 targetPosition;
        private CharacterComponent[] components;

        public float Speed
        {
            get => currentSpeed;
            private set
            {
                currentSpeed = value;
                _animator.SetFloat("Speed", value);
            }
        }
        public bool IsTargetReached
        {
            get => isTargetReached;
            set => isTargetReached = value;
        }

        private void Awake()
        {
            components = GetComponents<CharacterComponent>();

            GameServicesInstaller.DiContainer.Inject(this);

            gameStateService.CurrentGameState
                .Subscribe(state =>
                {
                    bool isActive = state == GameState.FreeRoam;
                    this.gameObject.SetActive(isActive);
                    foreach (var component in components)
                        if (isActive) component.Activate();
                        else component.Deactivate();
                })
                .AddTo(this);
        }

        private void Update()
        {
            if (!isMoving) return;

            Vector3 direction = (targetPosition - transform.position).normalized;
            float distance = Vector3.Distance(transform.position, targetPosition);

            // Если враг уже у цели
            if (distance <= _stoppingDistance)
            {
                isTargetReached = true;
                StopMoving();
                return;
            }

            // Плавный поворот в сторону движения
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    _rotationSpeed * Time.deltaTime
                );
            }

            transform.position += direction * (_moveSpeed * Time.deltaTime);
        }

        public void MoveTo(Vector3 position)
        {
            Debug.Log("MoveTo" + position);
            isTargetReached = false;
            targetPosition = position;
            //_targetPosition.y = transform.position.y;
            isMoving = true;
            Speed = _moveSpeed;
        }
        public void StopMoving()
        {
            isMoving = false;
            Speed = 0;

            //    if (_rigidbody != null)
            //    {
            //        _rigidbody.linearVelocity = Vector3.zero;
            //        _rigidbody.angularVelocity = Vector3.zero;
            //    }
        }

        public void ShowOutline(bool isShow)
        {
            // Логика подсветки (например, через Shader или отдельный Mesh)
        }
    }
}
