/// <summary>
/// 적 상태 테스트용 가짜 컨텍스트입니다. 상태가 보낸 요청을 기록합니다.
/// </summary>
public class FakeEnemyContext : IEnemyContext
{
    public bool HasTarget { get; set; }
    public bool IsTargetInDetectionRange { get; set; }
    public bool IsTargetWithinStopDistance { get; set; }

    public int MoveCount { get; private set; }
    public int DeathEffectCount { get; private set; }
    public EnemyState ChangedTo { get; private set; }

    public EnemyState IdleState { get; }
    public EnemyState ChaseState { get; }
    public EnemyState DeadState { get; }

    public FakeEnemyContext()
    {
        IdleState = new EnemyIdleState(this);
        ChaseState = new EnemyChaseState(this);
        DeadState = new EnemyDeadState(this);
    }

    public void MoveTowardsTarget()
    {
        MoveCount++;
    }

    public void PerformDeathEffects()
    {
        DeathEffectCount++;
    }

    public void ChangeState(EnemyState next)
    {
        ChangedTo = next;
    }
}
