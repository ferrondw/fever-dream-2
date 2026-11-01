using UnityEngine;
using Yakanashe.Yautl;

public class TeleporterMechanic : MonoBehaviour, IMechanic
{
    [SerializeField] private Transform endPosition;

    private Vector2 _cachedRigidbodyVelocity;
    private float _cachedRigidbodyRotation;

    public void OnEnter(GameObject other)
    {
        other.TryGetComponent<Rigidbody2D>(out var component);
        if (!component) return;

        _cachedRigidbodyVelocity = component.velocity;
        _cachedRigidbodyRotation = component.angularVelocity;

        component.TryGetComponent<PlayerMovement>(out var playerMovement);
        playerMovement?.SetMovementState(MovementState.Locked);

        var resetScale = component.transform.localScale;

        component.transform.MoveTo(transform.position, 0.5f, EaseType.InCubic);
        component.transform.EulerRotateTo(new Vector3(0, 0, 1080), 0.5f, EaseType.InCubic);
        component.transform.ScaleTo(new Vector3(0.1f, 0.1f, 0.1f), 0.5f, EaseType.InCubic).OnComplete(() =>
        {
            component.transform.MoveTo(endPosition.position, 0.5f, EaseType.InOutCubic).OnComplete(() =>
            {
                playerMovement?.SetMovementState(MovementState.Idle);
                component.velocity = _cachedRigidbodyVelocity;
                component.angularVelocity = _cachedRigidbodyRotation;
                component.transform.ScaleTo(resetScale, 0.5f, EaseType.OutCubic);
            });
        });
    }
}