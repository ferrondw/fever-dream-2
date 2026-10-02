using System;
using UnityEngine;
using Yakanashe.Yautl;

public class JumpPadMechanic : MonoBehaviour, IMechanic
{
    [SerializeField] private float strength = 5;
    
    private Material _innerMaterial;

    private void Start()
    {
        _innerMaterial = transform.GetChild(0).GetComponent<Renderer>().material;
    }

    public void OnEnter(GameObject other)
    {
        other.TryGetComponent<Rigidbody2D>(out var component);
        if (!component) return;

        component.velocity = new Vector2(component.velocity.x, strength);

        _innerMaterial.ShaderFloatTo("_GlowStrength", 2, 0).OnComplete(() =>
        {
            _innerMaterial.ShaderFloatTo("_GlowStrength", 0, 1f);
        });
    }
}