using Infrastructure;
using R3;
using UnityEngine;
using Zenject;

public class Enemy : MonoBehaviour
{
    [SerializeField] private CharacterComponent[] components;

    [Inject] private GameStateService gameStateService;


    private void Awake()
    {
        components = GetComponents<CharacterComponent>();

        GameServicesInstaller.DiContainer.Inject(this);

        // gameStateService.CurrentGameState
        //     .Subscribe(state => this.gameObject.SetActive(state == GameState.FreeRoam))
        //     .AddTo(this);
    }

    [SerializeField] private Animator _animator;
    //[SerializeField] private Rigidbody _rigidbody; // Оставляем для физики, но не используем velocity
    [SerializeField] private float _moveSpeed = 3f;
    [SerializeField] private float _stoppingDistance = 0.2f;
    [SerializeField] private float _rotationSpeed = 10f;

    [SerializeField] private float _currentSpeed;
    public float Speed
    {
        get
        {
            return _currentSpeed;
        }
        private set
        {
            _currentSpeed = value;
            _animator.SetFloat("Speed", value);
        }
    }

    //private static readonly int IsWalking = Animator.StringToHash("IsWalking");
    private Vector3 _targetPosition;
    private bool _isTargetReached = true;
    public bool IsTargetReached
    {
        get
        {
            return _isTargetReached;
        }
        set
        {
            _isTargetReached = value;
        }
    }
    private bool _isMoving;

    

    private void Update() // Изменили FixedUpdate на Update для плавности
    {
       if (!_isMoving) return;

       Vector3 direction = (_targetPosition - transform.position).normalized;
       float distance = Vector3.Distance(transform.position, _targetPosition);

       // Если враг уже у цели
       if (distance <= _stoppingDistance)
       {
            _isTargetReached = true;
            StopMoving();
            return;
       }

       // Поворот в сторону движения (плавный)
       if (direction != Vector3.zero)
       {
           Quaternion targetRotation = Quaternion.LookRotation(direction);
           transform.rotation = Quaternion.Slerp(
               transform.rotation,
               targetRotation,
               _rotationSpeed * Time.deltaTime // Time.deltaTime вместо Time.fixedDeltaTime
           );
       }

       // Движение через Transform (нефизическое)
       transform.position += direction * (_moveSpeed * Time.deltaTime);
    }

    public void MoveTo(Vector3 position)
    {
        Debug.Log("MoveTo" + position);
        _isTargetReached = false;
       _targetPosition = position;
    //    _targetPosition.y = transform.position.y; // Игнорируем разницу по высоте
       _isMoving = true;
        Speed = _moveSpeed;
    }
    public void StopMoving()
    {
       _isMoving = false;
        Speed = 0;

       // Если нужно гарантировать полную остановку (например, для Kinematic Rigidbody)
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