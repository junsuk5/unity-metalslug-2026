/// <summary>
/// 사망 연출을 재생하고 모든 행동을 멈춘 상태입니다.
/// </summary>
public class EnemyDeadState : EnemyState
{
    public EnemyDeadState(IEnemyContext context) : base(context) { }

    public override void Enter()
    {
        context.PerformDeathEffects();
    }
}
