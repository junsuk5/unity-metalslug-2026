using UnityEngine;

/// <summary>
/// 직선으로 날아가며 대상과 충돌하면 피해를 주고 사라지는 총알입니다.
/// </summary>
public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed = 20.0f;
    [SerializeField] private float _lifeTime = 1.0f;
    [SerializeField] private string _targetTag = "Enemy";

    private float _direction = 1f;
    private SpriteRenderer _spriteRenderer;

    public float Speed => _speed;
    public float Direction => _direction;
    public string TargetTag => _targetTag;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Destroy(gameObject, _lifeTime);
    }

    /// <summary>
    /// 발사 방향과 대상 태그를 설정합니다.
    /// </summary>
    /// <param name="direction">우(1 이상), 좌(-1 이하)</param>
    /// <param name="targetTag">충돌 대상 태그(생략 시 인스펙터 값 유지)</param>
    public void Initialize(float direction, string targetTag = null)
    {
        _direction = direction < 0f ? -1f : 1f;

        if (!string.IsNullOrEmpty(targetTag))
        {
            _targetTag = targetTag;
        }

        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (_spriteRenderer != null)
        {
            _spriteRenderer.flipX = _direction < 0f;
        }
    }

    private void Update()
    {
        Move(Time.deltaTime);
    }

    /// <summary>
    /// 현재 방향과 속도로 총알을 이동시킵니다.
    /// </summary>
    public void Move(float deltaTime)
    {
        transform.Translate(_direction * _speed * deltaTime * Vector3.right);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(_targetTag))
        {
            return;
        }

        if (TryHitEnemy(other))
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 대상 콜라이더가 살아있는 적이면 사망 처리하고 true를 반환합니다.
    /// </summary>
    public bool TryHitEnemy(Collider2D other)
    {
        if (other == null)
        {
            return false;
        }

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy == null || enemy.IsDead)
        {
            return false;
        }

        enemy.Die();
        return true;
    }
}
