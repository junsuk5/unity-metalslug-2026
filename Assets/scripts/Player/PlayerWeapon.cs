using UnityEngine;

/// <summary>
/// 플레이어의 공격(애니메이션 + 사운드 + 총알 발사)을 처리합니다.
/// </summary>
public class PlayerWeapon
{
    private readonly PlayerAnimator _animator;
    private readonly PlayerAudio _audio;
    private readonly Transform _owner;
    private readonly Bullet _bulletPrefab;
    private readonly Vector2 _muzzleOffset;

    public PlayerWeapon(PlayerAnimator animator, PlayerAudio audio)
        : this(animator, audio, null, null, Vector2.zero)
    {
    }

    public PlayerWeapon(
        PlayerAnimator animator,
        PlayerAudio audio,
        Transform owner,
        Bullet bulletPrefab,
        Vector2 muzzleOffset)
    {
        _animator = animator;
        _audio = audio;
        _owner = owner;
        _bulletPrefab = bulletPrefab;
        _muzzleOffset = muzzleOffset;
    }

    public void Fire()
    {
        _animator.PlayAttack();
        _audio.PlayGunfire();
        SpawnBullet();
    }

    private void SpawnBullet()
    {
        if (_bulletPrefab == null || _owner == null)
        {
            return;
        }

        float direction = _owner.localScale.x < 0f ? -1f : 1f;
        Vector3 offset = new Vector3(Mathf.Abs(_muzzleOffset.x) * direction, _muzzleOffset.y, 0f);
        Vector3 spawnPosition = _owner.position + offset;

        Bullet bullet = Object.Instantiate(_bulletPrefab, spawnPosition, Quaternion.identity);
        bullet.Initialize(direction, "Enemy");
    }
}
