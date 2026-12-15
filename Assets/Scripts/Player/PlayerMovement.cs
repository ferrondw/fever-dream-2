using System;
using UnityEngine;
using UnityEngine.Events;
using TMPro;
using UnityEngine.SceneManagement;
using Yakanashe.Wiper;

public class PlayerMovement : MonoBehaviour
{
    public MovementState state;
    public static bool canShoot = true;

    [SerializeField] private new Camera camera;
    [SerializeField] private new Rigidbody2D rigidbody;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private int numberOfPoints;
    [SerializeField] private float timeBetweenPoints;
    [SerializeField] private float forceMultiplier;
    [SerializeField] private Gradient stressColor;
    [SerializeField] private float stressColorMultiplier;
    [SerializeField] private float rayLength = 1.5f;
    [SerializeField] private LayerMask ignoreMask;
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private Vector2 cameraTargetStrength = new(0.3f, 0.15f);
    [SerializeField] private float cameraTargetMinDuration = 0.3f;

    [Space(20)] [SerializeField] private UnityEvent onPutt;
    [SerializeField] private UnityEvent onLand;
    public UnityEvent onBump;

    private Vector2 launchVelocity;
    private float _timeSincePuttHeld;
    private bool _puttTimerLocked;

    private void Start()
    {
        lineRenderer.positionCount = numberOfPoints;
        canShoot = true;
    }

    public void SetMovementState(MovementState stateToSet)
    {
        state = stateToSet;
    }

    private void Update()
    {
        var velocity = rigidbody.velocity;
        var targetSize = 7 + velocity.magnitude * 0.2f;

        camera.orthographicSize = Mathf.Lerp(camera.orthographicSize, targetSize, Time.deltaTime * 2);

        canShoot = CheckRays();

        if (canShoot && Input.GetMouseButton(0))
        {
            if (!_puttTimerLocked) _timeSincePuttHeld = Time.time;
            _puttTimerLocked = true;
            var worldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            worldPosition.z = 0;

            Vector2 force = (transform.position - worldPosition) * forceMultiplier;
            if (Time.time - _timeSincePuttHeld >= cameraTargetMinDuration)
            {
                var offset = new Vector2(force.x * cameraTargetStrength.x, (force.y * cameraTargetStrength.y) - (cameraTargetStrength.y * 0.5f));
                cameraTarget.position = (Vector2)transform.position + offset;
            }

            launchVelocity = force / rigidbody.mass;
            DrawArc(launchVelocity);
        }
        else if (canShoot && Input.GetMouseButtonUp(0))
        {
            ShootBall();
            cameraTarget.position = transform.position;
            _puttTimerLocked = false;
        }
        else
        {
            lineRenderer.enabled = false;
            cameraTarget.position = transform.position;
            _puttTimerLocked = false;
        }
    }

    private void DrawArc(Vector2 initialVelocity)
    {
        var diff = transform.position - camera.ScreenToWorldPoint(Input.mousePosition);
        var amount = Mathf.Clamp(Mathf.Clamp(diff.magnitude, 0, 20) / 30 - 0.2f, 0, 5);
        lineRenderer.startColor = stressColor.Evaluate(amount * stressColorMultiplier);
        var col = stressColor.Evaluate(amount * stressColorMultiplier);
        lineRenderer.endColor = new Color(col.r, col.g, col.b, 0);

        lineRenderer.enabled = true;
        var currentPosition = (Vector2)transform.position;
        var currentVelocity = initialVelocity;

        for (int i = 0; i < numberOfPoints; i++)
        {
            lineRenderer.SetPosition(i, currentPosition);

            currentPosition += currentVelocity * timeBetweenPoints;
            currentVelocity += Physics2D.gravity * (timeBetweenPoints);
        }
    }

    private void ShootBall()
    {
        rigidbody.velocity = launchVelocity;
        canShoot = false;
        var shakeAmount = launchVelocity.magnitude / 60;
        CameraFollow.Shake(0.1f, shakeAmount);
        lineRenderer.enabled = false;

        onPutt.Invoke();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        var collisionTransform = other.transform;
        var distanceY = transform.position.y - collisionTransform.position.y - collisionTransform.lossyScale.y / 2;
        if (!(distanceY > 0)) return; // on top of platform
        onLand.Invoke();
    }

    private bool CheckRays()
    {
        return Physics2D.OverlapCircle(transform.position, rayLength, ignoreMask);
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, rayLength);
    }
}