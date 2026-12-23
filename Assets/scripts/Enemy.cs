using FSM;
using UnityEngine;

/// <summary>
/// 감지 범위 안의 플레이어를 추적하고, 피격 시 사망 연출 후 사라지는 적입니다.
/// </summary>
public class Enemy : MonoBehaviour, IEnemyContext
{
    private static readonly int DieHash = Animator.StringToHash("die");

    [Header("이동 및 감지")]
    [SerializeField] private float _moveSpeed = 2.0f;
    [SerializeField] private float _detectionRange = 10.0f;
    [SerializeField] private float _stopDistance = 1.0f;
    [SerializeField] private string _targetTag = "Player";

    [Header("사망 연출")]
    [SerializeField] private AudioClip _deadClip;
    [SerializeField] private float _deathDestroyDelay = 0.7f;

    private Transform _target;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private Collider2D _collider;
    private Rigidbody2D _rigidbody;
    private AudioSource _audioSource;
    private StateMachine _stateMachine;
    private float _currentDeltaTime;

    public EnemyState IdleState { get; private set; }
    public EnemyState ChaseState { get; private set; }
    public EnemyState DeadState { get; private set; }

    public bool IsActive => _stateMachine.CurrentState == ChaseState;
    public bool IsDead => _stateMachine.CurrentState == DeadState;
    public float MoveSpeed => _moveSpeed;

    public bool HasTarget => _target != null;

    public bool IsTargetInDetectionRange =>
        _target != null && Vector3.Distance(_target.position, transform.position) < _detectionRange;

    public bool IsTargetWithinStopDistance =>
        _target != null && Mathf.Abs(_target.position.x - transform.position.x) <= _stopDistance;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _collider = GetComponent<Collider2D>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _audioSource = GetComponent<AudioSource>();

        _stateMachine = new StateMachine();
        IdleState = new EnemyIdleState(this);
        ChaseState = new EnemyChaseState(this);
        DeadState = new EnemyDeadState(this);
        _stateMachine.Initialize(IdleState);
    }

    private void Start()
    {
        if (_target == null)
        {
            GameObject player = GameObject.FindWithTag(_targetTag);
            if (player != null)
            {
                _target = player.transform;
            }
        }
    }

    private void Update()
    {
        Tick(Time.deltaTime);
    }

    /// <summary>
    /// 추적할 대상을 지정합니다.
    /// </summary>
    public void SetTarget(Transform target)
    {
        _target = target;
    }

    /// <summary>
    /// 한 프레임 동안 현재 상태 로직을 실행합니다.
    /// </summary>
    public void Tick(float deltaTime)
    {
        _currentDeltaTime = deltaTime;
        _stateMachine.Update();
    }

    public void MoveTowardsTarget()
    {
        if (_target == null)
        {
            return;
        }

        float deltaX = _target.position.x - transform.position.x;
        float direction = Mathf.Sign(deltaX);
        transform.Translate(direction * _moveSpeed * _currentDeltaTime * Vector3.right);

        if (_spriteRenderer != null)
        {
            // b01.png 기본 방향이 왼쪽이므로 오른쪽 이동 시 flipX = true
            _spriteRenderer.flipX = direction > 0f;
        }
    }

    public void ChangeState(EnemyState next)
    {
        _stateMachine.ChangeState(next);
    }

    /// <summary>
    /// 적을 사망 상태로 전환합니다.
    /// </summary>
    public void Die()
    {
        if (IsDead)
        {
            return;
        }

        ChangeState(DeadState);
    }

    public void PerformDeathEffects()
    {
        if (_collider != null)
        {
            _collider.enabled = false;
        }

        if (_rigidbody != null)
        {
            _rigidbody.linearVelocity = Vector2.zero;
            _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        }

        if (_animator != null)
        {
            _animator.SetTrigger(DieHash);
        }

        float destroyDelay = _deathDestroyDelay;
        if (_audioSource != null && _deadClip != null)
        {
            _audioSource.PlayOneShot(_deadClip);
            destroyDelay = Mathf.Max(destroyDelay, _deadClip.length);
        }

        Destroy(gameObject, destroyDelay);
    }

    /// <summary>기존 호출 호환용 메서드입니다.</summary>
    public void EnemyDead()
    {
        Die();
    }
}
