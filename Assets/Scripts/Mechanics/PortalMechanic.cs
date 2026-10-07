using UnityEngine;
using Yakanashe.Wiper;
using Yakanashe.Yautl;
using Yakapedia;
using EaseType = Yakanashe.Yautl.EaseType;

public class PortalMechanic : MonoBehaviour, IMechanic
{
    private Transition _transition;
    private Camera _camera;

    private void Start()
    {
        _transition ??= FindAnyObjectByType<Transition>();
        _camera ??= FindAnyObjectByType<Camera>();
    }

    public void OnEnter(GameObject other)
    {
        other.TryGetComponent<PlayerMovement>(out var component);
        if (!component) return;

        component.SetMovementState(MovementState.Locked);

        component.transform.MoveTo(transform.position, 0.5f, EaseType.InCubic);
        component.transform.EulerRotateTo(new Vector3(0, 0, 1000), 0.5f, EaseType.InCubic);
        component.transform.ScaleTo(Vector3.zero, 0.5f, EaseType.InCubic);
        _camera.OrthographicSizeTo(0.1f, 1f, EaseType.InCubic);
        _transition.In(0.3f, Utility.ReloadCurrentScene);
    }
}
