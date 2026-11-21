using System.Collections.Generic;
using UnityEngine;
using Yakanashe.Yautl;

public class TeleporterMechanic : MonoBehaviour, IMechanic
{
    [SerializeField] private Transform endPosition;

    private readonly List<GameObject> _currentTeleports = new();

    public void OnEnter(GameObject other)
    {
        if (_currentTeleports.Contains(other)) return;
        _currentTeleports.Add(other);

        other.TryGetComponent<Rigidbody2D>(out var component);
        if (!component) return;

        var cachedVelocity = component.velocity;
        var cachedAngularVelocity = component.angularVelocity;
        var cachedScale = component.transform.localScale;
        var cachedSimulated = component.simulated;

        component.simulated = false;
        component.transform.MoveTo(transform.position, 0.3f, EaseType.InCubic);
        component.transform.ScaleTo(new Vector3(0.1f, 0.1f, 0.1f), 0.3f, EaseType.InCubic).OnComplete(() =>
        {
            component.transform.MoveTo(endPosition.position, 0.3f, EaseType.InOutCubic).OnComplete(() =>
            {
                component.simulated = cachedSimulated;
                component.velocity = cachedVelocity;
                component.angularVelocity = cachedAngularVelocity;
                component.transform.ScaleTo(cachedScale, 0.08f, EaseType.OutCubic);

                _currentTeleports.Remove(other);
            });
        });
    }
}