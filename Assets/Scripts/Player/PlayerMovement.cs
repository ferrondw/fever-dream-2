using UnityEngine;
using UnityEngine.Events;

public class PlayerMovement : MonoBehaviour
{
    public MovementState state;
    public static bool canShoot = true;
    
    [SerializeField] private new Rigidbody2D rigidbody;
    
    [Header("Putt Prediction")]
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private int numberOfPoints = 40;
    [SerializeField] private float timeBetweenPoints = 0.04f;
    [SerializeField] private Gradient stressColor;
    [SerializeField] private float stressColorMultiplier;
    
    [Header("Putting")]
    [SerializeField] private float forceMultiplier = 3.2f;
    [SerializeField] private float groundCheckRadius = 0.8f;
    [SerializeField] private LayerMask groundLayerMask;
    
    [Header("Camera Tweaks")]
    [SerializeField] private new Camera camera;
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private Vector2 cameraTargetStrength = new(0.3f, 0.15f);
    [SerializeField] private float cameraTargetMinDuration = 0.3f;
    
    [Header("Sticking")]
    [SerializeField] private float stickForce = 5f;
    [SerializeField] private float unstickSpeedThreshold = 2f;
    
    [Header("Events")]
    [SerializeField] private UnityEvent onPutt;
    [SerializeField] private UnityEvent onBump;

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
        if (state == MovementState.Locked) return;
        var velocity = rigidbody.velocity;
        var targetSize = 7 + velocity.magnitude * 0.2f;

        camera.orthographicSize = Mathf.Lerp(camera.orthographicSize, targetSize, Time.deltaTime * 2);
        canShoot = IsNearGround();

        if (!canShoot)
        {
            lineRenderer.enabled = false;
            cameraTarget.position = transform.position;
            _puttTimerLocked = false;
            return;
        }

        if (Input.GetMouseButton(0))
        {
            if (!_puttTimerLocked) _timeSincePuttHeld = Time.time;
            _puttTimerLocked = true;
            var worldPosition = camera.ScreenToWorldPoint(Input.mousePosition);
            worldPosition.z = 0;

            Vector2 force = (transform.position - worldPosition) * forceMultiplier;
            if (Time.time - _timeSincePuttHeld >= cameraTargetMinDuration)
            {
                var offset = new Vector2(force.x * cameraTargetStrength.x, force.y * cameraTargetStrength.y - cameraTargetStrength.y * 0.5f);
                cameraTarget.position = (Vector2)transform.position + offset;
            }

            launchVelocity = force / rigidbody.mass;
            DrawArc(launchVelocity);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            ShootBall();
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

        onPutt?.Invoke();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        var collisionTransform = other.transform;
        onBump?.Invoke();
    }
    
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (rigidbody.velocity.magnitude < unstickSpeedThreshold)
            return;

        foreach (var contact in collision.contacts)
        {
            rigidbody.AddForce(-contact.normal * stickForce, ForceMode2D.Force);
        }
    }


    private bool IsNearGround()
    {
        return Physics2D.OverlapCircle(transform.position, groundCheckRadius, groundLayerMask);
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, groundCheckRadius);
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)rigidbody.velocity);
    }
}