using UnityEngine;
using Yakanashe.Wiper;
using Yakanashe.Yautl;
using Yakapedia;
using EaseType = Yakanashe.Yautl.EaseType;

public class LavaMechanic : MonoBehaviour, IMechanic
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
        
        other.TryGetComponent<Rigidbody2D>(out var rb);
        if (!rb) return;

        component.SetMovementState(MovementState.Locked);
        rb.bodyType = RigidbodyType2D.Static;
        _camera.OrthographicSizeTo(0.1f, 1f, EaseType.InCubic);
        _transition.In(0.3f, Utility.ReloadCurrentScene);
    }
}