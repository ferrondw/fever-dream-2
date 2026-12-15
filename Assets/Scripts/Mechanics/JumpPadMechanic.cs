using System;
using UnityEngine;
using Yakanashe.Yautl;

public class JumpPadMechanic : MonoBehaviour, IMechanic
{
    [SerializeField] private float strength = 5;
    
    private Material _innerMaterial;
    
    private static readonly int _zRotation = Shader.PropertyToID("_ZRotation");

    private void Start()
    {
        var _material = transform.GetComponent<Renderer>().material;
        _innerMaterial = transform.GetChild(0).GetComponent<Renderer>().material;
        _material.SetFloat(_zRotation, transform.eulerAngles.z);
        _innerMaterial.SetFloat(_zRotation, transform.eulerAngles.z);
    }

    public void OnEnter(GameObject other)
    {
        other.TryGetComponent<Rigidbody2D>(out var component);
        if (!component) return;

        component.AddForce(strength * transform.up, ForceMode2D.Impulse);

        _innerMaterial.ShaderFloatTo("_GlowStrength", 2, 0).OnComplete(() =>
        {
            _innerMaterial.ShaderFloatTo("_GlowStrength", 0, 1f);
        });
    }
}