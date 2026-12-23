using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class EnemyPlayModeTests
{
    private GameObject _enemyObject;
    private GameObject _targetObject;
    private Enemy _enemy;

    [SetUp]
    public void SetUp()
    {
        _enemyObject = new GameObject("Enemy");
        _enemyObject.AddComponent<SpriteRenderer>();
        _enemyObject.AddComponent<BoxCollider2D>();
        Rigidbody2D rb = _enemyObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        _enemy = _enemyObject.AddComponent<Enemy>();

        _targetObject = new GameObject("Player");
    }

    [TearDown]
    public void TearDown()
    {
        Object.Destroy(_enemyObject);
        Object.Destroy(_targetObject);
    }

    [UnityTest]
    public IEnumerator 감지_범위_밖에서는_활성화되지_않고_이동하지_않는다()
    {
        _targetObject.transform.position = new Vector3(20f, 0f, 0f);
        _enemy.SetTarget(_targetObject.transform);
        yield return null;

        _enemy.Tick(0.5f);

        Assert.IsFalse(_enemy.IsActive);
        Assert.AreEqual(0f, _enemyObject.transform.position.x, 0.001f);
    }

    [UnityTest]
    public IEnumerator 감지_범위_안에_들어오면_활성화되고_플레이어_쪽으로_이동한다()
    {
        _targetObject.transform.position = new Vector3(5f, 0f, 0f);
        _enemy.SetTarget(_targetObject.transform);
        yield return null;

        _enemy.Tick(0.5f);

        Assert.IsTrue(_enemy.IsActive);
        Assert.Greater(_enemyObject.transform.position.x, 0f);
    }

    [UnityTest]
    public IEnumerator 왼쪽에_있는_플레이어를_추적할_때_스프라이트를_반전하지_않는다()
    {
        SpriteRenderer sr = _enemyObject.GetComponent<SpriteRenderer>();
        _targetObject.transform.position = new Vector3(-5f, 0f, 0f);
        _enemy.SetTarget(_targetObject.transform);
        yield return null;

        _enemy.Tick(0.5f);

        Assert.Less(_enemyObject.transform.position.x, 0f);
        Assert.IsFalse(sr.flipX);
    }

    [UnityTest]
    public IEnumerator 정지_거리_안에서는_더_이상_이동하지_않는다()
    {
        _targetObject.transform.position = new Vector3(0.5f, 0f, 0f);
        _enemy.SetTarget(_targetObject.transform);
        yield return null;

        _enemy.Tick(0.5f);

        Assert.IsTrue(_enemy.IsActive);
        Assert.AreEqual(0f, _enemyObject.transform.position.x, 0.001f);
    }

    [UnityTest]
    public IEnumerator 사망하면_콜라이더를_끄고_물리를_Kinematic으로_전환해_더_이상_이동하지_않는다()
    {
        BoxCollider2D collider = _enemyObject.GetComponent<BoxCollider2D>();
        Rigidbody2D rigidbody = _enemyObject.GetComponent<Rigidbody2D>();
        rigidbody.linearVelocity = new Vector2(3f, -2f);
        _targetObject.transform.position = new Vector3(5f, 0f, 0f);
        _enemy.SetTarget(_targetObject.transform);
        yield return null;

        float xBeforeDeath = _enemyObject.transform.position.x;
        _enemy.Die();
        _enemy.Tick(0.5f);

        Assert.IsTrue(_enemy.IsDead);
        Assert.IsFalse(collider.enabled);
        Assert.AreEqual(Vector2.zero, rigidbody.linearVelocity);
        Assert.AreEqual(RigidbodyType2D.Kinematic, rigidbody.bodyType);
        Assert.AreEqual(xBeforeDeath, _enemyObject.transform.position.x, 0.001f);
    }
}
