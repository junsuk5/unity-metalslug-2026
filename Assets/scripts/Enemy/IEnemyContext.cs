/// <summary>
/// 적 상태가 사용하는 기능입니다. 상태는 이 인터페이스만 보고 "무엇을 할지"를 결정합니다.
/// </summary>
public interface IEnemyContext
{
    bool HasTarget { get; }
    bool IsTargetInDetectionRange { get; }
    bool IsTargetWithinStopDistance { get; }

    void MoveTowardsTarget();
    void PerformDeathEffects();

    EnemyState IdleState { get; }
    EnemyState ChaseState { get; }
    EnemyState DeadState { get; }
    void ChangeState(EnemyState next);
}
