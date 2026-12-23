using UnityEngine;

/// <summary>
/// 감지 범위 안의 플레이어를 추적하고, 피격 시 사망 연출 후 사라지는 적입니다.
/// </summary>
public class Enemy : MonoBehaviour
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
    private bool _isActive;
    private bool _isDead;

    public bool IsActive => _isActive;
    public bool IsDead => _isDead;
    public float MoveSpeed => _moveSpeed;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _collider = GetComponent<Collider2D>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _audioSource = GetComponent<AudioSource>();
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
    /// 한 프레임 동안의 감지 및 추적 로직을 실행합니다.
    /// </summary>
    public void Tick(float deltaTime)
    {
        if (_isDead || _target == null)
        {
            return;
        }

        float distance = Vector3.Distance(_target.position, transform.position);
        if (!_isActive)
        {
            if (distance < _detectionRange)
            {
                _isActive = true;
            }
            return;
        }

        float deltaX = _target.position.x - transform.position.x;
        if (Mathf.Abs(deltaX) <= _stopDistance)
        {
            return;
        }

        float direction = Mathf.Sign(deltaX);
        transform.Translate(direction * _moveSpeed * deltaTime * Vector3.right);

        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (_spriteRenderer != null)
        {
            // b01.png 기본 방향이 왼쪽이므로 오른쪽 이동 시 flipX = true
            _spriteRenderer.flipX = direction > 0f;
        }
    }

    /// <summary>
    /// 적을 사망 상태로 전환하고 연출을 재생한 뒤 제거합니다.
    /// </summary>
    public void Die()
    {
        if (_isDead)
        {
            return;
        }

        _isDead = true;

        if (_collider == null)
        {
            _collider = GetComponent<Collider2D>();
        }

        if (_collider != null)
        {
            _collider.enabled = false;
        }

        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody2D>();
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

        if (Application.isPlaying)
        {
            Destroy(gameObject, destroyDelay);
        }
    }

    /// <summary>기존 호출 호환용 메서드입니다.</summary>
    public void EnemyDead()
    {
        Die();
    }
}
