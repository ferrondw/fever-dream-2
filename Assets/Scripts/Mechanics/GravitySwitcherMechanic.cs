using UnityEngine;
using Yakanashe.Yautl;

public class GravitySwitcherMechanic : MonoBehaviour, IMechanic
{
    public void OnEnter(GameObject other)
    {
        other.TryGetComponent<Rigidbody2D>(out var component);
        if (!component) return;

        component.gravityScale *= -1;
    }
}