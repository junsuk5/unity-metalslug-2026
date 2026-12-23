/// <summary>
/// 플레이어를 향해 추적 이동하는 상태입니다.
/// </summary>
public class EnemyChaseState : EnemyState
{
    public EnemyChaseState(IEnemyContext context) : base(context) { }

    public override void Update()
    {
        if (!context.HasTarget || context.IsTargetWithinStopDistance)
        {
            return;
        }

        context.MoveTowardsTarget();
    }
}
