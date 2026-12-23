using NUnit.Framework;

public class EnemyDeadStateTests
{
    [Test]
    public void 진입하면_사망_연출을_한_번_실행한다()
    {
        FakeEnemyContext context = new FakeEnemyContext();

        context.DeadState.Enter();

        Assert.AreEqual(1, context.DeathEffectCount);
    }

    [Test]
    public void 업데이트해도_이동하거나_전이하지_않는다()
    {
        FakeEnemyContext context = new FakeEnemyContext
        {
            HasTarget = true,
            IsTargetInDetectionRange = true,
            IsTargetWithinStopDistance = false
        };

        context.DeadState.Update();

        Assert.AreEqual(0, context.MoveCount);
        Assert.IsNull(context.ChangedTo);
    }
}
