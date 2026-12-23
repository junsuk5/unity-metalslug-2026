using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class BulletPlayModeTests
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
        if (_bulletObject != null)
        {
            Object.Destroy(_bulletObject);
        }
    }

    [UnityTest]
    public IEnumerator 오른쪽으로_초기화하면_반전하지_않고_오른쪽으로_이동한다()
    {
        yield return null;
        float startX = _bulletObject.transform.position.x;

        _bullet.Initialize(1f, "Enemy");
        _bullet.Move(0.5f);

        Assert.AreEqual(1f, _bullet.Direction);
        Assert.AreEqual("Enemy", _bullet.TargetTag);
        Assert.IsFalse(_spriteRenderer.flipX);
        Assert.AreEqual(startX + _bullet.Speed * 0.5f, _bulletObject.transform.position.x, 0.001f);
    }

    [UnityTest]
    public IEnumerator 왼쪽으로_초기화하면_반전하고_왼쪽으로_이동한다()
    {
        yield return null;
        float startX = _bulletObject.transform.position.x;

        _bullet.Initialize(-1f, "Enemy");
        _bullet.Move(0.5f);

        Assert.AreEqual(-1f, _bullet.Direction);
        Assert.IsTrue(_spriteRenderer.flipX);
        Assert.AreEqual(startX - _bullet.Speed * 0.5f, _bulletObject.transform.position.x, 0.001f);
    }

    [UnityTest]
    public IEnumerator 살아있는_적과_충돌하면_사망_처리하고_중복_충돌하지_않는다()
    {
        GameObject enemyObject = new GameObject("Enemy");
        try
        {
            BoxCollider2D collider = enemyObject.AddComponent<BoxCollider2D>();
            Enemy enemy = enemyObject.AddComponent<Enemy>();
            yield return null;

            Assert.IsTrue(_bullet.TryHitEnemy(collider));
            Assert.IsTrue(enemy.IsDead);
            Assert.IsFalse(_bullet.TryHitEnemy(collider));
        }
        finally
        {
            Object.Destroy(enemyObject);
        }
    }
}
