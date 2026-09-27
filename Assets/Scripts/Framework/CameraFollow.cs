using System.Collections;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow instance;

    [SerializeField] private float smoothTime;
    [SerializeField] private Collider2D bounds;
    [SerializeField] private Transform target;
    [SerializeField] private float baseOrthoSize = 5;
    [SerializeField] private float velocityOrthoMultiplier = 0.55f;

    [SerializeField] private bool visualizeClampedTarget = true;
    [SerializeField] private bool clampTargetToBounds = true;

    private Camera _cam;
    private Vector3 _velocity = Vector3.zero;

    private Vector3 _shakeOffset = Vector3.zero;
    private float _timeAtCurrentFrame;
    private float _timeAtLastFrame;
    private float _fakeDelta;
    private Rigidbody2D _targetRigidbody;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        _cam = GetComponent<Camera>();
        _targetRigidbody = target.GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        _timeAtCurrentFrame = Time.realtimeSinceStartup;
        _fakeDelta = _timeAtCurrentFrame - _timeAtLastFrame;
        _timeAtLastFrame = _timeAtCurrentFrame;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        var delta = (clampTargetToBounds ? ClampToBounds(target.position) : target.position) -
                    _cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 10));
        var destination = transform.position + delta;
        transform.position = Vector3.SmoothDamp(transform.position, destination, ref _velocity, smoothTime);
        transform.position += _shakeOffset;
        _cam.orthographicSize = Mathf.Lerp(_cam.orthographicSize,
            baseOrthoSize + _targetRigidbody.velocity.magnitude * velocityOrthoMultiplier, Time.deltaTime * 2);
        transform.position = ClampToBounds(transform.position);

        if (visualizeClampedTarget) Debug.DrawLine(target.position, ClampToBounds(target.position), Color.green);
    }

    public static void Shake(float duration, float amount)
    {
        instance.StopAllCoroutines();
        instance.StartCoroutine(instance.cShake(duration, amount));
    }

    private IEnumerator cShake(float duration, float amount)
    {
        while (duration > 0)
        {
            _shakeOffset = Random.insideUnitSphere * amount;
            duration -= _fakeDelta;
            yield return null;
        }

        _shakeOffset = Vector3.zero;
    }

    private Vector3 ClampToBounds(Vector3 toClamp)
    {
        if (!bounds) return toClamp;

        var cameraHeight = _cam.orthographicSize * 2f;
        var cameraWidth = cameraHeight * _cam.aspect;

        var minPosition = bounds.bounds.min;
        var maxPosition = bounds.bounds.max;

        var clampedX = Mathf.Clamp(toClamp.x, minPosition.x + cameraWidth / 2f, maxPosition.x - cameraWidth / 2f);
        var clampedY = Mathf.Clamp(toClamp.y, minPosition.y + cameraHeight / 2f, maxPosition.y - cameraHeight / 2f);
        return  new Vector3(clampedX, clampedY, toClamp.z);
    }
}