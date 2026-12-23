using NUnit.Framework;

public class EnemyChaseStateTests
{
    private FakeEnemyContext _context;
    private EnemyState _state;

    [SetUp]
    public void SetUp()
    {
        _context = new FakeEnemyContext();
        _state = _context.ChaseState;
    }

    [Test]
    public void 대상이_있고_정지_거리_밖이면_이동한다()
    {
        _context.HasTarget = true;
        _context.IsTargetWithinStopDistance = false;

        _state.Update();

        Assert.AreEqual(1, _context.MoveCount);
    }

    [Test]
    public void 정지_거리_안이면_이동하지_않는다()
    {
        _context.HasTarget = true;
        _context.IsTargetWithinStopDistance = true;

        _state.Update();

        Assert.AreEqual(0, _context.MoveCount);
    }

    [Test]
    public void 대상이_없으면_이동하지_않는다()
    {
        _context.HasTarget = false;

        _state.Update();

        Assert.AreEqual(0, _context.MoveCount);
    }
}
