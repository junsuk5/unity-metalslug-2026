using UnityEngine;

/// <summary>
/// 대상의 X 좌표를 지정된 경계 안에서 부드럽게 따라가는 카메라입니다.
/// </summary>
public class FollowCam : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _smoothTime = 0.25f;
    [SerializeField] private float _minX = -0.078f;
    [SerializeField] private float _maxX = 66.7f;

    private Vector3 _velocity;

    public Transform Target => _target;

    public void SetTarget(Transform target)
    {
        _target = target;
    }

    private void LateUpdate()
    {
        if (_target == null)
        {
            return;
        }

        Vector3 current = transform.position;
        float targetX = Mathf.Clamp(_target.position.x, _minX, _maxX);
        Vector3 desired = new Vector3(targetX, current.y, current.z);

        transform.position = Vector3.SmoothDamp(current, desired, ref _velocity, _smoothTime);
    }
}
