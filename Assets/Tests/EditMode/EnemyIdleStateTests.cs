using NUnit.Framework;

public class EnemyIdleStateTests
{
    private FakeEnemyContext _context;
    private EnemyState _state;

    [SetUp]
    public void SetUp()
    {
        _context = new FakeEnemyContext();
        _state = _context.IdleState;
    }

    [Test]
    public void 대상이_없으면_전이하지_않는다()
    {
        _context.HasTarget = false;
        _context.IsTargetInDetectionRange = true;

        _state.Update();

        Assert.IsNull(_context.ChangedTo);
    }

    [Test]
    public void 감지_범위_밖에서는_전이하지_않는다()
    {
        _context.HasTarget = true;
        _context.IsTargetInDetectionRange = false;

        _state.Update();

        Assert.IsNull(_context.ChangedTo);
    }

    [Test]
    public void 감지_범위_안에_들어오면_Chase로_전이한다()
    {
        _context.HasTarget = true;
        _context.IsTargetInDetectionRange = true;

        _state.Update();

        Assert.AreSame(_context.ChaseState, _context.ChangedTo);
    }
}
