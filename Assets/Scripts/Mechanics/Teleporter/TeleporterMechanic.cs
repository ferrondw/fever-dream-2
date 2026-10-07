using UnityEngine;
using Yakanashe.Yautl;

public class TeleporterMechanic : MonoBehaviour, IMechanic
{
    [SerializeField] private Transform endPosition;

    private Rigidbody2D _cachedRigidbody;

    public void OnEnter(GameObject other)
    {
        other.TryGetComponent<PlayerMovement>(out var component);
        if (!component) return;

        _cachedRigidbody = component.RigidBody;
        component.SetMovementState(MovementState.Locked);

        component.transform.MoveTo(transform.position, 0.5f, EaseType.InCubic);
        component.transform.EulerRotateTo(new Vector3(0, 0, 1080), 0.5f, EaseType.InCubic); // 3 full rotations, temporary fix though...
        component.transform.ScaleTo(new Vector3(0.1f, 0.1f, 0.1f), 0.5f, EaseType.InCubic).OnComplete(() =>
        {
            component.transform.MoveTo(endPosition.position, 0.5f, EaseType.InOutCubic).OnComplete(() =>
            {
                component.SetMovementState(MovementState.Idle);
                component.RigidBody = _cachedRigidbody;
                component.transform.ScaleTo(component.DefaultScale, 0.5f, EaseType.OutCubic);
            });
        });
    }
}