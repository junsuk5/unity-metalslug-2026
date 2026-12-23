/// <summary>
/// 플레이어가 감지 범위에 들어오기를 기다리는 상태입니다.
/// </summary>
public class EnemyIdleState : EnemyState
{
    public EnemyIdleState(IEnemyContext context) : base(context) { }

    public override void Update()
    {
        if (context.HasTarget && context.IsTargetInDetectionRange)
        {
            context.ChangeState(context.ChaseState);
        }
    }
}
