using NUnit.Framework;
using UnityEngine;

public class BulletTests
{
    private GameObject _bulletObject;
    private Bullet _bullet;
    private SpriteRenderer _spriteRenderer;

    [SetUp]
    public void SetUp()
    {
        _bulletObject = new GameObject("Bullet");
        _spriteRenderer = _bulletObject.AddComponent<SpriteRenderer>();
        _bullet = _bulletObject.AddComponent<Bullet>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_bulletObject);
    }

    [TestCase(1f, false)]
    [TestCase(-1f, true)]
    public void 초기화하면_방향과_스프라이트_반전을_설정한다(float direction, bool expectedFlipX)
    {
        _bullet.Initialize(direction, "Enemy");

        Assert.AreEqual(direction, _bullet.Direction);
        Assert.AreEqual("Enemy", _bullet.TargetTag);
        Assert.AreEqual(expectedFlipX, _spriteRenderer.flipX);
    }

    [Test]
    public void 오른쪽으로_이동하면_x좌표가_증가한다()
    {
        _bullet.Initialize(1f);

        _bullet.Move(0.5f);

        Assert.AreEqual(_bullet.Speed * 0.5f, _bulletObject.transform.position.x, 0.001f);
    }

    [Test]
    public void 왼쪽으로_이동하면_x좌표가_감소한다()
    {
        _bullet.Initialize(-1f);

        _bullet.Move(0.5f);

        Assert.AreEqual(-_bullet.Speed * 0.5f, _bulletObject.transform.position.x, 0.001f);
    }

    [Test]
    public void 살아있는_적과_충돌하면_사망_처리하고_true를_반환한다()
    {
        GameObject enemyObject = new GameObject("Enemy");
        try
        {
            BoxCollider2D collider = enemyObject.AddComponent<BoxCollider2D>();
            Enemy enemy = enemyObject.AddComponent<Enemy>();

            bool hit = _bullet.TryHitEnemy(collider);

            Assert.IsTrue(hit);
            Assert.IsTrue(enemy.IsDead);
        }
        finally
        {
            Object.DestroyImmediate(enemyObject);
        }
    }

    [Test]
    public void 이미_사망한_적과는_중복_충돌하지_않는다()
    {
        GameObject enemyObject = new GameObject("Enemy");
        try
        {
            BoxCollider2D collider = enemyObject.AddComponent<BoxCollider2D>();
            Enemy enemy = enemyObject.AddComponent<Enemy>();
            enemy.Die();

            bool hit = _bullet.TryHitEnemy(collider);

            Assert.IsFalse(hit);
        }
        finally
        {
            Object.DestroyImmediate(enemyObject);
        }
    }
}
